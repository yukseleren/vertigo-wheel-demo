using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>Summary of the run's rewards, shown when the player leaves at a safe/super zone.</summary>
    public sealed class CashOutPopupView : PopupView
    {
        [AutoBind(UiNames.TransformPopupCashOutRewards)]
        [SerializeField] private RectTransform _rewardsContent;

        [AutoBind(UiNames.ButtonPopupCashOutCollect)]
        [SerializeField] private Button _collectButton;

        [SerializeField] private RewardRowView _rowPrefab;

        private readonly List<RewardRowView> _rows = new List<RewardRowView>();

        public event Action CollectClicked;

        private void Awake()
        {
            // Listener added in code by design: no Inspector OnClick references.
            _collectButton.onClick.AddListener(HandleCollect);
        }

        private void OnDestroy() => _collectButton.onClick.RemoveListener(HandleCollect);

        private void HandleCollect() => CollectClicked?.Invoke();

        public void Render(IReadOnlyList<RewardStack> stacks) =>
            RewardRowPool.Render(_rows, _rowPrefab, _rewardsContent, stacks);
    }
}
