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
