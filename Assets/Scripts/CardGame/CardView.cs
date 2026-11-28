using UnityEngine;
using UnityEngine.UI;
using static SelfEsteem.UIHelpers;

namespace SelfEsteem
{
    /// <summary>Draws a card in the hand.</summary>
    public static class CardView
    {
        // Card size (5x art)
        public static readonly Vector2 CardSize = new Vector2(260, 325);

        // Hover text
        const float InfoWidth = 320; // wrap width
        const float InfoGap = 16;    // gap above card
        const int TitleScale = 5;    // text sizes
        const int TextScale = 3;
        static readonly Color CostColor = new Color(1f, 0.85f, 0.4f);         // gold
        static readonly Color CantAffordColor = new Color(1f, 0.45f, 0.45f);  // red

        public static void Create(Transform parent, CardData card, GameManager game)
        {
            bool playable = game.CanPlay(card);

            // Card picture
            var cardRect = Box(parent, card.Title, Color.white);
            cardRect.sizeDelta = CardSize;
            cardRect.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(5, -5);

            Sprite art = LoadArt(card.ArtName);
            if (art != null) cardRect.GetComponent<Image>().sprite = art; // white if no art

            // Fade if unaffordable
            cardRect.gameObject.AddComponent<CanvasGroup>().alpha = playable ? 1f : 0.45f;

            // Click to play
            var button = cardRect.gameObject.AddComponent<Button>();
            button.interactable = playable;
            button.onClick.AddListener(() => game.Play(card));

            // Hover info
            var hover = cardRect.gameObject.AddComponent<CardHover>();
            hover.Info = CreateInfoBox(cardRect, card, playable);
        }

        static GameObject CreateInfoBox(RectTransform cardRect, CardData card, bool playable)
        {
            // Text holder
            var info = new GameObject("Info", typeof(RectTransform)).GetComponent<RectTransform>();
            info.SetParent(cardRect, false);
            info.anchorMin = info.anchorMax = new Vector2(0.5f, 1); // above card
            info.pivot = new Vector2(0.5f, 0);                      // grows up
            info.anchoredPosition = new Vector2(0, InfoGap);
            info.sizeDelta = new Vector2(InfoWidth, 0);

            // No fade, no clicks
            var group = info.gameObject.AddComponent<CanvasGroup>();
            group.ignoreParentGroups = true;
            group.blocksRaycasts = false;
            group.interactable = false;

            // Stack lines
            var stack = info.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.spacing = 10;
            stack.childAlignment = TextAnchor.LowerCenter;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = stack.childForceExpandHeight = false;
            info.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Name, cost, effect
            PixelLabel(info, card.Title, TitleScale, Color.white, InfoWidth, outline: true);
            string cost = card.Cost == 0 ? "Free" : $"{card.Cost} Energy";
            PixelLabel(info, cost, TextScale, playable ? CostColor : CantAffordColor, InfoWidth, outline: true);
            PixelLabel(info, card.RulesText(), TextScale, Color.white, InfoWidth, outline: true);

            info.gameObject.SetActive(false); // hidden
            return info.gameObject;
        }

        /// <summary>Loads card art.</summary>
        static Sprite LoadArt(string artName)
        {
            if (string.IsNullOrEmpty(artName)) return null;
            var sprite = Resources.Load<Sprite>($"{GameSettings.CardArtFolder}/{artName}");
            if (sprite != null) sprite.texture.filterMode = FilterMode.Point; // sharp pixels
            return sprite;
        }
    }
}
