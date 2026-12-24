using System.Collections;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 重ねて出す画面を短いフェードで開閉する。Slide From を決めると、フェードの代わりに画面の外などから滑らせる。
    /// ポーズ中も動く。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class UiPanelFade : MonoBehaviour
    {
        [SerializeField, Tooltip("閉じ始めたらすぐ操作を止める並び。空でもよい。空なら、この中から自分で探す")] private UiMenu menu;
        [SerializeField, Min(0f)] private float openSeconds = 0.15f;
        [SerializeField, Min(0f)] private float closeSeconds = 0.1f;
        [SerializeField, Tooltip("0 でなければ、フェードせずに、これだけ離れた所から滑らせて出す")] private Vector2 slideFrom;

        private CanvasGroup group;
        private Coroutine routine;
        private Vector2? home;

        // 0 で閉じている、1 で開いている。初めから出ているパネルを閉じるときは、開いた所から始める。
        private float openness = 1f;

        private CanvasGroup Group => group != null ? group : group = GetComponent<CanvasGroup>();

        public void Open()
        {
            if (!gameObject.activeSelf)
            {
                Show(0f);
            }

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
            Show(0f);
            gameObject.SetActive(false);
        }

        private void SetOperable(bool operable)
        {
            Group.blocksRaycasts = operable;
            if (menu == null)
            {
                menu = GetComponentInChildren<UiMenu>(true);
            }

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
            while (!Mathf.Approximately(openness, goal))
            {
                float step = seconds > 0f ? GameTime.RealDeltaTime / seconds : 1f;
                Show(Mathf.MoveTowards(openness, goal, step));
                yield return null;
            }

            routine = null;
            if (goal <= 0f)
            {
                gameObject.SetActive(false);
            }
        }

        private void Show(float amount)
        {
            openness = amount;
            if (slideFrom == Vector2.zero)
            {
                Group.alpha = amount;
                return;
            }

            var rect = (RectTransform)transform;
            home ??= rect.anchoredPosition;
            rect.anchoredPosition = home.Value + slideFrom * (1f - Ease.OutCubic(amount));
        }
    }
}
