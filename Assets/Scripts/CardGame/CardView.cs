using UnityEngine;
using UnityEngine.UI;
using static SelfEsteem.UIHelpers;

namespace SelfEsteem
{
    /// <summary>Draws a card in the hand.</summary>
    public static class CardView
    {
        // Card size on screen. The art is 52x65 pixels, so this is exactly 5x bigger.
        public static readonly Vector2 CardSize = new Vector2(260, 325);

        // Info text above the card (white pixel text, no box)
        const float InfoWidth = 320; // lines wrap if they get wider than this
        const float InfoGap = 16;    // space between the card and the text
        const int TitleScale = 5;    // pixel text sizes
        const int TextScale = 3;
        static readonly Color CostColor = new Color(1f, 0.85f, 0.4f);         // gold
        static readonly Color CantAffordColor = new Color(1f, 0.45f, 0.45f);  // red

        public static void Create(Transform parent, CardData card, GameManager game)
        {
            bool playable = game.CanPlay(card);

            // --- Card body: the picture fills the whole card ---
            var cardRect = Box(parent, card.Title, Color.white);
            cardRect.sizeDelta = CardSize;
            cardRect.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(5, -5);

            Sprite art = LoadArt(card.ArtName);
            if (art != null) cardRect.GetComponent<Image>().sprite = art; // no picture yet = plain white card

            // Fade cards you can't afford
            cardRect.gameObject.AddComponent<CanvasGroup>().alpha = playable ? 1f : 0.45f;

            // Clicking the card plays it
            var button = cardRect.gameObject.AddComponent<Button>();
            button.interactable = playable;
            button.onClick.AddListener(() => game.Play(card));

            // --- Info box, shown on hover ---
            var hover = cardRect.gameObject.AddComponent<CardHover>();
            hover.Info = CreateInfoBox(cardRect, card, playable);
        }

        static GameObject CreateInfoBox(RectTransform cardRect, CardData card, bool playable)
        {
            // An invisible holder (no box) for the lines of white pixel text
            var info = new GameObject("Info", typeof(RectTransform)).GetComponent<RectTransform>();
            info.SetParent(cardRect, false);
            info.anchorMin = info.anchorMax = new Vector2(0.5f, 1); // sits on top of the card...
            info.pivot = new Vector2(0.5f, 0);                      // ...growing upwards
            info.anchoredPosition = new Vector2(0, InfoGap);
            info.sizeDelta = new Vector2(InfoWidth, 0);

            // The text ignores the card's fade and never blocks the mouse
            var group = info.gameObject.AddComponent<CanvasGroup>();
            group.ignoreParentGroups = true;
            group.blocksRaycasts = false;
            group.interactable = false;

            // Stack the lines on top of each other, centred, and size the holder to fit them
            var stack = info.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.spacing = 10;
            stack.childAlignment = TextAnchor.LowerCenter;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = stack.childForceExpandHeight = false;
            info.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Just three things: name, cost (red if you can't afford it), what it does
            PixelLabel(info, card.Title, TitleScale, Color.white, InfoWidth, outline: true);
            string cost = card.Cost == 0 ? "Free" : $"{card.Cost} Energy";
            PixelLabel(info, cost, TextScale, playable ? CostColor : CantAffordColor, InfoWidth, outline: true);
            PixelLabel(info, card.RulesText(), TextScale, Color.white, InfoWidth, outline: true);

            info.gameObject.SetActive(false); // hidden until you hover
            return info.gameObject;
        }

        /// <summary>Loads card art.</summary>
        static Sprite LoadArt(string artName)
        {
            if (string.IsNullOrEmpty(artName)) return null;
            var sprite = Resources.Load<Sprite>($"{GameSettings.CardArtFolder}/{artName}");
            if (sprite != null) sprite.texture.filterMode = FilterMode.Point; // keep pixel art sharp
            return sprite;
        }
    }
}
