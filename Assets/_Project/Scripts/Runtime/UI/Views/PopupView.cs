using System;
using DG.Tweening;
using UnityEngine;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// Base fade + scale popup. The root only toggles activity; all animation
    /// happens on the dedicated content child, per the "animators on separated
    /// transforms" rule. The overlay image (created by the scene generator) blocks
    /// input purely by existing in the hierarchy with raycastTarget enabled.
    /// </summary>
    public abstract class PopupView : UIView
    {
        [AutoBind(UiNames.TransformPopupContent)]
        [SerializeField] private RectTransform _content;

        [AutoBind(AutoBindScope.Self)]
        [SerializeField] private CanvasGroup _canvasGroup;

        public void Show()
        {
            gameObject.SetActive(true);

            _canvasGroup.DOKill();
            _content.DOKill();

            _canvasGroup.alpha = 0f;
            DOTween.To(() => _canvasGroup.alpha, a => _canvasGroup.alpha = a, 1f, 0.25f)
                .SetTarget(_canvasGroup)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);

            _content.localScale = Vector3.one * 0.85f;
            _content.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(gameObject);

            OnShown();
        }

        public void Hide(Action onHidden = null)
        {
            _canvasGroup.DOKill();
            _content.DOKill();

            _content.DOScale(0.9f, 0.18f).SetEase(Ease.InQuad).SetLink(gameObject);
            DOTween.To(() => _canvasGroup.alpha, a => _canvasGroup.alpha = a, 0f, 0.18f)
                .SetTarget(_canvasGroup)
                .SetEase(Ease.InQuad)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    OnHidden();
                    onHidden?.Invoke();
                });
        }

        protected virtual void OnShown() { }
        protected virtual void OnHidden() { }
    }
}
