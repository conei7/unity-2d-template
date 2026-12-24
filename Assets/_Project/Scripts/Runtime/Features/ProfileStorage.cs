using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 記録を JSON のファイルと PlayerPrefs の両方に残す。
    /// 読むときは、読めたものの中で一番新しいものを使う。
    /// </summary>
    internal static class ProfileStorage
    {
        private const string FileName = "profile.json";
        private const string PlayerPrefsBackupKey = "Unity2DTemplate.Profile.Backup";
        private static readonly Encoding Utf8WithoutBom = new UTF8Encoding(false);

        /// <summary>テストが本物の記録を触らないように、保存先の名前の前に付ける文字。ふだんは空。</summary>
        internal static string TestPrefix { get; set; } = string.Empty;

        internal static string BackupKey => TestPrefix + PlayerPrefsBackupKey;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            TestPrefix = string.Empty;
        }

        public static ProfileData Load()
        {
            ProfileData best = null;
            foreach (string path in CandidatePaths())
            {
                ConsiderCandidate(TryReadFile(path), ref best);
            }

            if (PlayerPrefs.HasKey(BackupKey))
            {
                ConsiderCandidate(TryParse(PlayerPrefs.GetString(BackupKey)), ref best);
            }

            return best ?? new ProfileData();
        }

        public static bool Save(ProfileData data)
        {
            data.version = GameProfile.CurrentSaveVersion;
            data.revision = data.revision < long.MaxValue
                ? data.revision + 1L
                : long.MaxValue;
            data.integrityMarker = GameProfile.SaveIntegrityMarker;

            // Web版では PlayerPrefs.Save がファイルもまとめてブラウザへ残すので、ファイルを先に書く。
            string json = JsonUtility.ToJson(data, true);
            bool isWritten = TryWriteFile(GetPath(), json);
            PlayerPrefs.SetString(BackupKey, json);
            PlayerPrefs.Save();
            return isWritten;
        }

        public static void Delete()
        {
            foreach (string path in CandidatePaths())
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }

            PlayerPrefs.DeleteKey(BackupKey);
            PlayerPrefs.Save();
        }

        // 保存の途中で落ちても、どれか1つは読める。
        private static string[] CandidatePaths()
        {
            string path = GetPath();
            return new[] { path, path + ".bak", path + ".tmp" };
        }

        private static string GetPath()
        {
            string folder = Application.persistentDataPath;
#if UNITY_WEBGL && !UNITY_EDITOR
            // Unity が決めるフォルダは、ゲームを置いた URL ごとに替わる。更新で URL が替わっても
            // 記録が残るように、会社名と作品名で決まるフォルダへ置く。
            string name = $"{Application.companyName}_{Application.productName}";
            folder = Path.Combine(
                Path.GetDirectoryName(folder),
                string.Join("_", name.Split(Path.GetInvalidFileNameChars())));
#endif
            return Path.Combine(folder, TestPrefix + FileName);
        }

        private static ProfileData TryReadFile(string path)
        {
            try
            {
                return File.Exists(path)
                    ? TryParse(File.ReadAllText(path, Utf8WithoutBom))
                    : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"記録のファイルを読めなかった: {path}\n{exception.Message}");
                return null;
            }
        }

        private static ProfileData TryParse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)
                || !json.TrimEnd().EndsWith("}", StringComparison.Ordinal))
            {
                return null;
            }

            ProfileData data;
            try
            {
                data = JsonUtility.FromJson<ProfileData>(json);
            }
            catch (ArgumentException)
            {
                return null;
            }

            if (data == null || data.revision < 0L)
            {
                return null;
            }

            if (data.integrityMarker != GameProfile.SaveIntegrityMarker
                || data.version < 1 || data.version > GameProfile.CurrentSaveVersion)
            {
                Debug.LogWarning($"読めない形の記録があったので使わない（版 {data.version}、印 {data.integrityMarker}）");
                return null;
            }

            data.statistics ??= new List<StatisticRecord>();
            data.achievements ??= new List<UnlockRecord>();
            data.texts ??= new List<TextRecord>();
            return data;
        }

        private static void ConsiderCandidate(ProfileData candidate, ref ProfileData best)
        {
            if (candidate != null && (best == null || candidate.revision > best.revision))
            {
                best = candidate;
            }
        }

        private static bool TryWriteFile(string path, string json)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
#if UNITY_WEBGL && !UNITY_EDITOR
                File.WriteAllText(path, json, Utf8WithoutBom);
#else
                ReplaceFile(path, Utf8WithoutBom.GetBytes(json));
#endif
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"記録を保存できなかった: {path}\n{exception}");
                return false;
            }
        }

#if !UNITY_WEBGL || UNITY_EDITOR
        // 別の名前で書き終えてから入れ替える。途中で電源が切れても、前の記録が残る。
        private static void ReplaceFile(string path, byte[] bytes)
        {
            string temporaryPath = path + ".tmp";
            using (var stream = new FileStream(
                       temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }

            if (!File.Exists(path))
            {
                File.Move(temporaryPath, path);
                return;
            }

            File.Copy(path, path + ".bak", true);
            try
            {
                File.Replace(temporaryPath, path, null, true);
            }
            catch (Exception exception) when (exception is IOException or PlatformNotSupportedException)
            {
                File.Copy(temporaryPath, path, true);
                File.Delete(temporaryPath);
            }
        }
#endif
    }
}
