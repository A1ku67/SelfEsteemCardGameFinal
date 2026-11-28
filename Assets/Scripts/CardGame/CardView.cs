using UnityEngine;
using UnityEngine.UI;
using static SelfEsteem.UIHelpers;

namespace SelfEsteem
{
    /// <summary>
    /// Draws one card in your hand.
    ///
    ///  ┌──────────────────┐
    ///  │(1)   Title       │
    ///  │ ┌──────────────┐ │
    ///  │ │   PICTURE    │ │  <- PNG from Assets/Resources/CardArt/<ArtName>.png
    ///  │ └──────────────┘ │     (shows a placeholder box until you add one)
    ///  │   rules text     │
    ///  │   flavor text    │
    ///  └──────────────────┘
    /// </summary>
    public static class CardView
    {
        // Card size and picture size in pixels. Change these to resize cards.
        public static readonly Vector2 CardSize = new Vector2(250, 360);
        public static readonly Vector2 ArtSize = new Vector2(220, 150);

        static readonly Color PlaceholderColor = new Color(0, 0, 0, 0.15f);
        static readonly Vector2 Top = new Vector2(0.5f, 1);
        static readonly Vector2 Bottom = new Vector2(0.5f, 0);

        public static void Create(Transform parent, CardData card, GameManager game)
        {
            bool playable = game.CanPlay(card);

            // Card background
            var cardRect = Box(parent, card.Title, card.Color);
            cardRect.sizeDelta = CardSize;
            cardRect.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(5, -5);
            cardRect.gameObject.AddComponent<CanvasGroup>().alpha = playable ? 1f : 0.45f; // fade cards you can't afford

            // Clicking the card plays it
            var button = cardRect.gameObject.AddComponent<Button>();
            button.interactable = playable;
            button.onClick.AddListener(() => game.Play(card));
            if (playable) cardRect.gameObject.AddComponent<CardHover>();

            // Energy cost (top-left circle)
            var cost = Box(cardRect, "Cost", TextDark);
            Place(cost, new Vector2(0, 1), new Vector2(8, -8), new Vector2(46, 46));
            Stretch(Label(cost, card.Cost.ToString(), 30, TextAnchor.MiddleCenter, Gold, FontStyle.Bold).rectTransform);

            // Title
            var title = Label(cardRect, card.Title, 24, TextAnchor.MiddleCenter, TextDark, FontStyle.Bold);
            PlaceWide(title.rectTransform, 1, new Vector2(18, -8), new Vector2(-70, 50));

            // Picture
            CreateArt(cardRect, card);

            // Rules text
            var rules = Label(cardRect, card.RulesText(), 21, TextAnchor.MiddleCenter, TextDark);
            Place(rules.rectTransform, Top, new Vector2(0, -218), new Vector2(CardSize.x - 24, 80));

            // Flavor text
            var flavor = Label(cardRect, card.Flavor, 17, TextAnchor.LowerCenter,
                               new Color(TextDark.r, TextDark.g, TextDark.b, 0.7f), FontStyle.Italic);
            Place(flavor.rectTransform, Bottom, new Vector2(0, 12), new Vector2(CardSize.x - 24, 50));
        }

        static void CreateArt(RectTransform cardRect, CardData card)
        {
            var artRect = Box(cardRect, "Art", PlaceholderColor);
            Place(artRect, Top, new Vector2(0, -62), ArtSize);
            var image = artRect.GetComponent<Image>();
            image.raycastTarget = false;

            Sprite sprite = LoadArt(card.ArtName);
            if (sprite != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
                image.preserveAspect = true;
            }
            else
            {
                // PLACEHOLDER: shown until the PNG exists.
                Stretch(Label(artRect, $"Image goes here\n<size=14>CardArt/{card.ArtName}.png</size>", 18,
                              TextAnchor.MiddleCenter, new Color(TextDark.r, TextDark.g, TextDark.b, 0.6f)).rectTransform);
            }
        }

        /// <summary>Loads Assets/Resources/CardArt/&lt;name&gt;.png. Returns null if it isn't there yet.</summary>
        static Sprite LoadArt(string artName)
        {
            if (string.IsNullOrEmpty(artName)) return null;
            return Resources.Load<Sprite>($"{GameSettings.CardArtFolder}/{artName}");
        }
    }
}
