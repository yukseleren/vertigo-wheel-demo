using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>Top bar: persistent gold balance with a count-up on change.</summary>
    public sealed class HudView : UIView
    {
        [AutoBind(UiNames.TextHeaderGold)]
        [SerializeField] private TextMeshProUGUI _goldText;

        [AutoBind(UiNames.ImageHeaderGoldIcon)]
        [SerializeField] private Image _goldIcon;

        private long _displayedGold;
        private Tween _countTween;

        public void SetGold(long gold, bool animate)
        {
            _countTween?.Kill();

            if (!animate)
            {
                _displayedGold = gold;
                _goldText.text = AmountFormatter.Format(gold);
                return;
            }

            long from = _displayedGold;
            _countTween = DOTween
                .To(() => (float)from,
                    value =>
                    {
                        _displayedGold = (long)value;
                        _goldText.text = AmountFormatter.Format(_displayedGold);
                    },
                    gold, 0.45f)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    _displayedGold = gold;
                    _goldText.text = AmountFormatter.Format(gold);
                })
                .SetLink(gameObject);

            _goldIcon.rectTransform.DOKill(true);
            _goldIcon.rectTransform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 6, 0.7f).SetLink(gameObject);
        }
    }
}
