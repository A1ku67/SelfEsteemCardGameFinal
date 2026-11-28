using System.Collections.Generic;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>One card's stats.</summary>
    [System.Serializable]
    public class CardData
    {
        // Looks
        public string Title;     // card name
        public string ArtName;   // picture in Resources/CardArt

        // Cost
        public int Cost;         // energy cost

        // Effects
        public int Esteem;       // + Self-Esteem
        public int Block;        // block damage
        public bool BlockAll;    // block all damage
        public int Resilience;   // + Resilience
        public int Draw;         // draw cards

        /// <summary>Copies the card.</summary>
        public CardData Copy() => (CardData)MemberwiseClone();

        /// <summary>Card effect text.</summary>
        public string RulesText()
        {
            var lines = new List<string>();
            if (BlockAll) lines.Add("Block all damage");
            if (Block > 0) lines.Add($"Block {Block} damage");
            if (Esteem > 0) lines.Add($"+{Esteem} Self-Esteem");
            if (Resilience > 0) lines.Add($"+{Resilience} Resilience");
            if (Draw > 0) lines.Add(Draw == 1 ? "Draw 1 card" : $"Draw {Draw} cards");
            return string.Join("\n", lines);
        }
    }
}
