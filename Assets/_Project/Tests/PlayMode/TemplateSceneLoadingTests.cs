using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>Scene List に入れたシーンが全部開けることと、続けて移れることを確かめる。</summary>
    public sealed class TemplateSceneLoadingTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator EveryEnabledBuildSceneCanBeLoaded()
        {
            Assert.That(SceneNames, Is.Not.Empty, "Build Profiles の Scene List にシーンが無い");
            foreach (string scene in SceneNames)
            {
                yield return Open(scene);
                Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(scene));
            }
        }

        [UnityTest]
        public IEnumerator SceneCanMoveOnAsSoonAsItOpens()
        {
            var opened = new List<string>();
            SceneManager.sceneLoaded += Record;
            try
            {
                ScreenFader.LoadScene(GameScene);
                yield return WaitUntil(() => opened.Count == 2, 10f);
                Assert.That(opened, Is.EqualTo(new[] { GameScene, "Title" }));
            }
            finally
            {
                SceneManager.sceneLoaded -= Record;
            }

            void Record(Scene scene, LoadSceneMode mode)
            {
                opened.Add(scene.name);
                if (opened.Count == 1)
                {
                    new GameObject(nameof(GoesToTitleInStart)).AddComponent<GoesToTitleInStart>();
                }
            }
        }

        private sealed class GoesToTitleInStart : MonoBehaviour
        {
            private void Start()
            {
                ScreenFader.LoadScene("Title");
            }
        }
    }
}
