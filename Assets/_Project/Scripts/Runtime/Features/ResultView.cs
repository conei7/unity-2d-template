using System.Collections;
using TMPro;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 結果の画面に <see cref="GameResult.Score"/> を出す。点数は 0 から数え上げる。
    /// 最高点の保存と、「最高」か「新記録」の表示もここでする。
    /// </summary>
    public sealed class ResultView : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField, Min(0f), Tooltip("数え上げる秒数。0 ならすぐに出す")] private float countSeconds = 0.5f;
        [SerializeField, Tooltip("最高点を残す統計の ID と、点数の見せ方。ID が空なら点数だけを出す")]
        private StatisticDefinition best = new StatisticDefinition { id = "high_score", label = "最高" };
        [SerializeField, Tooltip("手数や時間のように、少ないほうがよいゲームでオンにする")] private bool lowerIsBetter;
        [SerializeField, Tooltip("最高点に届かなかったときに出す。空でもよい")] private TMP_Text bestText;
        [SerializeField, Tooltip("最高点を超えたときに出す。空でもよい")] private GameObject newRecordMark;

        private IEnumerator Start()
        {
            double score = GameResult.Score;
            string id = string.IsNullOrEmpty(GameResult.BestStatisticId) ? best.id : GameResult.BestStatisticId;
            GameProfile profile = string.IsNullOrWhiteSpace(id) ? null : GameProfile.Instance;
            bool isNewRecord = profile != null && (lowerIsBetter
                ? profile.SetLowestPositiveStatistic(id, score)
                : profile.SetHighestStatistic(id, score));
            double bestScore = profile != null ? profile.GetStatistic(id) : 0d;
            if (isNewRecord)
            {
                // 見せたあとすぐにブラウザを閉じられても残るようにする。
                profile.SaveNow();
            }

            if (bestText != null)
            {
                bestText.text = $"{best.label} {best.Format(bestScore)}";
            }

            ShowRecord(false, false);
            for (float time = 0f; time < countSeconds; time += GameTime.RealDeltaTime)
            {
                scoreText.text = best.Format(score * Ease.OutCubic(time / countSeconds));
                yield return null;
            }

            scoreText.text = best.Format(score);
            ShowRecord(!isNewRecord && bestScore > 0d, isNewRecord);
        }

        private void ShowRecord(bool showsBest, bool showsNewRecord)
        {
            if (bestText != null)
            {
                bestText.gameObject.SetActive(showsBest);
            }

            if (newRecordMark != null)
            {
                newRecordMark.SetActive(showsNewRecord);
            }
        }
    }
}
