using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// One-shot "reward flies into the collected panel" effect, spawned on the
    /// top-most FX layer so it renders above every panel.
    /// </summary>
    public sealed class RewardFlyer : UIView
    {
        [SerializeField] private float _flightDuration = 0.6f;
        [SerializeField] private float _iconSize = 150f;

        public void Fly(Sprite sprite, Vector3 fromWorldPosition, RectTransform target, Action onArrived)
        {
            if (sprite == null || target == null)
            {
                onArrived?.Invoke();
                return;
            }

            var flyerObject = new GameObject(UiNames.ImageFxReward, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)flyerObject.transform;
            rect.SetParent(transform, false);
            rect.sizeDelta = new Vector2(_iconSize, _iconSize);
            rect.position = fromWorldPosition;

            var image = flyerObject.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.maskable = false;

            Sequence sequence = DOTween.Sequence().SetLink(flyerObject);
            sequence.Append(rect.DOScale(1.25f, 0.15f).SetEase(Ease.OutQuad));
            sequence.Append(rect.DOMove(target.position, _flightDuration).SetEase(Ease.InCubic));
            sequence.Join(rect.DOScale(0.45f, _flightDuration).SetEase(Ease.InQuad));
            sequence.OnComplete(() =>
            {
                Destroy(flyerObject);
                onArrived?.Invoke();
            });
        }
    }
}
