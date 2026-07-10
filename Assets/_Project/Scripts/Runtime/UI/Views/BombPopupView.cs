using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// "A bomb exploded" decision popup: give up (lose the run) or pay gold to
    /// revive and continue from the next zone.
    /// </summary>
    public sealed class BombPopupView : PopupView
    {
        [AutoBind(UiNames.ButtonPopupBombGiveUp)]
        [SerializeField] private Button _giveUpButton;

        [AutoBind(UiNames.ButtonPopupBombRevive)]
        [SerializeField] private Button _reviveButton;

        [AutoBind(UiNames.TextPopupBombReviveCost)]
        [SerializeField] private TextMeshProUGUI _reviveCostText;

        [AutoBind(UiNames.TransformPopupBombVfx)]
        [SerializeField] private RectTransform _shineTransform;

        public event Action GiveUpClicked;
        public event Action ReviveClicked;

        private void Awake()
        {
            // Listeners added in code by design: no Inspector OnClick references.
            _giveUpButton.onClick.AddListener(HandleGiveUp);
            _reviveButton.onClick.AddListener(HandleRevive);
        }

        private void OnDestroy()
        {
            _giveUpButton.onClick.RemoveListener(HandleGiveUp);
            _reviveButton.onClick.RemoveListener(HandleRevive);
        }

        private void HandleGiveUp() => GiveUpClicked?.Invoke();
        private void HandleRevive() => ReviveClicked?.Invoke();

        public void Setup(long reviveCost, bool canAfford)
        {
            _reviveCostText.text = AmountFormatter.Format(reviveCost);
            _reviveButton.interactable = canAfford;
        }

        protected override void OnShown()
        {
            _shineTransform.DOKill();
            _shineTransform.localEulerAngles = Vector3.zero;
            _shineTransform
                .DOLocalRotate(new Vector3(0f, 0f, -360f), 9f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Incremental)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable);
        }
    }
}
