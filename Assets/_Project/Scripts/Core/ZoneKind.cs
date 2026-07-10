namespace WheelGame.Core
{
    /// <summary>Classification of a zone, driving wheel content and leave/bomb rules.</summary>
    public enum ZoneKind
    {
        /// <summary>Regular zone: bronze wheel, contains the bomb, player cannot leave.</summary>
        Normal,

        /// <summary>Every Nth zone (default 5): silver wheel, risk free, player may leave.</summary>
        Safe,

        /// <summary>Every Mth zone (default 30): golden wheel, special rewards, player may leave.</summary>
        Super
    }
}
