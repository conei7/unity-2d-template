using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 動きの緩急。0〜1 の進み具合を渡すと、緩急を付けた値を返す。
    /// 例: transform.position = Vector3.LerpUnclamped(from, to, Ease.OutBack(time / seconds));
    /// </summary>
    public static class Ease
    {
        // 行きすぎる量。1 に対して約1割はみ出す。
        private const float Overshoot = 1.70158f;

        /// <summary>速く始まり、ゆっくり止まる。迷ったらこれを使う。</summary>
        public static float OutCubic(float t)
        {
            t = 1f - Mathf.Clamp01(t);
            return 1f - t * t * t;
        }

        /// <summary>ゆっくり始まり、速く終わる。落ちる物や消える物に使う。</summary>
        public static float InCubic(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * t;
        }

        /// <summary>ゆっくり始まり、ゆっくり止まる。カメラなどの長い移動に使う。</summary>
        public static float InOutCubic(float t)
        {
            t = Mathf.Clamp01(t);
            return t < 0.5f ? 4f * InCubic(t) : 1f - 4f * InCubic(1f - t);
        }

        /// <summary>少し行きすぎてから戻る。現れる物を弾ませるのに使う。途中で 1 を超える。</summary>
        public static float OutBack(float t)
        {
            t = Mathf.Clamp01(t) - 1f;
            return 1f + t * t * ((Overshoot + 1f) * t + Overshoot);
        }
    }
}
