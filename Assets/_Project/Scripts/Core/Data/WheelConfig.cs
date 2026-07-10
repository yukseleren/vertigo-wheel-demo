using System.Collections.Generic;
using UnityEngine;

namespace WheelGame.Core.Data
{
    /// <summary>
    /// Everything that defines one wheel tier (bronze/silver/golden):
    /// its look and, most importantly, its editable slice content.
    /// </summary>
    [CreateAssetMenu(fileName = "wheel_", menuName = "Wheel Game/Wheel Config")]
    public sealed class WheelConfig : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private ZoneKind _intendedKind;
        [SerializeField] private string _displayTitle;
        [SerializeField] private Color _titleColor = Color.white;

        [Header("Visuals")]
        [SerializeField] private Sprite _baseSprite;
        [SerializeField] private Sprite _indicatorSprite;

        [Header("Content (editable per slice)")]
        [SerializeField] private List<WheelSliceEntry> _slices = new List<WheelSliceEntry>();

        public ZoneKind IntendedKind => _intendedKind;
        public string DisplayTitle => _displayTitle;
        public Color TitleColor => _titleColor;
        public Sprite BaseSprite => _baseSprite;
        public Sprite IndicatorSprite => _indicatorSprite;
        public IReadOnlyList<WheelSliceEntry> Slices => _slices;

        public bool ContainsBomb()
        {
            foreach (WheelSliceEntry slice in _slices)
            {
                if (slice.Reward != null && slice.Reward.IsBomb)
                    return true;
            }
            return false;
        }

        private void OnValidate()
        {
            // The provided cylinder art has exactly 8 chambers.
            if (_slices.Count != 0 && _slices.Count != 8)
                Debug.LogWarning($"[{name}] has {_slices.Count} slices; the cylinder art expects 8.", this);

            bool bombExpected = _intendedKind == ZoneKind.Normal;
            if (_slices.Count != 0 && ContainsBomb() != bombExpected)
            {
                Debug.LogWarning(bombExpected
                    ? $"[{name}] is a Normal-zone wheel but has no bomb slice."
                    : $"[{name}] is a risk-free wheel but contains a bomb slice.", this);
            }

            for (int i = 0; i < _slices.Count; i++)
            {
                WheelSliceEntry slice = _slices[i];
                if (slice.Reward == null)
                    Debug.LogWarning($"[{name}] slice {i} has no reward assigned.", this);
                else if (!slice.Reward.IsBomb && slice.BaseAmount <= 0 && slice.AmountPerZone <= 0)
                    Debug.LogWarning($"[{name}] slice {i} ({slice.Reward.name}) would always resolve to amount 0.", this);
            }
        }

#if UNITY_EDITOR
        /// <summary>Used by the data generator and edit-mode tests only.</summary>
        public void SetEditorData(
            ZoneKind intendedKind,
            string displayTitle,
            Color titleColor,
            Sprite baseSprite,
            Sprite indicatorSprite,
            List<WheelSliceEntry> slices)
        {
            _intendedKind = intendedKind;
            _displayTitle = displayTitle;
            _titleColor = titleColor;
            _baseSprite = baseSprite;
            _indicatorSprite = indicatorSprite;
            _slices = slices;
        }
#endif
    }
}
