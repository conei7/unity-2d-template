using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>統計のデータと時間の書き方を確かめる。統計の画面を使わない作品では、このファイルごと消す。</summary>
    public sealed class StatisticsCatalogTests
    {
        [Test]
        public void StatisticsHaveNamesAndUniqueIds()
        {
            foreach (StatisticsCatalog catalog in CatalogChecks.LoadAll<StatisticsCatalog>())
            {
                CatalogChecks.AssertNamesAndUniqueIds(
                    catalog.name, catalog.Definitions.Select(item => (item.id, item.label)));
            }
        }

        // 同じ最高点が、結果の画面では「0:43.20」、統計の画面では「43」と出るような食い違いを見つける。
        [Test]
        public void SameRecordLooksTheSameOnEveryScreen()
        {
            StatisticDefinition[] listed = CatalogChecks.LoadAll<StatisticsCatalog>()
                .SelectMany(catalog => catalog.Definitions).ToArray();
            foreach (string path in BuildScenes.Paths)
            {
                BuildScenes.Open(path, roots =>
                {
                    foreach (MonoBehaviour script in roots
                                 .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)).Where(script => script != null))
                    {
                        foreach (StatisticDefinition shown in DefinitionsOf(script))
                        {
                            foreach (StatisticDefinition same in listed.Where(item => item.id == shown.id))
                            {
                                Assert.That(LookOf(shown), Is.EqualTo(LookOf(same)),
                                    $"{path} の {script.name} と統計の一覧で、{shown.id} の名前か見せ方が違う");
                            }
                        }
                    }
                });
            }
        }

        // 記録がまだ無いときの見せ方も比べる。
        private static (string label, string value, string empty) LookOf(StatisticDefinition definition)
        {
            return (definition.label, definition.Format(83.456d), definition.Format(0d));
        }

        private static StatisticDefinition[] DefinitionsOf(MonoBehaviour script)
        {
            const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            return script.GetType().GetFields(Fields)
                .Where(field => field.FieldType == typeof(StatisticDefinition))
                .Select(field => (StatisticDefinition)field.GetValue(script))
                .Where(definition => definition != null).ToArray();
        }

        [TestCase(0d, 2, "0:00.00")]
        [TestCase(8.5d, 2, "0:08.50")]
        [TestCase(59.996d, 2, "0:59.99")]
        [TestCase(75d, 0, "1:15")]
        [TestCase(3725.5d, 2, "1:02:05")]
        [TestCase(360000d, 0, "100:00:00")]
        public void DurationIsEasyToRead(double seconds, int decimalPlaces, string expected)
        {
            Assert.That(StatisticDefinition.FormatDuration(seconds, decimalPlaces), Is.EqualTo(expected));
        }

        [Test]
        public void MissingRecordIsNotShownAsZero()
        {
            var time = new StatisticDefinition { format = StatisticDisplayFormat.Duration };
            var fewestMoves = new StatisticDefinition { dashWhenZero = true };
            Assert.That(new[] { time.Format(0d), fewestMoves.Format(0d) }, Is.All.EqualTo("-"));
            Assert.That(new StatisticDefinition().Format(0d), Is.EqualTo("0"), "遊んだ回数などの 0 はそのまま出す");
        }
    }
}
