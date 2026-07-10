using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>A single zone number tile inside the progress strip.</summary>
    public sealed class ZoneChipView : UIView
    {
        [AutoBind(UiNames.ImageZoneChip)]
        [SerializeField] private Image _background;

        [AutoBind(UiNames.TextZoneNumber)]
        [SerializeField] private TextMeshProUGUI _numberText;

        [Header("Sprites per zone kind (assigned by the scene generator)")]
        [SerializeField] private Sprite _normalSprite;
        [SerializeField] private Sprite _safeSprite;
        [SerializeField] private Sprite _superSprite;
        [SerializeField] private Sprite _currentNormalSprite;
        [SerializeField] private Sprite _currentSafeSprite;

        private static readonly Color PassedTint = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color PassedText = new Color(0.75f, 0.75f, 0.75f, 0.6f);

        public RectTransform Rect => (RectTransform)transform;

        public void Bind(int zoneIndex, ZoneKind kind, bool isCurrent, bool isPassed)
        {
            _background.sprite = SpriteFor(kind, isCurrent);
            _background.color = isPassed ? PassedTint : Color.white;

            _numberText.text = zoneIndex.ToString();
            _numberText.color = isPassed ? PassedText : Color.white;
            _numberText.fontStyle = isCurrent || kind != ZoneKind.Normal ? FontStyles.Bold : FontStyles.Normal;

            transform.DOKill();
            if (isCurrent)
            {
                transform.localScale = Vector3.one;
                transform.DOScale(1.18f, 0.25f).SetEase(Ease.OutBack).SetLink(gameObject);
            }
            else
            {
                transform.localScale = Vector3.one;
            }
        }

        private Sprite SpriteFor(ZoneKind kind, bool isCurrent)
        {
            switch (kind)
            {
                case ZoneKind.Super:
                    return _superSprite;
                case ZoneKind.Safe:
                    return isCurrent ? _currentSafeSprite : _safeSprite;
                default:
                    return isCurrent ? _currentNormalSprite : _normalSprite;
            }
        }

#if UNITY_EDITOR
        /// <summary>Used by the scene generator to assign the kind sprites on the prefab.</summary>
        public void SetEditorSprites(Sprite normal, Sprite safe, Sprite super, Sprite currentNormal, Sprite currentSafe)
        {
            _normalSprite = normal;
            _safeSprite = safe;
            _superSprite = super;
            _currentNormalSprite = currentNormal;
            _currentSafeSprite = currentSafe;
        }
#endif
    }
}
