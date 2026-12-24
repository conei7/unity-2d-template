using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>
    /// 画面の見え方の設定。変えるとすぐ効き、PlayerPrefs に残る。
    /// 音量は <see cref="AudioManager"/> が持つ。
    /// </summary>
    public static class GameSettings
    {
        // 保存に使う名前。変えると、前に保存した設定は読まれなくなる。
        public const string ShakeKey = "Settings.ScreenShake";
        public const string ReduceFlashKey = "Settings.ReduceFlash";

        private const float ReducedFlashScale = 0.4f;

        private static bool fullScreenInEditor;

        /// <summary>画面のゆれの強さ。0 でゆれず、1 で作ったとおりにゆれる。</summary>
        public static float ShakeStrength
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(ShakeKey, 1f));
            set => PlayerPrefs.SetFloat(ShakeKey, Mathf.Clamp01(value));
        }

        /// <summary>画面が光る演出を弱めるか。</summary>
        public static bool ReduceFlash
        {
            get => PlayerPrefs.GetInt(ReduceFlashKey, 0) != 0;
            set => PlayerPrefs.SetInt(ReduceFlashKey, value ? 1 : 0);
        }

        /// <summary>光の濃さに掛ける値。</summary>
        public static float FlashScale => ReduceFlash ? ReducedFlashScale : 1f;

        /// <summary>
        /// 全画面を切り替えられるか。
        /// ブラウザは開き直すと必ず元の大きさに戻り、iPhone では全画面にできないので使わない。
        /// </summary>
        public static bool CanChangeFullScreen =>
            Application.platform != RuntimePlatform.WebGLPlayer && !Application.isMobilePlatform;

        /// <summary>全画面か。次に開いたときの大きさは Unity が覚えている。Editor では値だけが変わる。</summary>
        public static bool FullScreen
        {
            get => Application.isEditor ? fullScreenInEditor : Screen.fullScreen;
            set
            {
                if (Application.isEditor)
                {
                    fullScreenInEditor = value;
                    return;
                }

                DisplayInfo display = Screen.mainWindowDisplayInfo;
                if (value)
                {
                    Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
                    return;
                }

                // 画面と同じ大きさの窓だと端がはみ出すので、小さくする。
                int width = display.width * 2 / 3;
                Screen.SetResolution(width, width * 9 / 16, FullScreenMode.Windowed);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            fullScreenInEditor = false;
        }
    }
}
