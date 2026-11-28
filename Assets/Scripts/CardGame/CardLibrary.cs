using UnityEngine;

namespace SelfEsteem
{
    /// <summary>All 5 cards.</summary>
    public static class CardLibrary
    {
        public static readonly CardData[] AllCards =
        {
            new CardData
            {
                Title = "Worth",
                ArtName = "Worth",
                Cost = 1,
                Esteem = 2,       // grow your Self-Esteem
            },
            new CardData
            {
                Title = "Virtue",
                ArtName = "Virtue",
                Cost = 0,
                Block = 1,        // free, small block
            },
            new CardData
            {
                Title = "Love",
                ArtName = "Love",
                Cost = 1,
                Esteem = 1,
                Draw = 1,         // a little Self-Esteem and a new card
            },
            new CardData
            {
                Title = "Patience",
                ArtName = "Patience",
                Cost = 1,
                Resilience = 2,   // save up protection for later attacks
            },
            new CardData
            {
                Title = "Overcome",
                ArtName = "Overcome",
                Cost = 2,
                BlockAll = true,
                Esteem = 2,       // shut the phone down and feel good about it
            },
        };

        /// <summary>Random card.</summary>
        public static CardData RandomCard()
        {
            return AllCards[Random.Range(0, AllCards.Length)].Copy();
        }
    }
}
