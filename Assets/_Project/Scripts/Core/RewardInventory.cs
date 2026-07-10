using System;
using System.Collections.Generic;
using WheelGame.Core.Data;

namespace WheelGame.Core
{
    /// <summary>
    /// Rewards collected during the current run. Everything here is "at risk":
    /// a bomb clears it, cashing out banks it.
    /// </summary>
    public sealed class RewardInventory
    {
        private readonly Dictionary<RewardDefinition, long> _amounts = new Dictionary<RewardDefinition, long>();
        private readonly List<RewardDefinition> _order = new List<RewardDefinition>();

        public event Action Changed;

        public bool IsEmpty => _order.Count == 0;

        public void Add(RewardDefinition definition, long amount)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Reward amounts must be positive.");

            if (_amounts.TryGetValue(definition, out long current))
            {
                _amounts[definition] = current + amount;
            }
            else
            {
                _amounts.Add(definition, amount);
                _order.Add(definition);
            }

            Changed?.Invoke();
        }

        public long AmountOf(RewardDefinition definition) =>
            definition != null && _amounts.TryGetValue(definition, out long amount) ? amount : 0;

        /// <summary>Snapshot in first-collected order, safe to hold while the inventory mutates.</summary>
        public IReadOnlyList<RewardStack> Snapshot()
        {
            var stacks = new List<RewardStack>(_order.Count);
            foreach (RewardDefinition definition in _order)
                stacks.Add(new RewardStack(definition, _amounts[definition]));
            return stacks;
        }

        public void Clear()
        {
            if (IsEmpty)
                return;

            _amounts.Clear();
            _order.Clear();
            Changed?.Invoke();
        }
    }
}
