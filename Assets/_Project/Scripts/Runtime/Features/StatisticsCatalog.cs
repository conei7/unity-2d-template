using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    public enum StatisticDisplayFormat
    {
        Integer,
        Decimal,
        Duration
    }

    [Serializable]
    public sealed class StatisticDefinition
    {
        public string id;
        public string label;
        public StatisticDisplayFormat format;
        [Range(0, 4)] public int decimalPlaces = 1;

        /// <summary>画面に出す形にした値。</summary>
        public string Format(double value)
        {
            switch (format)
            {
                case StatisticDisplayFormat.Duration:
                    return FormatDuration(value, decimalPlaces);

                case StatisticDisplayFormat.Decimal:
                    return value.ToString($"N{decimalPlaces}");

                default:
                    return value.ToString("N0");
            }
        }

        // 0 はまだ記録が無いという意味なので「-」にする。1時間を超えたら小数を出さない。
        internal static string FormatDuration(double seconds, int decimalPlaces)
        {
            if (seconds <= 0d)
            {
                return "-";
            }

            TimeSpan time = TimeSpan.FromSeconds(seconds);
            if (time.TotalHours >= 1d)
            {
                return $"{(long)time.TotalHours}:{time:mm\\:ss}";
            }

            string fraction = decimalPlaces > 0 ? "\\." + new string('f', decimalPlaces) : string.Empty;
            return time.ToString("m\\:ss" + fraction);
        }
    }

    [CreateAssetMenu(fileName = "StatisticsCatalog", menuName = "Unity 2D Template/Statistics Catalog")]
    public sealed class StatisticsCatalog : ScriptableObject
    {
        [SerializeField] private List<StatisticDefinition> definitions =
            new List<StatisticDefinition>();

        public IReadOnlyList<StatisticDefinition> Definitions => definitions;

        public StatisticDefinition Find(string id)
        {
            return definitions.Find(definition => definition.id == id);
        }
    }
}
