using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// THE CARDS. There are 5 different cards. Whenever you draw, one of these is picked
    /// at random, so you can get the same card more than once.
    ///
    /// To add a card: copy one of the blocks below, change the values, and it's in the game.
    /// To add its picture: put a PNG named after ArtName into Assets/Resources/CardArt/.
    /// </summary>
    public static class CardLibrary
    {
        public static readonly CardData[] AllCards =
        {
            new CardData
            {
                Title = "Worth",
                Flavor = "You matter, just as you are.",
                ArtName = "Worth",
                Color = new Color(0.99f, 0.84f, 0.45f), // yellow
                Cost = 1,
                Esteem = 2,
            },
            new CardData
            {
                Title = "Virtue",
                Flavor = "Remember the good in you.",
                ArtName = "Virtue",
                Color = new Color(0.52f, 0.72f, 0.98f), // blue
                Cost = 1,
                Reduce = 3,
            },
            new CardData
            {
                Title = "Love",
                Flavor = "You don't have to carry it alone.",
                ArtName = "Love",
                Color = new Color(0.55f, 0.85f, 0.60f), // green
                Cost = 2,
                Reduce = 2,
                Draw = 2,
            },
            new CardData
            {
                Title = "Patience",
                Flavor = "Growth takes time.",
                ArtName = "Patience",
                Color = new Color(0.97f, 0.63f, 0.75f), // pink
                Cost = 1,
                Resilience = 3,
            },
            new CardData
            {
                Title = "Determination",
                Flavor = "The critic doesn't get the final word.",
                ArtName = "Determination",
                Color = new Color(0.74f, 0.60f, 0.96f), // purple
                Cost = 2,
                Silence = true,
            },
        };

        /// <summary>Picks a random card. Duplicates are allowed.</summary>
        public static CardData RandomCard()
        {
            return AllCards[Random.Range(0, AllCards.Length)].Copy();
        }
    }
}
