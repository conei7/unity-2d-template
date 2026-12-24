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
        [SerializeField, Tooltip("説明を出す並び。空ならキーの案内だけを出す")] private UiMenu menu;
        [SerializeField] private TMP_Text helpLabel;
        [SerializeField, Tooltip("キーの案内。文字にはキーボード用を書いておく")] private TMP_Text keyHintLabel;
        [SerializeField, Tooltip("ゲームパッドを使っているときの案内")] private string gamepadHint;

        private string keyboardHint;
        private GameObject current;
        private UiSelectableFeel item;

        private void Awake()
        {
            keyboardHint = keyHintLabel.text;
        }

        private void OnEnable()
        {
            current = null;
            item = null;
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
            GameObject selected = menu != null && menu.gameObject.activeInHierarchy ? menu.Current : null;
            if (selected != current)
            {
                current = selected;
                item = selected != null ? selected.GetComponentInParent<UiSelectableFeel>() : null;
            }

            SetText(helpLabel, item != null ? item.HelpText : string.Empty);
        }

        private void ShowKeyHint()
        {
            SetText(keyHintLabel, UiInput.Device == UiInputDevice.Keyboard ? keyboardHint
                : UiInput.Device == UiInputDevice.Gamepad ? gamepadHint
                : string.Empty);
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
