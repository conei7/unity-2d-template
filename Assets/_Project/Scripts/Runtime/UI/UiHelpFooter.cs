using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 選んでいる項目の説明を画面の下に1行で出す。
    /// 右端のキーの案内は、最後に使った道具に合わせて替える。タッチのときは出さない。
    /// </summary>
    public sealed class UiHelpFooter : MonoBehaviour
    {
        [SerializeField, Tooltip("説明を出す並び。空なら、同じ Canvas の中で一番手前に開いている並び")] private UiMenu menu;
        [SerializeField] private TMP_Text helpLabel;
        [SerializeField, Tooltip("キーの案内。文字にはキーボード用を書いておく")] private TMP_Text keyHintLabel;
        [SerializeField, Tooltip("ゲームパッドを使っているときの案内")] private string gamepadHint;
        [SerializeField, Tooltip("スライダーかスイッチを選んでいる間だけ、案内の前に足す文。空でもよい")] private string valueHint;

        private string keyboardHint;
        private Canvas canvas;
        private GameObject current;
        private UiSelectableFeel item;
        private bool changesValue;

        // 遊んでいる途中で窓を開くと、その並びの説明に替わる。ポーズは別の Canvas なので、後ろの画面には出さない。
        private UiMenu Menu => menu != null ? menu
            : UiMenu.Front != null && RootCanvasOf(UiMenu.Front) == canvas ? UiMenu.Front
            : null;

        private void Awake()
        {
            keyboardHint = keyHintLabel.text;
            canvas = RootCanvasOf(this);
        }

        private void OnEnable()
        {
            current = null;
            item = null;
            changesValue = false;
            helpLabel.text = string.Empty;
            ShowKeyHint();
        }

        private void Update()
        {
            UiInput.Refresh();
            ShowHelp();
            ShowKeyHint();
        }

        // 並びごと隠れたら、説明も消す。
        private void ShowHelp()
        {
            UiMenu shown = Menu;
            GameObject selected = shown != null && shown.gameObject.activeInHierarchy ? shown.Current : null;
            if (selected != current)
            {
                current = selected;
                item = selected != null ? selected.GetComponentInParent<UiSelectableFeel>() : null;
                changesValue = selected != null
                    && (selected.GetComponentInParent<UiSliderRow>() != null || selected.GetComponentInParent<UiToggleRow>() != null);
            }

            SetText(helpLabel, item != null && !item.HidesSelection ? item.HelpText : string.Empty);
        }

        private void ShowKeyHint()
        {
            string added = changesValue ? valueHint : string.Empty;
            SetText(keyHintLabel, UiInput.Device == UiInputDevice.Keyboard ? added + keyboardHint
                : UiInput.Device == UiInputDevice.Gamepad ? added + gamepadHint
                : string.Empty);
        }

        private static Canvas RootCanvasOf(Component target)
        {
            var canvas = target.GetComponentInParent<Canvas>(true);
            return canvas != null ? canvas.rootCanvas : null;
        }

        private static void SetText(TMP_Text label, string text)
        {
            if (label.text != text)
            {
                label.text = text;
            }
        }
    }
}
