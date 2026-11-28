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
                Cost = 1,
                Esteem = 2,
            },
            new CardData
            {
                Title = "Virtue",
                Flavor = "Remember the good in you.",
                ArtName = "Virtue",
                Cost = 1,
                Reduce = 3,
            },
            new CardData
            {
                Title = "Love",
                Flavor = "You don't have to carry it alone.",
                ArtName = "Love",
                Cost = 2,
                Reduce = 2,
                Draw = 2,
            },
            new CardData
            {
                Title = "Patience",
                Flavor = "Growth takes time.",
                ArtName = "Patience",
                Cost = 1,
                Resilience = 3,
            },
            new CardData
            {
                Title = "Overcome",
                Flavor = "Your phone doesn't get the final word.",
                ArtName = "Overcome",
                Cost = 2,
                Silence = true,
                Esteem = 1,
            },
        };

        /// <summary>Picks a random card. Duplicates are allowed.</summary>
        public static CardData RandomCard()
        {
            return AllCards[Random.Range(0, AllCards.Length)].Copy();
        }
    }
}
