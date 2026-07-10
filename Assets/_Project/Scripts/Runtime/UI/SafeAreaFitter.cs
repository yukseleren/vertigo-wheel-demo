using UnityEngine;

namespace WheelGame.UI
{
    /// <summary>
    /// Shrinks its RectTransform to the device safe area so notches and rounded
    /// corners (common on 20:9 phones) never cover interactive UI.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private Rect _appliedArea = Rect.zero;

        private void Awake()
        {
            _rectTransform = (RectTransform)transform;
            Apply();
        }

        private void Update()
        {
            // Cheap Rect compare per frame; handles rotation / split-screen changes.
            if (Screen.safeArea != _appliedArea)
                Apply();
        }

        private void Apply()
        {
            Rect safeArea = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            Vector2 min = safeArea.position;
            Vector2 max = safeArea.position + safeArea.size;
            min.x /= Screen.width;
            min.y /= Screen.height;
            max.x /= Screen.width;
            max.y /= Screen.height;

            _rectTransform.anchorMin = min;
            _rectTransform.anchorMax = max;
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;

            _appliedArea = safeArea;
        }
    }
}
