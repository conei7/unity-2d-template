using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Unity2DTemplate.Features
{
    /// <summary>ステージを選ぶ画面の札1枚。絵を足すなら、プレハブの Visual の中へ入れる。</summary>
    [RequireComponent(typeof(Button), typeof(UiSelectableFeel))]
    public sealed class StageCard : MonoBehaviour
    {
        [SerializeField] private TMP_Text numberText;
        [SerializeField, Tooltip("最高点。まだ無ければ空になる")] private TMP_Text bestText;
        [SerializeField, Tooltip("クリアしたステージに出す印")] private GameObject clearedMark;

        public Button Button => GetComponent<Button>();

        /// <summary>名前と記録を入れる。まだ遊べないステージは薄く見せるだけにして、選んで説明を読めるようにする。</summary>
        public void Bind(StageCatalog catalog, int number)
        {
            bool isOpen = StageProgress.IsOpen(catalog, number);
            string label = catalog.Stages[number - 1].label;
            string stageName = string.IsNullOrWhiteSpace(label) ? $"ステージ {number}" : label;
            string bestId = catalog.BestIdOf(number);
            double best = bestId != null && GameProfile.Instance != null ? GameProfile.Instance.GetStatistic(bestId) : 0d;
            bool showsBest = isOpen && best > 0d;

            numberText.text = number.ToString();
            bestText.text = showsBest ? catalog.Best.Format(best) : string.Empty;
            clearedMark.SetActive(StageProgress.IsCleared(catalog, number));
            UiSelectableFeel feel = GetComponent<UiSelectableFeel>();
            feel.LooksLocked = !isOpen;
            feel.HelpText = !isOpen ? "前のステージをクリアすると遊べる"
                : showsBest ? $"{stageName}　{catalog.Best.label} {catalog.Best.Format(best)}"
                : stageName;
        }
    }
}
