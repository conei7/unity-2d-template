using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 今遊んでいるステージと、どこまで進んだか。シーンが替わっても消えない。
    /// ステージを選ぶ画面を通らずに遊んでいる間は <see cref="IsPlaying"/> が false で、番号は1になる。
    /// </summary>
    public static class StageProgress
    {
        private static StageCatalog catalog;

        /// <summary>今遊んでいるステージの番号。1から数える。遊びのシーンはこれを見て、ステージの中身を並べる。</summary>
        public static int Number { get; private set; } = 1;

        /// <summary>ステージを選んで遊んでいるか。</summary>
        public static bool IsPlaying => catalog != null;

        /// <summary>今のステージの最高点を残す統計の ID。分けて残さないなら null。</summary>
        public static string BestId => IsPlaying ? catalog.BestIdOf(Number) : null;

        /// <summary>今のステージをクリアしてあり、次のステージが遊べるか。</summary>
        public static bool HasOpenNext =>
            IsPlaying && Number < catalog.Stages.Count && IsCleared(catalog, Number) && IsOpen(catalog, Number + 1);

        internal static StageCatalog Catalog => catalog;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            Leave();
        }

        /// <summary>遊ぶステージを決めて、開くシーンの名前を返す。</summary>
        public static string Choose(StageCatalog stages, int number)
        {
            catalog = stages;
            Number = number;
            return stages.SceneOf(number);
        }

        /// <summary>ステージを選んでいない状態に戻す。ステージの無い遊び方も一緒に入れるゲームで、そちらを始める前に呼ぶ。</summary>
        public static void Leave()
        {
            catalog = null;
            Number = 1;
        }

        /// <summary>
        /// 今のステージをクリアしたことにする。Game Session Statistics の CompleteSession からも呼ばれるので、
        /// それを使うゲームでは呼ばなくてよい。
        /// </summary>
        public static void Clear()
        {
            if (IsPlaying && GameProfile.Instance != null)
            {
                GameProfile.Instance.SetStatistic(catalog.ClearedIdOf(Number), 1d);
                GameProfile.Instance.SaveNow();
            }
        }

        public static bool IsCleared(StageCatalog stages, int number)
        {
            return GameProfile.Instance != null && GameProfile.Instance.GetStatistic(stages.ClearedIdOf(number)) > 0d;
        }

        /// <summary>遊べるか。クリアしたステージと、まだのステージのうち前から Open At Once 個が遊べる。</summary>
        public static bool IsOpen(StageCatalog stages, int number)
        {
            int waiting = 0;
            for (int before = 1; before < number; before++)
            {
                waiting += IsCleared(stages, before) ? 0 : 1;
            }

            return waiting < stages.OpenAtOnce || IsCleared(stages, number);
        }

        /// <summary>次に遊ぶステージ。前に遊んだ所から後ろへ、まだクリアしていないものを探す。全部クリアしてあれば、前に遊んだもの。</summary>
        internal static int NumberToPlayNext(StageCatalog stages)
        {
            int count = stages.Stages.Count;
            int last = catalog == stages && Number <= count ? Number : 1;
            for (int i = 0; i < count; i++)
            {
                int number = (last - 1 + i) % count + 1;
                if (!IsCleared(stages, number) && IsOpen(stages, number))
                {
                    return number;
                }
            }

            return last;
        }
    }
}
