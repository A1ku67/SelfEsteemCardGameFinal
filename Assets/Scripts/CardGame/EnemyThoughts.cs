using UnityEngine;

namespace SelfEsteem
{
    /// <summary>A negative thought sent by the enemy (the phone). Its Intensity is how much it hurts.</summary>
    public class ThoughtData
    {
        public string Text;
        public int Intensity;
    }

    /// <summary>What the phone says when it attacks, and how hard it hits.</summary>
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

        /// <summary>A random line with random damage between EnemyMinDamage and EnemyMaxDamage (see GameSettings).</summary>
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
