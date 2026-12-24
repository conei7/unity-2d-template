using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Unity2DTemplate.Features;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>記録の保存と、ファイルが壊れたときの読み直しを確かめる。本物の記録とは別の名前で試す。</summary>
    public sealed class ProfileStorageTests
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "test-profile.json");

        [SetUp]
        public void UseTestSave()
        {
            ProfileStorage.TestPrefix = "test-";
            ProfileStorage.Delete();
        }

        [TearDown]
        public void ReturnToRealSave()
        {
            ProfileStorage.Delete();
            ProfileStorage.TestPrefix = string.Empty;
        }

        [Test]
        public void SavedRecordIsReadBack()
        {
            SaveTwice(1d, 2d);
            Assert.That(SavedScore(), Is.EqualTo(2d));
        }

        [Test]
        public void BrokenFileFallsBackToTheBackupFile()
        {
            SaveTwice(1d, 2d);
            File.WriteAllText(FilePath, "{ \"version\": 1, \"revi");
            PlayerPrefs.DeleteKey(ProfileStorage.BackupKey);
            Assert.That(SavedScore(), Is.EqualTo(1d));
        }

        [Test]
        public void NewestCopyIsUsed()
        {
            SaveTwice(1d, 2d);
            File.Copy(FilePath + ".bak", FilePath, true);
            Assert.That(SavedScore(), Is.EqualTo(2d), "PlayerPrefs に残したほうが新しい");
        }

        [Test]
        public void SaveFromANewerVersionIsNotUsed()
        {
            SaveTwice(1d, 2d);
            string json = File.ReadAllText(FilePath).Replace(
                $"\"version\": {GameProfile.CurrentSaveVersion}", $"\"version\": {GameProfile.CurrentSaveVersion + 1}");
            ProfileStorage.Delete();
            File.WriteAllText(FilePath, json);
            LogAssert.Expect(LogType.Warning, new Regex("読めない形の記録"));
            Assert.That(ProfileStorage.Load().statistics, Is.Empty);
        }

        [Test]
        public void SaveFromBeforeAnItemWasAddedIsStillRead()
        {
            File.WriteAllText(FilePath,
                $"{{\"version\":1,\"revision\":1,\"integrityMarker\":\"{GameProfile.SaveIntegrityMarker}\"," +
                "\"statistics\":[{\"id\":\"score\",\"value\":3.0}]}");
            Assert.That(SavedScore(), Is.EqualTo(3d));
            Assert.That(ProfileStorage.Load().texts, Is.Empty);
        }

        [Test]
        public void DeletingLeavesNoCopy()
        {
            SaveTwice(1d, 2d);
            ProfileStorage.Delete();
            Assert.That(ProfileStorage.Load().statistics, Is.Empty);
        }

        private static void SaveTwice(double first, double second)
        {
            var data = new ProfileData();
            var record = new StatisticRecord { id = "score", value = first };
            data.statistics.Add(record);
            Assert.That(ProfileStorage.Save(data), Is.True);
            record.value = second;
            Assert.That(ProfileStorage.Save(data), Is.True);
        }

        private static double SavedScore()
        {
            return ProfileStorage.Load().statistics.Single(record => record.id == "score").value;
        }
    }
}
