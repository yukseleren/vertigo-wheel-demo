using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// Bottom action bar. The leave button only exists while leaving is legal
    /// (idle wheel + safe/super zone), so the rule is visible at a glance.
    /// </summary>
    public sealed class ActionsView : UIView
    {
        [AutoBind(UiNames.ButtonActionsLeave)]
        [SerializeField] private Button _leaveButton;

        public event Action LeaveClicked;

        private void Awake()
        {
            // Listener added in code by design: no Inspector OnClick references.
            _leaveButton.onClick.AddListener(HandleLeaveClicked);
        }

        private void OnDestroy() => _leaveButton.onClick.RemoveListener(HandleLeaveClicked);

        private void HandleLeaveClicked() => LeaveClicked?.Invoke();

        public void SetLeaveAvailable(bool available)
        {
            Transform buttonTransform = _leaveButton.transform;
            buttonTransform.DOKill();

            if (available && !_leaveButton.gameObject.activeSelf)
            {
                _leaveButton.gameObject.SetActive(true);
                buttonTransform.localScale = Vector3.one * 0.8f;
                buttonTransform.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
            }
            else if (!available)
            {
                buttonTransform.localScale = Vector3.one;
                _leaveButton.gameObject.SetActive(false);
            }
        }
    }
}
