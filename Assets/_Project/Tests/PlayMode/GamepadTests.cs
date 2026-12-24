using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>仮想のゲームパッドだけで、設定・確認・ポーズを操作できることを確かめる。</summary>
    public sealed class GamepadTests : ScreenTestBase
    {
        [UnitySetUp]
        public IEnumerator Connect()
        {
            yield return ConnectGamepad();
        }

        [UnityTest]
        public IEnumerator SettingsAndDialogCloseByB()
        {
            yield return Select("Settings Button");
            yield return Press(pad.buttonSouth);
            yield return null;
            yield return PushStick(Vector2.right);
            Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.6f).Within(0.001f));
            yield return Press(pad.buttonEast);
            yield return WaitForSettingsToClose();
            Assert.That(SelectedName, Is.EqualTo("Settings Button"));

            // B は「いいえ」と同じ。
            bool cancelled = false;
            Dialog.Show("質問", string.Empty, null, () => cancelled = true);
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("No Button"));
            yield return Press(pad.buttonEast);
            yield return null;
            Assert.That(cancelled, Is.True);
            Assert.That(SelectedName, Is.EqualTo("Settings Button"));
        }

        [UnityTest]
        public IEnumerator StartPausesAndBackClosesOneScreenAtATime()
        {
            yield return OpenGame();
            string before = SelectedName;
            yield return Press(pad.startButton);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            yield return Press(pad.startButton);
            yield return WaitForSettingsToClose();
            Assert.That(Time.timeScale, Is.EqualTo(1f));

            yield return Press(pad.startButton);
            yield return null;
            yield return Select("Return To Title Button");
            yield return Press(pad.buttonSouth);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("No Button"));

            yield return Press(pad.buttonEast);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("Return To Title Button"), "1回の B で閉じるのは確認だけ");
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            yield return Press(pad.buttonEast);
            yield return WaitForSettingsToClose();
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(SelectedName, Is.EqualTo(before));
        }
    }
}
