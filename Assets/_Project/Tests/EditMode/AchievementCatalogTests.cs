using System.Linq;
using NUnit.Framework;
using Unity2DTemplate.Features;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>実績のデータを確かめる。実績を使わない作品では、このファイルごと消す。</summary>
    public sealed class AchievementCatalogTests
    {
        [Test]
        public void AchievementsHaveNamesAndUniqueIds()
        {
            foreach (AchievementCatalog catalog in CatalogChecks.LoadAll<AchievementCatalog>())
            {
                CatalogChecks.AssertNamesAndUniqueIds(
                    catalog.name, catalog.Definitions.Select(item => (item.id, item.title)));
            }
        }
    }
}
