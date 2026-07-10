using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>Compact icon + amount entry, reused by the collected panel and the cash-out popup.</summary>
    public sealed class RewardRowView : UIView
    {
        [AutoBind(UiNames.ImageRewardIcon)]
        [SerializeField] private Image _icon;

        [AutoBind(UiNames.TextRewardAmount)]
        [SerializeField] private TextMeshProUGUI _amountText;

        public void Bind(RewardStack stack)
        {
            _icon.sprite = stack.Definition.Icon;
            _icon.preserveAspect = true; // brief: never stretch source art
            _amountText.text = "x" + AmountFormatter.Format(stack.Amount);
        }
    }
}
