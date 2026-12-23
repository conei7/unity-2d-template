using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>画面に入りきらない長い文を、上下キーとゲームパッドで送れるようにする。指では ScrollRect がそのまま送る。</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    public sealed class UiKeyScroll : MonoBehaviour
    {
        [SerializeField, Tooltip("この並びを操作している間だけ送る")] private UiMenu menu;
        [SerializeField, Min(0f), Tooltip("1秒に送る長さ（1920×1080 のとき）")] private float speed = 900f;

        private ScrollRect scroll;

        private void Awake()
        {
            scroll = GetComponent<ScrollRect>();
        }

        private void Update()
        {
            if ((menu != null && !menu.IsFront) || ScreenFader.IsLeaving || EventSystem.current == null)
            {
                return;
            }

            var module = EventSystem.current.currentInputModule as InputSystemUIInputModule;
            if (module == null || module.move == null)
            {
                return;
            }

            float direction = module.move.action.ReadValue<Vector2>().y;
            float hidden = scroll.content.rect.height - scroll.viewport.rect.height;
            if (hidden <= 0f || Mathf.Approximately(direction, 0f))
            {
                return;
            }

            scroll.verticalNormalizedPosition = Mathf.Clamp01(
                scroll.verticalNormalizedPosition + direction * speed * Time.unscaledDeltaTime / hidden);
        }
    }
}
