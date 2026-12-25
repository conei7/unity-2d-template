using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// ボタンと行の反応。選ぶと少し大きくなって色が変わり、押すと縮む。
    /// マウスを動かすとその下の項目が選ばれるので、光る項目はいつも1つになる。
    /// UiMenu の外に置くと、マウスと指で押すだけのボタンになる。遊んでいる間に出すボタンに使う。
    /// そのときは、マウスを乗せている間だけ選んだ色になる。
    /// ポーズ中も動く。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiSelectableFeel : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler,
        IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, ISubmitHandler
    {
        [SerializeField, Tooltip("選ばれる部品。空なら同じ場所の部品を使う")] private Selectable selectable;
        [SerializeField, Tooltip("大きさを変える見た目。空なら変えない")] private RectTransform visual;
        [SerializeField, Tooltip("押せないときに薄くする。空でもよい")] private CanvasGroup visualGroup;
        [SerializeField, Range(1f, 1.2f)] private float selectedScale = 1.03f;
        [SerializeField, Range(0.8f, 1f)] private float pressedScale = 0.96f;
        [SerializeField, Min(0.01f)] private float changeSeconds = 0.08f;
        [SerializeField, Range(0f, 1f), Tooltip("押せないときの濃さ。1 なら薄くしない")] private float disabledAlpha = 0.4f;
        [SerializeField, Tooltip("指で遊んでいる間は、触るまで選んだ色を出さない。クイズの答えのように、塗ってあると選んだように見えるボタンで使う")]
        private bool hidesSelectionOnTouch;
        [SerializeField, Tooltip("選んだときに画面の下へ出す1行")] private string helpText;

        private ThemedColor[] colors;
        private UiMenu menu;
        private bool wasSelected;
        private bool wasPressable;
        private bool held;
        private bool hovered;
        private float pressedUntil;
        private float selectedAmount;
        private float scale = 1f;

        /// <summary>選んだときに画面の下へ出す1行。データから並べた札には、並べるときに入れる。</summary>
        public string HelpText
        {
            get => helpText;
            set => helpText = value;
        }

        /// <summary>
        /// 押せないボタンと同じ見た目にする。選ぶことと、On Click が呼ばれることは変わらない。
        /// お金が足りない品物のように、押せなくても説明を読ませたいボタンで使い、押されたらコードで断る。
        /// </summary>
        public bool LooksLocked { get; set; }

        private bool IsSelected =>
            EventSystem.current != null
            && selectable != null
            && EventSystem.current.currentSelectedGameObject == selectable.gameObject;

        // 並びに入れず、押すだけに使うボタンか。
        private bool IsPointerOnly => selectable != null && selectable.navigation.mode == Navigation.Mode.None;

        // 押せるように見せるか。見せないときは薄くして、押しても縮まず、決定の音も鳴らさない。
        private bool LooksPressable => !LooksLocked && (selectable == null || selectable.IsInteractable());

        /// <summary>指で遊んでいて、まだ触っていないので、選んだ印を隠しているか。</summary>
        internal bool HidesSelection => hidesSelectionOnTouch && UiInput.Device == UiInputDevice.Touch && !held;

        // 押すだけのボタンは、マウスを乗せている間も光らせる。
        private bool LooksSelected =>
            !HidesSelection && (IsSelected || (hovered && IsPointerOnly && LooksPressable));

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
            wasPressable = LooksPressable;
            held = false;
            hovered = false;
            pressedUntil = 0f;
            selectedAmount = LooksSelected ? 1f : 0f;
            scale = LooksSelected ? selectedScale : 1f;
            Show();
        }

        private void Update()
        {
            // 押すだけのボタンは、光っても音は鳴らさない。遊んでいる間にマウスが通るたびに鳴ると邪魔になる。
            if (IsSelected != wasSelected)
            {
                wasSelected = !wasSelected;
                if (wasSelected && UiMenu.AutoSelectedFrame != Time.frameCount)
                {
                    PlaySelectSound();
                }
            }

            wasPressable = LooksPressable;
            bool selected = LooksSelected;
            // 薄く見せた物は、押さえても縮まない。押さえている間、説明は出す。
            bool pressed = (held && LooksPressable) || Time.unscaledTime < pressedUntil;
            float goal = pressed ? pressedScale : selected ? selectedScale : 1f;
            float step = Time.unscaledDeltaTime / changeSeconds;
            scale = Mathf.MoveTowards(scale, goal, step * (selectedScale - pressedScale));
            selectedAmount = Mathf.MoveTowards(selectedAmount, selected ? 1f : 0f, step);
            Show();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
        }

        // Enter ではなく Move を使う。止まっているマウスの下に画面が開いても、キーボードの選択を奪わない。
        // 名前などを打っている途中でマウスが少し動いても、入力欄から外れないようにする。
        public void OnPointerMove(PointerEventData eventData)
        {
            if (eventData.pointerPress != null || eventData.dragging || IsSelected || IsPointerOnly
                || selectable == null || !selectable.IsInteractable()
                || EventSystem.current == null || UiInput.IsTyping)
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
            if (wasPressable)
            {
                pressedUntil = Time.unscaledTime + changeSeconds;
            }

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
                visualGroup.alpha = LooksPressable ? 1f : disabledAlpha;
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

        // 「買う」「1手戻す」のように、押した処理の中で押せなくするボタンでも鳴るように、押す前の状態で決める。
        private void PlaySubmitSound()
        {
            if (UiThemeSettings.Instance != null && selectable != null && wasPressable)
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
