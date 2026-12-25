using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 文字の大きさを見た目の設定から決める。ゲームの名前と見出しは字間も決める。
    /// 文字の Auto Size をオンにすると、入りきらないときだけ小さくなる。
    /// </summary>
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
            label.fontSizeMax = theme.GetSize(size);
            if (size == UiTextSize.Title || size == UiTextSize.Heading)
            {
                label.characterSpacing = theme.HeadingSpacing;
            }
        }
    }
}
