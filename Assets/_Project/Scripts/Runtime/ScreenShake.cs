using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 付けた物をゆらす。カメラに付けると画面がゆれる。
    /// 強さには設定の「画面のゆれ」が掛かる。ヒットストップ中もポーズ中も動く。
    /// ほかのスクリプトで動かす物には付けず、その子に付ける。カメラなら親の Camera Rig を動かす。
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [DisallowMultipleComponent]
    public sealed class ScreenShake : MonoBehaviour
    {
        [SerializeField, Tooltip("一番強いときのずれ。カメラなら 0.35 くらい、画面の部品なら 10 くらい")]
        private Vector2 maxOffset = new Vector2(0.35f, 0.35f);
        [SerializeField, Min(0.01f), Tooltip("一番強いゆれが止まるまでの秒数")] private float seconds = 0.5f;
        [SerializeField, Min(1f), Tooltip("ゆれの細かさ")] private float frequency = 25f;

        private float amount;

        /// <summary>今、元の位置からずらしている分。</summary>
        internal Vector3 Offset { get; private set; }

        /// <summary>ゆらす。強さは 0〜1。続けて呼ぶと強いほうに合わせる。</summary>
        public void Shake(float strength = 1f)
        {
            amount = Mathf.Max(amount, Mathf.Clamp01(strength));
        }

        private void LateUpdate()
        {
            if (amount <= 0f && Offset == Vector3.zero)
            {
                return;
            }

            // 終わりぎわを早く静かにするため2乗する。
            float strength = amount * amount * GameSettings.ShakeStrength;
            float time = Time.unscaledTime * frequency;
            Move(new Vector3(
                (Mathf.PerlinNoise(time, 0.5f) * 2f - 1f) * maxOffset.x,
                (Mathf.PerlinNoise(0.5f, time) * 2f - 1f) * maxOffset.y) * strength);
            amount = Mathf.Max(0f, amount - Time.unscaledDeltaTime / seconds);
        }

        private void OnDisable()
        {
            amount = 0f;
            Move(Vector3.zero);
        }

        // 前にずらした分を戻してから足す。シーンで決めた元の位置へ必ず戻る。
        private void Move(Vector3 offset)
        {
            transform.localPosition += offset - Offset;
            Offset = offset;
        }
    }
}
