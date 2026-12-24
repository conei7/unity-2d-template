using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>ゲームのシーンでのポーズを確かめる。シーンの中身を作り替えても通る。</summary>
    public sealed class PauseTests : ScreenTestBase
    {
        [UnitySetUp]
        public IEnumerator StartFromTheGame()
        {
            yield return OpenGame();
        }

        // ポーズのキーは作品で変えられるので、プレハブに決めてあるキーを全部試す。
        [UnityTest]
        public IEnumerator EveryPauseKeyStopsAndContinuesTheGame()
        {
            // 遊びの画面の並びが、開いてしばらく何も受け付けないこともある。
            yield return WaitForInput();
            string before = SelectedName;
            KeyControl[] keys = Settings.PauseAction.controls.OfType<KeyControl>().ToArray();
            Assert.That(keys, Is.Not.Empty, "SettingsMenu の Pause Action にキーが無い");
            foreach (KeyControl key in keys)
            {
                yield return Press(key);
                Assert.That(Time.timeScale, Is.EqualTo(0f), key.name);
                Assert.That(GameTime.IsPaused, Is.True, key.name);
                yield return Press(key);
                yield return WaitForSettingsToClose();
                Assert.That(Time.timeScale, Is.EqualTo(1f), key.name);
                Assert.That(GameTime.IsPaused, Is.False, key.name);
                Assert.That(SelectedName, Is.EqualTo(before), key.name);
            }
        }

        [UnityTest]
        public IEnumerator EnterRightAfterPausingContinues()
        {
            yield return Press(keyboard.escapeKey);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("Close Button"));

            yield return Press(keyboard.enterKey);
            yield return WaitUntil(() => Time.timeScale > 0f);
            Assert.That(SettingsPanel.activeSelf, Is.False, "ゲームの画面が見えてから動き出す");
            Assert.That(GameTime.IsPaused, Is.True, "動き出したフレームは、まだポーズ中として扱う");
            yield return null;
            Assert.That(GameTime.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator PausingAgainBeforeTheGameMovesKeepsItStopped()
        {
            yield return OpenSettings();
            Settings.Close();
            yield return null;
            Settings.Open();
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            Settings.Close();
            yield return WaitForSettingsToClose();
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator HoldingAMoveKeyWhilePausingMovesNothing()
        {
            // 押しっぱなしの送りが始まるまで、左へ走ってからポーズする。
            input.Press(keyboard.aKey);
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Press(keyboard.escapeKey);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(SelectedName, Is.EqualTo("Close Button"), "となりのボタンへ動くと、うっかり押してしまう");
            Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.5f).Within(0.001f));

            input.Release(keyboard.aKey);
            yield return null;
            yield return Press(keyboard.leftArrowKey);
            Assert.That(SelectedName, Is.Not.EqualTo("Close Button"), "離したあとはふつうに動く");
        }

        [UnityTest]
        public IEnumerator RetryStartsTheSameSceneAgain()
        {
            var leftover = new GameObject("前の回の物");
            yield return OpenSettings();
            yield return Select("Retry Button");
            yield return Press(keyboard.enterKey);
            yield return WaitUntil(() => leftover == null);
            yield return WaitForScene(GameScene);
            yield return WaitForPlay();
            Assert.That(SettingsPanel.activeSelf, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator ReturningToTitleAsksFirst()
        {
            yield return OpenSettings();
            yield return Select("Return To Title Button");
            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("No Button"));
            yield return Press(keyboard.escapeKey);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("Return To Title Button"), "1回の Esc で閉じるのは確認だけ");
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            yield return Press(keyboard.enterKey);
            yield return null;
            yield return Press(keyboard.leftArrowKey);
            Assert.That(SelectedName, Is.EqualTo("Yes Button"));
            yield return Press(keyboard.enterKey);
            Assert.That(Time.timeScale, Is.EqualTo(0f), "画面が替わるまで、止めたゲームは動かない");
            yield return WaitForScene("Title");
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator QuestionDuringPlayStopsTheGame()
        {
            bool answered = false;
            Dialog.Show("次の階へ進みますか？", string.Empty, () => answered = true);
            yield return null;
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Press(keyboard.leftArrowKey);
            Assert.That(SelectedName, Is.EqualTo("Yes Button"));

            input.Press(keyboard.spaceKey);
            yield return null;
            Assert.That(answered, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(GameTime.IsPaused, Is.True, "答えたボタンで、自機がジャンプしない");
            input.Release(keyboard.spaceKey);
            yield return null;
            Assert.That(GameTime.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator PauseCanBeRefusedForAWhile()
        {
            const string Guide = "UI Canvas/Help Footer/Key Hint";
            bool hasGuide = IsShown(Guide);
            Settings.CanOpen = false;
            Assert.That(IsShown("Open Button"), Is.False);
            Assert.That(IsShown(Guide), Is.False, "押せないキーの案内は出さない");
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.False);

            Settings.CanOpen = true;
            Assert.That(IsShown("Open Button"), Is.True);
            Assert.That(IsShown(Guide), Is.EqualTo(hasGuide));
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator SwitchingTheMenuOffWhileOpenDoesNotLeaveTheGameStopped()
        {
            SettingsMenuController settings = Settings;
            yield return OpenSettings();
            settings.RequestReturnToTitle();
            settings.gameObject.SetActive(false);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            yield return null;
            settings.gameObject.SetActive(true);
            yield return null;
            Assert.That(SettingsPanel.activeSelf, Is.False);
            Assert.That(IsShown("Dialog Panel"), Is.False);
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.True, "もう一度オンにしたあともポーズできる");
        }
    }
}
