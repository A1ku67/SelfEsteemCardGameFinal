namespace SelfEsteem
{
    /// <summary>Game numbers you can tweak.</summary>
    public static class GameSettings
    {
        // Self-Esteem
        public const int StartEsteem = 12;   // starting value
        public const int MaxEsteem = 30;     // win at this

        // Turns
        public const int EnergyPerTurn = 2;  // energy per turn
        public const int HandSize = 3;       // hand refills to this
        public const int MaxHandSize = 6;    // hand limit

        // Phone enemy
        public const int EnemyAttackEvery = 2;  // attack every N turns
        public const int EnemyMinDamage = 1;    // damage range
        public const int EnemyMaxDamage = 2;

        // Phone sprite sheet
        public const string EnemySpriteSheet = "Enemies/Phone"; // Resources path
        public const int EnemyFrameCount = 4;
        public const float EnemyFramesPerSecond = 6;
        public const int EnemyScale = 7;        // display size
        public const float TypingSpeed = 30;    // letters per second

        // Player portrait
        public const string PlayerPicture = "Characters/Player";
        public const int PlayerScale = 4;       // display size

        // Win heart
        public const string WinHeartPicture = "UI/Heart";
        public const int WinHeartScale = 10;    // display size

        // Boss music
        public const string MusicTrack = "Audio/BossMusic";
        public const float MusicVolume = 0.5f;  // 0 to 1

        // Chill music
        public const string ChillMusicTrack = "Audio/ChillMusic";
        public const int ChillMusicAt = 20;
        public const float MusicFadeSeconds = 3f; // fade time

        // Card art folder
        public const string CardArtFolder = "CardArt";

        // Background picture
        public const string BackgroundFolder = "Backgrounds";
        public const string BackgroundImage = "Forest";
    }
}
