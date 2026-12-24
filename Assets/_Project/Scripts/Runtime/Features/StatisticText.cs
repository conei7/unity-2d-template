using TMPro;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 統計を1つだけ、「最高点 1,200」の形で出す。タイトルに最高点を出すのに使っている。
    /// まだ記録が無ければ何も出さない。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class StatisticText : MonoBehaviour
    {
        [SerializeField] private StatisticsCatalog catalog;
        [SerializeField, Tooltip("出す統計の ID")] private string id = "high_score";

        private void OnEnable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.StatisticChanged += HandleStatisticChanged;
                GameProfile.Instance.Cleared += Refresh;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.StatisticChanged -= HandleStatisticChanged;
                GameProfile.Instance.Cleared -= Refresh;
            }
        }

        private void HandleStatisticChanged(string changedId)
        {
            if (changedId == id)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            StatisticDefinition definition = catalog.Find(id);
            if (definition == null)
            {
                Debug.LogWarning($"統計 {id} が {catalog.name} に無いので、{name} には何も出ない", this);
            }

            double value = GameProfile.Instance != null ? GameProfile.Instance.GetStatistic(id) : 0d;
            GetComponent<TMP_Text>().text = definition != null && value > 0d
                ? $"{definition.label} {definition.Format(value)}"
                : string.Empty;
        }
    }
}
