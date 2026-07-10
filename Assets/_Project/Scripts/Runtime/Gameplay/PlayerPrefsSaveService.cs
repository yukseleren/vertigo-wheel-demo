using System.Globalization;
using UnityEngine;
using WheelGame.Core;

namespace WheelGame.Gameplay
{
    /// <summary>PlayerPrefs-backed persistence (stored as string to keep long precision).</summary>
    public sealed class PlayerPrefsSaveService : ISaveService
    {
        private const string GoldKey = "wheelgame.wallet.gold";

        public long LoadGold(long fallback)
        {
            string stored = PlayerPrefs.GetString(GoldKey, string.Empty);
            return long.TryParse(stored, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value)
                ? value
                : fallback;
        }

        public void SaveGold(long amount)
        {
            PlayerPrefs.SetString(GoldKey, amount.ToString(CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
        }
    }
}
