using UnityEngine;
using UnityEngine.InputSystem;

namespace Unity2DTemplate
{
    public sealed class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private UiPanelFade settingsPanel;
        [SerializeField] private UiSliderRow bgmRow;
        [SerializeField] private UiSliderRow seRow;
        [SerializeField, Tooltip("タイトル画面では隠す")] private GameObject returnToTitleButton;
        [SerializeField, Tooltip("画面の右上に置く、設定を開くボタン。タイトル画面では隠す")] private GameObject openButton;
        [SerializeField] private ConfirmationDialog confirmationDialog;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private string titleSceneName = "Title";
        [SerializeField, Tooltip("ポーズと設定を開け閉めするキーとボタン")] private InputAction pauseAction = DefaultPause();

        private bool isOpen;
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
        }

        private void Start()
        {
            RefreshSliders();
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
            RefreshSliders();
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

        private void RefreshSliders()
        {
            if (AudioManager.Instance == null)
            {
                return;
            }

            bgmRow?.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);
            seRow?.SetValueWithoutNotify(AudioManager.Instance.SeVolume);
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
