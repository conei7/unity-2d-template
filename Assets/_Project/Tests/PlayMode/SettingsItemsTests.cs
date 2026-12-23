using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>設定の項目が効くこと、残ること、前の版の記録を読めることを確かめる。</summary>
    public sealed class SettingsItemsTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator EverySettingChangesByKeyboard()
        {
            GameSettings.ShakeStrength = 1f;
            GameSettings.ReduceFlash = false;
            yield return Press(keyboard.escapeKey);
            yield return null;
            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("画面のゆれ"));
            yield return Press(keyboard.leftArrowKey);
            Assert.That(GameSettings.ShakeStrength, Is.EqualTo(0.9f).Within(0.001f));
            Assert.That(ValueOf("Shake Row"), Is.EqualTo("90"));

            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.enterKey);
            Assert.That(GameSettings.ReduceFlash, Is.True);
            Assert.That(ValueOf("Reduce Flash Row"), Is.EqualTo("オン"));
            yield return Press(keyboard.rightArrowKey);
            Assert.That(GameSettings.ReduceFlash, Is.True, "オンのときに右を押しても変わらない");
            yield return Press(keyboard.leftArrowKey);
            Assert.That(GameSettings.ReduceFlash, Is.False);
            Assert.That(ValueOf("Reduce Flash Row"), Is.EqualTo("オフ"));

            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.enterKey);
            Assert.That(GameSettings.FullScreen, Is.True);
            Assert.That(ValueOf("Full Screen Row"), Is.EqualTo("オン"));
        }

        [UnityTest]
        public IEnumerator SettingsAreShownAgainAfterReopening()
        {
            GameSettings.ShakeStrength = 0.4f;
            GameSettings.ReduceFlash = true;
            PlayerPrefs.Save();
            yield return ReopenWithSavedValues();
            Assert.That(ValueOf("Shake Row"), Is.EqualTo("40"));
            Assert.That(ValueOf("Reduce Flash Row"), Is.EqualTo("オン"));
        }

        [UnityTest]
        public IEnumerator SaveFromThePreviousVersionIsRead()
        {
            // 前の版が残したのは音量の2つだけ。
            PlayerPrefs.DeleteKey(GameSettings.ShakeKey);
            PlayerPrefs.DeleteKey(GameSettings.ReduceFlashKey);
            PlayerPrefs.SetFloat("Audio.BgmVolume", 0.3f);
            PlayerPrefs.SetFloat("Audio.SeVolume", 0.6f);
            yield return ReopenWithSavedValues();
            Assert.That(ValueOf("BGM Row"), Is.EqualTo("30"));
            Assert.That(ValueOf("SE Row"), Is.EqualTo("60"));
            Assert.That(ValueOf("Shake Row"), Is.EqualTo("100"), "記録が無ければ作ったとおりにゆれる");
            Assert.That(ValueOf("Reduce Flash Row"), Is.EqualTo("オフ"));
        }

        [UnityTest]
        public IEnumerator ShakeFollowsTheSettingAndReturnsToTheSamePlace()
        {
            var target = new GameObject("Shake Target");
            target.transform.position = new Vector3(3f, 2f, -10f);
            Vector3 home = target.transform.position;
            var shake = target.AddComponent<ScreenShake>();

            GameSettings.ShakeStrength = 0f;
            float none = 0f;
            yield return MeasureShake(shake, home, value => none = value);
            GameSettings.ShakeStrength = 0.3f;
            float weak = 0f;
            yield return MeasureShake(shake, home, value => weak = value);
            GameSettings.ShakeStrength = 1f;
            float strong = 0f;
            yield return MeasureShake(shake, home, value => strong = value);

            Assert.That(none, Is.EqualTo(0f));
            Assert.That(weak, Is.GreaterThan(0f));
            Assert.That(strong, Is.GreaterThan(weak));
            Assert.That(Vector3.Distance(target.transform.position, home), Is.LessThan(0.0001f));
            Object.Destroy(target);
        }

        [UnityTest]
        public IEnumerator FlashFollowsTheSettingAndNeverBlinksFast()
        {
            var target = new GameObject("Flash Target", typeof(RectTransform), typeof(Image));
            target.transform.SetParent(Object.FindAnyObjectByType<Canvas>().transform, false);
            var image = target.GetComponent<Image>();
            var flash = target.AddComponent<ScreenFlash>();
            Assert.That(image.enabled, Is.False);

            GameSettings.ReduceFlash = false;
            flash.Flash(new Color(1f, 1f, 1f, 0.5f));
            float normal = image.color.a;
            GameSettings.ReduceFlash = true;
            flash.Flash(new Color(1f, 1f, 1f, 0.5f));
            float reduced = image.color.a;
            Assert.That(normal, Is.EqualTo(0.5f).Within(0.01f));
            Assert.That(reduced, Is.EqualTo(0.2f).Within(0.01f));

            flash.Flash(Color.white);
            flash.Flash(Color.red);
            Assert.That(image.color.g, Is.EqualTo(1f), "1秒に4回目は光らない");
            yield return WaitUntil(() => !image.enabled);
            Object.Destroy(target);
        }

        [UnityTest]
        public IEnumerator SettingsScreenShowsASampleOfShakeAndFlash()
        {
            GameSettings.ReduceFlash = false;
            GameSettings.ShakeStrength = 0.9f;
            yield return Press(keyboard.escapeKey);
            yield return null;
            Transform menu = GameObject.Find("Settings Panel/Menu").transform;
            Vector3 home = menu.localPosition;
            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.downArrowKey);
            input.Press(keyboard.rightArrowKey);
            float farthest = 0f;
            for (int i = 0; i < 30; i++)
            {
                yield return null;
                farthest = Mathf.Max(farthest, Vector3.Distance(menu.localPosition, home));
            }

            input.Release(keyboard.rightArrowKey);
            Assert.That(farthest, Is.GreaterThan(0.5f), "ポーズ中でも見本がゆれる");
            Assert.That(menu.localPosition.x, Is.EqualTo(home.x).Within(0.01f), "横にゆらすとスライダーの値がぶれる");

            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.enterKey);
            var image = Object.FindAnyObjectByType<ScreenFlash>().GetComponent<Image>();
            Assert.That(image.enabled, Is.True);
            yield return WaitUntil(() => !image.enabled);
            yield return Press(keyboard.escapeKey);
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            Assert.That(Vector3.Distance(menu.localPosition, home), Is.LessThan(0.01f));
        }

        private static string ValueOf(string row)
        {
            return GameObject.Find(row + "/Value").GetComponent<TMP_Text>().text;
        }

        // 起動し直したときと同じように、残っている記録から読み直して設定を開く。
        private IEnumerator ReopenWithSavedValues()
        {
            Object.Destroy(AudioManager.Instance.gameObject);
            yield return null;
            yield return SceneManager.LoadSceneAsync("Title");
            yield return null;
            yield return null;
            yield return Press(keyboard.escapeKey);
            yield return null;
        }

        private static IEnumerator MeasureShake(ScreenShake shake, Vector3 home, System.Action<float> result)
        {
            float farthest = 0f;
            float end = Time.realtimeSinceStartup + 0.8f;
            shake.Shake();
            while (Time.realtimeSinceStartup < end)
            {
                yield return null;
                farthest = Mathf.Max(farthest, Vector3.Distance(shake.transform.position, home));
            }

            result(farthest);
        }
    }
}
