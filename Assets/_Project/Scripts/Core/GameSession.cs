using System;

namespace WheelGame.Core
{
    /// <summary>
    /// Mutable state of one player run: which zone we are in and what has been
    /// collected (but not yet banked) so far.
    /// </summary>
    public sealed class GameSession
    {
        public const int FirstZone = 1;

        public int ZoneIndex { get; private set; } = FirstZone;
        public RewardInventory Inventory { get; }

        public GameSession(RewardInventory inventory) =>
            Inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));

        public void AdvanceZone() => ZoneIndex++;

        /// <summary>Bomb accepted or rewards banked: back to zone 1 with an empty inventory.</summary>
        public void ResetRun()
        {
            Inventory.Clear();
            ZoneIndex = FirstZone;
        }
    }
}
