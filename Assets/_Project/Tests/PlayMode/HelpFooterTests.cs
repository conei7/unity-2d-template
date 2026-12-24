using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>画面の下の案内を確かめる。タイトルから案内を外した作品では、このファイルごと消す。</summary>
    public sealed class HelpFooterTests : ScreenTestBase
    {
        private static string KeyHint =>
            GameObject.Find("UI Canvas/Help Footer/Key Hint").GetComponent<TMP_Text>().text;

        private static string SettingsHelp =>
            SettingsPanel.transform.Find("Help Footer/Help").GetComponent<TMP_Text>().text;

        [UnityTest]
        public IEnumerator KeyHintFollowsTheLastDevice()
        {
            yield return ConnectGamepad();
            yield return ConnectTouchscreen();
            yield return Press(keyboard.downArrowKey);
            string keyboardHint = KeyHint;
            Assert.That(keyboardHint, Is.Not.Empty);

            input.Set(pad.leftStick, new Vector2(0.3f, 0f));
            yield return null;
            yield return null;
            Assert.That(KeyHint, Is.EqualTo(keyboardHint), "スティックのわずかな傾きでは替わらない");
            input.Set(pad.leftStick, Vector2.zero);

            yield return Press(pad.dpad.down);
            Assert.That(KeyHint, Is.Not.Empty.And.Not.EqualTo(keyboardHint));
            Assert.That(UiInput.Device, Is.EqualTo(UiInputDevice.Gamepad));

            yield return Tap(EmptyPoint());
            Assert.That(KeyHint, Is.Empty, "指で遊んでいるときは出さない");
        }

        [UnityTest]
        public IEnumerator HelpFollowsTheSelection()
        {
            yield return OpenSettings();
            yield return Select("SE Row");
            yield return null;
            string first = SettingsHelp;
            yield return Select("Reduce Flash Row");
            yield return null;
            Assert.That(first, Is.Not.Empty);
            Assert.That(SettingsHelp, Is.Not.Empty.And.Not.EqualTo(first));
        }
    }
}
