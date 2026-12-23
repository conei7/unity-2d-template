using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    public sealed class StatisticsPanelController : MonoBehaviour
    {
        [SerializeField] private StatisticsCatalog catalog;
        [SerializeField, Tooltip("1行分のプレハブ")] private StatisticRowView rowPrefab;
        [SerializeField, Tooltip("行を並べる場所")] private Transform content;

        private readonly List<StatisticRowView> rows = new List<StatisticRowView>();

        private void OnEnable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.StatisticChanged += HandleStatisticChanged;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (GameProfile.Instance != null)
            {
                GameProfile.Instance.StatisticChanged -= HandleStatisticChanged;
            }
        }

        public void Refresh()
        {
            if (catalog == null)
            {
                Debug.LogWarning("StatisticsCatalog が設定されていない", this);
                return;
            }

            RowList.Resize(rows, catalog.Definitions.Count, rowPrefab, content);
            for (int index = 0; index < rows.Count; index++)
            {
                StatisticDefinition definition = catalog.Definitions[index];
                double value = GameProfile.Instance?.GetStatistic(definition.id) ?? 0d;
                rows[index].Bind(definition.label, FormatValue(value, definition));
            }
        }

        private void HandleStatisticChanged(string _)
        {
            Refresh();
        }

        private static string FormatValue(double value, StatisticDefinition definition)
        {
            switch (definition.format)
            {
                case StatisticDisplayFormat.Duration:
                    TimeSpan elapsed = TimeSpan.FromSeconds(Math.Max(0d, value));
                    long hours = (long)elapsed.TotalHours;
                    return $"{hours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";

                case StatisticDisplayFormat.Decimal:
                    return Math.Max(0d, value).ToString($"N{definition.decimalPlaces}");

                default:
                    return Math.Max(0d, value).ToString("N0");
            }
        }
    }
}
