#if UNITY_EDITOR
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
    /// <summary>
    /// ステージを選んで遊び、クリアすると次が開くことを確かめる。
    /// ステージを選ぶ画面を Scene List に入れていなくても動く。ステージのしくみか結果の画面を消した作品では、このファイルごと消す。
    /// </summary>
    public sealed class StageSelectTests : ScreenTestBase
    {
        private const string SelectPath = "Assets/_Project/Scenes/StageSelect.unity";

        private StageCatalog stages;

        private static string HelpText => TextOf("UI Canvas/Help Footer/Help");

        [UnityTest]
        public IEnumerator ClearingAStageOpensTheNextOne()
        {
            yield return OpenSelect(12);
            Assert.That(SelectedName, Is.EqualTo("StageCard 1"));
            yield return Select("StageCard 2");
            Assert.That(HelpText, Does.Contain("クリア"), "まだ遊べない理由が読める");
            yield return Press(keyboard.enterKey);
            Assert.That(ScreenFader.IsLeaving, Is.False, "まだ遊べないステージは始まらない");

            yield return Select("StageCard 1");
            yield return Press(keyboard.enterKey);
            yield return WaitForScene(GameScene);
            Assert.That((StageProgress.IsPlaying, StageProgress.Number), Is.EqualTo((true, 1)));
            StageProgress.Clear();

            GameResult.Set(1200);
            yield return Open("Result");
            yield return WaitUntil(() => SelectedName == "Next Stage Button");
            Assert.That(IsShown("Title Button"), Is.False, "タイトルへは、ステージを選ぶ画面から戻る");
            yield return Press(keyboard.enterKey);
            yield return WaitForScene(GameScene);
            Assert.That(StageProgress.Number, Is.EqualTo(2));

            yield return OpenSelect(12);
            Assert.That(SelectedName, Is.EqualTo("StageCard 2"), "次に遊ぶステージが選ばれている");
            yield return Select("StageCard 1");
            Assert.That(HelpText, Does.Contain(1200.ToString("N0")));
            Assert.That(GameProfile.Instance.GetStatistic("stage_test_1_best"), Is.EqualTo(1200d));
            Assert.That(IsShown("StageCard 1/Visual/Cleared Mark"), Is.True);
            Assert.That(IsShown("StageCard 2/Visual/Cleared Mark"), Is.False);
        }

        [UnityTest]
        public IEnumerator SeveralStagesCanBeOpenAtOnce()
        {
            yield return OpenSelect(4, openAtOnce: 2);
            Assert.That(OpenNumbers(), Is.EqualTo(new[] { 1, 2 }));
            StageProgress.Choose(stages, 2);
            StageProgress.Clear();
            Assert.That(OpenNumbers(), Is.EqualTo(new[] { 1, 2, 3 }), "1を飛ばしても先へ進める");
            StageProgress.Choose(stages, 1);
            Assert.That(StageProgress.HasOpenNext, Is.False, "負けたときに「次のステージ」を出さない");
        }

        [UnityTest]
        public IEnumerator LastStageHasNoNextButton()
        {
            yield return OpenSelect(1);
            StageProgress.Choose(stages, 1);
            StageProgress.Clear();
            yield return Open("Result");
            Assert.That(IsShown("Next Stage Button"), Is.False);
            Assert.That(IsShown("Stage Select Button"), Is.True);
        }

        // ステージの無いゲームでは、結果もポーズも元のままにする。
        [UnityTest]
        public IEnumerator ButtonsAreHiddenWithoutStages()
        {
            yield return Open("Result");
            Assert.That((IsShown("Next Stage Button"), IsShown("Stage Select Button"), IsShown("Title Button")),
                Is.EqualTo((false, false, true)));
            yield return OpenGame();
            yield return OpenSettings();
            Assert.That((IsShown("Stage Select Button"), IsShown("Return To Title Button")), Is.EqualTo((false, true)));
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator PauseAndResultLeadBackToTheStages()
        {
            yield return OpenSelect(3);
            StageProgress.Choose(stages, 1);
            yield return OpenGame();
            yield return OpenSettings();
            yield return WaitForSettingsToOpen();
            Assert.That((IsShown("Stage Select Button"), IsShown("Return To Title Button")), Is.EqualTo((true, false)));
            yield return TakePictures("StageSelect Pause", AssertOnScreen);
            AssertFingerSized("ポーズ", SettingsPanel.GetComponentsInChildren<Button>());
            if (SceneNames.Contains(stages.SelectScene))
            {
                yield return Select("Stage Select Button");
                yield return Press(keyboard.enterKey);
                yield return WaitForScene(stages.SelectScene);
                Assert.That(Time.timeScale, Is.EqualTo(1f));
            }

            StageProgress.Clear();
            GameResult.Set(1200);
            yield return Open("Result");
            yield return TakePictures("StageSelect Result", AssertOnScreen, 1f);
            AssertFingerSized("結果", Object.FindAnyObjectByType<UiMenu>().GetComponentsInChildren<Button>());
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator CardsFitTheScreenAndScroll()
        {
            yield return OpenSelect(40);
            for (int number = 1; number <= 3; number++)
            {
                StageProgress.Choose(stages, number);
                StageProgress.Clear();
                GameProfile.Instance.SetStatistic(stages.BestIdOf(number), 1200d * number);
            }

            yield return OpenSelect(40);
            yield return TakePictures("StageSelect Many", AssertOnScreen);
            AssertFingerSized("ステージを選ぶ画面", Object.FindAnyObjectByType<UiMenu>().GetComponentsInChildren<Button>());
            yield return Select("Back Button");
            yield return Press(keyboard.upArrowKey);
            Assert.That(SelectedName, Is.EqualTo("StageCard 36"));
            Assert.That(Object.FindAnyObjectByType<ScrollRect>().verticalNormalizedPosition, Is.LessThan(0.02f));
        }

        [UnityTest]
        public IEnumerator FingerStartsAStage()
        {
            yield return ConnectTouchscreen();
            yield return OpenSelect(3);
            yield return Tap("StageCard 1");
            yield return WaitForScene(GameScene);
            Assert.That(StageProgress.Number, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DeletingRecordsClosesTheStagesAgain()
        {
            yield return OpenSelect(3);
            StageProgress.Choose(stages, 1);
            StageProgress.Clear();
            yield return OpenSelect(3);
            Assert.That(IsShown("StageCard 1/Visual/Cleared Mark"), Is.True);
            GameProfile.DeleteAll();
            yield return null;
            Assert.That(IsShown("StageCard 1/Visual/Cleared Mark"), Is.False);
            Assert.That(OpenNumbers(), Is.EqualTo(new[] { 1 }));
        }

        private int[] OpenNumbers()
        {
            return Enumerable.Range(1, stages.Stages.Count).Where(number => StageProgress.IsOpen(stages, number)).ToArray();
        }

        // 作品のステージの数や開き方が変わっても同じように試せるように、仮のステージを並べる。
        private IEnumerator OpenSelect(int count, int openAtOnce = 1)
        {
            if (!System.IO.File.Exists(SelectPath))
            {
                Assert.Ignore("ステージを選ぶ画面が無い");
            }

            stages = UnityEditor.AssetDatabase.LoadAssetAtPath<StageCatalog>("Assets/_Project/Data/Features/StageCatalog.asset");
            string items = string.Join(",", Enumerable.Range(1, count).Select(number => $"{{\"id\":\"test_{number}\"}}"));
            ChangeCatalog(stages, $"{{\"gameScene\":\"{GameScene}\",\"openAtOnce\":{openAtOnce},"
                + $"\"best\":{{\"id\":\"best\",\"label\":\"最高点\",\"format\":0}},\"stages\":[{items}]}}");
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                SelectPath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
        }
    }
}
#endif
