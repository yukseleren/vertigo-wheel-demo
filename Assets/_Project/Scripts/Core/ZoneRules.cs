using System;

namespace WheelGame.Core
{
    /// <summary>
    /// Interval-driven zone classification. Super zones take precedence over safe zones
    /// (zone 30 is divisible by both 5 and 30 and must resolve to Super).
    /// </summary>
    public sealed class ZoneRules : IZoneRules
    {
        private readonly int _safeZoneInterval;
        private readonly int _superZoneInterval;

        public ZoneRules(int safeZoneInterval, int superZoneInterval)
        {
            if (safeZoneInterval < 2)
                throw new ArgumentOutOfRangeException(nameof(safeZoneInterval));
            if (superZoneInterval < 2)
                throw new ArgumentOutOfRangeException(nameof(superZoneInterval));

            _safeZoneInterval = safeZoneInterval;
            _superZoneInterval = superZoneInterval;
        }

        public ZoneKind KindOf(int zoneIndex)
        {
            if (zoneIndex < 1)
                throw new ArgumentOutOfRangeException(nameof(zoneIndex), "Zones are 1-based.");

            if (zoneIndex % _superZoneInterval == 0)
                return ZoneKind.Super;
            if (zoneIndex % _safeZoneInterval == 0)
                return ZoneKind.Safe;
            return ZoneKind.Normal;
        }

        public bool CanLeave(ZoneKind kind) => kind != ZoneKind.Normal;
    }
}
