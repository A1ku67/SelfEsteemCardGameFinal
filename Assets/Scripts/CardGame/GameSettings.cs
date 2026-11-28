namespace SelfEsteem
{
    /// <summary>Game numbers you can tweak.</summary>
    public static class GameSettings
    {
        // Self-Esteem
        public const int StartEsteem = 12;   // what you start the game with
        public const int MaxEsteem = 30;     // reach this to WIN (drop to 0 and you lose)

        // Each round
        public const int EnergyPerTurn = 2;  // energy you get to spend on cards every round (2 = pick 2 of your 3 cards)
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
        public const float TypingSpeed = 30;    // letters per second when the phone's insult is typed out

        // Main character portrait (bottom-left): first 64x64 frame of Assets/Resources/Characters/Player.png
        public const string PlayerPicture = "Characters/Player";
        public const int PlayerScale = 4;       // shown 4x bigger (256x256)

        // Big heart behind the "you win" text: Assets/Resources/UI/Heart.png
        public const string WinHeartPicture = "UI/Heart";
        public const int WinHeartScale = 10;    // 64x64 shown 10x bigger (640x640)

        // Background music: Assets/Resources/Audio/BossMusic.wav, loops forever
        public const string MusicTrack = "Audio/BossMusic";
        public const float MusicVolume = 0.5f;  // 0 = silent, 1 = full volume

        // Chill music: Assets/Resources/Audio/ChillMusic.wav, fades in at this much Self-Esteem
        public const string ChillMusicTrack = "Audio/ChillMusic";
        public const int ChillMusicAt = 20;
        public const float MusicFadeSeconds = 3f; // how long the crossfade takes

        // Card images live in Assets/Resources/<this folder>/
        public const string CardArtFolder = "CardArt";

        // Background picture: Assets/Resources/Backgrounds/Forest.png (fills the whole screen)
        public const string BackgroundFolder = "Backgrounds";
        public const string BackgroundImage = "Forest";
    }
}
