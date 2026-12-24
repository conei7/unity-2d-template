using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// カメラの背景の色を、見た目の設定の「背景」にそろえる。
    /// 作品だけの色にするときは、これを外してカメラの Background を変える。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class ThemedCameraColor : ThemedElement
    {
        private Camera target;

        protected override void Apply(UiTheme theme)
        {
            if (target == null)
            {
                target = GetComponent<Camera>();
            }

            target.backgroundColor = theme.GetColor(UiColorRole.Background);
        }
    }
}
