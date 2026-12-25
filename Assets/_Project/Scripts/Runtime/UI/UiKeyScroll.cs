using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// 画面に入りきらない長い文や一覧を、キーボードとゲームパッドで送れるようにする。
    /// 中にボタンがあれば、選んだボタンが見える所まで送る。無ければ上下キーで送る。
    /// マウスと指では ScrollRect がそのまま送る。指のわずかなずれでは送らず、触れたボタンを押す。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    public sealed class UiKeyScroll : MonoBehaviour
    {
        // 指がこれより動いたら送る操作とみなす。画面の高さを1とした長さで、スマホではおよそ1.3mm。
        private const float DragStart = 0.02f;

        [SerializeField, Tooltip("この並びを操作している間だけ送る。空なら、親に付いた並びを使う。それも無ければいつでも送る")] private UiMenu menu;
        [SerializeField, Min(0f), Tooltip("1秒に送る長さ（1920×1080 のとき）")] private float speed = 900f;

        private ScrollRect scroll;
        private GameObject lastSelected;

        private void Awake()
        {
            scroll = GetComponent<ScrollRect>();
            if (menu == null)
            {
                menu = GetComponentInParent<UiMenu>();
            }
        }

        // 初めの設定は10画素で、画面の細かいスマホでは押しただけの指でも超えてしまう。
        private void Start()
        {
            EventSystem events = EventSystem.current;
            if (events != null)
            {
                events.pixelDragThreshold = Mathf.Max(events.pixelDragThreshold, Mathf.RoundToInt(Screen.height * DragStart));
            }
        }

        private void Update()
        {
            if ((menu != null && !menu.IsFront) || ScreenFader.IsLeaving || EventSystem.current == null)
            {
                return;
            }

            GameObject selected = EventSystem.current.currentSelectedGameObject;
            if (selected != null && selected.transform.IsChildOf(scroll.content))
            {
                // マウスで選んだときは送らない。送ると、マウスの下の項目が次々に替わってしまう。
                if (selected != lastSelected
                    && (UiInput.IsMoveHeld || UiMenu.AutoSelectedFrame == Time.frameCount))
                {
                    ScrollTo((RectTransform)selected.transform);
                }

                lastSelected = selected;
                return;
            }

            // 選んでいるボタンが押せなくなると、選択が外れてすぐ戻る。そのときは送らない。
            if (selected != null)
            {
                lastSelected = null;
            }

            var module = EventSystem.current.currentInputModule as InputSystemUIInputModule;
            if (module != null && module.move != null)
            {
                Scroll(module.move.action.ReadValue<Vector2>().y * speed * Time.unscaledDeltaTime);
            }
        }

        // 選んだ項目の先も少し見せて、続きがあることが分かるようにする。
        private void ScrollTo(RectTransform item)
        {
            Canvas.ForceUpdateCanvases();
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport, item);
            float margin = bounds.extents.y;
            float above = bounds.max.y + margin - scroll.viewport.rect.yMax;
            float below = scroll.viewport.rect.yMin - (bounds.min.y - margin);
            if (above > 0f)
            {
                Scroll(above);
            }
            else if (below > 0f)
            {
                Scroll(-below);
            }
        }

        private void Scroll(float upward)
        {
            float hidden = scroll.content.rect.height - scroll.viewport.rect.height;
            if (hidden > 0f && !Mathf.Approximately(upward, 0f))
            {
                scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + upward / hidden);
            }
        }
    }
}
