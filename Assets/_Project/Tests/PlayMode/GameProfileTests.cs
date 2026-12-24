using System.Collections;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>ゲームから残した記録が、次に始めたときも読めることを確かめる。</summary>
    public sealed class GameProfileTests : ScreenTestBase
    {
        [UnityTest]
        public IEnumerator OnlyBetterRecordsAreKept()
        {
            GameProfile profile = GameProfile.Instance;
            Assert.That(profile.SetHighestStatistic("test_high", 10d), Is.True);
            Assert.That(profile.SetHighestStatistic("test_high", 9d), Is.False);
            Assert.That(profile.GetStatistic("test_high"), Is.EqualTo(10d));

            Assert.That(profile.SetLowestPositiveStatistic("test_time", 12.5d), Is.True);
            Assert.That(profile.SetLowestPositiveStatistic("test_time", 13d), Is.False);
            Assert.That(profile.SetLowestPositiveStatistic("test_time", 0d), Is.False);
            Assert.That(profile.GetStatistic("test_time"), Is.EqualTo(12.5d));

            yield return StartAgain();
            Assert.That(GameProfile.Instance.GetStatistic("test_high"), Is.EqualTo(10d));
            Assert.That(GameProfile.Instance.GetStatistic("test_time"), Is.EqualTo(12.5d));
        }

        [UnityTest]
        public IEnumerator TextIsKeptUntilItIsEmptied()
        {
            const string Run = "{\"stage\":3,\"name\":\"箱\"}\n12手";
            Assert.That(GameProfile.Instance.GetText("test_run"), Is.Empty);
            GameProfile.Instance.SetText("test_run", Run);
            yield return StartAgain();
            Assert.That(GameProfile.Instance.GetText("test_run"), Is.EqualTo(Run));

            GameProfile.Instance.SetText("test_run", string.Empty);
            yield return StartAgain();
            Assert.That(GameProfile.Instance.GetText("test_run"), Is.Empty);
        }

        // 記録はシーンが替わると保存される。持っている物を消してから、もう一度読ませる。
        private static IEnumerator StartAgain()
        {
            yield return Open("Title");
            Object.Destroy(GameProfile.Instance.gameObject);
            yield return null;
            yield return Open("Title");
        }
    }
}
