using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>文字の大きさを見た目の設定から決める。</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class ThemedTextSize : ThemedElement
    {
        [SerializeField] private UiTextSize size = UiTextSize.Body;

        private TMP_Text label;

        protected override void Apply(UiTheme theme)
        {
            if (label == null)
            {
                label = GetComponent<TMP_Text>();
            }

            label.fontSize = theme.GetSize(size);
        }
    }
}
