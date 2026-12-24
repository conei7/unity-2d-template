using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>ポーズ・ヒットストップ・スローが重なっても、ゲームの速さが正しく戻ることを確かめる。</summary>
    public sealed class GameTimeTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator HitStopEndsByItself()
        {
            GameTime.HitStop(0.1f);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            Assert.That(GameTime.IsPaused, Is.False, "ヒットストップはポーズではない");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator HitStopThatEndsWhilePausedDoesNotStartTheGame()
        {
            GameTime.HitStop(0.1f);
            GameTime.SetPaused(true);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            GameTime.SetPaused(false);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator SpeedComesBackAfterPauseAndHitStop()
        {
            GameTime.Speed = 0.5f;
            GameTime.SetPaused(true);
            GameTime.SetPaused(false);
            Assert.That(Time.timeScale, Is.EqualTo(0.5f));
            GameTime.HitStop(0.1f);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(Time.timeScale, Is.EqualTo(0.5f));
        }

        [UnityTest]
        public IEnumerator ClosingTheSettingsKeepsThePauseMadeByTheGame()
        {
            GameTime.SetPaused(true);
            yield return OpenSettings();
            Settings.Close();
            yield return WaitUntil(() => !SettingsPanel.activeSelf);
            yield return null;
            Assert.That(GameTime.IsPaused, Is.True);
            Assert.That(Time.timeScale, Is.EqualTo(0f));
        }

        [UnityTest]
        public IEnumerator NextSceneStartsAtNormalSpeed()
        {
            GameTime.Speed = 0.5f;
            GameTime.HitStop(10f);
            GameTime.SetPaused(true);
            yield return Open("Title");
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(GameTime.IsPaused, Is.False);
        }

        [UnityTest]
        public IEnumerator PauseMadeWhileTheNextSceneOpensIsKept()
        {
            // 新しいシーンの Awake と OnEnable のあと、Start の前に呼ばれる。
            SceneManager.activeSceneChanged += Pause;
            try
            {
                yield return Open("Title");
                Assert.That(GameTime.IsPaused, Is.True);
                Assert.That(Time.timeScale, Is.EqualTo(0f));
            }
            finally
            {
                SceneManager.activeSceneChanged -= Pause;
            }
        }

        private static void Pause(Scene previous, Scene next)
        {
            GameTime.SetPaused(true);
        }
    }
}
