using System.Collections;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>重ねて出す画面を短いフェードで開閉する。ポーズ中も動く。</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class UiPanelFade : MonoBehaviour
    {
        [SerializeField, Tooltip("閉じ始めたらすぐ前の画面の操作へ戻す。並びの無い物は空でよい")] private UiMenu menu;
        [SerializeField, Min(0f)] private float openSeconds = 0.15f;
        [SerializeField, Min(0f)] private float closeSeconds = 0.1f;

        private CanvasGroup group;
        private Coroutine routine;

        private CanvasGroup Group => group != null ? group : group = GetComponent<CanvasGroup>();

        public void Open()
        {
            gameObject.SetActive(true);
            SetOperable(true);
            Play(1f, openSeconds);
        }

        public void Close()
        {
            if (!gameObject.activeInHierarchy)
            {
                HideNow();
                return;
            }

            SetOperable(false);
            Play(0f, closeSeconds);
        }

        public void HideNow()
        {
            routine = null;
            Group.alpha = 0f;
            gameObject.SetActive(false);
        }

        private void SetOperable(bool operable)
        {
            Group.blocksRaycasts = operable;
            if (menu != null)
            {
                menu.enabled = operable;
            }
        }

        private void Play(float goal, float seconds)
        {
            if (routine != null)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(Fade(goal, seconds));
        }

        private IEnumerator Fade(float goal, float seconds)
        {
            while (!Mathf.Approximately(Group.alpha, goal))
            {
                float step = seconds > 0f ? GameTime.RealDeltaTime / seconds : 1f;
                Group.alpha = Mathf.MoveTowards(Group.alpha, goal, step);
                yield return null;
            }

            routine = null;
            if (goal <= 0f)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
