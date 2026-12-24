using System;
using TMPro;
using UnityEngine;

namespace Unity2DTemplate
{
    /// <summary>「はい」か「いいえ」を聞く画面。出している間はゲームを止める。</summary>
    public sealed class ConfirmationDialog : MonoBehaviour
    {
        [SerializeField] private GameObject dialogPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text messageText;

        private Action confirmed;
        private Action cancelled;

        public bool IsOpen { get; private set; }

        private void OnEnable()
        {
            dialogPanel.SetActive(false);
        }

        private void OnDisable()
        {
            SetOpen(false);
        }

        public void Show(
            string title,
            string message,
            Action onConfirmed,
            Action onCancelled = null)
        {
            SetOpen(true);
            confirmed = onConfirmed;
            cancelled = onCancelled;
            titleText.text = title;
            messageText.text = message;
            dialogPanel.SetActive(true);
        }

        public void Confirm()
        {
            Close(confirmed);
        }

        public void Cancel()
        {
            Close(cancelled);
        }

        private void Close(Action callback)
        {
            SetOpen(false);
            dialogPanel.SetActive(false);
            callback?.Invoke();
        }

        private void SetOpen(bool value)
        {
            confirmed = null;
            cancelled = null;
            if (IsOpen != value)
            {
                IsOpen = value;
                GameTime.SetPausedByMenu(value);
            }
        }
    }
}
