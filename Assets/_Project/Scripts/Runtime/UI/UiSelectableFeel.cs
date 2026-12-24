using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// ボタンと行の反応。選ぶと少し大きくなって色が変わり、押すと縮む。
    /// マウスを動かすとその下の項目が選ばれるので、光る項目はいつも1つになる。
    /// UiMenu の外に置くと、マウスと指で押すだけのボタンになる。遊んでいる間に出すボタンに使う。
    /// ポーズ中も動く。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiSelectableFeel : MonoBehaviour,
        IPointerMoveHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, ISubmitHandler
    {
        [SerializeField, Tooltip("選ばれる部品。空なら同じ場所の部品を使う")] private Selectable selectable;
        [SerializeField, Tooltip("大きさを変える見た目。空なら変えない")] private RectTransform visual;
        [SerializeField, Tooltip("押せないときに薄くする。空でもよい")] private CanvasGroup visualGroup;
        [SerializeField, Range(1f, 1.2f)] private float selectedScale = 1.03f;
        [SerializeField, Range(0.8f, 1f)] private float pressedScale = 0.96f;
        [SerializeField, Min(0.01f)] private float changeSeconds = 0.08f;
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.4f;
        [SerializeField, Tooltip("選んだときに画面の下へ出す1行")] private string helpText;

        private ThemedColor[] colors;
        private UiMenu menu;
        private bool wasSelected;
        private bool held;
        private float pressedUntil;
        private float selectedAmount;
        private float scale = 1f;

        public string HelpText => helpText;

        private bool IsSelected =>
            EventSystem.current != null
            && selectable != null
            && EventSystem.current.currentSelectedGameObject == selectable.gameObject;

        private void Awake()
        {
            if (selectable == null)
            {
                selectable = GetComponent<Selectable>();
            }

            colors = GetComponentsInChildren<ThemedColor>(true);
        }

        // 作ったあとで親を決めることもあるので、Awake では調べない。
        private void Start()
        {
            menu = GetComponentInParent<UiMenu>(true);
            if (menu == null && selectable != null)
            {
                // 押したあと選ばれたままになると、次のジャンプのキーでもう一度押してしまう。
                selectable.navigation = new Navigation { mode = Navigation.Mode.None };
            }
        }

        private void OnEnable()
        {
            wasSelected = IsSelected;
            held = false;
            pressedUntil = 0f;
            selectedAmount = wasSelected ? 1f : 0f;
            scale = wasSelected ? selectedScale : 1f;
            Show();
        }

        private void Update()
        {
            bool selected = IsSelected;
            if (selected != wasSelected)
            {
                wasSelected = selected;
                if (selected && UiMenu.AutoSelectedFrame != Time.frameCount)
                {
                    PlaySelectSound();
                }
            }

            bool pressed = held || Time.unscaledTime < pressedUntil;
            float goal = pressed ? pressedScale : selected ? selectedScale : 1f;
            float step = Time.unscaledDeltaTime / changeSeconds;
            scale = Mathf.MoveTowards(scale, goal, step * (selectedScale - pressedScale));
            selectedAmount = Mathf.MoveTowards(selectedAmount, selected ? 1f : 0f, step);
            Show();
        }

        // Enter ではなく Move を使う。止まっているマウスの下に画面が開いても、キーボードの選択を奪わない。
        public void OnPointerMove(PointerEventData eventData)
        {
            if (eventData.pointerPress != null || eventData.dragging || IsSelected
                || selectable == null || !selectable.IsInteractable() || EventSystem.current == null)
            {
                return;
            }

            // 並びに入れず、押すだけに使うボタン。
            if (selectable.navigation.mode == Navigation.Mode.None)
            {
                return;
            }

            if (menu != null && !menu.HasPointerMoved(eventData.position))
            {
                return;
            }

            EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            held = IsLeftButton(eventData) && selectable != null && selectable.IsInteractable();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            held = false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsLeftButton(eventData) && selectable != null && selectable.gameObject == gameObject)
            {
                PlaySubmitSound();
            }
        }

        public void OnSubmit(BaseEventData eventData)
        {
            pressedUntil = Time.unscaledTime + changeSeconds;
            PlaySubmitSound();
        }

        private void Show()
        {
            if (visual != null)
            {
                visual.localScale = new Vector3(scale, scale, 1f);
            }

            if (visualGroup != null)
            {
                visualGroup.alpha = selectable == null || selectable.IsInteractable() ? 1f : disabledAlpha;
            }

            foreach (ThemedColor color in colors)
            {
                if (color != null)
                {
                    color.SetSelectedAmount(selectedAmount);
                }
            }
        }

        // 右や真ん中のボタンでは何も起きないので、反応もしない。指で押したときは左と同じになる。
        private static bool IsLeftButton(PointerEventData eventData)
        {
            return eventData.button == PointerEventData.InputButton.Left;
        }

        private static void PlaySelectSound()
        {
            if (UiThemeSettings.Instance != null)
            {
                Play(UiThemeSettings.Instance.SelectSound);
            }
        }

        private void PlaySubmitSound()
        {
            if (UiThemeSettings.Instance != null && selectable != null && selectable.IsInteractable())
            {
                Play(UiThemeSettings.Instance.SubmitSound);
            }
        }

        private static void Play(AudioClip clip)
        {
            if (clip != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySe(clip);
            }
        }
    }
}
