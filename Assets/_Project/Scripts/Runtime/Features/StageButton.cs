using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 結果とポーズのボタンを、ステージを選んで遊んでいるときだけ入れ替える。
    /// ステージの無いゲームでは何も変わらないので、付けたままでよい。
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class StageButton : MonoBehaviour
    {
        private enum Role
        {
            [InspectorName("次のステージへ（遊べるときだけ出す）")] Next,
            [InspectorName("ステージを選ぶ画面へ")] Select,
            [InspectorName("ステージを遊んでいる間は隠す")] HiddenInStage
        }

        [SerializeField] private Role role;

        private void Awake()
        {
            bool isShown = role == Role.Next ? StageProgress.HasOpenNext
                : role == Role.Select ? StageProgress.IsPlaying
                : !StageProgress.IsPlaying;
            gameObject.SetActive(isShown);
            if (role != Role.HiddenInStage)
            {
                GetComponent<Button>().onClick.AddListener(Leave);
            }
        }

        private void Leave()
        {
            // ポーズで変えた音量は、ふだんは閉じるときに書き込む。閉じずに移るので、ここで書き込む。
            AudioManager.Instance?.SaveVolumeSettings();
            StageCatalog catalog = StageProgress.Catalog;
            ScreenFader.LoadScene(role == Role.Next
                ? StageProgress.Choose(catalog, StageProgress.Number + 1)
                : catalog.SelectScene);
        }
    }
}
