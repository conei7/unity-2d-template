using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Unity2DTemplate
{
    /// <summary>
    /// 設定とポーズの画面。開いている間はゲームを止める。タイトル以外では曲も小さくする。
    /// 閉じたあとは、隠れていたゲームの画面が見えてから動き出す。
    /// </summary>
    public sealed class SettingsMenuController : MonoBehaviour
    {
        // つまみを動かしている間、音量の見本を鳴らす間隔。
        private const float SampleSoundInterval = 0.1f;

        [SerializeField] private UiPanelFade settingsPanel;
        [SerializeField, Tooltip("使わない行は消して、空にしてよい")] private UiSliderRow bgmRow;
        [SerializeField, Tooltip("使わない行は消して、空にしてよい")] private UiSliderRow seRow;
        [SerializeField, Tooltip("使わない行は消して、空にしてよい")] private UiSliderRow shakeRow;
        [SerializeField, Tooltip("使わない行は消して、空にしてよい")] private UiToggleRow reduceFlashRow;
        [SerializeField, Tooltip("全画面を切り替えられない所では隠す。使わなければ空にしてよい")] private UiToggleRow fullScreenRow;
        [SerializeField, Tooltip("ゆれの強さを変えたとき、見本としてゆらす物。空でもよい")] private ScreenShake shakeSample;
        [SerializeField, Tooltip("光の強さを変えたとき、見本として光らせる物。空でもよい")] private ScreenFlash flash;
        [SerializeField, Tooltip("画面の右上に置く、設定を開くボタン。タイトル画面では隠す")] private GameObject openButton;
        [SerializeField, Tooltip("「Esc / P ポーズ」のような案内。開けない間は隠す。空でもよい")] private GameObject openGuide;
        [SerializeField] private ConfirmationDialog confirmationDialog;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private string titleSceneName = "Title";
        [SerializeField, TextArea, Tooltip("「タイトルへ戻る」を押したときに出す注意")]
        private string returnToTitleWarning = "途中のゲームは続きから遊べません。";
        [SerializeField, Tooltip("ほかの窓へ移ったときにも開いて止める。ゲームのシーンでだけオンにする")]
        private bool pauseWhenUnfocused;
        [SerializeField, Min(0f), Tooltip("閉じて画面が見えてから、ゲームが動き出すまでの秒数。急がないゲームなら 0 でよい")]
        private float resumeDelay;
        [SerializeField, Tooltip("ポーズと設定を開け閉めするキーとボタン")] private InputAction pauseAction;

        private static readonly Color FlashSample = new Color(1f, 1f, 1f, 0.6f);

        private bool canOpen = true;
        private bool isOpen;
        private bool holdsGame;
        private float resumeWait;
        private bool wasFullScreen;
        private float nextSampleSoundTime;

        internal InputAction PauseAction => pauseAction;

        private bool IsTitle => gameObject.scene.name == titleSceneName;

        /// <summary>
        /// 開けるか。ゲームのシーンの中で結果やカウントダウンを出す間だけ false にする。
        /// 右上のボタンとキーの案内も隠れる。
        /// </summary>
        public bool CanOpen
        {
            get => canOpen;
            set
            {
                canOpen = value;
                ShowOpenButton();

                // 開けない間にほかの窓へ移っていたら、ここで止める。
                if (canOpen && didStart && isActiveAndEnabled)
                {
                    OnApplicationFocus(Application.isFocused);
                }
            }
        }

        private void Awake()
        {
            ShowOpenButton();
            if (fullScreenRow != null)
            {
                fullScreenRow.gameObject.SetActive(GameSettings.CanChangeFullScreen);
            }
        }

        private void OnEnable()
        {
            settingsPanel.HideNow();
            UiInput.StartPause(pauseAction);
        }

        // 画面が替わる間にほかの窓へ移っていたら、OnApplicationFocus は届かないのでここで確かめる。
        private void Start()
        {
            OnApplicationFocus(Application.isFocused);
        }

        private void OnDisable()
        {
            UiInput.StopPause(pauseAction);
            HoldGame(false);
            if (isOpen)
            {
                isOpen = false;
                AudioManager.Instance?.SetBgmQuiet(false);
            }
        }

        private void Update()
        {
            // 画面の下の案内が無いシーンでも、最後に使った道具が分かるようにする。
            UiInput.Refresh();
            if (ScreenFader.IsLeaving)
            {
                return;
            }

            if (UiInput.PausePressed)
            {
                if (confirmationDialog.IsOpen)
                {
                    PlaySubmitSound();
                    confirmationDialog.Cancel();
                    return;
                }

                bool wasOpen = isOpen;
                Toggle();
                if (isOpen != wasOpen)
                {
                    PlaySubmitSound();
                }
            }

            if (!isOpen)
            {
                WaitToResume();
                return;
            }

            // 曲を小さくするのはポーズのときだけ。音量を変えている間は、本当の大きさで聞かせる。
            AudioManager.Instance?.SetBgmQuiet(!IsTitle && !IsSelected(bgmRow));

            // Alt+Enter で替わったときも、開いている画面の表示を合わせる。
            if (wasFullScreen != GameSettings.FullScreen)
            {
                RefreshFullScreen();
            }
        }

        // Editor では Console などを触るたびに止まって困るので、書き出したゲームでだけ働く。
        // 確認の画面が出ている間は、もう止まっている。
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && pauseWhenUnfocused && !Application.isEditor
                && !ScreenFader.IsLeaving && !confirmationDialog.IsOpen)
            {
                Open();
            }
        }

        public void Toggle()
        {
            if (isOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void Open()
        {
            if (isOpen || !canOpen)
            {
                return;
            }

            isOpen = true;
            HoldGame(true);
            RefreshRows();
            settingsPanel.Open();
        }

        public void Close()
        {
            if (!isOpen)
            {
                return;
            }

            isOpen = false;
            resumeWait = resumeDelay;
            settingsPanel.Close();
            AudioManager.Instance?.SetBgmQuiet(false);
            AudioManager.Instance?.SaveVolumeSettings();
        }

        public void SetBgmVolume(float volume)
        {
            AudioManager.Instance?.SetBgmVolume(volume);
        }

        public void SetSeVolume(float volume)
        {
            AudioManager.Instance?.SetSeVolume(volume);
            if (Time.unscaledTime >= nextSampleSoundTime)
            {
                nextSampleSoundTime = Time.unscaledTime + SampleSoundInterval;
                AudioManager.Instance?.PlaySe(UiThemeSettings.Instance?.SelectSound);
            }
        }

        public void SetShake(float strength)
        {
            GameSettings.ShakeStrength = strength;
            if (shakeSample != null)
            {
                shakeSample.Shake();
            }
        }

        public void SetReduceFlash(bool reduce)
        {
            GameSettings.ReduceFlash = reduce;
            if (flash != null)
            {
                flash.Flash(FlashSample);
            }
        }

        public void SetFullScreen(bool fullScreen)
        {
            GameSettings.FullScreen = fullScreen;
        }

        /// <summary>今のシーンを最初からやり直す。</summary>
        public void Retry()
        {
            LeaveTo(gameObject.scene.name);
        }

        public void RequestReturnToTitle()
        {
            confirmationDialog.Show(
                "タイトルへ戻りますか？",
                returnToTitleWarning,
                () => LeaveTo(titleSceneName));
        }

        /// <summary>
        /// ポーズから別のシーンへ移る。「ステージ選択へ」などのボタンを足すときは、On Click からこれを呼ぶ。
        /// </summary>
        public void LeaveTo(string sceneName)
        {
            // 画面が替わるまで開いたままにして、止めたゲームが動いて見えるのを防ぐ。次のシーンが開くと時間は動き出す。
            AudioManager.Instance?.SaveVolumeSettings();
            sceneLoader.LoadScene(sceneName);
        }

        private void WaitToResume()
        {
            if (!holdsGame || settingsPanel.gameObject.activeSelf)
            {
                return;
            }

            resumeWait -= GameTime.RealDeltaTime;
            if (resumeWait <= 0f)
            {
                HoldGame(false);
            }
        }

        private void HoldGame(bool value)
        {
            if (holdsGame != value)
            {
                holdsGame = value;
                GameTime.SetPausedByMenu(value);
            }
        }

        // ボタンは押すと自分で鳴らす。キーで開け閉めしたときも同じ音にする。
        private static void PlaySubmitSound()
        {
            AudioManager.Instance?.PlaySe(UiThemeSettings.Instance?.SubmitSound);
        }

        private void ShowOpenButton()
        {
            if (openButton != null)
            {
                openButton.SetActive(canOpen && !IsTitle);
            }

            if (openGuide != null)
            {
                openGuide.SetActive(canOpen);
            }
        }

        private static bool IsSelected(Component row)
        {
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            return row != null && selected != null && selected.transform.IsChildOf(row.transform);
        }

        private void RefreshRows()
        {
            if (shakeRow != null)
            {
                shakeRow.SetValueWithoutNotify(GameSettings.ShakeStrength);
            }

            if (reduceFlashRow != null)
            {
                reduceFlashRow.SetIsOnWithoutNotify(GameSettings.ReduceFlash);
            }

            if (bgmRow != null && AudioManager.Instance != null)
            {
                bgmRow.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);
            }

            if (seRow != null && AudioManager.Instance != null)
            {
                seRow.SetValueWithoutNotify(AudioManager.Instance.SeVolume);
            }

            RefreshFullScreen();
        }

        private void RefreshFullScreen()
        {
            wasFullScreen = GameSettings.FullScreen;
            if (fullScreenRow != null)
            {
                fullScreenRow.SetIsOnWithoutNotify(wasFullScreen);
            }
        }
    }
}
