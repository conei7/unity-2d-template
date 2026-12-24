using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>Build Settings に入れたシーンが全部開けることを確かめる。</summary>
    public sealed class TemplateSceneLoadingTests
    {
        [UnityTest]
        public IEnumerator EveryEnabledBuildSceneCanBeLoaded()
        {
            string[] all = Enumerable.Range(0, SceneManager.sceneCountInBuildSettings)
                .Select(SceneUtility.GetScenePathByBuildIndex)
                .ToArray();

            // テストを動かす仮のシーンも一覧に混ざることがある。開くと、全部のテストが最初から重なって走る。
            string[] paths = all.Where(path => !path.Contains("InitTestScene")).ToArray();
            Assert.That(paths, Is.Not.Empty, "Build Settings にシーンが無い");

            foreach (string path in paths)
            {
                yield return SceneManager.LoadSceneAsync(path);
                yield return null;
                Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(path));
            }
        }
    }
}
