using System.Collections.Generic;
using UnityEngine;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>The always-visible "collected this run" panel (pooled rows).</summary>
    public sealed class RewardsPanelView : UIView
    {
        [AutoBind(UiNames.TransformCollectedContent)]
        [SerializeField] private RectTransform _content;

        [SerializeField] private RewardRowView _rowPrefab;

        private readonly List<RewardRowView> _rows = new List<RewardRowView>();

        /// <summary>Fly-to target for the reward pickup animation.</summary>
        public RectTransform FlyTarget => _content;

        public void Render(IReadOnlyList<RewardStack> stacks) =>
            RewardRowPool.Render(_rows, _rowPrefab, _content, stacks);
    }
}
