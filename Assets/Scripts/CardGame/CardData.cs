using System.Text;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// Describes one card. Every effect is optional: leave it at 0 / false and the card
    /// just doesn't do that thing. A card can mix several effects.
    /// The actual cards are listed in CardLibrary.cs.
    /// </summary>
    [System.Serializable]
    public class CardData
    {
        // --- What the card looks like ---
        public string Title;     // name shown at the top of the card
        public string Flavor;    // small italic line at the bottom
        public string ArtName;   // image file name (no ".png") in Assets/Resources/CardArt/
        public Color Color;      // background colour of the card

        // --- What it costs ---
        public int Cost;         // energy needed to play it

        // --- What it does ---
        public int Esteem;       // gain this much Self-Esteem
        public int Reduce;       // weaken the critic's thought by this much
        public int Resilience;   // gain a shield that blocks damage and lasts between rounds
        public int Draw;         // draw this many extra cards
        public int Energy;       // gain this much energy this round
        public bool Silence;     // cancel the critic's thought completely

        /// <summary>Makes a separate copy, so two of the same card in your hand are two different objects.</summary>
        public CardData Copy() => (CardData)MemberwiseClone();

        /// <summary>The rules text printed on the card, built from the effects above.</summary>
        public string RulesText()
        {
            var text = new StringBuilder();
            if (Silence) text.AppendLine("Silence the thought completely.");
            if (Reduce > 0) text.AppendLine($"Weaken the thought by {Reduce}.");
            if (Esteem > 0) text.AppendLine($"+{Esteem} Self-Esteem.");
            if (Resilience > 0) text.AppendLine($"+{Resilience} Resilience.");
            if (Energy > 0) text.AppendLine($"+{Energy} Energy.");
            if (Draw > 0) text.AppendLine(Draw == 1 ? "Draw 1 card." : $"Draw {Draw} cards.");
            return text.ToString().TrimEnd();
        }
    }
}
