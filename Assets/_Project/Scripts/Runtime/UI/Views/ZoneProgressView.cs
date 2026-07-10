using System;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// Horizontal zone map. A fixed pool of chips is re-bound around the current
    /// zone (object pooling: no allocation while progressing), and the content
    /// strip slides one step on each advance.
    /// </summary>
    public sealed class ZoneProgressView : UIView
    {
        [AutoBind(UiNames.TransformZonesContent)]
        [SerializeField] private RectTransform _content;

        [SerializeField] private ZoneChipView _chipPrefab;
        [SerializeField] private float _chipSpacing = 108f;
        [SerializeField] private int _poolSize = 15;

        private readonly List<ZoneChipView> _chips = new List<ZoneChipView>();
        private int _lastRenderedZone = -1;
        private Tween _slideTween;

        public void Render(int currentZone, Func<int, ZoneKind> kindOf)
        {
            EnsurePool();

            int windowStart = Mathf.Max(GameSession.FirstZone, currentZone - _poolSize / 2);
            for (int i = 0; i < _chips.Count; i++)
            {
                int zone = windowStart + i;
                ZoneChipView chip = _chips[i];
                chip.Rect.anchoredPosition = new Vector2(zone * _chipSpacing, 0f);
                chip.Bind(zone, kindOf(zone), zone == currentZone, zone < currentZone);
            }

            float targetX = -currentZone * _chipSpacing;
            bool slide = _lastRenderedZone >= 0 && currentZone == _lastRenderedZone + 1;

            _slideTween?.Kill();
            if (slide)
            {
                _slideTween = DOTween
                    .To(() => _content.anchoredPosition.x,
                        x => _content.anchoredPosition = new Vector2(x, 0f),
                        targetX, 0.35f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject);
            }
            else
            {
                _content.anchoredPosition = new Vector2(targetX, 0f);
            }

            _lastRenderedZone = currentZone;
        }

        private void EnsurePool()
        {
            while (_chips.Count < _poolSize)
                _chips.Add(Instantiate(_chipPrefab, _content));
        }
    }
}
