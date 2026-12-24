using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>ゲームの結果を Result のシーンへ渡す入れ物。シーンが替わっても消えない。</summary>
    public static class GameResult
    {
        /// <summary>今回の点数。Result へ移る前に入れる。</summary>
        public static int Score { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            Score = 0;
        }
    }
}
