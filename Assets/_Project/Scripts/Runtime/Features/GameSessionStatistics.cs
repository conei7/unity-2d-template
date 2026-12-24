using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 1回のプレイを数える。回数と時間は自動で残る。クリアしたら <see cref="CompleteSession"/> を呼ぶ。
    /// ポーズ中の時間は数えない。
    /// </summary>
    public sealed class GameSessionStatistics : MonoBehaviour
    {
        // ブラウザは途中で閉じられたことが分からないので、Web版では終わりを待たずにこの間隔で足す。
        private const float WebCommitSeconds = 10f;

        [SerializeField] private string startedStatisticId = "games_started";
        [SerializeField] private string playTimeStatisticId = "play_time_seconds";
        [SerializeField] private string clearsStatisticId = "games_cleared";
        [SerializeField] private string bestClearTimeStatisticId = "best_clear_time_seconds";
        [SerializeField] private string firstStartAchievementId = "first_steps";
        [SerializeField] private string firstClearAchievementId = "first_clear";

        private float elapsedSeconds;
        private float committedSeconds;
        private bool completed;

        private void Start()
        {
            GameProfile.Instance?.AddStatistic(startedStatisticId, 1d);
            GameProfile.Instance?.UnlockAchievement(firstStartAchievementId);
        }

        private void Update()
        {
            elapsedSeconds += Time.deltaTime;
            if (Application.platform == RuntimePlatform.WebGLPlayer
                && elapsedSeconds - committedSeconds >= WebCommitSeconds)
            {
                CommitPlayTime();
            }
        }

        /// <summary>クリアの回数と最速の時間を残す。結果の画面へ移る前に1回だけ呼ぶ。</summary>
        public void CompleteSession()
        {
            if (completed || GameProfile.Instance == null)
            {
                return;
            }

            completed = true;
            CommitPlayTime();
            GameProfile.Instance.AddStatistic(clearsStatisticId, 1d);
            GameProfile.Instance.SetLowestPositiveStatistic(bestClearTimeStatisticId, elapsedSeconds);
            GameProfile.Instance.UnlockAchievement(firstClearAchievementId);
            GameProfile.Instance.SaveNow();
        }

        private void CommitPlayTime()
        {
            float uncommittedSeconds = elapsedSeconds - committedSeconds;
            if (uncommittedSeconds <= 0f || GameProfile.Instance == null)
            {
                return;
            }

            GameProfile.Instance.AddStatistic(playTimeStatisticId, uncommittedSeconds);
            committedSeconds = elapsedSeconds;
        }

        private void OnDisable()
        {
            CommitPlayTime();
        }

        // 終了するときは、OnDisable より先に記録のほうが消えることがある。
        private void OnApplicationQuit()
        {
            CommitPlayTime();
        }
    }
}
