using System;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 全画面が使う見た目を1か所で選ぶ設定。
    /// Resources/UiThemeSettings.asset に1つだけ置く。
    /// </summary>
    public sealed class UiThemeSettings : ScriptableObject
    {
        public const string ResourceName = "UiThemeSettings";

        [SerializeField, Tooltip("全画面で使う配色と文字の大きさ")] private UiTheme theme;

        [Header("ボタンの音")]
        [SerializeField, Tooltip("選んだとき。空なら鳴らさない")] private AudioClip selectSound;
        [SerializeField, Tooltip("決めたとき。空なら鳴らさない")] private AudioClip submitSound;

        private static UiThemeSettings instance;

        /// <summary>見た目が変わったときに呼ぶ。画面の部品が受け取って塗り直す。</summary>
        public static event Action Changed;

        public static UiThemeSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<UiThemeSettings>(ResourceName);
                }

                return instance;
            }
        }

        /// <summary>今の見た目。設定が無ければ null。</summary>
        public static UiTheme Current => Instance != null ? Instance.theme : null;

        public AudioClip SelectSound => selectSound;
        public AudioClip SubmitSound => submitSound;

        /// <summary>見た目を切り替えて全画面を塗り直す。</summary>
        public void Use(UiTheme newTheme)
        {
            if (newTheme == null || newTheme == theme)
            {
                return;
            }

            theme = newTheme;
            Changed?.Invoke();
        }

#if UNITY_EDITOR
        private static bool notifyQueued;

        // OnValidate の中では画面の部品を触れないので、直後に呼ぶ。
        internal static void NotifyChangedInEditor()
        {
            if (notifyQueued)
            {
                return;
            }

            notifyQueued = true;
            UnityEditor.EditorApplication.delayCall += () =>
            {
                notifyQueued = false;
                Changed?.Invoke();
            };
        }

        private void OnValidate()
        {
            NotifyChangedInEditor();
        }
#endif
    }
}
