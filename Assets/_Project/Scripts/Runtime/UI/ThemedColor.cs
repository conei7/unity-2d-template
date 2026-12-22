using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// 絵や文字の色を見た目の設定から塗る。
    /// ボタンと行の中では、選んだときの色へも変わる。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Graphic))]
    public sealed class ThemedColor : ThemedElement
    {
        [SerializeField, Tooltip("ふだんの色")] private UiColorRole role = UiColorRole.Text;
        [SerializeField, Tooltip("選んだときに色を変える")] private bool changesWhenSelected;
        [SerializeField, Tooltip("選んだときの色")] private UiColorRole selectedRole = UiColorRole.Accent;

        private Graphic graphic;
        private float selectedAmount;

        /// <summary>0 でふだんの色、1 で選んだときの色。</summary>
        public void SetSelectedAmount(float amount)
        {
            if (!changesWhenSelected || Mathf.Approximately(selectedAmount, amount))
            {
                return;
            }

            selectedAmount = amount;
            Refresh();
        }

        protected override void Apply(UiTheme theme)
        {
            if (graphic == null)
            {
                graphic = GetComponent<Graphic>();
            }

            Color normal = theme.GetColor(role);
            if (!changesWhenSelected)
            {
                graphic.color = normal;
                return;
            }

            Color selected = theme.GetColor(selectedRole);
            // 透明との間は、色味を保って濃さだけを変える。
            if (role == UiColorRole.None)
            {
                normal = new Color(selected.r, selected.g, selected.b, 0f);
            }
            else if (selectedRole == UiColorRole.None)
            {
                selected = new Color(normal.r, normal.g, normal.b, 0f);
            }

            graphic.color = Color.Lerp(normal, selected, selectedAmount);
        }
    }
}
