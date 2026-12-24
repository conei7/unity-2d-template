using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>ゲームの結果を Result のシーンへ渡す入れ物。シーンが替わっても消えない。</summary>
    public static class GameResult
    {
        /// <summary>今回の点数。Result へ移る前に入れる。時間を競うゲームでは秒数を入れる。</summary>
        public static double Score { get; set; }

        /// <summary>
        /// 最高点を残す統計の ID。ステージごとに記録を分けるゲームで、Result へ移る前に入れる。
        /// 空なら Result View で決めた ID に残す。
        /// </summary>
        public static string BestStatisticId { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            Score = 0d;
            BestStatisticId = null;
        }
    }
}
