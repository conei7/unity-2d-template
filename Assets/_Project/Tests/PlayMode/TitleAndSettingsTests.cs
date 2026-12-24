using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>タイトルと設定を、仮想のキーボードとマウスで操作して確かめる。</summary>
    public sealed class TitleAndSettingsTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator KeyboardMovesThroughTitleAndWrapsAround()
        {
            Button[] buttons = Object.FindAnyObjectByType<UiMenu>().GetComponentsInChildren<Button>()
                .Where(button => button.IsInteractable()).ToArray();
            string[] items = buttons.Select(button => button.name).ToArray();
            Assert.That(items, Has.Length.GreaterThan(1));
            Assert.That(SelectedName, Is.EqualTo(items[0]));

            bool isRow = buttons[0].transform.parent.GetComponent<HorizontalLayoutGroup>() != null;
            KeyControl next = isRow ? keyboard.rightArrowKey : keyboard.downArrowKey;
            KeyControl previous = isRow ? keyboard.leftArrowKey : keyboard.upArrowKey;
            foreach (string expected in items.Skip(1).Append(items[0]))
            {
                yield return Press(next);
                Assert.That(SelectedName, Is.EqualTo(expected));
            }

            yield return Press(previous);
            Assert.That(SelectedName, Is.EqualTo(items.Last()));
        }

        [UnityTest]
        public IEnumerator KeyboardOpensSettingsAndComesBack()
        {
            yield return Select("Settings Button");
            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SettingsPanel.activeSelf, Is.True);
            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedName, Is.EqualTo("Close Button"), "「とじる」はいつも一番下にあるので、上へ1回で届く");
            yield return Press(keyboard.enterKey);
            yield return WaitForSettingsToClose();
            Assert.That(SelectedName, Is.EqualTo("Settings Button"));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator EscapeOpensAndClosesSettings()
        {
            string before = SelectedName;
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.True);
            yield return Press(keyboard.escapeKey);
            yield return WaitForSettingsToClose();
            Assert.That(SelectedName, Is.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator DialogStartsFromNoAndComesBackToTheSameButton()
        {
            string before = SelectedName;
            bool confirmed = false;
            Dialog.Show("質問", string.Empty, () => confirmed = true);
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("No Button"));

            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(confirmed, Is.False);
            Assert.That(SelectedName, Is.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator EnterStartsTheGameThroughFade()
        {
            yield return Select("Start Button");
            yield return Press(keyboard.enterKey);
            Assert.That(ScreenFader.IsLeaving, Is.True);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Title"), "暗くなる前に替わらない");
            yield return WaitUntil(() => SceneManager.GetActiveScene().name != "Title" && !ScreenFader.IsLeaving);
        }

        [UnityTest]
        public IEnumerator MouseHoversOpensDragsAndCloses()
        {
            yield return MoveMouse(ScreenPoint(GameObject.Find("Settings Button"), 0.5f));
            Assert.That(SelectedName, Is.EqualTo("Settings Button"));
            yield return Click();
            yield return WaitForSettingsToOpen();

            Slider slider = SettingsPanel.GetComponentInChildren<Slider>();
            if (slider != null)
            {
                yield return MoveMouse(ScreenPoint(slider.gameObject, 0.5f));
                Assert.That(SelectedName, Is.EqualTo(slider.GetComponentInParent<UiSliderRow>().name));
                input.Press(mouse.leftButton);
                yield return null;
                yield return MoveMouse(ScreenPoint(slider.gameObject, 0.25f));
                input.Release(mouse.leftButton);
                yield return null;
                Assert.That(slider.normalizedValue, Is.EqualTo(0.25f).Within(0.03f));
            }

            yield return MoveMouse(ScreenPoint(GameObject.Find("Close Button"), 0.5f));
            yield return Click();
            yield return WaitForSettingsToClose();
            Assert.That(SelectedName, Is.EqualTo("Settings Button"));
        }

        [UnityTest]
        public IEnumerator PointerThatWasAlreadyThereDoesNotStealTheFirstSelection()
        {
            string before = SelectedName;
            Vector2 point = ScreenPoint(GameObject.Find("Settings Button"), 0.5f);
            input.Set(mouse.position, point);
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo(before));

            input.Set(mouse.position, point + new Vector2(4f, 0f));
            yield return null;
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("Settings Button"));
        }

        [UnityTest]
        public IEnumerator MouseThatDoesNotMoveStillClicksAfterTheSceneChanges()
        {
            yield return MoveMouse(ScreenPoint(GameObject.Find("Settings Button"), 0.5f));
            yield return Open("Title");
            yield return Click();
            Assert.That(SettingsPanel.activeSelf, Is.True);
        }

        // P も Esc も、名前を入れる欄では文字を打つためのキーになる。
        [UnityTest]
        public IEnumerator TypingDoesNotOpenTheSettings()
        {
            var field = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources()).GetComponent<TMP_InputField>();
            field.transform.SetParent(Object.FindAnyObjectByType<UiMenu>().transform, false);
            yield return null;
            foreach (KeyControl key in Settings.PauseAction.controls.OfType<KeyControl>().ToArray())
            {
                yield return Select(field.name);
                field.ActivateInputField();
                yield return null;
                yield return null;
                Assert.That(field.isFocused, Is.True);
                yield return Press(key);
                Assert.That(SettingsPanel.activeSelf, Is.False, key.name);
            }

            field.DeactivateInputField();
            yield return null;
            yield return null;
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.True, "入力をやめたあとは、ふつうに開く");
        }

        [UnityTest]
        public IEnumerator MovingTheMouseDoesNotStopTyping()
        {
            yield return MoveMouse(ScreenPoint(GameObject.Find("Settings Button"), 0.3f));
            var field = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources()).GetComponent<TMP_InputField>();
            field.transform.SetParent(Object.FindAnyObjectByType<UiMenu>().transform, false);
            yield return null;
            yield return Select(field.name);
            field.ActivateInputField();
            yield return null;
            yield return null;
            Assert.That(field.isFocused, Is.True);
            yield return MoveMouse(ScreenPoint(GameObject.Find("Settings Button"), 0.6f));
            Assert.That(field.isFocused, Is.True);
        }

        // 背景は絵に替えることがあるので、見出しの文字で調べる。
        [UnityTest]
        public IEnumerator SwitchingThemeRepaintsTheScreen()
        {
            UiThemeSettings settings = UiThemeSettings.Instance;
            UiTheme original = UiThemeSettings.Current;
            UiTheme other = Object.Instantiate(original);
            JsonUtility.FromJsonOverwrite(
                "{\"text\":{\"r\":0.2,\"g\":0.4,\"b\":0.6,\"a\":1},\"headingSize\":70}", other);
            yield return OpenSettings();
            var heading = SettingsPanel.transform.Find("Heading").GetComponent<TMP_Text>();

            settings.Use(other);
            try
            {
                yield return null;
                Assert.That(heading.color.g, Is.EqualTo(0.4f).Within(0.001f));
                Assert.That(heading.fontSize, Is.EqualTo(70f));
            }
            finally
            {
                settings.Use(original);
                Object.Destroy(other);
            }
        }
    }
}
