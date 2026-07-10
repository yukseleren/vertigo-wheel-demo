using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>One chamber of the wheel: reward icon plus scaled amount label.</summary>
    public sealed class WheelSliceView : UIView
    {
        [AutoBind(UiNames.ImageWheelSliceIcon)]
        [SerializeField] private Image _icon;

        [AutoBind(UiNames.TextWheelSliceAmount)]
        [SerializeField] private TextMeshProUGUI _amountText;

        public void Bind(ResolvedSlice slice)
        {
            _icon.sprite = slice.Definition != null ? slice.Definition.Icon : null;
            _icon.enabled = _icon.sprite != null;
            _icon.preserveAspect = true; // brief: never stretch source art

            bool showAmount = !slice.IsBomb && slice.Amount > 0;
            _amountText.gameObject.SetActive(showAmount);
            if (showAmount)
                _amountText.text = "x" + AmountFormatter.Format(slice.Amount);
        }
    }
}
