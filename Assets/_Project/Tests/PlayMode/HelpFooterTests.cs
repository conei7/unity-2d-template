using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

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
            yield return null;
            string first = SettingsHelp;
            Assert.That(first, Is.Not.Empty);
            yield return Press(keyboard.downArrowKey);
            yield return null;
            Assert.That(SettingsHelp, Is.Not.Empty.And.Not.EqualTo(first));
        }

        // 横に並んだボタンでは、左右キーで値は変わらない。
        [UnityTest]
        public IEnumerator ValueKeysAreShownOnlyOnRowsWithAValue()
        {
            yield return OpenSettings();
            yield return null;
            var hint = SettingsPanel.transform.Find("Help Footer/Key Hint").GetComponent<TMP_Text>();
            if (SettingsPanel.GetComponentInChildren<UiSliderRow>() == null)
            {
                Assert.Ignore("スライダーの行が無い");
            }

            EventSystem.current.SetSelectedGameObject(SettingsPanel.GetComponentInChildren<UiSliderRow>().GetComponentInChildren<Slider>().gameObject);
            yield return null;
            yield return null;
            string onSlider = hint.text;
            EventSystem.current.SetSelectedGameObject(SettingsPanel.transform.Find("Menu/Buttons").GetComponentInChildren<Button>().gameObject);
            yield return null;
            yield return null;
            Assert.That(onSlider, Does.Contain("変える"));
            Assert.That(hint.text, Is.Not.Empty.And.Not.Contain("変える"));
        }

        // データから並べた札の説明はコードで入れる。遊んでいる間は、並びを隠したら説明も消えてほしい。
        [UnityTest]
        public IEnumerator HelpCanBeSetByCodeAndDisappearsWithTheMenu()
        {
            var footer = GameObject.Find("UI Canvas/Help Footer/Help").GetComponent<TMP_Text>();
            var menu = Object.FindAnyObjectByType<UiMenu>();
            menu.Current.GetComponentInParent<UiSelectableFeel>().HelpText = "札の説明";
            yield return null;
            Assert.That(footer.text, Is.EqualTo("札の説明"));
            menu.gameObject.SetActive(false);
            yield return null;
            Assert.That(footer.text, Is.Empty);
        }

        // 遊びの画面の案内は、並びを決めていない。途中で開いた窓の説明がそのまま出る。
        [UnityTest]
        public IEnumerator FooterWithoutAMenuFollowsTheFrontOne()
        {
            GameObject footer = GameObject.Find("UI Canvas/Help Footer");
            JsonUtility.FromJsonOverwrite("{\"menu\":{\"instanceID\":0}}", footer.GetComponent<UiHelpFooter>());
            UiMenu.Front.Current.GetComponentInParent<UiSelectableFeel>().HelpText = "札の説明";
            yield return null;
            var help = footer.transform.Find("Help").GetComponent<TMP_Text>();
            Assert.That(help.text, Is.EqualTo("札の説明"));
            yield return OpenSettings();
            Assert.That(help.text, Is.Empty, "ポーズを開いている間、後ろの画面には出さない");
        }

        // 選んだ色を隠した札の説明だけが出ていると、指で遊ぶ人にはどの札のことか分からない。
        [UnityTest]
        public IEnumerator HelpWaitsForAFingerWhenTheSelectionIsHidden()
        {
            var help = GameObject.Find("UI Canvas/Help Footer/Help").GetComponent<TMP_Text>();
            GameObject card = UiMenu.Front.Current;
            var feel = card.GetComponentInParent<UiSelectableFeel>();
            JsonUtility.FromJsonOverwrite("{\"hidesSelectionOnTouch\":true,\"helpText\":\"札の説明\"}", feel);
            yield return null;
            Assert.That(help.text, Is.EqualTo("札の説明"));

            yield return ConnectTouchscreen();
            yield return Tap(EmptyPoint());
            Assert.That(help.text, Is.Empty);
            foreach (bool looksLocked in new[] { false, true })
            {
                feel.LooksLocked = looksLocked;
                input.BeginTouch(1, ScreenPoint(card, 0.5f), queueEventOnly: true, screen: touch);
                yield return WaitUntil(() => help.text == "札の説明");
                input.EndTouch(1, EmptyPoint(), queueEventOnly: true, screen: touch);
                yield return WaitUntil(() => help.text.Length == 0);
            }
        }
    }
}
