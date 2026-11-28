using UnityEngine;

namespace SelfEsteem
{
    /// <summary>A negative thought sent by the Inner Critic. Its Intensity is how much it hurts.</summary>
    public class ThoughtData
    {
        public string Text;
        public int Intensity;
    }

    /// <summary>The Inner Critic: what it says and how strong it gets.</summary>
    public static class CriticThoughts
    {
        // Add or change lines here.
        static readonly string[] Lines =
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

        /// <summary>Thoughts get stronger as the rounds go on.</summary>
        public static ThoughtData Next(int round)
        {
            int weakest = 2 + round / 3;   // round 1: 2, round 6: 4, round 9: 5
            int strongest = 4 + round / 2; // round 1: 4, round 6: 7, round 10: 9

            return new ThoughtData
            {
                Text = Lines[Random.Range(0, Lines.Length)],
                Intensity = Random.Range(weakest, strongest + 1),
            };
        }
    }
}
