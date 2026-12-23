using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// 画面全体を一瞬光らせる。設定の「光を弱める」がオンのときは薄くなる。
    /// 強い点滅で気分が悪くならないように、1秒に3回までしか光らない。ポーズ中も動く。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    public sealed class ScreenFlash : MonoBehaviour
    {
        private const int MaxPerSecond = 3;

        private readonly Queue<float> recent = new Queue<float>();
        private Image image;
        private Coroutine routine;

        private void Awake()
        {
            image = GetComponent<Image>();
            image.raycastTarget = false;
            image.enabled = false;
        }

        private void OnDisable()
        {
            routine = null;
            image.enabled = false;
        }

        /// <summary>光らせる。色の透け具合がそのまま光の強さになる。</summary>
        public void Flash(Color color, float seconds = 0.3f)
        {
            float now = Time.unscaledTime;
            while (recent.Count > 0 && now - recent.Peek() >= 1f)
            {
                recent.Dequeue();
            }

            if (recent.Count >= MaxPerSecond || !isActiveAndEnabled)
            {
                return;
            }

            recent.Enqueue(now);
            color.a *= GameSettings.FlashScale;
            if (routine != null)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(Fade(color, seconds));
        }

        private IEnumerator Fade(Color color, float seconds)
        {
            float strength = color.a;
            image.enabled = true;
            for (float time = 0f; time < seconds; time += Time.unscaledDeltaTime)
            {
                color.a = strength * (1f - time / seconds);
                image.color = color;
                yield return null;
            }

            image.enabled = false;
            routine = null;
        }
    }
}
