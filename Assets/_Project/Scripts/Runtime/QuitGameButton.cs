using UnityEngine;

namespace Unity2DTemplate
{
    public sealed class QuitGameButton : MonoBehaviour
    {
        [SerializeField] private ConfirmationDialog confirmationDialog;

        private void Awake()
        {
            // ブラウザではゲームの側から画面を閉じられない。
            if (Application.platform != RuntimePlatform.WebGLPlayer)
            {
                return;
            }

            gameObject.SetActive(false);
            UiMenu menu = GetComponentInParent<UiMenu>(true);
            if (menu != null)
            {
                menu.Rebuild();
            }
        }

        public void RequestQuit()
        {
            if (confirmationDialog == null)
            {
                Quit();
                return;
            }

            confirmationDialog.Show(
                "ゲームを終了しますか？",
                "記録は保存されます。",
                Quit);
        }

        private static void Quit()
        {
            Application.Quit();
        }
    }
}
