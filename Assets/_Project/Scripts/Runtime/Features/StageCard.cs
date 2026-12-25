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
        [SerializeField, Tooltip("まだ遊べないステージに出す印")] private GameObject lockedMark;
        [SerializeField, Tooltip("札の面。まだ遊べないステージでは枠だけに見せる")] private ThemedColor surface;

        public Button Button => GetComponent<Button>();

        /// <summary>名前と記録を入れる。まだ遊べないステージは枠と錠の印だけにして、選んで説明を読めるようにする。</summary>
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
            lockedMark.SetActive(!isOpen);
            surface.Role = isOpen ? UiColorRole.Panel : UiColorRole.Background;
            numberText.GetComponent<ThemedColor>().Role = isOpen ? UiColorRole.Text : UiColorRole.SubText;

            // 最高点が無い札は、番号を真ん中に置く。
            numberText.rectTransform.anchorMin = new Vector2(0f, showsBest ? 0.34f : 0f);
            numberText.rectTransform.anchorMax = new Vector2(1f, showsBest ? 0.94f : 1f);
            UiSelectableFeel feel = GetComponent<UiSelectableFeel>();
            feel.LooksLocked = !isOpen;
            feel.HelpText = !isOpen ? "前のステージをクリアすると遊べる"
                : showsBest ? $"{stageName}　{catalog.Best.label} {catalog.Best.Format(best)}"
                : stageName;
        }
    }
}
