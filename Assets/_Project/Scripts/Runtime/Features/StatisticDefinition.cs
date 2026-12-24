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
        [Tooltip("記録がまだ無いとき、0 の代わりに「-」を出す。手数のように、少ないほどよい記録でオンにする")]
        public bool dashWhenZero;

        /// <summary>画面に出す形にした値。</summary>
        public string Format(double value)
        {
            // 時間の 0 は、いつでも記録がまだ無いという意味。
            if (value <= 0d && (dashWhenZero || format == StatisticDisplayFormat.Duration))
            {
                return "-";
            }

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
