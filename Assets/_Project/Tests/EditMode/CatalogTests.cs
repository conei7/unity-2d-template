using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEditor;
using UnityEngine;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>統計と実績のデータの書き間違いを見つける。行はデータから作られるので、ここが唯一の確認になる。</summary>
    public sealed class CatalogTests
    {
        [Test]
        public void StatisticsHaveNamesAndUniqueIds()
        {
            foreach (StatisticsCatalog catalog in LoadAll<StatisticsCatalog>())
            {
                AssertItems(catalog.name, catalog.Definitions.Select(item => (item.id, item.label)));
            }
        }

        [Test]
        public void AchievementsHaveNamesAndUniqueIds()
        {
            foreach (AchievementCatalog catalog in LoadAll<AchievementCatalog>())
            {
                AssertItems(catalog.name, catalog.Definitions.Select(item => (item.id, item.title)));
            }
        }

        private static IEnumerable<T> LoadAll<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>);
        }

        private static void AssertItems(string place, IEnumerable<(string id, string name)> items)
        {
            var ids = new HashSet<string>();
            foreach ((string id, string name) in items)
            {
                Assert.That(id, Is.Not.Null.And.Not.Empty, $"{place} に ID の無い項目がある");
                Assert.That(id, Is.EqualTo(id.Trim()), $"{place} の {id} の前後に空白がある");
                Assert.That(ids.Add(id), Is.True, $"{place} に {id} が2つある");
                Assert.That(name, Is.Not.Null.And.Not.Empty, $"{place} の {id} に名前が無い");
            }
        }
    }
}
