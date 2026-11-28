using System.Collections.Generic;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// Core rules. Each round the Inner Critic sends a negative thought with an intensity.
    /// Spend energy on cards to weaken it and build yourself up. When you end your turn,
    /// whatever intensity is left (minus Resilience) hurts your Self-Esteem.
    /// Reach MaxEsteem to win; drop to 0 and you lose.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public const int MaxEsteem = 30;
        public const int StartEsteem = 12;
        public const int EnergyPerTurn = 3;
        public const int HandSize = 5;

        public int Esteem { get; private set; }
        public int Energy { get; private set; }
        public int Resilience { get; private set; }
        public int Round { get; private set; }
        public ThoughtData Thought { get; private set; }
        public int ThoughtIntensity { get; private set; }
        public bool GameOver { get; private set; }
        public bool Won { get; private set; }

        public readonly List<CardData> Hand = new List<CardData>();
        public readonly List<CardData> DrawPile = new List<CardData>();
        public readonly List<CardData> DiscardPile = new List<CardData>();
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
            Esteem = StartEsteem;
            Resilience = 0;
            Round = 0;
            GameOver = false;
            Won = false;
            Hand.Clear();
            DiscardPile.Clear();
            DrawPile.Clear();
            DrawPile.AddRange(CardLibrary.StarterDeck());
            Shuffle(DrawPile);
            Log.Clear();
            AddLog("Your Inner Critic is getting loud. Time to push back.");
            StartRound();
        }

        void StartRound()
        {
            Round++;
            Energy = EnergyPerTurn;
            Thought = CardLibrary.NextThought(Round);
            ThoughtIntensity = Thought.Intensity;
            DrawCards(HandSize);
            AddLog($"Round {Round}: the critic says {Thought.Text} ({ThoughtIntensity})");
            ui.Refresh();
        }

        public bool CanPlay(CardData card) => !GameOver && card.Cost <= Energy;

        public void Play(CardData card)
        {
            if (!CanPlay(card) || !Hand.Contains(card)) return;

            Energy -= card.Cost;
            Hand.Remove(card);
            DiscardPile.Add(card);

            if (card.Silence) ThoughtIntensity = 0;
            if (card.Reduce > 0) ThoughtIntensity = Mathf.Max(0, ThoughtIntensity - card.Reduce);
            if (card.Esteem > 0) Esteem = Mathf.Min(MaxEsteem, Esteem + card.Esteem);
            Resilience += card.Resilience;
            Energy += card.Energy;
            if (card.Draw > 0) DrawCards(card.Draw);

            AddLog($"You played {card.Title}.");

            if (Esteem >= MaxEsteem) EndGame(true);
            ui.Refresh();
        }

        public void EndTurn()
        {
            if (GameOver) return;

            int damage = ThoughtIntensity;
            int absorbed = Mathf.Min(Resilience, damage);
            Resilience -= absorbed;
            damage -= absorbed;
            Esteem = Mathf.Max(0, Esteem - damage);

            if (damage > 0)
                AddLog(absorbed > 0
                    ? $"Resilience absorbed {absorbed}. The thought still stung for {damage}."
                    : $"The thought stung for {damage}.");
            else
                AddLog("The thought passed without hurting you.");

            DiscardPile.AddRange(Hand);
            Hand.Clear();

            if (Esteem <= 0)
            {
                EndGame(false);
                ui.Refresh();
                return;
            }

            StartRound();
        }

        void EndGame(bool won)
        {
            GameOver = true;
            Won = won;
            AddLog(won ? "You believe in yourself. The critic goes quiet." : "The critic won this time. Be gentle with yourself and try again.");
        }

        void DrawCards(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (DrawPile.Count == 0)
                {
                    if (DiscardPile.Count == 0) return;
                    DrawPile.AddRange(DiscardPile);
                    DiscardPile.Clear();
                    Shuffle(DrawPile);
                }
                Hand.Add(DrawPile[DrawPile.Count - 1]);
                DrawPile.RemoveAt(DrawPile.Count - 1);
            }
        }

        void AddLog(string line)
        {
            Log.Add(line);
            if (Log.Count > 6) Log.RemoveAt(0);
        }

        static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
