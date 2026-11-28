using System.Collections.Generic;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>One card's stats.</summary>
    [System.Serializable]
    public class CardData
    {
        // --- What the card looks like ---
        public string Title;     // name shown above the card when you hover
        public string ArtName;   // picture file name (no ".png") in Assets/Resources/CardArt/ - it fills the whole card

        // --- What it costs ---
        public int Cost;         // energy needed to play it

        // --- What it does ---
        public int Esteem;       // gain this much Self-Esteem
        public int Block;        // block this much of the phone's attack this turn
        public bool BlockAll;    // block the phone's whole attack this turn
        public int Resilience;   // gain Resilience: blocks future damage and lasts until it's used up
        public int Draw;         // draw this many extra cards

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
