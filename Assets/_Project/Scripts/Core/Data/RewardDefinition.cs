using UnityEngine;

namespace WheelGame.Core.Data
{
    /// <summary>
    /// One reward type (cash, gold, a grenade, a skin...). Designers create these
    /// as assets; the bomb is simply a definition with <see cref="IsBomb"/> ticked.
    /// </summary>
    [CreateAssetMenu(fileName = "reward_", menuName = "Wheel Game/Reward Definition")]
    public sealed class RewardDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField] private bool _isBomb;

        public string Id => _id;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public bool IsBomb => _isBomb;

#if UNITY_EDITOR
        /// <summary>Used by the data generator and edit-mode tests only.</summary>
        public void SetEditorData(string id, string displayName, Sprite icon, bool isBomb)
        {
            _id = id;
            _displayName = displayName;
            _icon = icon;
            _isBomb = isBomb;
        }
#endif
    }
}
