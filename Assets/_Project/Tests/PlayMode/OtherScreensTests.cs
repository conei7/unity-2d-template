using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>記録・ポーズ・結果などの画面を、キーボードとマウスだけで行き来できることを確かめる。</summary>
    public sealed class OtherScreensTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator RecordScreensOpenAndComeBackByKeyboard()
        {
            yield return Press(keyboard.downArrowKey);
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Extras");

            (string label, string scene)[] screens =
            {
                ("統計", "Statistics"), ("実績", "Achievements"), ("ギャラリー", "Gallery"), ("クレジット", "Credits")
            };
            for (int i = 0; i < screens.Length; i++)
            {
                Assert.That(SelectedLabel, Is.EqualTo("統計"), "開いたとき先頭が選ばれている");
                for (int step = 0; step < i; step++)
                {
                    yield return Press(keyboard.downArrowKey);
                }

                Assert.That(SelectedLabel, Is.EqualTo(screens[i].label));
                yield return Press(keyboard.enterKey);
                yield return WaitForScene(screens[i].scene);
                Assert.That(SelectedLabel, Is.Not.EqualTo("(なし)"));

                // 「もどる」はいつも一番下にあるので、上へ1回で届く。
                yield return Press(keyboard.upArrowKey);
                Assert.That(SelectedLabel, Is.EqualTo("もどる"));
                yield return Press(keyboard.enterKey);
                yield return WaitForScene("Extras");
            }

            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("もどる"));
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator RecordsShowCatalogContents()
        {
            yield return SceneManager.LoadSceneAsync("Statistics");
            yield return null;
            Assert.That(Object.FindObjectsByType<StatisticRowView>(), Has.Length.EqualTo(4));

            yield return SceneManager.LoadSceneAsync("Achievements");
            yield return null;
            Assert.That(Object.FindObjectsByType<AchievementRowView>(), Has.Length.EqualTo(3));

            yield return SceneManager.LoadSceneAsync("Credits");
            yield return null;
            Assert.That(Object.FindObjectsByType<CreditSectionView>(), Has.Length.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator GalleryDetailOpensAndReturnsToTheSameItem()
        {
            yield return SceneManager.LoadSceneAsync("Gallery");
            yield return null;
            yield return null;
            yield return Press(keyboard.downArrowKey);
            string item = SelectedLabel;
            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo("とじる"));
            yield return Press(keyboard.enterKey);
            yield return null;
            Assert.That(SelectedLabel, Is.EqualTo(item));
        }

        [UnityTest]
        public IEnumerator PauseContinuesAndGameGoesToResultAndRetries()
        {
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Game");
            Assert.That(SelectedLabel, Is.EqualTo("クリアする"));

            yield return Press(keyboard.escapeKey);
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            Assert.That(GameObject.Find("Settings Panel/Heading").GetComponent<TMP_Text>().text, Is.EqualTo("ポーズ"));
            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("つづける"));
            yield return Press(keyboard.enterKey);
            yield return WaitUntil(() => GameObject.Find("Settings Panel") == null);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(SelectedLabel, Is.EqualTo("クリアする"));

            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Result");
            Assert.That(SelectedLabel, Is.EqualTo("もう一回"));
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Game");
        }

        [UnityTest]
        public IEnumerator EverySceneShowsTheAchievementToast()
        {
            string[] scenes =
            {
                "Title", "Game", "Result", "Extras", "Statistics", "Achievements", "Gallery", "Credits"
            };
            foreach (string scene in scenes)
            {
                yield return SceneManager.LoadSceneAsync(scene);
                yield return null;
                var toast = Object.FindAnyObjectByType<AchievementToastView>();
                toast.Show("first_clear");
                yield return null;

                Transform root = toast.transform.Find("Achievement Toast");
                Assert.That(root.gameObject.activeSelf, Is.True, scene);
                Assert.That(root.Find("Title").GetComponent<TMP_Text>().text, Is.EqualTo("ゲームクリア"));

                var corners = new Vector3[4];
                ((RectTransform)root).GetWorldCorners(corners);
                Assert.That(corners[2].x - corners[0].x, Is.GreaterThan(Screen.width * 0.2f), $"{scene} の通知が小さすぎて見えない");
                Assert.That(corners[2].x, Is.LessThanOrEqualTo(Screen.width), $"{scene} の通知が画面からはみ出している");
            }
        }

        [UnityTest]
        public IEnumerator LongCreditsScrollByKeyboard()
        {
            yield return SceneManager.LoadSceneAsync("Credits");
            yield return null;
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            CreditSectionView section = Object.FindObjectsByType<CreditSectionView>().First();
            for (int i = 0; i < 10; i++)
            {
                Object.Instantiate(section, scroll.content);
            }

            yield return null;
            yield return null;
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.01f));
            input.Press(keyboard.downArrowKey);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition <= 0.01f);
            input.Release(keyboard.downArrowKey);
            Assert.That(SelectedLabel, Is.EqualTo("もどる"));
        }

        [UnityTest]
        public IEnumerator MouseOpensStatisticsAndComesBack()
        {
            yield return SceneManager.LoadSceneAsync("Extras");
            yield return null;
            yield return null;
            yield return MoveMouse(ScreenPoint(GameObject.Find("Achievements Button"), 0.5f));
            Assert.That(SelectedLabel, Is.EqualTo("実績"));
            yield return Click();
            yield return WaitForScene("Achievements");
            yield return MoveMouse(ScreenPoint(GameObject.Find("Back Button"), 0.5f));
            yield return Click();
            yield return WaitForScene("Extras");
        }
    }
}
