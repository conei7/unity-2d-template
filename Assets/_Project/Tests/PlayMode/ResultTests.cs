using System.Collections;
using System.Linq;
using System.Reflection;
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

        private static string viewSettings;

        private static Button[] Buttons =>
            Object.FindAnyObjectByType<UiMenu>().GetComponentsInChildren<Button>()
                .Where(button => button.IsInteractable()).ToArray();

        // 結果の画面の1つ目のボタン。遊び直すためのボタンを置く。
        private static GameObject FirstButton => Buttons[0].gameObject;

        [UnityTest]
        public IEnumerator ScoreAndBestScoreAreShown()
        {
            ChangeView(StatisticDisplayFormat.Integer, false);
            GameResult.Set(1200);
            yield return Open(ResultScene);
            yield return WaitUntil(() => IsShown("New Record"));
            Transform mark = GameObject.Find("New Record").transform;
            yield return WaitUntil(() => mark.localScale == Vector3.one);
            Assert.That(TextOf("UI Canvas/Score"), Is.EqualTo(1200.ToString("N0")));
            Assert.That(IsShown("Best"), Is.False, "新記録のときは、前の最高点を出さない");

            GameResult.Set(300);
            yield return Open(ResultScene);
            yield return WaitUntil(() => IsShown("Best"));
            Assert.That(TextOf("UI Canvas/Score"), Is.EqualTo(300.ToString("N0")));
            Assert.That(TextOf("UI Canvas/Best"), Does.Contain(1200.ToString("N0")));
            Assert.That(IsShown("New Record"), Is.False);
        }

        // どちらも点数があるときだけ出るので、全部の画面を撮るテストの写真には写らない。
        // 同じ点数で2回開くと、1回目は「新記録」、2回目は「最高点」になる。
        [UnityTest, Timeout(600000)]
        public IEnumerator RecordMarksCanBeDrawnInThreeShapes()
        {
            foreach (string mark in new[] { "New Record", "Best" })
            {
                GameResult.Set(123456, "test_best");
                yield return Open(ResultScene);
                yield return TakePictures($"{ResultScene} {mark}", AssertOnScreen, 1f);
            }
        }

        [UnityTest]
        public IEnumerator OnlyANewRecordMakesItsSound()
        {
            yield return Open(ResultScene);
            var sound = (AudioClip)typeof(ResultView)
                .GetField("newRecordSound", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(Object.FindAnyObjectByType<ResultView>());
            if (sound == null)
            {
                Assert.Ignore("新記録の音を決めていない");
            }

            AudioSource[] sources = AudioManager.Instance.GetComponentsInChildren<AudioSource>();
            foreach (string mark in new[] { "New Record", "Best" })
            {
                System.Array.ForEach(sources, source => source.clip = null);
                GameResult.Set(1200, "test_best");
                yield return Open(ResultScene);
                yield return WaitUntil(() => IsShown(mark));
                Assert.That(sources.Any(source => source.clip == sound), Is.EqualTo(mark == "New Record"), mark);
            }
        }

        // 0 から数え上げるので、桁の区切りが付いた瞬間に数字が跳ねると目立つ。
        [UnityTest]
        public IEnumerator DigitsStayAtTheSameHeight()
        {
            yield return Open(ResultScene);
            var score = GameObject.Find("UI Canvas/Score").GetComponent<TMP_Text>();
            Assert.That(BaselineOf(score, "1,000"), Is.EqualTo(BaselineOf(score, "999")).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator StagesKeepTheirOwnRecordAndFewerCanBeBetter()
        {
            ChangeView(StatisticDisplayFormat.Integer, true);
            GameResult.Set(12, "test_stage_1");
            yield return Open(ResultScene);
            yield return WaitUntil(() => IsShown("New Record"));

            GameResult.Set(20, "test_stage_1");
            yield return Open(ResultScene);
            yield return WaitUntil(() => IsShown("Best"));
            Assert.That(TextOf("UI Canvas/Best"), Does.Contain("12"), "少ないほうが残る");

            GameResult.Set(20, "test_stage_2");
            yield return Open(ResultScene);
            yield return WaitUntil(() => IsShown("New Record"));

            GameResult.Set(30);
            yield return Open(ResultScene);
            yield return WaitUntil(() => IsShown("New Record"));
            Assert.That(GameProfile.Instance.GetStatistic("test_stage_2"), Is.EqualTo(20d), "前に渡した ID には残さない");
        }

        // 「-」は時間の記録が無いときの表示なので、クリアしたときは一瞬でも見せない。数え始めの所で止めて調べる。
        [UnityTest]
        public IEnumerator TimeStartsFromZeroAndADashMeansNoTime()
        {
            ChangeView(StatisticDisplayFormat.Duration, false, ",\"delaySeconds\":0,\"countSeconds\":1000000000");
            GameResult.Set(83.4);
            yield return Open(ResultScene);
            for (int frame = 0; frame < 3; frame++)
            {
                Assert.That(TextOf("UI Canvas/Score"), Does.StartWith("0:00"));
                yield return null;
            }

            GameResult.Set(0);
            yield return Open(ResultScene);
            Assert.That(TextOf("UI Canvas/Score"), Is.EqualTo("-"));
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

        // ステージ2を遊んだあとの「もう一回」で、ステージ1が始まらないようにする。タイトルをステージ2の代わりに使う。
        [UnityTest]
        public IEnumerator RetryGoesBackToTheSceneThatWasPlayed()
        {
            yield return Open("Title");
            yield return Open(ResultScene);
            Button retry = Buttons.FirstOrDefault(button =>
                Enumerable.Range(0, button.onClick.GetPersistentEventCount()).Any(index =>
                    button.onClick.GetPersistentMethodName(index) == nameof(SceneLoader.LoadPreviousScene)));
            if (retry == null)
            {
                Assert.Ignore("行き先を決めたボタンしか無い");
            }

            yield return WaitUntil(() => SelectedName == FirstButton.name);
            yield return Select(retry.name);
            yield return Press(keyboard.enterKey);
            yield return WaitForScene("Title");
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
        public void StopChangingTheView()
        {
            SceneManager.sceneLoaded -= ApplyViewSettings;
        }

        // Result View の欄を決めてから試す。作品に合わせて記録の残し方を変えてあっても、同じように調べられる。
        // 記録を調べる Start より前に変える。
        private static void ChangeView(StatisticDisplayFormat format, bool lowerIsBetter, string more = "")
        {
            viewSettings = $"{{\"lowerIsBetter\":{(lowerIsBetter ? "true" : "false")},"
                + $"\"best\":{{\"id\":\"test_best\",\"format\":{(int)format}}}{more}}}";
            SceneManager.sceneLoaded += ApplyViewSettings;
        }

        private static void ApplyViewSettings(Scene scene, LoadSceneMode mode)
        {
            ResultView view = Object.FindAnyObjectByType<ResultView>();
            if (view != null)
            {
                JsonUtility.FromJsonOverwrite(viewSettings, view);
            }
        }

        private static float BaselineOf(TMP_Text label, string text)
        {
            label.text = text;
            label.ForceMeshUpdate();
            return label.textInfo.characterInfo[0].baseLine;
        }

        private static bool HasLeft()
        {
            return SceneManager.GetActiveScene().name != ResultScene && !ScreenFader.IsLeaving;
        }
    }
}
