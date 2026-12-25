using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>ステージの一覧の書き間違いを見つける。ステージのしくみを消した作品では、このファイルごと消す。</summary>
    public sealed class StageCatalogTests
    {
        private static string[] SceneNames => BuildScenes.Paths.Select(Path.GetFileNameWithoutExtension).ToArray();

        [Test]
        public void StagesHaveUniqueIds()
        {
            foreach (StageCatalog catalog in CatalogChecks.LoadAll<StageCatalog>())
            {
                CatalogChecks.AssertNamesAndUniqueIds(catalog.name, catalog.Stages.Select(stage => (stage.id, stage.id)));
            }
        }

        // 行き先のシーンが Scene List に無いと、押しても始まらない。
        [Test]
        public void EveryStageCanBeOpened()
        {
            foreach (StageCatalog catalog in StagesInUse())
            {
                for (int number = 1; number <= catalog.Stages.Count; number++)
                {
                    Assert.That(SceneNames, Does.Contain(catalog.SceneOf(number)),
                        $"{catalog.name} の {number} 番目を遊ぶシーンが、Build Profiles の Scene List に無い");
                }
            }
        }

        // 同じ記録が、結果の画面では「0:43.20」、札では「43」と出るような食い違いを見つける。
        // 結果の画面を消した作品でもコンパイルできるように、Result View は名前で探す。
        [Test]
        public void BestLooksTheSameOnTheCardAndTheResult()
        {
            foreach (StageCatalog catalog in StagesInUse().Where(catalog => !string.IsNullOrEmpty(catalog.Best.id)))
            {
                foreach (string path in BuildScenes.Paths)
                {
                    BuildScenes.Open(path, roots =>
                    {
                        foreach (MonoBehaviour view in roots.SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                                     .Where(item => item != null && item.GetType().Name == "ResultView"))
                        {
                            var shown = (StatisticDefinition)view.GetType()
                                .GetField("best", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(view);
                            Assert.That((catalog.Best.label, catalog.Best.Format(83.456d)),
                                Is.EqualTo((shown.label, shown.Format(83.456d))),
                                $"{catalog.name} と {path} の Result View で、Best の名前か見せ方が違う");
                        }
                    });
                }
            }
        }

        // ステージを選ぶ画面を使っていなければ、調べるものは無い。
        private static StageCatalog[] StagesInUse()
        {
            return CatalogChecks.LoadAll<StageCatalog>().Where(catalog => SceneNames.Contains(catalog.SelectScene)).ToArray();
        }
    }
}
