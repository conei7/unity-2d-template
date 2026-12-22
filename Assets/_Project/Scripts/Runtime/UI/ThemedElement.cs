using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 見た目の設定を受け取る部品の土台。
    /// 編集中も動くので、設定を変えるとシーンにすぐ出る。
    /// </summary>
    [ExecuteAlways]
    public abstract class ThemedElement : MonoBehaviour
    {
        protected virtual void OnEnable()
        {
            UiThemeSettings.Changed += Refresh;
            Refresh();
        }

        protected virtual void OnDisable()
        {
            UiThemeSettings.Changed -= Refresh;
        }

        /// <summary>今の設定で塗り直す。</summary>
        public void Refresh()
        {
            UiTheme theme = UiThemeSettings.Current;
            if (theme != null)
            {
                Apply(theme);
            }
        }

        protected abstract void Apply(UiTheme theme);

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            UiThemeSettings.NotifyChangedInEditor();
        }
#endif
    }
}
