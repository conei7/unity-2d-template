using System.Linq;
using NUnit.Framework;
using Unity2DTemplate.Features;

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

        [TestCase(0d, 2, "-")]
        [TestCase(8.5d, 2, "0:08.50")]
        [TestCase(59.996d, 2, "0:59.99")]
        [TestCase(75d, 0, "1:15")]
        [TestCase(3725.5d, 2, "1:02:05")]
        [TestCase(360000d, 0, "100:00:00")]
        public void DurationIsEasyToRead(double seconds, int decimalPlaces, string expected)
        {
            Assert.That(StatisticDefinition.FormatDuration(seconds, decimalPlaces), Is.EqualTo(expected));
        }
    }
}
