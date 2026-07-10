using UnityEngine;

namespace WheelGame.Core.Data
{
    /// <summary>
    /// Single tuning asset for the whole game: zone cadence, wheel tiers,
    /// economy and spin feel. Designers balance here, never in code.
    /// </summary>
    [CreateAssetMenu(fileName = "game_config", menuName = "Wheel Game/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Zone cadence")]
        [SerializeField, Min(2)] private int _safeZoneInterval = 5;
        [SerializeField, Min(2)] private int _superZoneInterval = 30;

        [Header("Wheels per zone kind")]
        [SerializeField] private WheelConfig _bronzeWheel;
        [SerializeField] private WheelConfig _silverWheel;
        [SerializeField] private WheelConfig _goldenWheel;

        [Header("Economy")]
        [SerializeField, Min(0)] private long _startingGold = 150;
        [SerializeField, Min(0)] private long _reviveCostGold = 25;
        [Tooltip("Which reward definition counts as wallet gold when cashing out.")]
        [SerializeField] private RewardDefinition _goldReward;

        [Header("Spin feel")]
        [SerializeField, Range(1f, 10f)] private float _spinDuration = 4f;
        [SerializeField, Range(1, 12)] private int _spinFullRotations = 5;
        [Tooltip("Random visual offset inside the winning slice, in degrees.")]
        [SerializeField, Range(0f, 20f)] private float _sliceJitterDegrees = 12f;

        public int SafeZoneInterval => _safeZoneInterval;
        public int SuperZoneInterval => _superZoneInterval;
        public long StartingGold => _startingGold;
        public long ReviveCostGold => _reviveCostGold;
        public RewardDefinition GoldReward => _goldReward;
        public float SpinDuration => _spinDuration;
        public int SpinFullRotations => _spinFullRotations;
        public float SliceJitterDegrees => _sliceJitterDegrees;

        public WheelConfig WheelFor(ZoneKind kind)
        {
            switch (kind)
            {
                case ZoneKind.Safe: return _silverWheel;
                case ZoneKind.Super: return _goldenWheel;
                default: return _bronzeWheel;
            }
        }

#if UNITY_EDITOR
        /// <summary>Used by the data generator and edit-mode tests only.</summary>
        public void SetEditorData(
            WheelConfig bronze,
            WheelConfig silver,
            WheelConfig golden,
            RewardDefinition goldReward)
        {
            _bronzeWheel = bronze;
            _silverWheel = silver;
            _goldenWheel = golden;
            _goldReward = goldReward;
        }
#endif
    }
}
