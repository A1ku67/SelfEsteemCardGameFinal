namespace SelfEsteem
{
    /// <summary>
    /// All the main numbers for the game in one place.
    /// Change these to make the game easier or harder.
    /// </summary>
    public static class GameSettings
    {
        // Self-Esteem
        public const int StartEsteem = 12;   // what you start the game with
        public const int MaxEsteem = 30;     // reach this to WIN (drop to 0 and you lose)

        // Each round
        public const int EnergyPerTurn = 3;  // energy you get to spend on cards every round
        public const int HandSize = 3;       // at the start of each round your hand is topped up to this many cards
        public const int MaxHandSize = 6;    // hand can never go above this (extra draws are skipped)

        // The enemy (the phone)
        public const int EnemyAttackEvery = 2;  // attacks every this-many turns
        public const int EnemyMinDamage = 1;    // each attack deals a random amount between these two
        public const int EnemyMaxDamage = 2;

        // Enemy picture: a sprite sheet with its animation frames side by side, left to right
        public const string EnemySpriteSheet = "Enemies/Phone"; // Assets/Resources/Enemies/Phone.png
        public const int EnemyFrameCount = 4;
        public const float EnemyFramesPerSecond = 6;
        public const int EnemyScale = 7;        // 64x64 frames are shown 7x bigger (448x448)

        // Background music: Assets/Resources/Audio/BossMusic.wav, loops forever
        public const string MusicTrack = "Audio/BossMusic";
        public const float MusicVolume = 0.5f;  // 0 = silent, 1 = full volume

        // Card images live in Assets/Resources/<this folder>/
        public const string CardArtFolder = "CardArt";

        // Background picture: Assets/Resources/Backgrounds/Forest.png (fills the whole screen)
        public const string BackgroundFolder = "Backgrounds";
        public const string BackgroundImage = "Forest";
    }
}
