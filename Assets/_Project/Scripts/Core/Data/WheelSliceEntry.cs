using System;
using UnityEngine;

namespace WheelGame.Core.Data
{
    /// <summary>
    /// One editable slice row inside a <see cref="WheelConfig"/>.
    /// Amount grows linearly with zone: base + perZone * (zone - 1).
    /// </summary>
    [Serializable]
    public sealed class WheelSliceEntry
    {
        [SerializeField] private RewardDefinition _reward;
        [SerializeField, Min(0)] private long _baseAmount = 1;
        [SerializeField, Min(0)] private long _amountPerZone;
        [Tooltip("Relative landing probability. 1 for every slice = uniform odds.")]
        [SerializeField, Min(0f)] private float _weight = 1f;

        public RewardDefinition Reward => _reward;
        public long BaseAmount => _baseAmount;
        public long AmountPerZone => _amountPerZone;
        public float Weight => _weight;

#if UNITY_EDITOR
        public WheelSliceEntry() { }

        /// <summary>Used by the data generator and edit-mode tests only.</summary>
        public WheelSliceEntry(RewardDefinition reward, long baseAmount, long amountPerZone, float weight)
        {
            _reward = reward;
            _baseAmount = baseAmount;
            _amountPerZone = amountPerZone;
            _weight = weight;
        }
#endif
    }
}
