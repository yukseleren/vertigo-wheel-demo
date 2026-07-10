using System;
using System.Collections.Generic;
using WheelGame.Core.Data;

namespace WheelGame.Core
{
    /// <summary>
    /// Scales slice amounts linearly with the zone index so rewards
    /// "get better every zone": amount = base + perZone * (zone - 1).
    /// </summary>
    public sealed class WheelContentResolver : IWheelContentResolver
    {
        public IReadOnlyList<ResolvedSlice> Resolve(WheelConfig config, int zoneIndex)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));
            if (zoneIndex < 1)
                throw new ArgumentOutOfRangeException(nameof(zoneIndex));

            IReadOnlyList<WheelSliceEntry> entries = config.Slices;
            var slices = new ResolvedSlice[entries.Count];

            for (int i = 0; i < entries.Count; i++)
            {
                WheelSliceEntry entry = entries[i];
                long amount = entry.Reward != null && entry.Reward.IsBomb
                    ? 0
                    : entry.BaseAmount + entry.AmountPerZone * (zoneIndex - 1);
                slices[i] = new ResolvedSlice(entry.Reward, amount, entry.Weight);
            }

            return slices;
        }
    }
}
