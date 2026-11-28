using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>One card the player can play. Effects are additive, so a card can combine several.</summary>
    [System.Serializable]
    public class CardData
    {
        public string Title;
        public string Flavor;
        public int Cost;
        public int Esteem;      // gain self-esteem
        public int Reduce;      // lower the current negative thought's intensity
        public int Resilience;  // shield that persists between rounds and absorbs damage
        public int Draw;        // draw extra cards
        public int Energy;      // gain energy this round
        public bool Silence;    // cancel the current negative thought entirely
        public Color Color;

        public CardData Clone() => (CardData)MemberwiseClone();

        public string RulesText()
        {
            var sb = new StringBuilder();
            if (Silence) sb.AppendLine("Silence the thought completely.");
            if (Reduce > 0) sb.AppendLine($"Weaken the thought by {Reduce}.");
            if (Esteem > 0) sb.AppendLine($"+{Esteem} Self-Esteem.");
            if (Resilience > 0) sb.AppendLine($"+{Resilience} Resilience.");
            if (Energy > 0) sb.AppendLine($"+{Energy} Energy.");
            if (Draw > 0) sb.AppendLine(Draw == 1 ? "Draw 1 card." : $"Draw {Draw} cards.");
            return sb.ToString().TrimEnd();
        }
    }

    /// <summary>A negative thought sent by the Inner Critic each round.</summary>
    public class ThoughtData
    {
        public string Text;
        public int Intensity;
    }

    public static class CardLibrary
    {
        static readonly Color Yellow = new Color(0.99f, 0.84f, 0.45f);
        static readonly Color Blue = new Color(0.52f, 0.72f, 0.98f);
        static readonly Color Green = new Color(0.55f, 0.85f, 0.60f);
        static readonly Color Teal = new Color(0.50f, 0.86f, 0.84f);
        static readonly Color Gold = new Color(0.98f, 0.70f, 0.35f);
        static readonly Color Pink = new Color(0.97f, 0.63f, 0.75f);
        static readonly Color Purple = new Color(0.74f, 0.60f, 0.96f);
        static readonly Color Lime = new Color(0.78f, 0.91f, 0.55f);
        static readonly Color Lavender = new Color(0.80f, 0.78f, 0.95f);

        public static List<CardData> StarterDeck()
        {
            var deck = new List<CardData>();
            Add(deck, 4, new CardData { Title = "I Am Enough", Flavor = "A kind word, to yourself.", Cost = 1, Esteem = 2, Color = Yellow });
            Add(deck, 4, new CardData { Title = "Reframe It", Flavor = "Is that really true?", Cost = 1, Reduce = 3, Color = Blue });
            Add(deck, 2, new CardData { Title = "Talk to a Friend", Flavor = "You don't have to carry it alone.", Cost = 2, Reduce = 2, Draw = 2, Color = Green });
            Add(deck, 2, new CardData { Title = "Deep Breath", Flavor = "In for four, out for six.", Cost = 0, Reduce = 1, Color = Teal });
            Add(deck, 2, new CardData { Title = "Celebrate a Win", Flavor = "Small steps still count.", Cost = 2, Esteem = 4, Color = Gold });
            Add(deck, 2, new CardData { Title = "Self-Care", Flavor = "Rest is productive too.", Cost = 1, Resilience = 3, Color = Pink });
            Add(deck, 1, new CardData { Title = "Challenge the Critic", Flavor = "You don't get the final word.", Cost = 2, Silence = true, Color = Purple });
            Add(deck, 2, new CardData { Title = "Gratitude Journal", Flavor = "Three good things today.", Cost = 1, Esteem = 1, Draw = 1, Color = Lime });
            Add(deck, 1, new CardData { Title = "Good Night's Sleep", Flavor = "Tomorrow-you says thanks.", Cost = 0, Energy = 2, Color = Lavender });
            return deck;
        }

        static void Add(List<CardData> deck, int copies, CardData card)
        {
            for (int i = 0; i < copies; i++) deck.Add(card.Clone());
        }

        static readonly string[] Thoughts =
        {
            "\"I'm not good enough.\"",
            "\"Everyone else has it figured out.\"",
            "\"That mistake proves I'm a failure.\"",
            "\"I should be further along by now.\"",
            "\"They probably think I'm boring.\"",
            "\"I don't deserve good things.\"",
            "\"I'll never be as talented as them.\"",
            "\"If I try, I'll just embarrass myself.\"",
            "\"Nobody really listens to me.\"",
            "\"I always mess things up.\"",
        };

        /// <summary>Thoughts grow louder the longer the game goes on.</summary>
        public static ThoughtData NextThought(int round)
        {
            int min = 2 + round / 3;
            int max = 4 + round / 2;
            return new ThoughtData
            {
                Text = Thoughts[Random.Range(0, Thoughts.Length)],
                Intensity = Random.Range(min, max + 1),
            };
        }
    }
}
