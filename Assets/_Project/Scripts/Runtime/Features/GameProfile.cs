using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 統計・実績と、途中の状態などの文字の記録。シーンが替わっても1つだけ残る。
    /// 変えた記録は、シーンが替わるとき・実績を解除したとき・ほかの窓へ移ったとき・終了するときに保存する。
    /// </summary>
    // ほかのスクリプトが Awake や OnEnable で使えるように、先に作る。
    [DefaultExecutionOrder(-300)]
    [DisallowMultipleComponent]
    public sealed class GameProfile : MonoBehaviour
    {
        /// <summary>
        /// 保存の形の版。項目を足すだけなら変えない。前の記録では、足した項目が初期値になる。
        /// 今ある項目の意味を変えるときだけ上げて、ProfileStorage で前の版の値を直す。
        /// </summary>
        public const int CurrentSaveVersion = 1;
        public const string SaveIntegrityMarker = "unity-2d-template-profile-v1";

        // ブラウザは閉じられたことが分からないので、こまめに保存する。
        private const float WebSaveInterval = 3f;

        [SerializeField, Min(1f), Tooltip("変えた記録を保存するまでの秒数。Web版ではいつも3秒")]
        private float autoSaveIntervalSeconds = 30f;

        private readonly Dictionary<string, StatisticRecord> statisticIndex =
            new Dictionary<string, StatisticRecord>(StringComparer.Ordinal);
        private readonly Dictionary<string, UnlockRecord> achievementIndex =
            new Dictionary<string, UnlockRecord>(StringComparer.Ordinal);
        private readonly Dictionary<string, TextRecord> textIndex =
            new Dictionary<string, TextRecord>(StringComparer.Ordinal);

        private ProfileData data;
        private bool isDirty;
        private float autoSaveTimer;

        public static GameProfile Instance { get; private set; }

        public event Action<string> StatisticChanged;
        public event Action<string> AchievementUnlocked;

        /// <summary>記録を全部消したとき。開いている一覧を作り直すのに使う。</summary>
        public event Action Cleared;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            data = ProfileStorage.Load();
            RebuildIndexes();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void Update()
        {
            if (!isDirty)
            {
                return;
            }

            autoSaveTimer += Time.unscaledDeltaTime;
            bool isWeb = Application.platform == RuntimePlatform.WebGLPlayer;
            if (autoSaveTimer >= (isWeb ? WebSaveInterval : autoSaveIntervalSeconds))
            {
                SaveNow();
            }
        }

        /// <summary>記録の値。まだ無ければ 0。</summary>
        public double GetStatistic(string id)
        {
            string normalizedId = NormalizeId(id);
            return normalizedId != null && statisticIndex.TryGetValue(normalizedId, out StatisticRecord record)
                ? record.value
                : 0d;
        }

        public void AddStatistic(string id, double amount)
        {
            if (!IsFinite(amount) || Math.Abs(amount) <= double.Epsilon)
            {
                return;
            }

            StatisticRecord record = GetOrCreateStatistic(id);
            if (record == null)
            {
                return;
            }

            record.value += amount;
            NotifyStatisticChanged(record.id);
        }

        public void SetStatistic(string id, double value)
        {
            if (!IsFinite(value))
            {
                return;
            }

            StatisticRecord record = GetOrCreateStatistic(id);
            if (record == null || Math.Abs(record.value - value) <= double.Epsilon)
            {
                return;
            }

            record.value = value;
            NotifyStatisticChanged(record.id);
        }

        /// <summary>前の記録より大きければ残す。最高点に使う。0以下は残さない。記録が替わったら true。</summary>
        public bool SetHighestStatistic(string id, double candidate)
        {
            if (!IsFinite(candidate) || candidate <= GetStatistic(id))
            {
                return false;
            }

            SetStatistic(id, candidate);
            return true;
        }

        /// <summary>前の記録より小さければ残す。最速の時間に使う。0以下は残さない。記録が替わったら true。</summary>
        public bool SetLowestPositiveStatistic(string id, double candidate)
        {
            double current = GetStatistic(id);
            if (!IsFinite(candidate) || candidate <= 0d || (current > 0d && candidate >= current))
            {
                return false;
            }

            SetStatistic(id, candidate);
            return true;
        }

        /// <summary>
        /// 実績を解除する。初めてなら true。通知は自動で出る。
        /// ID は先に AchievementCatalog へ足す。無い ID でも記録には残るが、画面には出ない。
        /// </summary>
        public bool UnlockAchievement(string id)
        {
            string normalizedId = NormalizeId(id);
            if (normalizedId == null || achievementIndex.ContainsKey(normalizedId))
            {
                return false;
            }

            var record = new UnlockRecord
            {
                id = normalizedId,
                unlockedUtcTicks = DateTime.UtcNow.Ticks
            };

            data.achievements.Add(record);
            achievementIndex.Add(normalizedId, record);
            MarkDirty();
            AchievementUnlocked?.Invoke(normalizedId);
            SaveNow();
            return true;
        }

        public bool IsAchievementUnlocked(string id)
        {
            string normalizedId = NormalizeId(id);
            return normalizedId != null && achievementIndex.ContainsKey(normalizedId);
        }

        public DateTime? GetAchievementUnlockedAtUtc(string id)
        {
            string normalizedId = NormalizeId(id);
            if (normalizedId == null
                || !achievementIndex.TryGetValue(normalizedId, out UnlockRecord record)
                || record.unlockedUtcTicks <= 0L)
            {
                return null;
            }

            return new DateTime(record.unlockedUtcTicks, DateTimeKind.Utc);
        }

        /// <summary>残した文字。まだ無ければ空の文字。</summary>
        public string GetText(string id)
        {
            string normalizedId = NormalizeId(id);
            return normalizedId != null && textIndex.TryGetValue(normalizedId, out TextRecord record)
                ? record.value
                : string.Empty;
        }

        /// <summary>
        /// プレイヤーの名前や、途中のゲームの状態を文字で残す。空の文字を渡すと消える。画面には出ない。
        /// 状態は JsonUtility.ToJson で文字にしてから渡す。
        /// </summary>
        public void SetText(string id, string text)
        {
            string normalizedId = NormalizeId(id);
            text ??= string.Empty;
            if (normalizedId == null || GetText(normalizedId) == text)
            {
                return;
            }

            if (!textIndex.TryGetValue(normalizedId, out TextRecord record))
            {
                record = new TextRecord { id = normalizedId };
                data.texts.Add(record);
                textIndex.Add(normalizedId, record);
            }

            record.value = text;
            if (text.Length == 0)
            {
                data.texts.Remove(record);
                textIndex.Remove(normalizedId);
            }

            MarkDirty();
        }

        /// <summary>変えた記録をすぐ保存する。ふだんは自動で保存されるので呼ばなくてよい。</summary>
        public void SaveNow()
        {
            if (data == null || !isDirty)
            {
                return;
            }

            // 保存できなかったときも、次に試すのは決めた秒数のあとにする。
            autoSaveTimer = 0f;
            isDirty = !ProfileStorage.Save(data);
        }

        /// <summary>統計・実績・文字を全部消す。元には戻せない。</summary>
        public static void DeleteAll()
        {
            ProfileStorage.Delete();
            if (Instance != null)
            {
                Instance.data = new ProfileData();
                Instance.isDirty = false;
                Instance.RebuildIndexes();
                Instance.Cleared?.Invoke();
            }
        }

        private StatisticRecord GetOrCreateStatistic(string id)
        {
            string normalizedId = NormalizeId(id);
            if (normalizedId == null)
            {
                return null;
            }

            if (statisticIndex.TryGetValue(normalizedId, out StatisticRecord existing))
            {
                return existing;
            }

            var created = new StatisticRecord { id = normalizedId };
            data.statistics.Add(created);
            statisticIndex.Add(normalizedId, created);
            return created;
        }

        private void NotifyStatisticChanged(string id)
        {
            MarkDirty();
            StatisticChanged?.Invoke(id);
        }

        private void MarkDirty()
        {
            isDirty = true;
        }

        private void RebuildIndexes()
        {
            Index(data.statistics, statisticIndex, record => IsFinite(record.value));
            Index(data.achievements, achievementIndex, record => true);
            Index(data.texts, textIndex, record => !string.IsNullOrEmpty(record.value));
        }

        // ID から引けるようにする。使えない記録と、同じ ID の古いほうは捨てる。
        private static void Index<TRecord>(
            List<TRecord> records, Dictionary<string, TRecord> index, Predicate<TRecord> isUsable)
            where TRecord : ProfileRecord
        {
            index.Clear();
            for (int i = records.Count - 1; i >= 0; i--)
            {
                TRecord record = records[i];
                string id = record == null ? null : NormalizeId(record.id);
                if (id == null || !isUsable(record) || index.ContainsKey(id))
                {
                    records.RemoveAt(i);
                    continue;
                }

                record.id = id;
                index.Add(id, record);
            }
        }

        private static string NormalizeId(string id)
        {
            return string.IsNullOrWhiteSpace(id) ? null : id.Trim();
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SaveNow();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                SaveNow();
            }
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
            {
                SaveNow();
            }
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
                SaveNow();
                Instance = null;
            }
        }
    }
}
