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
    /// <summary>統計の一覧と記録の残り方を確かめる。統計の画面を使わない作品では、このファイルごと消す。</summary>
    public sealed class StatisticsTests : ScreenTestBase
    {
        private static StatisticsCatalog Catalog =>
            Resources.FindObjectsOfTypeAll<StatisticsCatalog>().First();

        [UnityTest]
        public IEnumerator RowsFollowTheData()
        {
            yield return Open("Statistics");
            var panel = Object.FindAnyObjectByType<StatisticsPanelController>();
            int before = Catalog.Definitions.Count;
            Assert.That(panel.GetComponentsInChildren<StatisticRowView>(), Has.Length.EqualTo(before));

            FillCatalog(Catalog, "label", 12);
            panel.Refresh();
            yield return null;
            yield return null;
            StatisticRowView[] rows = panel.GetComponentsInChildren<StatisticRowView>();
            Assert.That(rows, Has.Length.EqualTo(12));
            Assert.That(rows[11].GetComponentInChildren<TMP_Text>().text, Is.EqualTo("項目12"));

            // 入りきらない行は送って見る。最後の行の下の端まで見える所に来る。
            var scroll = panel.GetComponentInChildren<ScrollRect>();
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1f).Within(0.01f), "開いたときは一番上");
            input.Press(keyboard.downArrowKey);
            yield return WaitUntil(() => scroll.verticalNormalizedPosition <= 0.001f);
            input.Release(keyboard.downArrowKey);
            yield return null;
            var row = new Vector3[4];
            var view = new Vector3[4];
            ((RectTransform)rows[11].transform).GetWorldCorners(row);
            scroll.viewport.GetWorldCorners(view);
            Assert.That(row[0].y, Is.GreaterThanOrEqualTo(view[0].y - 1f));

            RestoreCatalog();
            panel.Refresh();
            yield return null;
            Assert.That(panel.GetComponentsInChildren<StatisticRowView>(), Has.Length.EqualTo(before), "減らしたときも行の数が合う");
        }

        [UnityTest]
        public IEnumerator DeletingRecordsUpdatesTheOpenScreen()
        {
            yield return Open("Statistics");
            FillCatalog(Catalog, "label", 1);
            GameProfile.Instance.SetStatistic("test_1", 5d);
            yield return null;
            TMP_Text value = Object.FindAnyObjectByType<StatisticRowView>().transform.Find("Value").GetComponent<TMP_Text>();
            Assert.That(value.text, Is.EqualTo("5"));
            GameProfile.DeleteAll();
            Assert.That(value.text, Is.EqualTo("0"));
        }

        [UnityTest]
        public IEnumerator RecordOnTheTitleAppearsOnceThereIsOne()
        {
            var record = Object.FindAnyObjectByType<StatisticText>();
            if (record == null)
            {
                Assert.Ignore("タイトルに記録を出していない");
            }

            FillCatalog(Catalog, "label", 1);
            JsonUtility.FromJsonOverwrite("{\"id\":\"test_1\"}", record);
            var text = record.GetComponent<TMP_Text>();
            record.enabled = false;
            record.enabled = true;
            Assert.That(text.text, Is.Empty, "まだ遊んでいない人に 0 を見せない");

            GameProfile.Instance.SetStatistic("test_1", 1200d);
            record.enabled = false;
            record.enabled = true;
            Assert.That(text.text, Is.EqualTo("項目1 " + 1200.ToString("N0")));
            yield return null;
        }

        [UnityTest]
        public IEnumerator OnlyBetterRecordsAreKept()
        {
            GameProfile.DeleteAll();
            GameProfile profile = GameProfile.Instance;
            Assert.That(profile.SetHighestStatistic("test_high", 10d), Is.True);
            Assert.That(profile.SetHighestStatistic("test_high", 9d), Is.False);
            Assert.That(profile.GetStatistic("test_high"), Is.EqualTo(10d));

            Assert.That(profile.SetLowestPositiveStatistic("test_time", 12.5d), Is.True);
            Assert.That(profile.SetLowestPositiveStatistic("test_time", 13d), Is.False);
            Assert.That(profile.SetLowestPositiveStatistic("test_time", 0d), Is.False);
            Assert.That(profile.GetStatistic("test_time"), Is.EqualTo(12.5d));

            // シーンが替わると保存される。作り直した記録から同じ値が読める。
            yield return Open("Title");
            Object.Destroy(profile.gameObject);
            yield return null;
            yield return Open("Title");
            Assert.That(GameProfile.Instance.GetStatistic("test_high"), Is.EqualTo(10d));
            Assert.That(GameProfile.Instance.GetStatistic("test_time"), Is.EqualTo(12.5d));
        }
    }
}
