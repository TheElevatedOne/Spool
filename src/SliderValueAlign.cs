using UnityEngine;
using UnityEngine.UI;

namespace Spool
{
    /// <summary>
    /// Keeps a slider's value text left-aligned just right of the slider bar, so long values ("33% 60°") grow away from
    /// the bar instead of into it. Re-placed every frame while visible; layout can move the row.
    /// </summary>
    internal class SliderValueAlign : MonoBehaviour
    {
        private const float Gap = 10f;
        private Text text;
        private RectTransform bar;

        private void Awake()
        {
            text = GetComponent<Text>();
            Slider slider = GetComponentInParent<Slider>();
            if (!slider)
                slider = transform.parent ? transform.parent.GetComponentInChildren<Slider>(true) : null;
            bar = slider ? (RectTransform)slider.transform : null;
        }

        private void LateUpdate()
        {
            if (!text || !bar)
                return;
            var rt = text.rectTransform;
            var parent = (RectTransform)rt.parent;
            var corners = new Vector3[4];
            bar.GetWorldCorners(corners);
            float barRight = parent.InverseTransformPoint(corners[2]).x;
            text.alignment = TextAnchor.MiddleLeft;
            // Left edge of the text rect = bar's right edge + gap.
            float left = barRight + Gap;
            float width = rt.rect.width;
            float anchorX = Mathf.Lerp(parent.rect.xMin, parent.rect.xMax, rt.anchorMin.x);
            rt.anchoredPosition = new Vector2(left + width * rt.pivot.x - anchorX, rt.anchoredPosition.y);
        }
    }
}
