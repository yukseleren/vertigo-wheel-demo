using System;
using System.Collections.Generic;

namespace WheelGame.Core
{
    /// <summary>
    /// Classic roulette-wheel selection: probability of a slice equals its weight
    /// divided by the sum of all positive weights. Weights &lt;= 0 never win.
    /// </summary>
    public sealed class WeightedSpinResultSelector : ISpinResultSelector
    {
        private readonly IRandomProvider _random;

        public WeightedSpinResultSelector(IRandomProvider random) =>
            _random = random ?? throw new ArgumentNullException(nameof(random));

        public int SelectIndex(IReadOnlyList<float> weights)
        {
            if (weights == null || weights.Count == 0)
                throw new ArgumentException("At least one weight is required.", nameof(weights));

            float total = 0f;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] > 0f)
                    total += weights[i];
            }

            if (total <= 0f)
                throw new ArgumentException("At least one weight must be positive.", nameof(weights));

            float roll = _random.NextFloat01() * total;
            int lastPositive = -1;

            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] <= 0f)
                    continue;

                lastPositive = i;
                roll -= weights[i];
                if (roll < 0f)
                    return i;
            }

            // Float rounding can leave a microscopic remainder; the last valid slice wins.
            return lastPositive;
        }
    }
}
