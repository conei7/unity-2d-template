using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>仮想のゲームパッドだけで全画面を行き来できることを確かめる。</summary>
    public sealed class GamepadTests : ScreenTestBase
    {
        private Gamepad pad;

        [UnitySetUp]
        public IEnumerator ConnectGamepad()
        {
            // 遊んでいる途中でつないだときと同じように、画面が開いてから足す。
            pad = InputSystem.AddDevice<Gamepad>();
            yield return null;
        }

        [UnityTest]
        public IEnumerator GamepadGoesAroundEveryScreen()
        {
            // 記録の4画面。どれも B で前の画面へ戻る。
            yield return Press(pad.dpad.down);
            Assert.That(SelectedLabel, Is.EqualTo("記録"));
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Extras");
            string[] screens = { "Statistics", "Achievements", "Gallery", "Credits" };
            for (int i = 0; i < screens.Length; i++)
            {
                for (int step = 0; step < i; step++)
                {
                    yield return Press(pad.dpad.down);
                }

                yield return Press(pad.buttonSouth);
                yield return WaitForScene(screens[i]);
                yield return Press(pad.buttonEast);
                yield return WaitForScene("Extras");
                Assert.That(SelectedLabel, Is.EqualTo("統計"));
            }

            yield return Press(pad.buttonEast);
            yield return WaitForScene("Title");

            // 設定。スティックで選び、左右で音量を変え、B で閉じる。
            AudioManager.Instance.SetBgmVolume(0.5f);
            yield return PushStick(Vector2.down);
            yield return PushStick(Vector2.down);
            Assert.That(SelectedLabel, Is.EqualTo("設定"));
            yield return Press(pad.buttonSouth);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("音楽"));
            yield return PushStick(Vector2.right);
            Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.6f).Within(0.001f));
            yield return Press(pad.buttonEast);
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            Assert.That(SelectedLabel, Is.EqualTo("設定"));

            // 終了の確認。B は「いいえ」と同じ。
            yield return Press(pad.dpad.down);
            yield return Press(pad.buttonSouth);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("いいえ"));
            yield return Press(pad.buttonEast);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("終了"));

            // ゲームから結果を通ってタイトルへ。
            yield return Press(pad.dpad.down);
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Game");
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Result");
            Assert.That(SelectedLabel, Is.EqualTo("もう一回"));
            yield return Press(pad.dpad.down);
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator StartPausesAndBackClosesOneScreenAtATime()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            yield return null;
            yield return Press(pad.startButton);
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Press(pad.startButton);
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            yield return Press(pad.startButton);
            yield return null;
            yield return Press(pad.dpad.up);
            yield return Press(pad.dpad.left);
            Assert.That(SelectedLabel, Is.EqualTo("タイトルへ戻る"));
            yield return Press(pad.buttonSouth);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("いいえ"));

            yield return Press(pad.buttonEast);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("タイトルへ戻る"), "1回の B で閉じるのは確認だけ");
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            yield return Press(pad.buttonEast);
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(SelectedLabel, Is.EqualTo("クリアする"));
        }

        [UnityTest]
        public IEnumerator BackClosesTheGalleryDetailBeforeLeaving()
        {
            yield return SceneManager.LoadSceneAsync("Gallery");
            yield return null;
            yield return null;
            string item = SelectedLabel;
            yield return Press(pad.buttonSouth);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("とじる"));
            yield return Press(pad.buttonEast);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo(item));
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Gallery"));
            yield return Press(pad.buttonEast);
            yield return WaitForScene("Extras");
        }

        [UnityTest]
        public IEnumerator LongCreditsScrollByStick()
        {
            yield return SceneManager.LoadSceneAsync("Credits");
            yield return null;
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            yield return MakeCreditsLong(scroll);

            input.Set(pad.leftStick, Vector2.down);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition <= 0.01f);
            input.Set(pad.leftStick, Vector2.up);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition >= 0.99f);
            input.Set(pad.leftStick, Vector2.zero);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("もどる"));
        }

        [UnityTest]
        public IEnumerator EverySettingChangesByGamepad()
        {
            GameSettings.ShakeStrength = 1f;
            GameSettings.ReduceFlash = false;
            yield return Press(pad.startButton);
            yield return null;
            yield return Press(pad.dpad.down);
            yield return Press(pad.dpad.down);
            Assert.That(SelectedLabel, Is.EqualTo("画面のゆれ"));
            yield return PushStick(Vector2.left);
            Assert.That(GameSettings.ShakeStrength, Is.EqualTo(0.9f).Within(0.001f));

            yield return Press(pad.dpad.down);
            Assert.That(SelectedLabel, Is.EqualTo("光を弱める"));
            yield return Press(pad.buttonSouth);
            Assert.That(GameSettings.ReduceFlash, Is.True);
            yield return PushStick(Vector2.left);
            Assert.That(GameSettings.ReduceFlash, Is.False);

            yield return Press(pad.dpad.down);
            Assert.That(SelectedLabel, Is.EqualTo("全画面"));
            yield return Press(pad.dpad.right);
            Assert.That(GameSettings.FullScreen, Is.True);
            yield return Press(pad.buttonSouth);
            Assert.That(GameSettings.FullScreen, Is.False);
        }

        [UnityTest]
        public IEnumerator LongRecordsScrollByStick()
        {
            yield return OpenAchievementsWithManyItems(12);
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            input.Set(pad.leftStick, Vector2.down);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition <= 0.01f);
            input.Set(pad.leftStick, Vector2.zero);
            yield return Press(pad.buttonEast);
            yield return WaitForScene("Extras");
        }

        [UnityTest]
        public IEnumerator KeyHintFollowsTheLastDevice()
        {
            var hint = GameObject.Find("UI Canvas/Help Footer/Key Hint").GetComponent<TMP_Text>();
            yield return Press(keyboard.downArrowKey);
            Assert.That(hint.text, Is.EqualTo("Enter 決定"));
            yield return Press(pad.dpad.down);
            Assert.That(hint.text, Is.EqualTo("A 決定"));

            input.Set(pad.leftStick, new Vector2(0.1f, 0f));
            yield return Press(keyboard.downArrowKey);
            yield return null;
            Assert.That(hint.text, Is.EqualTo("Enter 決定"), "スティックのわずかな傾きでは替わらない");
        }

        private IEnumerator PushStick(Vector2 direction)
        {
            input.Set(pad.leftStick, direction);
            yield return null;
            input.Set(pad.leftStick, Vector2.zero);
            yield return null;
        }
    }
}
