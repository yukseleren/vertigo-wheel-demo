using WheelGame.Core.Data;

namespace WheelGame.Core
{
    /// <summary>An amount of one reward type, as held by the inventory.</summary>
    public readonly struct RewardStack
    {
        public RewardDefinition Definition { get; }
        public long Amount { get; }

        public RewardStack(RewardDefinition definition, long amount)
        {
            Definition = definition;
            Amount = amount;
        }
    }
}
