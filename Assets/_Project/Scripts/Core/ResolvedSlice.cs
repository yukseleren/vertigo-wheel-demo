using WheelGame.Core.Data;

namespace WheelGame.Core
{
    /// <summary>
    /// A wheel slice with its amount already scaled for the current zone.
    /// This is what the UI renders and what the spin can award.
    /// </summary>
    public readonly struct ResolvedSlice
    {
        public RewardDefinition Definition { get; }
        public long Amount { get; }
        public float Weight { get; }

        public bool IsBomb => Definition != null && Definition.IsBomb;

        public ResolvedSlice(RewardDefinition definition, long amount, float weight)
        {
            Definition = definition;
            Amount = amount;
            Weight = weight;
        }
    }
}
