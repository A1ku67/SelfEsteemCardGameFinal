using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SelfEsteem
{
    /// <summary>UI shortcuts.</summary>
    public static class UIHelpers
    {
        public static readonly Color Gold = new Color(0.99f, 0.78f, 0.40f);

        /// <summary>Coloured box.</summary>
        public static RectTransform Box(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = color;
            return (RectTransform)go.transform;
        }

        /// <summary>Pixel text label.</summary>
        public static RawImage PixelLabel(Transform parent, string content, int scale, Color color, float maxWidth,
                                          bool outline = false, bool leftAlign = false)
        {
            var go = new GameObject("PixelText", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<RawImage>();
            image.color = color; // tints the letters; the black outline stays black
            image.raycastTarget = false;
            go.AddComponent<LayoutElement>(); // tells layout groups how big it is

            if (!outline)
            {
                var shadow = go.AddComponent<Shadow>();
                shadow.effectColor = new Color(0, 0, 0, 0.85f);
                shadow.effectDistance = new Vector2(scale, -scale);
            }

            SetPixelText(image, content, scale, maxWidth, outline, leftAlign);
            return image;
        }

        /// <summary>Changes pixel text.</summary>
        public static void SetPixelText(RawImage label, string content, int scale, float maxWidth,
                                        bool outline = false, bool leftAlign = false)
        {
            ShowPixelTexture(label, PixelFont.Render(content, PixelWidth(maxWidth, scale), outline, leftAlign), scale);
        }

        /// <summary>Screen to font pixels.</summary>
        public static int PixelWidth(float maxWidth, int scale) => Mathf.FloorToInt(maxWidth / scale);

        /// <summary>Shows pixel text.</summary>
        public static void ShowPixelTexture(RawImage label, Texture2D texture, int scale)
        {
            var size = new Vector2(texture.width, texture.height) * scale;
            label.texture = texture;
            label.rectTransform.sizeDelta = size;
            var layout = label.GetComponent<LayoutElement>();
            if (layout != null)
            {
                layout.preferredWidth = size.x;
                layout.preferredHeight = size.y;
            }
        }

        /// <summary>Pixel-art button.</summary>
        public static Button PixelButton(Transform parent, string label, Color color, UnityAction onClick,
                                         int pixel = 4, int textScale = 4)
        {
            var root = new GameObject(label, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);

            // Coloured inside, one pixel in from the outline
            var fill = Box(root, "Fill", color);
            Stretch(fill);
            fill.offsetMin = new Vector2(pixel, pixel);
            fill.offsetMax = new Vector2(-pixel, -pixel);

            // Darker strip along the bottom, so the button looks raised
            var shade = Box(fill, "Shade", Color.Lerp(color, Color.black, 0.35f));
            shade.anchorMin = Vector2.zero;
            shade.anchorMax = new Vector2(1, 0);
            shade.pivot = new Vector2(0.5f, 0);
            shade.offsetMin = Vector2.zero;
            shade.offsetMax = new Vector2(0, pixel * 2);

            PixelOutline(root, pixel, Color.white);

            // Label, nudged up a little so it sits above the dark strip
            var text = PixelLabel(root, label, textScale, Color.white, 2000);
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            text.rectTransform.anchoredPosition = new Vector2(0, pixel / 2f);

            root.gameObject.AddComponent<CardHover>(); // grows slightly on hover
            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = fill.GetComponent<Image>(); // darkens when you press it
            button.onClick.AddListener(onClick);
            return button;
        }

        /// <summary>Pixel outline with rounded corners.</summary>
        public static void PixelOutline(RectTransform target, int pixel, Color color)
        {
            Edge(target, pixel, color, new Vector2(0, 1), new Vector2(1, 1), new Vector2(pixel, -pixel), new Vector2(-pixel, 0)); // top
            Edge(target, pixel, color, new Vector2(0, 0), new Vector2(1, 0), new Vector2(pixel, 0), new Vector2(-pixel, pixel));  // bottom
            Edge(target, pixel, color, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, pixel), new Vector2(pixel, -pixel));  // left
            Edge(target, pixel, color, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-pixel, pixel), new Vector2(0, -pixel)); // right
        }

        static void Edge(RectTransform target, int pixel, Color color, Vector2 anchorMin, Vector2 anchorMax,
                         Vector2 offsetMin, Vector2 offsetMax)
        {
            var edge = Box(target, "Outline", color);
            edge.anchorMin = anchorMin;
            edge.anchorMax = anchorMax;
            edge.offsetMin = offsetMin;
            edge.offsetMax = offsetMax;
        }

        /// <summary>Sets anchor, position and size.</summary>
        public static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Place, full width.</summary>
        public static void PlaceWide(RectTransform rect, float anchorY, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0, anchorY);
            rect.anchorMax = new Vector2(1, anchorY);
            rect.pivot = new Vector2(0.5f, anchorY);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Fills the parent.</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
