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
        [SerializeField, Tooltip("最高点を残す統計の ID。空なら点数だけを出す")] private string bestStatisticId = "high_score";
        [SerializeField, Tooltip("最高点に届かなかったときに出す")] private TMP_Text bestText;
        [SerializeField, Tooltip("最高点を超えたときに出す")] private GameObject newRecordMark;

        private IEnumerator Start()
        {
            int score = GameResult.Score;
            GameProfile profile = GameProfile.Instance;
            bool keepsBest = profile != null && !string.IsNullOrWhiteSpace(bestStatisticId);
            bool isNewRecord = keepsBest && profile.SetHighestStatistic(bestStatisticId, score);
            double best = keepsBest ? profile.GetStatistic(bestStatisticId) : 0d;
            if (isNewRecord)
            {
                // 見せたあとすぐにブラウザを閉じられても残るようにする。
                profile.SaveNow();
            }

            bestText.text = $"最高 {best:N0}";
            bestText.gameObject.SetActive(false);
            newRecordMark.SetActive(false);

            for (float time = 0f; time < countSeconds; time += GameTime.RealDeltaTime)
            {
                scoreText.text = Mathf.RoundToInt(score * Ease.OutCubic(time / countSeconds)).ToString("N0");
                yield return null;
            }

            scoreText.text = score.ToString("N0");
            bestText.gameObject.SetActive(!isNewRecord && best > 0d);
            newRecordMark.SetActive(isNewRecord);
        }
    }
}
