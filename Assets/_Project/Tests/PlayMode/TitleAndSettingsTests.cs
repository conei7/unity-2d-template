using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>タイトルと設定を、仮想のキーボードとマウスで操作して確かめる。</summary>
    public sealed class TitleAndSettingsTests
    {
        private const float LongEnough = 3f;

        private readonly InputTestFixture input = new InputTestFixture();
        private Keyboard keyboard;
        private Mouse mouse;
        private float bgmVolume;
        private float seVolume;

        private static string SelectedLabel
        {
            get
            {
                GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
                if (selected == null)
                {
                    return "(なし)";
                }

                var row = selected.GetComponentInParent<UiSliderRow>();
                return (row != null ? row.gameObject : selected).GetComponentInChildren<TMP_Text>().text;
            }
        }

        private static GameObject SettingsPanel =>
            Object.FindAnyObjectByType<SettingsMenuController>().transform.Find("Settings Panel").gameObject;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            yield return SceneManager.LoadSceneAsync("Title");
            yield return null;
            yield return null;
            bgmVolume = AudioManager.Instance.BgmVolume;
            seVolume = AudioManager.Instance.SeVolume;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            AudioManager.Instance.SetBgmVolume(bgmVolume);
            AudioManager.Instance.SetSeVolume(seVolume);
            Time.timeScale = 1f;
            yield return null;
            input.TearDown();
        }

        [UnityTest]
        public IEnumerator KeyboardMovesThroughTitleAndWrapsAround()
        {
            Assert.That(SelectedLabel, Is.EqualTo("はじめる"));

            foreach (string expected in new[] { "記録", "設定", "終了", "はじめる" })
            {
                yield return Press(keyboard.downArrowKey);
                Assert.That(SelectedLabel, Is.EqualTo(expected));
            }

            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("終了"));
        }

        [UnityTest]
        public IEnumerator KeyboardOpensSettingsChangesVolumeAndComesBack()
        {
            AudioManager.Instance.SetBgmVolume(0.5f);
            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.enterKey);
            yield return null;

            Assert.That(SettingsPanel.activeSelf, Is.True);
            Assert.That(SelectedLabel, Is.EqualTo("音楽"));

            yield return Press(keyboard.rightArrowKey);
            Assert.That(AudioManager.Instance.BgmVolume, Is.EqualTo(0.6f).Within(0.001f));

            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("効果音"));
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("とじる"), "タイトルでは「タイトルへ戻る」を飛ばす");

            yield return Press(keyboard.enterKey);
            yield return WaitUntil(() => !SettingsPanel.activeSelf);
            Assert.That(SelectedLabel, Is.EqualTo("設定"));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator EscapeOpensAndClosesSettings()
        {
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.True);
            yield return Press(keyboard.escapeKey);
            yield return WaitUntil(() => !SettingsPanel.activeSelf);
            Assert.That(SelectedLabel, Is.EqualTo("はじめる"));
        }

        [UnityTest]
        public IEnumerator QuitDialogReturnsToQuitButton()
        {
            yield return Press(keyboard.upArrowKey);
            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("いいえ"));

            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("終了"));
        }

        [UnityTest]
        public IEnumerator EnterStartsGameThroughFade()
        {
            yield return Press(keyboard.enterKey);
            Assert.That(ScreenFader.IsLeaving, Is.True);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Title"), "暗くなる前に替わらない");
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == "Game" && !ScreenFader.IsLeaving);
        }

        [UnityTest]
        public IEnumerator SettingsInGameCanReturnToTitle()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
            yield return Press(keyboard.escapeKey);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("音楽"));
            Assert.That(Time.timeScale, Is.EqualTo(0f));

            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.downArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("タイトルへ戻る"));
            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("いいえ"));
            yield return Press(keyboard.leftArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("はい"));
            yield return Press(keyboard.enterKey);
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == "Title" && !ScreenFader.IsLeaving);
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(SelectedLabel, Is.EqualTo("はじめる"));
        }

        [UnityTest]
        public IEnumerator MouseHoversOpensDragsAndCloses()
        {
            GameObject settingsButton = GameObject.Find("Settings Button");
            yield return MoveMouse(ScreenPoint(settingsButton, 0.5f));
            Assert.That(SelectedLabel, Is.EqualTo("設定"));

            yield return Click();
            yield return WaitUntil(() => SettingsPanel.GetComponent<CanvasGroup>().alpha >= 1f);

            Slider slider = SettingsPanel.GetComponentsInChildren<Slider>()[1];
            yield return MoveMouse(ScreenPoint(slider.gameObject, 0.5f));
            Assert.That(SelectedLabel, Is.EqualTo("効果音"));
            input.Press(mouse.leftButton);
            yield return null;
            yield return MoveMouse(ScreenPoint(slider.gameObject, 0.25f));
            input.Release(mouse.leftButton);
            yield return null;
            Assert.That(AudioManager.Instance.SeVolume, Is.EqualTo(0.25f).Within(0.03f));

            GameObject closeButton = GameObject.Find("Close Button");
            yield return MoveMouse(ScreenPoint(closeButton, 0.5f));
            yield return Click();
            yield return WaitUntil(() => !SettingsPanel.activeSelf);
            Assert.That(SelectedLabel, Is.EqualTo("設定"));
        }

        [UnityTest]
        public IEnumerator PointerThatWasAlreadyThereDoesNotStealTheFirstSelection()
        {
            Vector2 point = ScreenPoint(GameObject.Find("Settings Button"), 0.5f);
            input.Set(mouse.position, point);
            yield return null;
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("はじめる"));

            input.Set(mouse.position, point + new Vector2(4f, 0f));
            yield return null;
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("設定"));
        }

        [UnityTest]
        public IEnumerator SwitchingThemeRepaintsTheScreen()
        {
            UiThemeSettings settings = UiThemeSettings.Instance;
            UiTheme original = UiThemeSettings.Current;
            UiTheme other = Object.Instantiate(original);
            JsonUtility.FromJsonOverwrite(
                "{\"background\":{\"r\":0.2,\"g\":0.4,\"b\":0.6,\"a\":1},\"titleSize\":70}", other);
            var background = GameObject.Find("UI Canvas/Background").GetComponent<Graphic>();
            var title = GameObject.Find("UI Canvas/Scene Title").GetComponent<TMP_Text>();

            settings.Use(other);
            try
            {
                yield return null;
                Assert.That(background.color.g, Is.EqualTo(0.4f).Within(0.001f));
                Assert.That(title.fontSize, Is.EqualTo(70f));
            }
            finally
            {
                settings.Use(original);
                Object.Destroy(other);
            }
        }

        private IEnumerator Press(ButtonControl key)
        {
            input.Press(key);
            yield return null;
            input.Release(key);
            yield return null;
        }

        private IEnumerator Click()
        {
            input.Press(mouse.leftButton);
            yield return null;
            input.Release(mouse.leftButton);
            yield return null;
        }

        private IEnumerator MoveMouse(Vector2 point)
        {
            input.Set(mouse.position, point - new Vector2(4f, 0f));
            yield return null;
            input.Set(mouse.position, point);
            yield return null;
            yield return null;
        }

        private static Vector2 ScreenPoint(GameObject target, float horizontal)
        {
            var rect = (RectTransform)target.transform;
            var local = new Vector2(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, horizontal), rect.rect.center.y);
            return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(local));
        }

        private static IEnumerator WaitUntil(System.Func<bool> condition)
        {
            float limit = Time.realtimeSinceStartup + LongEnough;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(limit), "時間内に終わらなかった");
                yield return null;
            }
        }
    }
}
