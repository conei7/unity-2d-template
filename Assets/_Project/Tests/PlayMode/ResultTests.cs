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
    /// <summary>結果の画面に点数が渡ることと、連打で飛ばないことを確かめる。結果の画面を外した作品では、このファイルごと消す。</summary>
    public sealed class ResultTests : ScreenTestBase
    {
        private const string ResultScene = "Result";

        private static Button[] Buttons =>
            Object.FindAnyObjectByType<UiMenu>().GetComponentsInChildren<Button>()
                .Where(button => button.IsInteractable()).ToArray();

        // 結果の画面の1つ目のボタン。遊び直すためのボタンを置く。
        private static GameObject FirstButton => Buttons[0].gameObject;

        [UnityTest]
        public IEnumerator ScoreAndBestScoreAreShown()
        {
            GameProfile.DeleteAll();
            GameResult.Score = 1200;
            yield return Open(ResultScene);
            yield return WaitUntil(() => GameObject.Find("New Record") != null);
            Assert.That(TextOf("Score"), Is.EqualTo(1200.ToString("N0")));
            Assert.That(GameObject.Find("Best"), Is.Null, "新記録のときは、前の最高点を出さない");

            GameResult.Score = 300;
            yield return Open(ResultScene);
            yield return WaitUntil(() => GameObject.Find("Best") != null);
            Assert.That(TextOf("Score"), Is.EqualTo(300.ToString("N0")));
            Assert.That(TextOf("Best"), Does.Contain(1200.ToString("N0")));
            Assert.That(GameObject.Find("New Record"), Is.Null);
        }

        [UnityTest]
        public IEnumerator StagesKeepTheirOwnRecordAndFewerCanBeBetter()
        {
            GameProfile.DeleteAll();
            SceneManager.sceneLoaded += PreferFewer;
            GameResult.BestStatisticId = "test_stage_1";
            GameResult.Score = 12;
            yield return Open(ResultScene);
            yield return WaitUntil(() => GameObject.Find("New Record") != null);

            GameResult.Score = 20;
            yield return Open(ResultScene);
            yield return WaitUntil(() => GameObject.Find("Best") != null);
            Assert.That(TextOf("Best"), Does.Contain("12"), "少ないほうが残る");

            GameResult.BestStatisticId = "test_stage_2";
            yield return Open(ResultScene);
            yield return WaitUntil(() => GameObject.Find("New Record") != null);
        }

        [UnityTest]
        public IEnumerator MashingDoesNotSkipTheResult()
        {
            yield return Open(ResultScene);
            yield return Press(keyboard.enterKey);
            input.Set(mouse.position, ScreenPoint(FirstButton, 0.5f));
            yield return Click();
            Assert.That(ScreenFader.IsLeaving, Is.False);

            yield return WaitUntil(() => SelectedName == FirstButton.name);
            yield return Press(keyboard.enterKey);
            yield return WaitUntil(HasLeft);
        }

        [UnityTest]
        public IEnumerator EveryButtonLeavesTheResult()
        {
            yield return Open(ResultScene);
            foreach (string button in Buttons.Select(button => button.name).ToArray())
            {
                yield return Open(ResultScene);
                yield return WaitUntil(() => SelectedName == FirstButton.name);
                yield return Select(button);
                yield return Press(keyboard.enterKey);
                yield return WaitUntil(HasLeft);
            }
        }

        [UnityTest]
        public IEnumerator GamepadGoesToTitle()
        {
            yield return ConnectGamepad();
            yield return Open(ResultScene);
            yield return WaitUntil(() => SelectedName == FirstButton.name);
            yield return Select("Title Button");
            yield return Press(pad.buttonSouth);
            yield return WaitForScene("Title");
        }

        [UnityTest]
        public IEnumerator FingerPressesTheFirstButton()
        {
            yield return ConnectTouchscreen();
            yield return Open(ResultScene);
            yield return WaitUntil(() => SelectedName == FirstButton.name);
            yield return Tap(FirstButton.name);
            yield return WaitUntil(HasLeft);
        }

        [TearDown]
        public void ResetResult()
        {
            SceneManager.sceneLoaded -= PreferFewer;
            GameResult.BestStatisticId = null;
        }

        // 記録を調べる Start より前に変える。
        private static void PreferFewer(Scene scene, LoadSceneMode mode)
        {
            ResultView view = Object.FindAnyObjectByType<ResultView>();
            if (view != null)
            {
                JsonUtility.FromJsonOverwrite("{\"lowerIsBetter\":true}", view);
            }
        }

        private static bool HasLeft()
        {
            return SceneManager.GetActiveScene().name != ResultScene && !ScreenFader.IsLeaving;
        }

        private static string TextOf(string objectName)
        {
            return GameObject.Find("UI Canvas/" + objectName).GetComponent<TMP_Text>().text;
        }
    }
}
