using UnityEngine;
using UnityEngine.InputSystem;

namespace Unity2DTemplate
{
    public sealed class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private UiPanelFade settingsPanel;
        [SerializeField] private UiSliderRow bgmRow;
        [SerializeField] private UiSliderRow seRow;
        [SerializeField] private UiSliderRow shakeRow;
        [SerializeField] private UiToggleRow reduceFlashRow;
        [SerializeField, Tooltip("全画面を切り替えられない所では隠す")] private UiToggleRow fullScreenRow;
        [SerializeField, Tooltip("ゆれの強さを変えたとき、見本としてゆらす物")] private ScreenShake shakeSample;
        [SerializeField, Tooltip("光の強さを変えたとき、見本として光らせる物")] private ScreenFlash flash;
        [SerializeField, Tooltip("タイトル画面では隠す")] private GameObject returnToTitleButton;
        [SerializeField, Tooltip("画面の右上に置く、設定を開くボタン。タイトル画面では隠す")] private GameObject openButton;
        [SerializeField] private ConfirmationDialog confirmationDialog;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private string titleSceneName = "Title";
        [SerializeField, Tooltip("ポーズと設定を開け閉めするキーとボタン")] private InputAction pauseAction = DefaultPause();

        private static readonly Color FlashSample = new Color(1f, 1f, 1f, 0.6f);

        private bool isOpen;
        private bool wasFullScreen;
        private float previousTimeScale = 1f;

        private void Awake()
        {
            if (settingsPanel != null)
            {
                settingsPanel.HideNow();
            }

            bool isTitle = gameObject.scene.name == titleSceneName;
            if (returnToTitleButton != null)
            {
                returnToTitleButton.SetActive(!isTitle);
            }

            if (openButton != null)
            {
                openButton.SetActive(!isTitle);
            }

            if (fullScreenRow != null)
            {
                fullScreenRow.gameObject.SetActive(GameSettings.CanChangeFullScreen);
            }
        }

        private void Start()
        {
            RefreshRows();
            UiInput.StartPause(pauseAction);
        }

        private void OnDisable()
        {
            UiInput.StopPause();
        }

        private void Update()
        {
            if (ScreenFader.IsLeaving)
            {
                return;
            }

            if (UiInput.PausePressed)
            {
                if (confirmationDialog != null && confirmationDialog.IsOpen)
                {
                    confirmationDialog.Cancel();
                    return;
                }

                Toggle();
            }

            // Alt+Enter で替わったときも、開いている画面の表示を合わせる。
            if (isOpen && wasFullScreen != GameSettings.FullScreen)
            {
                RefreshFullScreen();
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
            if (isOpen || settingsPanel == null)
            {
                return;
            }

            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            isOpen = true;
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
            settingsPanel.Close();
            Time.timeScale = previousTimeScale;
            AudioManager.Instance?.SaveVolumeSettings();
        }

        public void SetBgmVolume(float volume)
        {
            AudioManager.Instance?.SetBgmVolume(volume);
        }

        public void SetSeVolume(float volume)
        {
            AudioManager.Instance?.SetSeVolume(volume);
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

        public void RequestReturnToTitle()
        {
            if (confirmationDialog == null)
            {
                ReturnToTitle();
                return;
            }

            confirmationDialog.Show(
                "タイトルへ戻りますか？",
                "途中のゲームは続きから遊べません。",
                ReturnToTitle);
        }

        private static InputAction DefaultPause()
        {
            var action = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            action.AddBinding("<Gamepad>/start");
            return action;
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

            RefreshFullScreen();
            if (AudioManager.Instance == null)
            {
                return;
            }

            bgmRow?.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);
            seRow?.SetValueWithoutNotify(AudioManager.Instance.SeVolume);
        }

        private void RefreshFullScreen()
        {
            wasFullScreen = GameSettings.FullScreen;
            if (fullScreenRow != null)
            {
                fullScreenRow.SetIsOnWithoutNotify(wasFullScreen);
            }
        }

        private void OnDestroy()
        {
            if (isOpen)
            {
                Time.timeScale = previousTimeScale;
            }
        }

        private void ReturnToTitle()
        {
            // 画面が替わるまで開いたままにして、止めたゲームが動いて見えるのを防ぐ。
            previousTimeScale = 1f;
            AudioManager.Instance?.SaveVolumeSettings();
            sceneLoader?.LoadScene(titleSceneName);
        }
    }
}
