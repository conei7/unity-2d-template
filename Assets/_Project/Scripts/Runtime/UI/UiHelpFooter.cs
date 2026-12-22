using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>選んでいる項目の説明を画面の下に1行で出す。</summary>
    public sealed class UiHelpFooter : MonoBehaviour
    {
        [SerializeField, Tooltip("説明を出す並び")] private UiMenu menu;
        [SerializeField] private TMP_Text helpLabel;

        private GameObject shown;

        private void OnEnable()
        {
            shown = null;
            helpLabel.text = string.Empty;
        }

        private void Update()
        {
            GameObject current = menu != null ? menu.Current : null;
            if (current == shown)
            {
                return;
            }

            shown = current;
            UiSelectableFeel item = current != null ? current.GetComponentInParent<UiSelectableFeel>() : null;
            helpLabel.text = item != null ? item.HelpText : string.Empty;
        }
    }
}
