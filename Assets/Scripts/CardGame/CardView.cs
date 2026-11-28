using UnityEngine;
using UnityEngine.UI;
using static SelfEsteem.UIHelpers;

namespace SelfEsteem
{
    /// <summary>
    /// Draws one card in your hand.
    ///
    ///   ┌────────────────┐
    ///   │ Title          │  <- info box: only shows while the mouse is over the card
    ///   │ Cost / rules   │
    ///   └────────────────┘
    ///   ┌──────────┐
    ///   │          │
    ///   │ PICTURE  │  <- the whole card is the PNG from Assets/Resources/CardArt/<ArtName>.png
    ///   │          │     (plain white until that PNG exists)
    ///   └──────────┘
    /// </summary>
    public static class CardView
    {
        // Card size on screen. The art is 52x65 pixels, so this is exactly 5x bigger.
        public static readonly Vector2 CardSize = new Vector2(260, 325);

        // Info box above the card
        const float InfoWidth = 300;
        const float InfoGap = 14; // space between the card and the info box
        static readonly Color InfoBackground = new Color(0.08f, 0.08f, 0.14f, 0.95f);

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
            var info = Box(cardRect, "Info", InfoBackground);
            info.anchorMin = info.anchorMax = new Vector2(0.5f, 1); // sits on top of the card...
            info.pivot = new Vector2(0.5f, 0);                      // ...growing upwards
            info.anchoredPosition = new Vector2(0, InfoGap);
            info.sizeDelta = new Vector2(InfoWidth, 0);
            info.gameObject.AddComponent<Outline>().effectColor = new Color(1, 1, 1, 0.25f);

            // The box ignores the card's fade and never blocks the mouse
            var group = info.gameObject.AddComponent<CanvasGroup>();
            group.ignoreParentGroups = true;
            group.blocksRaycasts = false;
            group.interactable = false;

            // Stack the text lines and size the box to fit them
            var stack = info.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.padding = new RectOffset(16, 16, 12, 14);
            stack.spacing = 6;
            stack.childAlignment = TextAnchor.UpperCenter;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = true;
            stack.childForceExpandHeight = false;
            info.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            Label(info, card.Title, 28, TextAnchor.MiddleCenter, Gold, FontStyle.Bold);

            string costLine = card.Cost == 1 ? "Cost: 1 Energy" : $"Cost: {card.Cost} Energy";
            if (!playable) costLine += "  <color=#ff9999>(not enough)</color>";
            Label(info, costLine, 20, TextAnchor.MiddleCenter, new Color(0.8f, 0.82f, 0.9f));

            Label(info, card.RulesText(), 22, TextAnchor.MiddleCenter, TextLight);
            Label(info, card.Flavor, 18, TextAnchor.MiddleCenter, new Color(0.75f, 0.77f, 0.86f), FontStyle.Italic);

            info.gameObject.SetActive(false); // hidden until you hover
            return info.gameObject;
        }

        /// <summary>Loads Assets/Resources/CardArt/&lt;name&gt;.png. Returns null if it isn't there yet.</summary>
        static Sprite LoadArt(string artName)
        {
            if (string.IsNullOrEmpty(artName)) return null;
            var sprite = Resources.Load<Sprite>($"{GameSettings.CardArtFolder}/{artName}");
            if (sprite != null) sprite.texture.filterMode = FilterMode.Point; // keep pixel art sharp
            return sprite;
        }
    }
}
