using Silksong.ModMenu.Elements;
using UnityEngine;
using UnityEngine.UI;

namespace Spool
{
    /// <summary>
    /// Picture of the pogo zone next to the Pogo Angle slider: the stick's circle, with the part that pogos filled in.
    /// Shown while the slider is selected (like a description) and redrawn whenever the value changes.
    /// It sits on the menu's root canvas, left of the option list, so the scroll pane's mask does not cut it off.
    /// </summary>
    internal class PogoPreview : MonoBehaviour
    {
        private const int Size = 256;
        private const float DisplaySize = 230f;

        private static readonly Color Ink = new Color(0.95f, 0.92f, 0.86f, 1f);

        private SelectableElement element;
        private RawImage image;
        private Texture2D texture;
        private float drawn = float.NaN;

        internal static void Attach(MenuElement element)
        {
            if (element is not SelectableElement selectable)
                return;
            var preview = element.Container.AddComponent<PogoPreview>();
            preview.element = selectable;
        }

        private void LateUpdate()
        {
            bool show = element != null && element.IsSelected && element.Container.activeInHierarchy;
            if (!show)
            {
                if (image)
                    image.enabled = false;
                return;
            }
            if (!image && !Create())
                return;

            float value = Settings.PogoAngle.Value;
            if (!Mathf.Approximately(value, drawn))
                Draw(value);

            // Left of the list, level with the slider.
            var canvasRect = (RectTransform)image.canvas.transform;
            Vector3 local = canvasRect.InverseTransformPoint(element.Container.transform.position);
            float half = canvasRect.rect.height / 2f - DisplaySize / 2f - 20f;
            image.rectTransform.anchoredPosition = new Vector2(-canvasRect.rect.width * 0.33f, Mathf.Clamp(local.y, -half, half));
            image.color = new Color(1f, 1f, 1f, Alpha());
            image.enabled = true;
        }

        /// <summary>Follow the menu's own fade so the picture does not linger while screens change.</summary>
        private float Alpha()
        {
            float alpha = 1f;
            foreach (CanvasGroup group in element.Container.GetComponentsInParent<CanvasGroup>())
                alpha *= group.ignoreParentGroups ? 1f : group.alpha;
            return alpha;
        }

        private bool Create()
        {
            Canvas canvas = element.Container.GetComponentInParent<Canvas>();
            if (!canvas)
                return false;
            canvas = canvas.rootCanvas;
            var go = new GameObject("Spool Pogo Preview", typeof(RectTransform), typeof(RawImage));
            go.layer = element.Container.layer;
            go.transform.SetParent(canvas.transform, false);
            go.transform.SetAsLastSibling();
            image = go.GetComponent<RawImage>();
            image.raycastTarget = false;
            var rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(DisplaySize, DisplaySize);
            texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            image.texture = texture;
            return true;
        }

        private void OnDestroy()
        {
            if (image)
                Destroy(image.gameObject);
            if (texture)
                Destroy(texture);
        }

        /// <summary>
        /// Soft-edged drawing from distances: faint cross, filled zone, the zone's two edges, dashed marks at the
        /// game's own 60° for reference, and the stick's circle.
        /// </summary>
        private void Draw(float value)
        {
            drawn = value;
            float zone = WidePogo.ZoneDegrees(value);
            float vanilla = WidePogo.ZoneDegrees(WidePogo.Vanilla);
            float c = (Size - 1) / 2f;
            float radius = c - 6f;
            var pixels = new Color32[Size * Size];
            Vector2 edgeL = Direction(-zone), edgeR = Direction(zone);
            Vector2 vanL = Direction(-vanilla), vanR = Direction(vanilla);

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    var p = new Vector2(x - c, y - c);
                    float r = p.magnitude;
                    float a = 0f;

                    if (r <= radius + 1f)
                    {
                        // Cross through the centre.
                        a = Mathf.Max(a, 0.22f * Line(Mathf.Abs(p.x), 1f) * Inside(r, radius));
                        a = Mathf.Max(a, 0.22f * Line(Mathf.Abs(p.y), 1f) * Inside(r, radius));

                        // Filled zone: angle from straight down (texture y grows upwards).
                        float fromDown = Vector2.Angle(Vector2.down, p);
                        float fill = Mathf.Clamp01((zone - fromDown) * 0.8f + 0.5f) * Inside(r, radius);
                        if (p.y > 0f)
                            fill = 0f;
                        a = Mathf.Max(a, 0.38f * fill);

                        // Zone edges, and the game's own angle as a dashed reference.
                        a = Mathf.Max(a, 0.95f * Segment(p, edgeL, radius, 1.4f));
                        a = Mathf.Max(a, 0.95f * Segment(p, edgeR, radius, 1.4f));
                        if (Mathf.Abs(zone - vanilla) > 1f && Mathf.Repeat(r, 14f) < 7f)
                        {
                            a = Mathf.Max(a, 0.45f * Segment(p, vanL, radius, 1f));
                            a = Mathf.Max(a, 0.45f * Segment(p, vanR, radius, 1f));
                        }
                    }

                    // Stick circle.
                    a = Mathf.Max(a, Line(Mathf.Abs(r - radius), 2f));
                    pixels[y * Size + x] = new Color(Ink.r, Ink.g, Ink.b, a);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }

        /// <summary>Unit vector at this many degrees from straight down, positive towards the right.</summary>
        private static Vector2 Direction(float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad));
        }

        private static float Line(float distance, float halfWidth) => Mathf.Clamp01(halfWidth + 0.5f - distance);

        private static float Inside(float r, float radius) => Mathf.Clamp01(radius - r + 0.5f);

        private static float Segment(Vector2 p, Vector2 dir, float length, float halfWidth)
        {
            float t = Vector2.Dot(p, dir);
            if (t < 0f || t > length)
                return 0f;
            return Line((p - dir * t).magnitude, halfWidth);
        }
    }
}
