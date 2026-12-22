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
        [SerializeField] private ConfirmationDialog confirmationDialog;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private string titleSceneName = "Title";

        private bool isOpen;
        private float previousTimeScale = 1f;

        private void Awake()
        {
            if (settingsPanel != null)
            {
                settingsPanel.HideNow();
            }

            if (returnToTitleButton != null)
            {
                returnToTitleButton.SetActive(gameObject.scene.name != titleSceneName);
            }
        }

        private void Start()
        {
            RefreshSliders();
        }

        private void Update()
        {
            if (ScreenFader.IsLeaving)
            {
                return;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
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
                "保存されていない進行状況は失われます。",
                ReturnToTitle);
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
