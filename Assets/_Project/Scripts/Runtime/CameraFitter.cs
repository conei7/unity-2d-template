using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 16:9 より縦長の画面でも、左右が切れないようにカメラを引く。
    /// 16:9 より横長の画面では、左右がそのぶん広く見える。
    /// カメラの Size は 16:9 の画面で決めればよい。遊んでいる間に変えるときは、カメラではなくこの部品の Size を変える。
    /// </summary>
    // ゲームのスクリプトが Awake で Size を変えても消えないように、先に動く。
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        private const float DesignAspect = 16f / 9f;

        private Camera target;
        private float size;

        /// <summary>16:9 の画面での、見える高さの半分。寄るときは小さく、引くときは大きくする。</summary>
        public float Size
        {
            get => size;
            set
            {
                size = value;
                Fit();
            }
        }

        private void Awake()
        {
            target = GetComponent<Camera>();
            Size = target.orthographicSize;
        }

        // 遊んでいる間に窓の大きさが変わることもあるので、毎回確かめる。
        private void LateUpdate()
        {
            Fit();
        }

        private void Fit()
        {
            // 窓が隠れている間は、縦横の比が取れないことがある。
            if (target.aspect > 0f)
            {
                target.orthographicSize = size * Mathf.Max(1f, DesignAspect / target.aspect);
            }
        }
    }
}
