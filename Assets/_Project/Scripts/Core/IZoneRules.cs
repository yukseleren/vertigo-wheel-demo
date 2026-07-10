namespace WheelGame.Core
{
    /// <summary>Zone-cadence rules: classification and when leaving is allowed.</summary>
    public interface IZoneRules
    {
        ZoneKind KindOf(int zoneIndex);

        /// <summary>The player may cash out and leave only while a risk-free zone is active.</summary>
        bool CanLeave(ZoneKind kind);
    }
}
