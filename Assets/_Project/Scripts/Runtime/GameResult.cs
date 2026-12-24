using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>ゲームの結果を Result のシーンへ渡す入れ物。シーンが替わっても消えない。</summary>
    public static class GameResult
    {
        /// <summary>今回の点数。時間を競うゲームでは秒数。</summary>
        public static double Score { get; private set; }

        /// <summary>最高点を残す統計の ID。空なら Result View で決めた ID に残す。</summary>
        public static string BestStatisticId { get; private set; }

        /// <summary>
        /// 今回の点数を決める。Result へ移る前に呼ぶ。
        /// ステージごとに記録を分けるゲームでは、最高点を残す統計の ID も渡す。省くと前に渡した ID も消える。
        /// </summary>
        public static void Set(double score, string bestStatisticId = null)
        {
            Score = score;
            BestStatisticId = bestStatisticId;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetState()
        {
            Set(0d);
        }
    }
}
