using System;
using System.Globalization;

namespace IdleGame.Core
{
    public static class NumberFormatUtility
    {
        static readonly CultureInfo Culture = new("tr-TR");

        /// <summary>10³ K … 10³³ Ds, sonra Ut/Dc…; daha büyük aa, ab…</summary>
        static readonly string[] Suffixes =
        {
            "K", "M", "Mrd", "T", "Ka", "Ke", "Sx", "Sp", "Ok", "No", "Ds",
            "Ut", "Dc", "Ud", "Dd", "Td"
        };

        public static string Format(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "—";

            if (value < 0)
                return "-" + Format(-value);

            if (value < 10_000)
                return value.ToString("#,0.##", Culture);

            var tier = (int)Math.Floor(Math.Log10(value) / 3d);
            tier = Math.Max(1, tier);

            var scaled = value / Math.Pow(1000d, tier);
            var suffix = GetSuffix(tier);
            return FormatScaled(scaled) + suffix;
        }

        /// <summary>Suffix'li idle sayılar — binlik nokta yok (100.979,7 → 1009797 karışıklığı olmasın).</summary>
        static string FormatScaled(double scaled)
        {
            if (scaled >= 1000d)
                return Math.Round(scaled).ToString("0", CultureInfo.InvariantCulture);

            if (scaled >= 100d)
                return Math.Round(scaled).ToString("0", CultureInfo.InvariantCulture);

            if (scaled >= 10d)
                return Math.Round(scaled, 1).ToString("0.#", CultureInfo.InvariantCulture);

            return Math.Round(scaled, 2).ToString("0.##", CultureInfo.InvariantCulture);
        }

        static string GetSuffix(int tier)
        {
            if (tier <= Suffixes.Length)
                return Suffixes[tier - 1];

            var index = tier - Suffixes.Length - 1;
            var first = 'a' + index / 26;
            var second = 'a' + index % 26;
            return $"{first}{second}";
        }
    }
}
