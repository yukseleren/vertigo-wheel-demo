using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;
using WheelGame.Core.Data;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// Renders the revolver-cylinder wheel and animates spins. Chamber 0 sits at
    /// 12 o'clock; chambers are placed clockwise, so rotating the rotator by
    /// +chamberAngle (counter-clockwise in Unity) brings a chamber under the
    /// indicator. All motion targets dedicated child transforms, never this root.
    /// </summary>
    public sealed class WheelView : UIView
    {
        [AutoBind(UiNames.TransformWheelPivot)]
        [SerializeField] private RectTransform _pivot;

        [AutoBind(UiNames.TransformWheelRotator)]
        [SerializeField] private RectTransform _rotator;

        [AutoBind(UiNames.ImageWheelBase)]
        [SerializeField] private Image _baseImage;

        [AutoBind(UiNames.TransformWheelSlices)]
        [SerializeField] private RectTransform _sliceContainer;

        [AutoBind(UiNames.ImageWheelIndicator)]
        [SerializeField] private Image _indicatorImage;

        [AutoBind(UiNames.ButtonWheelSpin)]
        [SerializeField] private Button _spinButton;

        [AutoBind(UiNames.TextWheelTitle)]
        [SerializeField] private TextMeshProUGUI _titleText;

        [SerializeField] private WheelSliceView _slicePrefab;

        [Tooltip("Distance from wheel center to each chamber center, in canvas units.")]
        [SerializeField] private float _sliceRadius = 291f;

        /// <summary>Keeps the landing point safely inside the winning slice's arc.</summary>
        private const float LandingSafetyMarginDegrees = 4f;

        private readonly List<WheelSliceView> _sliceViews = new List<WheelSliceView>();
        private int _sliceCount;

        public event Action SpinClicked;

        /// <summary>Where won rewards fly from (the indicator marks the winning chamber).</summary>
        public Vector3 IndicatorWorldPosition => _indicatorImage.transform.position;

        private void Awake()
        {
            // Listener added in code by design: no Inspector OnClick references.
            _spinButton.onClick.AddListener(HandleSpinClicked);
        }

        private void OnDestroy() => _spinButton.onClick.RemoveListener(HandleSpinClicked);

        private void HandleSpinClicked() => SpinClicked?.Invoke();

        public void SetStyle(WheelConfig config)
        {
            _baseImage.sprite = config.BaseSprite;
            _indicatorImage.sprite = config.IndicatorSprite;
            _titleText.text = config.DisplayTitle;
            _titleText.color = config.TitleColor;

            _pivot.DOKill();
            _pivot.localScale = Vector3.one * 0.94f;
            _pivot.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        public void SetSlices(IReadOnlyList<ResolvedSlice> slices)
        {
            _sliceCount = slices.Count;
            _rotator.DOKill();
            _rotator.localEulerAngles = Vector3.zero;

            EnsurePool(slices.Count);

            float angleStep = 360f / slices.Count;
            for (int i = 0; i < _sliceViews.Count; i++)
            {
                WheelSliceView view = _sliceViews[i];
                bool active = i < slices.Count;
                view.gameObject.SetActive(active);
                if (!active)
                    continue;

                float clockwiseAngle = i * angleStep;
                float radians = clockwiseAngle * Mathf.Deg2Rad;
                var rect = (RectTransform)view.transform;
                rect.anchoredPosition = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * _sliceRadius;
                rect.localEulerAngles = new Vector3(0f, 0f, -clockwiseAngle);
                view.Bind(slices[i]);
            }
        }

        public void SetSpinInteractable(bool interactable) => _spinButton.interactable = interactable;

        /// <summary>
        /// Animates to the pre-selected winning slice. Randomness (jitter) is decided
        /// by the caller so this view stays deterministic and dumb.
        /// </summary>
        public void PlaySpin(int sliceIndex, float jitterDegrees, float duration, int fullRotations, Action onComplete)
        {
            if (_sliceCount == 0)
                throw new InvalidOperationException("SetSlices must run before PlaySpin.");

            float angleStep = 360f / _sliceCount;
            float maxJitter = Mathf.Max(0f, angleStep * 0.5f - LandingSafetyMarginDegrees);
            float safeJitter = Mathf.Clamp(jitterDegrees, -maxJitter, maxJitter);
            float targetZ = fullRotations * 360f + sliceIndex * angleStep + safeJitter;

            _rotator.DOKill();
            _rotator.localEulerAngles = Vector3.zero;

            Sequence sequence = DOTween.Sequence().SetLink(gameObject);
            // Small wind-up in the opposite direction, then the long release.
            sequence.Append(_rotator
                .DOLocalRotate(new Vector3(0f, 0f, -18f), 0.28f)
                .SetEase(Ease.OutCubic));
            sequence.Append(_rotator
                .DOLocalRotate(new Vector3(0f, 0f, targetZ), duration, RotateMode.FastBeyond360)
                .SetEase(Ease.OutQuart));
            sequence.AppendCallback(PunchIndicator);
            sequence.OnComplete(() => onComplete?.Invoke());
        }

        public void PlayBombShake(Action onComplete)
        {
            _pivot.DOKill(true);
            _pivot.DOShakeRotation(0.7f, new Vector3(0f, 0f, 9f), 24, 90f)
                .SetLink(gameObject)
                .OnComplete(() => onComplete?.Invoke());
        }

        private void PunchIndicator()
        {
            _indicatorImage.rectTransform.DOKill(true);
            _indicatorImage.rectTransform
                .DOPunchScale(Vector3.one * 0.35f, 0.3f, 8, 0.8f)
                .SetLink(gameObject);
        }

        private void EnsurePool(int needed)
        {
            while (_sliceViews.Count < needed)
                _sliceViews.Add(Instantiate(_slicePrefab, _sliceContainer));
        }
    }
}
