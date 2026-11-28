using System.Collections.Generic;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// The rules of the game.
    ///
    /// 1. Each round the Inner Critic says a negative thought with a strength (intensity).
    /// 2. Your hand is topped up to 3 cards and you get 3 energy.
    /// 3. Play cards to weaken the thought and build yourself up.
    /// 4. End Turn: whatever strength is left (minus your Resilience) is taken off your Self-Esteem.
    ///    Cards you didn't play stay in your hand for next round.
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
        public ThoughtData Thought { get; private set; }
        public int ThoughtIntensity { get; private set; } // how strong the thought is right now, after your cards
        public bool GameOver { get; private set; }
        public bool Won { get; private set; }

        public readonly List<CardData> Hand = new List<CardData>();
        public readonly List<string> Log = new List<string>();

        GameUI ui;

        void Start()
        {
            ui = gameObject.AddComponent<GameUI>();
            ui.Build(this);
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

            AddLog("Your Inner Critic is getting loud. Time to push back.");
            StartRound();
        }

        void StartRound()
        {
            Round++;
            Energy = GameSettings.EnergyPerTurn;
            Thought = CriticThoughts.Next(Round);
            ThoughtIntensity = Thought.Intensity;

            // Top the hand back up to the normal hand size.
            DrawCards(GameSettings.HandSize - Hand.Count);

            AddLog($"Round {Round}: the critic says {Thought.Text} ({ThoughtIntensity})");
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

        /// <summary>Called by the End Turn button.</summary>
        public void EndTurn()
        {
            if (GameOver) return;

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

            StartRound();
        }

        void EndGame(bool won)
        {
            GameOver = true;
            Won = won;
            AddLog(won ? "You believe in yourself. The critic goes quiet."
                       : "The critic won this time. Be gentle with yourself and try again.");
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
