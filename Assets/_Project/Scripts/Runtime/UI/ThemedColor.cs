using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Unity2DTemplate
{
    /// <summary>
    /// 画面の絵と文字、ゲームの中のスプライト・タイルマップ・粒（Particle System）の色を、見た目の設定から塗る。
    /// ボタンと行の中では、選んだときの色へも変わる。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ThemedColor : ThemedElement
    {
        [SerializeField, Tooltip("ふだんの色")] private UiColorRole role = UiColorRole.Text;
        [SerializeField, Tooltip("選んだときに色を変える")] private bool changesWhenSelected;
        [SerializeField, Tooltip("選んだときの色")] private UiColorRole selectedRole = UiColorRole.Accent;
        [SerializeField, Range(0f, 1f), Tooltip("濃さ。1 で透けない")] private float opacity = 1f;

        private Graphic graphic;
        private SpriteRenderer sprite;
        private Tilemap tilemap;
        private float selectedAmount;

        /// <summary>ふだんの色。まだ遊べない札のように、状態で色を替えるときにコードから入れる。</summary>
        public UiColorRole Role
        {
            get => role;
            set
            {
                if (role != value)
                {
                    role = value;
                    Refresh();
                }
            }
        }

        /// <summary>0 でふだんの色、1 で選んだときの色。チェックを外してあれば、自分で決めた色のままにする。</summary>
        public void SetSelectedAmount(float amount)
        {
            if (!enabled || !changesWhenSelected || Mathf.Approximately(selectedAmount, amount))
            {
                return;
            }

            selectedAmount = amount;
            Refresh();
        }

        protected override void Apply(UiTheme theme)
        {
            Color normal = theme.GetColor(role);
            if (!changesWhenSelected)
            {
                Paint(normal);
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

            Paint(Color.Lerp(normal, selected, selectedAmount));
        }

        private void Paint(Color color)
        {
            color.a *= opacity;
            if (graphic != null || TryGetComponent(out graphic))
            {
                graphic.color = color;
            }
            else if (sprite != null || TryGetComponent(out sprite))
            {
                sprite.color = color;
            }
            else if (tilemap != null || TryGetComponent(out tilemap))
            {
                tilemap.color = color;
            }
            else if (TryGetComponent(out ParticleSystem particles))
            {
                ParticleSystem.MainModule main = particles.main;
                main.startColor = color;
            }
            else if (Application.isPlaying)
            {
                Debug.LogWarning("ThemedColor で塗れる物が付いていない。ThemedCameraColor.cs を手本に、その物を塗るコードを書く。", this);
            }
        }
    }
}
