using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>実績の一覧と通知を確かめる。実績を使わない作品では、このファイルごと消す。</summary>
    public sealed class AchievementsTests : ScreenTestBase
    {
        private static AchievementCatalog Catalog =>
            Resources.FindObjectsOfTypeAll<AchievementCatalog>().First();

        private static GameObject Toast =>
            Object.FindAnyObjectByType<AchievementToastView>().transform.Find("Achievement Toast").gameObject;

        private static string ToastTitle => Toast.transform.Find("Title").GetComponent<TMP_Text>().text;

        [UnityTest]
        public IEnumerator RowsFollowTheData()
        {
            yield return Open("Achievements");
            var panel = Object.FindAnyObjectByType<AchievementsPanelController>();
            Assert.That(panel.GetComponentsInChildren<AchievementRowView>(), Has.Length.EqualTo(Catalog.Definitions.Count));

            FillCatalog(Catalog, "title", 12);
            panel.Refresh();
            yield return null;
            yield return null;
            AchievementRowView[] rows = panel.GetComponentsInChildren<AchievementRowView>();
            Assert.That(rows, Has.Length.EqualTo(12));
            Assert.That(rows[11].transform.Find("Title").GetComponent<TMP_Text>().text, Is.EqualTo("項目12"));

            // 入りきらない行は、スティックでも指でも送れる。
            var scroll = Object.FindAnyObjectByType<ScrollRect>();
            yield return ConnectGamepad();
            input.Set(pad.leftStick, Vector2.down);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition <= 0.01f);
            input.Set(pad.leftStick, Vector2.zero);
            yield return ConnectTouchscreen();
            yield return SwipeToBottom(scroll);
        }

        [UnityTest]
        public IEnumerator UnlockingShowsTheToastAndTheRow()
        {
            FillCatalog(Catalog, "title", 2);
            Assert.That(GameProfile.Instance.UnlockAchievement("test_1"), Is.True);
            Assert.That(GameProfile.Instance.UnlockAchievement("test_1"), Is.False, "2回目は解除にならない");
            yield return WaitUntil(() => Toast.activeSelf);
            Assert.That(ToastTitle, Is.EqualTo("項目1"));

            yield return Open("Achievements");
            Assert.That(CountUnlockedRows(), Is.EqualTo(1));
            GameProfile.DeleteAll();
            Assert.That(CountUnlockedRows(), Is.Zero, "記録を消すと、開いている画面も変わる");
        }

        [UnityTest]
        public IEnumerator ToastsAreShownInTurnAndSurviveASceneChange()
        {
            FillCatalog(Catalog, "title", 2);
            GameProfile.Instance.UnlockAchievement("test_1");
            GameProfile.Instance.UnlockAchievement("test_2");

            // ゲームを終えるときに解除すると、見せ終わる前に次の画面へ替わる。
            yield return Open("Title");
            yield return WaitUntil(() => Toast.activeSelf);
            Assert.That(ToastTitle, Is.EqualTo("項目1"));

            yield return WaitUntil(() => ToastTitle == "項目2", 8f);
            Assert.That(Toast.activeSelf, Is.True);

            GameProfile.DeleteAll();
            yield return Open("Title");
            Assert.That(Toast.activeSelf, Is.False, "記録を消したら、見せ終わっていない通知も出さない");
        }

        [UnityTest]
        public IEnumerator ToastWaitsForTheNextSceneWhereItIsTurnedOff()
        {
            FillCatalog(Catalog, "title", 1);
            Object.FindAnyObjectByType<AchievementToastView>().ShowsHere = false;
            GameProfile.Instance.UnlockAchievement("test_1");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(Toast.activeSelf, Is.False);

            yield return Open("Title");
            yield return WaitUntil(() => Toast.activeSelf);
            Assert.That(ToastTitle, Is.EqualTo("項目1"));
        }

        [UnityTest]
        public IEnumerator ToastFitsInEveryScene()
        {
            // シーンを開いた途端に解除される実績の通知と重ならないように、先に全部解除しておく。
            foreach (AchievementDefinition definition in Catalog.Definitions)
            {
                GameProfile.Instance.UnlockAchievement(definition.id);
            }

            string id = Catalog.Definitions[0].id;
            foreach (string scene in SceneNames.ToArray())
            {
                // 前のシーンで見せ終わっていない分が、開いた途端に出てこないようにする。
                AchievementToastView.ClearWaiting();
                yield return Open(scene);
                var view = Object.FindAnyObjectByType<AchievementToastView>();
                if (view == null)
                {
                    continue;
                }

                Assert.That(ToastArea().xMin, Is.GreaterThanOrEqualTo(Screen.width - 1f), $"{scene} の通知は、出る前は画面の外にある");
                view.ShowsHere = true;
                view.Show(id);
                yield return WaitUntil(() => Toast.activeSelf && ToastArea().xMax <= Screen.width);
                Assert.That(ToastArea().width, Is.GreaterThan(Screen.width * 0.2f), $"{scene} の通知が小さすぎて見えない");
                Assert.That(ToastArea().yMin >= 0f && ToastArea().yMax <= Screen.height, Is.True, $"{scene} の通知が画面からはみ出している");
            }
        }

        private static Rect ToastArea()
        {
            var corners = new Vector3[4];
            ((RectTransform)Toast.transform).GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static int CountUnlockedRows()
        {
            return Object.FindObjectsByType<AchievementRowView>()
                .Count(row => row.transform.Find("Status").GetComponent<TMP_Text>().text.Length > 0);
        }
    }
}
