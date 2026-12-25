using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// 角の丸みを見た目の設定から決める。
    /// 低い部品では、高さの半分までに抑える。超えると端が楕円につぶれる。
    /// 角丸の画像（UiRoundedRect）を Sliced で貼った Image に付ける。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    public sealed class ThemedCorner : ThemedElement
    {
        private const float SmallestRadius = 0.5f;

        [SerializeField, Tooltip("設定の丸みに足す値。枠の内側の面は枠の太さだけ引く")] private float radiusOffset;
        [SerializeField, Tooltip("丸みの上限。0 なら制限しない"), Min(0f)] private float maxRadius;

        private Image image;

        // 文字の長さで幅が決まる部品もあるので、大きさが変わるたびに決め直す。
        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled)
            {
                Refresh();
            }
        }

        protected override void Apply(UiTheme theme)
        {
            if (image == null)
            {
                image = GetComponent<Image>();
            }

            if (image.sprite == null || image.sprite.border.x <= 0f)
            {
                return;
            }

            float radius = Mathf.Max(theme.CornerRadius + radiusOffset, SmallestRadius);
            if (maxRadius > 0f)
            {
                radius = Mathf.Min(radius, maxRadius);
            }

            Rect rect = image.rectTransform.rect;
            float half = Mathf.Min(rect.width, rect.height) / 2f;
            if (half > SmallestRadius)
            {
                radius = Mathf.Min(radius, half);
            }

            image.pixelsPerUnitMultiplier = image.sprite.border.x / radius;
        }
    }
}
