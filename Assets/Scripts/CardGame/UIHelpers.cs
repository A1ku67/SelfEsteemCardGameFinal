using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SelfEsteem
{
    /// <summary>Small shortcuts for making UI pieces in code. Used by GameUI and CardView.</summary>
    public static class UIHelpers
    {
        public static readonly Color TextLight = new Color(0.95f, 0.95f, 0.98f);
        public static readonly Color TextDark = new Color(0.12f, 0.12f, 0.18f);
        public static readonly Color Gold = new Color(0.99f, 0.78f, 0.40f);

        static Font font;
        static Font DefaultFont => font != null ? font : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        /// <summary>A coloured rectangle.</summary>
        public static RectTransform Box(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = color;
            return (RectTransform)go.transform;
        }

        /// <summary>A text label. It ignores clicks so the card/button underneath still gets them.</summary>
        public static Text Label(Transform parent, string content, int size, TextAnchor anchor, Color color,
                                 FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = DefaultFont;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = anchor;
            text.color = color;
            text.supportRichText = true;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>
        /// Pixel-style text (see PixelFont). scale = how big each font pixel is on screen.
        /// maxWidth = widest a line can be on screen before it wraps. Has a 1-pixel dark shadow so it
        /// stays readable on top of the background.
        /// </summary>
        public static RawImage PixelLabel(Transform parent, string content, int scale, Color color, float maxWidth)
        {
            var go = new GameObject("PixelText", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<RawImage>();
            image.color = color;
            image.raycastTarget = false;
            go.AddComponent<LayoutElement>(); // tells layout groups how big it is

            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.85f);
            shadow.effectDistance = new Vector2(scale, -scale);

            SetPixelText(image, content, scale, maxWidth);
            return image;
        }

        /// <summary>Changes the words on a PixelLabel (e.g. a number that goes up and down).</summary>
        public static void SetPixelText(RawImage label, string content, int scale, float maxWidth)
        {
            var texture = PixelFont.Render(content, Mathf.FloorToInt(maxWidth / scale));
            var size = new Vector2(texture.width, texture.height) * scale;

            label.texture = texture;
            label.rectTransform.sizeDelta = size;
            var layout = label.GetComponent<LayoutElement>();
            layout.preferredWidth = size.x;
            layout.preferredHeight = size.y;
        }

        /// <summary>A clickable button with a label.</summary>
        public static Button Button(Transform parent, string label, Color color, UnityAction onClick)
        {
            var rect = Box(parent, label, color);
            rect.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(4, -4);
            rect.gameObject.AddComponent<CardHover>();
            var button = rect.gameObject.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            Stretch(Label(rect, label, 34, TextAnchor.MiddleCenter, TextDark, FontStyle.Bold).rectTransform);
            return button;
        }

        /// <summary>
        /// A pixel-art button: coloured inside, a darker strip along the bottom for depth,
        /// a white pixel outline with rounded corners, and white pixel text.
        /// pixel = size of one "art pixel" on screen.
        /// </summary>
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

        /// <summary>
        /// Draws a white (or any colour) pixel outline around the inside edge of a rectangle.
        /// The 4 edges stop short of the corners, which gives a rounded pixel-art look.
        /// </summary>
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

        /// <summary>
        /// Positions a UI element. anchor = which point of the parent it sticks to (0,0 bottom-left, 1,1 top-right),
        /// position = offset from that point in pixels, size = width/height in pixels.
        /// </summary>
        public static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Like Place, but stretches across the full width of the parent. Width here is padding (negative = inset).</summary>
        public static void PlaceWide(RectTransform rect, float anchorY, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0, anchorY);
            rect.anchorMax = new Vector2(1, anchorY);
            rect.pivot = new Vector2(0.5f, anchorY);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Fills the whole parent.</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
