using System.Collections;
using System.Linq;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>記録の画面を行き来できることを確かめる。記録の画面を全部外した作品では、このファイルごと消す。</summary>
    public sealed class RecordScreensTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator KeyboardOpensAndComesBack()
        {
            yield return Select("Records Button");
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Extras");
            string first = SelectedName;
            Assert.That(first, Is.Not.EqualTo("Back Button"));

            foreach (string item in RecordItems())
            {
                Assert.That(SelectedName, Is.EqualTo(first), "開いたとき、いつも同じ項目が選ばれている");
                yield return Select(item);
                yield return Press(keyboard.enterKey);
                yield return WaitUntil(HasLeftExtras);
                yield return null;

                // 「もどる」はいつも一番下にあるので、上へ1回で届く。
                yield return Press(keyboard.upArrowKey);
                Assert.That(SelectedName, Is.EqualTo("Back Button"), item);
                yield return Press(keyboard.enterKey);
                yield return WaitForScene("Extras");
            }
        }

        [UnityTest]
        public IEnumerator EscapeGoesBackOneScreenAtATime()
        {
            yield return Open("Extras");
            yield return Select(RecordItems()[0]);
            yield return Press(keyboard.enterKey);
            yield return WaitUntil(HasLeftExtras);
            yield return null;
            yield return Press(keyboard.escapeKey);
            Assert.That(SettingsPanel.activeSelf, Is.False, "戻る画面では、Esc で設定を開かない");
            yield return WaitForScene("Extras");
            yield return Press(keyboard.escapeKey);
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator CreditsShowEverySection()
        {
            yield return Open("Credits");
            int expected = Resources.FindObjectsOfTypeAll<CreditsCatalog>().First().Sections.Count;
            Assert.That(Object.FindObjectsByType<CreditSectionView>(), Has.Length.EqualTo(expected));
        }

        [UnityTest]
        public IEnumerator LongCreditsScrollByKeyboardStickAndFinger()
        {
            yield return Open("Credits");
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            var section = Object.FindAnyObjectByType<CreditSectionView>();
            for (int i = 0; i < 10; i++)
            {
                Object.Instantiate(section, scroll.content);
            }

            yield return null;
            yield return null;
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.01f), "開いたときは一番上");

            input.Press(keyboard.downArrowKey);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition <= 0.01f, 10f);
            input.Release(keyboard.downArrowKey);
            Assert.That(SelectedName, Is.EqualTo("Back Button"));

            yield return ConnectGamepad();
            input.Set(pad.leftStick, Vector2.up);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition >= 0.99f, 10f);
            input.Set(pad.leftStick, Vector2.zero);
            yield return null;
            Assert.That(SelectedName, Is.EqualTo("Back Button"));

            yield return ConnectTouchscreen();
            yield return SwipeToBottom(scroll);
        }

        [UnityTest]
        public IEnumerator MouseOpensAndComesBack()
        {
            yield return Open("Extras");
            string item = RecordItems().Last();
            yield return MoveMouse(ScreenPoint(GameObject.Find(item), 0.5f));
            Assert.That(SelectedName, Is.EqualTo(item));
            yield return Click();
            yield return WaitUntil(HasLeftExtras);
            yield return null;
            yield return MoveMouse(ScreenPoint(GameObject.Find("Back Button"), 0.5f));
            yield return Click();
            yield return WaitForScene("Extras");
        }

        [UnityTest]
        public IEnumerator GamepadOpensByAAndComesBackByB()
        {
            yield return ConnectGamepad();
            yield return Select("Records Button");
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Extras");
            string first = SelectedName;
            foreach (string item in RecordItems())
            {
                yield return Select(item);
                yield return Press(pad.buttonSouth);
                yield return WaitUntil(HasLeftExtras);
                yield return null;
                yield return Press(pad.buttonEast);
                yield return WaitForScene("Extras");
                Assert.That(SelectedName, Is.EqualTo(first));
            }

            yield return Press(pad.buttonEast);
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator FingerOpensAndComesBack()
        {
            yield return ConnectTouchscreen();
            yield return Tap("Records Button");
            yield return WaitForScene("Extras");
            foreach (string item in RecordItems())
            {
                yield return Tap(item);
                yield return WaitUntil(HasLeftExtras);
                yield return null;
                yield return Tap("Back Button");
                yield return WaitForScene("Extras");
            }

            yield return Tap("Back Button");
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator MusicOfTheTitleGoesOn()
        {
            AudioClip clip = AudioClip.Create("Test Clip", 22050 * 10, 1, 22050, false);
            AudioManager.Instance.PlayBgm(clip);
            yield return Open("Extras");
            if (Object.FindAnyObjectByType<SceneBgm>() != null)
            {
                Assert.Ignore("記録の画面に、別の曲を決めてある");
            }

            yield return new WaitForSecondsRealtime(0.5f);
            AudioSource bgm = AudioManager.Instance.GetComponentsInChildren<AudioSource>().Single(source => source.clip == clip);
            Assert.That(bgm.isPlaying, Is.True);
        }

        private static bool HasLeftExtras()
        {
            return SceneManager.GetActiveScene().name != "Extras" && !ScreenFader.IsLeaving;
        }

        // 記録の画面を足したり外したりしても通るように、今あるボタンを調べる。別の画面を開かないボタンは数えない。
        private static string[] RecordItems()
        {
            return Object.FindAnyObjectByType<UiMenu>().GetComponentsInChildren<Button>()
                .Where(button => button.IsInteractable() && button.name != "Back Button"
                    && button.onClick.GetPersistentEventCount() > 0
                    && button.onClick.GetPersistentTarget(0) is SceneLoader)
                .Select(button => button.name)
                .ToArray();
        }
    }
}
