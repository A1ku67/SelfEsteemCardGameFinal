using UnityEngine;

namespace SelfEsteem
{
    /// <summary>An insult and its damage.</summary>
    public class ThoughtData
    {
        public string Text;
        public int Intensity;
    }

    /// <summary>Phone insults.</summary>
    public static class EnemyThoughts
    {
        // Add or change lines here.
        static readonly string[] Lines =
        {
            "\"Everyone else's life looks perfect.\"",
            "\"Only 3 likes? Nobody cares.\"",
            "\"Why haven't they texted back?\"",
            "\"Look how far ahead they are.\"",
            "\"You weren't invited.\"",
            "\"I'm not good enough.\"",
            "\"I should be further along by now.\"",
            "\"They probably think I'm boring.\"",
            "\"I'll never be as talented as them.\"",
            "\"I always mess things up.\"",
        };

        /// <summary>Random insult.</summary>
        public static ThoughtData Next()
        {
            return new ThoughtData
            {
                Text = Lines[Random.Range(0, Lines.Length)],
                Intensity = Random.Range(GameSettings.EnemyMinDamage, GameSettings.EnemyMaxDamage + 1),
            };
        }
    }
}
