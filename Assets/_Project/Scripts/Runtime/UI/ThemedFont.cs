using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 文字の書体を見た目の設定から決める。題・見出し・ボタン・点数のような、太い文字に付ける。
    /// 説明や補足の文字には付けない。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class ThemedFont : ThemedElement
    {
        private TMP_Text label;

        protected override void Apply(UiTheme theme)
        {
            if (label == null)
            {
                label = GetComponent<TMP_Text>();
            }

            if (theme.HeadingFont == null || (label.font == theme.HeadingFont && label.fontSharedMaterial == theme.HeadingMaterial))
            {
                return;
            }

            label.font = theme.HeadingFont;
            label.fontSharedMaterial = theme.HeadingMaterial;
        }
    }
}
