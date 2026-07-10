using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Verifies the brief's UI rules on the open scene:
    /// no raycast targets outside interactive elements, no maskable graphics
    /// outside masks, sliced sprites where borders exist, no distorted images,
    /// and no Animator sitting on a panel root. Run before every submission.
    /// </summary>
    public static class UiHygieneAuditor
    {
        [MenuItem("Tools/Wheel Game/7. Audit UI Hygiene", priority = 7)]
        public static void Audit()
        {
            var report = new StringBuilder("[WheelGame] UI hygiene audit\n");
            int issues = 0;

            foreach (Graphic graphic in Object.FindObjectsOfType<Graphic>(true))
            {
                if (!graphic.gameObject.scene.IsValid())
                    continue;

                string path = Path(graphic.transform);

                bool interactive = graphic.GetComponentInParent<Selectable>(true) != null;
                bool isOverlay = graphic.gameObject.name == UI.UiNames.ImagePopupOverlay;
                if (graphic.raycastTarget && !interactive && !isOverlay)
                {
                    report.AppendLine($"  raycastTarget ON without a Selectable/overlay: {path}");
                    issues++;
                }

                // 'maskable' lives on MaskableGraphic (Image, TMP text), not on Graphic.
                if (graphic is MaskableGraphic maskableGraphic)
                {
                    bool underMask = graphic.GetComponentInParent<RectMask2D>(true) != null;
                    if (maskableGraphic.maskable && !underMask)
                    {
                        report.AppendLine($"  maskable ON outside any RectMask2D: {path}");
                        issues++;
                    }
                    else if (!maskableGraphic.maskable && underMask)
                    {
                        report.AppendLine($"  maskable OFF under a RectMask2D (will not clip): {path}");
                        issues++;
                    }
                }

                if (graphic is Image image && image.sprite != null)
                {
                    if (image.sprite.border != Vector4.zero && image.type != Image.Type.Sliced)
                    {
                        report.AppendLine($"  sprite has 9-slice borders but Image is not Sliced: {path}");
                        issues++;
                    }

                    if (image.type == Image.Type.Simple && !image.preserveAspect)
                    {
                        report.AppendLine($"  Simple image without preserveAspect (may stretch): {path}");
                        issues++;
                    }
                }

                if (graphic is TextMeshProUGUI == false && graphic is Text)
                {
                    report.AppendLine($"  legacy UI Text found (use TextMeshPro): {path}");
                    issues++;
                }
            }

            foreach (Animator animator in Object.FindObjectsOfType<Animator>(true))
            {
                if (animator.GetComponent<Canvas>() != null || animator.GetComponent<UI.UIView>() != null)
                {
                    report.AppendLine($"  Animator on a root/panel transform: {Path(animator.transform)}");
                    issues++;
                }
            }

            report.AppendLine(issues == 0 ? "  All checks passed." : $"  {issues} issue(s) found.");
            if (issues == 0)
                Debug.Log(report.ToString());
            else
                Debug.LogWarning(report.ToString());
        }

        private static string Path(Transform transform)
        {
            var builder = new StringBuilder(transform.name);
            for (Transform current = transform.parent; current != null; current = current.parent)
                builder.Insert(0, current.name + "/");
            return builder.ToString();
        }
    }
}
