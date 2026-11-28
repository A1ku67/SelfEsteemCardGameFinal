using System.Collections.Generic;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// The rules of the game.
    ///
    /// 1. Every 2nd turn the enemy (your phone) sends a negative thought that deals 1-2 damage.
    ///    On the turns in between it is charging up.
    /// 2. Each turn your hand is topped up to 3 cards and you get 3 energy.
    /// 3. Play cards to weaken the thought and build yourself up.
    /// 4. "Let it slide..." (end turn): if the phone is attacking, whatever damage is left (minus your Resilience)
    ///    is taken off your Self-Esteem. Cards you didn't play stay in your hand for next turn.
    /// 5. Reach MaxEsteem to win. Drop to 0 and you lose.
    ///
    /// The numbers live in GameSettings.cs, the cards in CardLibrary.cs.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // --- Current state (the UI reads these) ---
        public int Esteem { get; private set; }
        public int Energy { get; private set; }
        public int Resilience { get; private set; }
        public int Round { get; private set; }
        public ThoughtData Thought { get; private set; }  // null on turns when the phone isn't attacking
        public int ThoughtIntensity { get; private set; } // damage the thought will do right now, after your cards
        public bool GameOver { get; private set; }
        public bool Won { get; private set; }

        public bool EnemyAttacksThisTurn => Thought != null;

        public readonly List<CardData> Hand = new List<CardData>();
        public readonly List<string> Log = new List<string>();

        GameUI ui;

        void Start()
        {
            ui = gameObject.AddComponent<GameUI>();
            ui.Build(this);
            gameObject.AddComponent<MusicPlayer>();
            NewGame();
        }

        public void NewGame()
        {
            Esteem = GameSettings.StartEsteem;
            Resilience = 0;
            Round = 0;
            GameOver = false;
            Won = false;
            Hand.Clear();
            Log.Clear();

            AddLog("Your phone lights up. Time to push back.");
            StartRound();
        }

        void StartRound()
        {
            Round++;
            Energy = GameSettings.EnergyPerTurn;

            // Top the hand back up to the normal hand size.
            DrawCards(GameSettings.HandSize - Hand.Count);

            // The phone only attacks every few turns.
            if (Round % GameSettings.EnemyAttackEvery == 0)
            {
                Thought = EnemyThoughts.Next();
                ThoughtIntensity = Thought.Intensity;
                AddLog($"Turn {Round}: your phone says {Thought.Text} ({ThoughtIntensity} damage)");
            }
            else
            {
                Thought = null;
                ThoughtIntensity = 0;
                AddLog($"Turn {Round}: your phone is charging up...");
            }

            ui.Refresh();
        }

        public bool CanPlay(CardData card) => !GameOver && card.Cost <= Energy;

        /// <summary>Called when you click a card.</summary>
        public void Play(CardData card)
        {
            if (!CanPlay(card) || !Hand.Contains(card)) return;

            Energy -= card.Cost;
            Hand.Remove(card);

            // Apply each effect the card has.
            if (card.Silence) ThoughtIntensity = 0;
            ThoughtIntensity = Mathf.Max(0, ThoughtIntensity - card.Reduce);
            Esteem = Mathf.Min(GameSettings.MaxEsteem, Esteem + card.Esteem);
            Resilience += card.Resilience;
            Energy += card.Energy;
            DrawCards(card.Draw);

            AddLog($"You played {card.Title}.");

            if (Esteem >= GameSettings.MaxEsteem) EndGame(won: true);
            ui.Refresh();
        }

        /// <summary>Called by the "Let it slide..." (end turn) button.</summary>
        public void EndTurn()
        {
            if (GameOver) return;

            if (EnemyAttacksThisTurn)
            {
                ui.EnemyAttacked(); // shake the phone

                // Resilience soaks up damage first, then the rest hits Self-Esteem.
                int damage = ThoughtIntensity;
                int blocked = Mathf.Min(Resilience, damage);
                Resilience -= blocked;
                damage -= blocked;
                Esteem = Mathf.Max(0, Esteem - damage);

                if (damage == 0) AddLog("The thought passed without hurting you.");
                else if (blocked > 0) AddLog($"Resilience blocked {blocked}. The thought still stung for {damage}.");
                else AddLog($"The thought stung for {damage}.");

                if (Esteem <= 0)
                {
                    EndGame(won: false);
                    ui.Refresh();
                    return;
                }
            }

            StartRound();
        }

        void EndGame(bool won)
        {
            GameOver = true;
            Won = won;
            AddLog(won ? "You believe in yourself. The phone goes quiet."
                       : "The phone won this time. Be gentle with yourself and try again.");
        }

        /// <summary>Adds random cards to your hand (duplicates allowed), never going over MaxHandSize.</summary>
        void DrawCards(int count)
        {
            for (int i = 0; i < count && Hand.Count < GameSettings.MaxHandSize; i++)
                Hand.Add(CardLibrary.RandomCard());
        }

        void AddLog(string line)
        {
            Log.Add(line);
            if (Log.Count > 6) Log.RemoveAt(0); // only keep the last few lines on screen
        }
    }
}
