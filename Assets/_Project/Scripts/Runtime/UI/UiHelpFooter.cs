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
        private GameObject shown;

        private void Awake()
        {
            keyboardHint = keyHintLabel.text;
        }

        private void OnEnable()
        {
            shown = null;
            helpLabel.text = string.Empty;
            ShowKeyHint();
        }

        private void Update()
        {
            UiInput.Refresh();
            ShowKeyHint();

            GameObject current = menu != null ? menu.Current : null;
            if (current == shown)
            {
                return;
            }

            shown = current;
            UiSelectableFeel item = current != null ? current.GetComponentInParent<UiSelectableFeel>() : null;
            helpLabel.text = item != null ? item.HelpText : string.Empty;
        }

        private void ShowKeyHint()
        {
            string hint = UiInput.Device == UiInputDevice.Keyboard ? keyboardHint
                : UiInput.Device == UiInputDevice.Gamepad ? gamepadHint
                : string.Empty;
            if (keyHintLabel.text != hint)
            {
                keyHintLabel.text = hint;
            }
        }
    }
}
