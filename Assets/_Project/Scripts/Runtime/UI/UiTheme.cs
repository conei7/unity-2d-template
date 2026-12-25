using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 画面の部品と、ゲームの中の1色の絵が使う色の役割。色そのものは <see cref="UiTheme"/> が持つ。
    /// 足りなければここへ足し、UiTheme にも色の欄を足す。
    /// </summary>
    public enum UiColorRole
    {
        [InspectorName("なし（透明）")] None = 0,
        [InspectorName("背景")] Background = 1,
        [InspectorName("面（選んだ行・窓）")] Panel = 2,
        [InspectorName("文字")] Text = 3,
        [InspectorName("補足の文字")] SubText = 4,
        [InspectorName("強調")] Accent = 5,
        [InspectorName("強調の上の文字")] OnAccent = 6,
        [InspectorName("線")] Line = 7,
        [InspectorName("危険（敵・とげ・ミス）")] Danger = 8
    }

    /// <summary>文字の大きさの役割。</summary>
    public enum UiTextSize
    {
        [InspectorName("ゲームの名前")] Title = 0,
        [InspectorName("見出し")] Heading = 1,
        [InspectorName("本文・ボタン")] Body = 2,
        [InspectorName("補足")] Small = 3
    }

    /// <summary>
    /// 画面の見た目の設定。色・文字の大きさ・見出しの書体・角の丸みを持つ。
    /// どの設定を使うかは <see cref="UiThemeSettings"/> で選ぶ。
    /// </summary>
    [CreateAssetMenu(fileName = "UiTheme", menuName = "Unity 2D Template/画面の見た目")]
    public sealed class UiTheme : ScriptableObject
    {
        [Header("色")]
        [SerializeField, Tooltip("画面全体の背景")] private Color background = Color.black;
        [SerializeField, Tooltip("選んだ行や窓の面")] private Color panel = Color.gray;
        [SerializeField, Tooltip("ふつうの文字")] private Color text = Color.white;
        [SerializeField, Tooltip("説明や数字などの補足")] private Color subText = Color.white;
        [SerializeField, Tooltip("選んでいるボタンとスライダー")] private Color accent = Color.yellow;
        [SerializeField, Tooltip("強調の色に重ねる文字")] private Color onAccent = Color.black;
        [SerializeField, Tooltip("区切り線とスライダーの溝")] private Color line = Color.gray;
        [SerializeField, Tooltip("敵・とげ・ミスの知らせ。強調の色と見分けが付く色にする")] private Color danger = Color.red;

        [Header("文字の大きさ（1920×1080 のとき）")]
        [SerializeField, Min(8f)] private float titleSize = 160f;
        [SerializeField, Min(8f)] private float headingSize = 56f;
        [SerializeField, Min(8f)] private float bodySize = 36f;
        [SerializeField, Min(8f)] private float smallSize = 28f;
        [SerializeField, Tooltip("ゲームの名前と見出しの字間。0 でふつう。大きくすると広がる")] private float headingSpacing;

        [Header("書体")]
        [SerializeField, Tooltip("題・見出し・ボタン・点数のフォント。空でもよい。空なら文字に付いているフォントのまま")]
        private TMP_FontAsset headingFont;
        [SerializeField, Tooltip("上のフォントで画面に描くときのマテリアル。空でもよい。空ならフォントに付いているものを使う")]
        private Material headingMaterial;

        [Header("形（1920×1080 のとき）")]
        [SerializeField, Range(0f, 60f), Tooltip("0 で四角。大きくすると丸くなる")] private float cornerRadius = 14f;

        public float CornerRadius => cornerRadius;
        public float HeadingSpacing => headingSpacing;
        public TMP_FontAsset HeadingFont => headingFont;
        public Material HeadingMaterial => headingMaterial != null || headingFont == null ? headingMaterial : headingFont.material;

        public Color GetColor(UiColorRole role)
        {
            switch (role)
            {
                case UiColorRole.Background: return background;
                case UiColorRole.Panel: return panel;
                case UiColorRole.Text: return text;
                case UiColorRole.SubText: return subText;
                case UiColorRole.Accent: return accent;
                case UiColorRole.OnAccent: return onAccent;
                case UiColorRole.Line: return line;
                case UiColorRole.Danger: return danger;
                default: return Color.clear;
            }
        }

        public float GetSize(UiTextSize size)
        {
            switch (size)
            {
                case UiTextSize.Title: return titleSize;
                case UiTextSize.Heading: return headingSize;
                case UiTextSize.Small: return smallSize;
                default: return bodySize;
            }
        }

        /// <summary>2色の明るさの比（WCAG の式）。文字には 4.5 以上がほしい。</summary>
        public static float ContrastRatio(Color a, Color b)
        {
            float la = Luminance(a);
            float lb = Luminance(b);
            return (Mathf.Max(la, lb) + 0.05f) / (Mathf.Min(la, lb) + 0.05f);
        }

        private static float Luminance(Color color)
        {
            return 0.2126f * ToLinear(color.r) + 0.7152f * ToLinear(color.g) + 0.0722f * ToLinear(color.b);
        }

        private static float ToLinear(float value)
        {
            return value <= 0.04045f ? value / 12.92f : Mathf.Pow((value + 0.055f) / 1.055f, 2.4f);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UiThemeSettings.NotifyChangedInEditor();
        }
#endif
    }
}
