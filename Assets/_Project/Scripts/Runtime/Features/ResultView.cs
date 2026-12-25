using System.Collections;
using TMPro;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 結果の画面に <see cref="GameResult.Score"/> を出す。点数は 0 から数え上げる。
    /// 最高点の保存と、「最高点」か「新記録」の表示もここでする。
    /// </summary>
    public sealed class ResultView : MonoBehaviour
    {
        // 「新記録」がぽんと現れるのにかける秒数。
        private const float AppearSeconds = 0.15f;

        [SerializeField] private TMP_Text scoreText;
        [SerializeField, Min(0f), Tooltip("数え上げを始めるまでの秒数。画面が明るくなるのを待つ")] private float delaySeconds = 0.15f;
        [SerializeField, Min(0f), Tooltip("数え上げる秒数。0 ならすぐに出す")] private float countSeconds = 0.5f;
        [SerializeField, Tooltip("最高点を残す統計の ID と、点数の見せ方。ID が空なら点数だけを出す")]
        private StatisticDefinition best = new StatisticDefinition { id = "high_score", label = "最高点" };
        [SerializeField, Tooltip("手数や時間のように、少ないほうがよいゲームでオンにする")] private bool lowerIsBetter;
        [SerializeField, Tooltip("最高点に届かなかったときに出す。空でもよい")] private TMP_Text bestText;
        [SerializeField, Tooltip("最高点を超えたときに出す。空でもよい")] private GameObject newRecordMark;
        [SerializeField, Tooltip("最高点を超えたときに鳴らす。空でもよい")] private AudioClip newRecordSound;

        private IEnumerator Start()
        {
            double score = GameResult.Score;
            string id = !string.IsNullOrEmpty(GameResult.BestStatisticId) ? GameResult.BestStatisticId
                : !string.IsNullOrEmpty(StageProgress.BestId) ? StageProgress.BestId
                : best.id;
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
            for (float time = -delaySeconds; time < countSeconds; time += GameTime.RealDeltaTime)
            {
                double counted = time > 0f ? score * Ease.OutCubic(time / countSeconds) : 0d;

                // 時間の表示は 0 だと「記録なし」の「-」になるので、数え始めは 0 よりわずかに大きくする。
                scoreText.text = best.Format(score > 0d ? System.Math.Max(counted, double.Epsilon) : counted);
                yield return null;
            }

            scoreText.text = best.Format(score);
            ShowRecord(!isNewRecord && bestScore > 0d, isNewRecord);
            if (isNewRecord)
            {
                if (scoreText.TryGetComponent(out ThemedColor scoreColor))
                {
                    scoreColor.SetSelectedAmount(1f);
                }

                AudioManager.Instance?.PlaySe(newRecordSound);
            }

            for (float time = 0f; isNewRecord && newRecordMark != null && time < AppearSeconds; time += GameTime.RealDeltaTime)
            {
                newRecordMark.transform.localScale = Vector3.one * Ease.OutBack(time / AppearSeconds);
                yield return null;
            }

            if (newRecordMark != null)
            {
                newRecordMark.transform.localScale = Vector3.one;
            }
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
