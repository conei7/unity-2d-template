using System;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    public enum StatisticDisplayFormat
    {
        Integer,
        Decimal,
        Duration
    }

    /// <summary>統計1つの ID と、画面での見せ方。統計の一覧と結果の画面で使う。</summary>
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
                    // 0 はまだ記録が無いという意味。
                    return value > 0d ? FormatDuration(value, decimalPlaces) : "-";

                case StatisticDisplayFormat.Decimal:
                    return value.ToString($"N{decimalPlaces}");

                default:
                    return value.ToString("N0");
            }
        }

        /// <summary>
        /// 秒数を「1:23.4」の形にする。遊んでいる間の時計にも使える。1時間を超えたら小数を出さない。
        /// </summary>
        public static string FormatDuration(double seconds, int decimalPlaces)
        {
            TimeSpan time = TimeSpan.FromSeconds(Math.Max(seconds, 0d));
            if (time.TotalHours >= 1d)
            {
                return $"{(long)time.TotalHours}:{time:mm\\:ss}";
            }

            string fraction = decimalPlaces > 0 ? "\\." + new string('f', decimalPlaces) : string.Empty;
            return time.ToString("m\\:ss" + fraction);
        }
    }
}
