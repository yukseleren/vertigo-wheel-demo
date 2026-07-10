using System.Globalization;

namespace WheelGame.Core
{
    /// <summary>Compact "1.5K / 300K / 2M" formatting used across all reward labels.</summary>
    public static class AmountFormatter
    {
        public static string Format(long amount)
        {
            if (amount < 0)
                return "-" + Format(-amount);
            if (amount < 1_000)
                return amount.ToString(CultureInfo.InvariantCulture);
            if (amount < 1_000_000)
                return Compact(amount / 1_000d) + "K";
            if (amount < 1_000_000_000)
                return Compact(amount / 1_000_000d) + "M";
            return Compact(amount / 1_000_000_000d) + "B";
        }

        /// <summary>One decimal under 10 (1.5K), none above (15K) — like mobile HUDs.</summary>
        private static string Compact(double value)
        {
            // Truncate instead of round so 1999 shows as 1.9K, never a lying "2K".
            double truncated = value < 10 ? System.Math.Floor(value * 10) / 10 : System.Math.Floor(value);
            return truncated.ToString(truncated < 10 && truncated % 1 != 0 ? "0.#" : "0", CultureInfo.InvariantCulture);
        }
    }
}
