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

        // Card images live in Assets/Resources/<this folder>/
        public const string CardArtFolder = "CardArt";
    }
}
