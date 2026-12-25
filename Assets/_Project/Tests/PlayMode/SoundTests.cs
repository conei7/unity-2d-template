using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>曲の入れ替わりと大きさ、効果音の重なりを確かめる。</summary>
    public sealed class SoundTests : ScreenTestBase
    {
        private static AudioSource[] Sources => AudioManager.Instance.GetComponentsInChildren<AudioSource>();

        [UnityTest]
        public IEnumerator EmptySceneBgmStopsTheMusicOfThePreviousScene()
        {
            AudioClip clip = MakeClip(10f);
            AudioManager.Instance.PlayBgm(clip);
            yield return null;
            AudioSource bgm = Playing(clip).Single();
            new GameObject("Scene Bgm").AddComponent<SceneBgm>();
            yield return WaitUntil(() => bgm.clip != clip);
        }

        [UnityTest]
        public IEnumerator MusicIsQuieterWhilePausedButNotWhileItsVolumeIsChosen()
        {
            yield return OpenGame();
            AudioClip clip = MakeClip(10f);
            AudioManager.Instance.PlayBgm(clip, 0.8f);
            yield return null;
            AudioSource bgm = Playing(clip).Single();
            Assert.That(bgm.volume, Is.EqualTo(0.8f).Within(0.001f));

            yield return OpenSettings();
            yield return WaitUntil(() => bgm.volume < 0.5f);
            if (HasSettingsRow("BGM Row"))
            {
                yield return Select("BGM Row");
                yield return WaitUntil(() => bgm.volume > 0.79f);
                yield return Select("Close Button");
                yield return WaitUntil(() => bgm.volume < 0.5f);
            }

            Settings.Close();
            yield return WaitUntil(() => bgm.volume > 0.79f);
        }

        [UnityTest]
        public IEnumerator SoundEffectsOverlapWithTheirOwnPitch()
        {
            AudioClip clip = MakeClip(1f);
            AudioManager.Instance.PlaySe(clip, 0.5f, 0.9f);
            AudioManager.Instance.PlaySe(clip, 1f, 1.1f);
            yield return null;
            Assert.That(Playing(clip).Select(source => source.pitch), Is.EquivalentTo(new[] { 0.9f, 1.1f }));
        }

        [UnityTest]
        public IEnumerator SameSoundIsNotPiledUp()
        {
            AudioClip clip = MakeClip(5f);
            for (int i = 0; i < 40; i++)
            {
                AudioManager.Instance.PlaySe(clip);
            }

            yield return null;
            Assert.That(Playing(clip), Has.Length.EqualTo(2), "いちどに重ねると音が割れる");

            // 少し間が空けば、前の音が鳴っていても重ねて鳴らす。鳴らせる数を超えてもエラーにならない。
            for (int i = 0; i < Sources.Length + 1; i++)
            {
                yield return new WaitForSecondsRealtime(0.1f);
                AudioManager.Instance.PlaySe(clip);
            }

            Assert.That(Playing(clip), Has.Length.GreaterThan(2));
        }

        [UnityTest]
        public IEnumerator RightClickMakesNoSound()
        {
            AudioClip submit = UiThemeSettings.Instance.SubmitSound;
            if (submit == null)
            {
                Assert.Ignore("ボタンの音を決めていない");
            }

            yield return MoveMouse(ScreenPoint(GameObject.Find("Settings Button"), 0.5f));
            ForgetSounds();
            yield return Press(mouse.rightButton);
            Assert.That(Sources.Any(source => source.clip == submit), Is.False);
            yield return Click();
            Assert.That(Sources.Any(source => source.clip == submit), Is.True);
        }

        // 「買う」や「1手戻す」は、押した処理の中で押せなくすることがある。
        [UnityTest]
        public IEnumerator ButtonThatLocksItselfSoundsOnlyOnce()
        {
            AudioClip submit = UiThemeSettings.Instance.SubmitSound;
            if (submit == null)
            {
                Assert.Ignore("ボタンの音を決めていない");
            }

            var button = GameObject.Find("Settings Button").GetComponent<Button>();
            button.onClick.AddListener(() => button.interactable = false);
            yield return Select("Settings Button");
            ForgetSounds();
            yield return Press(keyboard.enterKey);
            Assert.That(Sources.Any(source => source.clip == submit), Is.True);

            Settings.Close();
            yield return WaitForSettingsToClose();
            ForgetSounds();
            yield return MoveMouse(ScreenPoint(button.gameObject, 0.5f));
            yield return Click();
            Assert.That(Sources.Any(source => source.clip == submit), Is.False, "押せないボタンは鳴らない");
        }

        // お金が足りない品物のように、薄く見せても選べて、押されたらコードで断るボタン。断った音と重ならないようにする。
        [UnityTest]
        public IEnumerator ButtonThatLooksLockedIsPressedWithoutItsSound()
        {
            AudioClip submit = UiThemeSettings.Instance.SubmitSound;
            if (submit == null)
            {
                Assert.Ignore("ボタンの音を決めていない");
            }

            GameObject button = GameObject.Find("Settings Button");
            button.GetComponent<UiSelectableFeel>().LooksLocked = true;
            yield return Select("Settings Button");
            Assert.That(button.GetComponentInChildren<CanvasGroup>().alpha, Is.LessThan(1f));
            ForgetSounds();
            yield return Press(keyboard.enterKey);
            Assert.That(SettingsPanel.activeSelf, Is.True, "押したことはコードに届く");
            Assert.That(Sources.Any(source => source.clip == submit), Is.False);
        }

        [UnityTest]
        public IEnumerator PausingByKeySoundsLikeAButton()
        {
            AudioClip submit = UiThemeSettings.Instance.SubmitSound;
            if (submit == null)
            {
                Assert.Ignore("ボタンの音を決めていない");
            }

            foreach (KeyControl key in Settings.PauseAction.controls.OfType<KeyControl>().ToArray())
            {
                foreach (string action in new[] { "開く", "閉じる" })
                {
                    ForgetSounds();
                    yield return Press(key);
                    Assert.That(Sources.Count(source => source.clip == submit), Is.EqualTo(1), $"{key.name} で{action}とき");
                }
            }
        }

        private static void ForgetSounds()
        {
            foreach (AudioSource source in Sources)
            {
                source.clip = null;
            }
        }

        private static AudioSource[] Playing(AudioClip clip)
        {
            return Sources.Where(source => source.clip == clip && source.isPlaying).ToArray();
        }

        private static AudioClip MakeClip(float seconds)
        {
            const int Rate = 22050;
            return AudioClip.Create("Test Clip", Mathf.CeilToInt(Rate * seconds), 1, Rate, false);
        }
    }
}
