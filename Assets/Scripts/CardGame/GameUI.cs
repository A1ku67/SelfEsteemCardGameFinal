using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static SelfEsteem.UIHelpers;

namespace SelfEsteem
{
    /// <summary>
    /// Builds the game screen in code, so it works in any empty scene.
    /// Layout is designed for 1920x1080 and scales to other sizes.
    ///
    ///  ┌───────────────── Self-Esteem bar ── Round / Energy / Resilience ─┐
    ///  │                    [ Inner Critic's thought ]                    │
    ///  │  Log                                                  How to play │
    ///  │                                                       [End Turn]  │
    ///  │                  [card] [card] [card]                             │
    ///  └──────────────────────────────────────────────────────────────────┘
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        static readonly Color Background = new Color(0.13f, 0.14f, 0.22f);
        static readonly Color Panel = new Color(0.20f, 0.21f, 0.32f);
        static readonly Color CriticColor = new Color(0.30f, 0.24f, 0.36f);
        static readonly Color BarBack = new Color(0.08f, 0.08f, 0.14f);
        static readonly Color ThoughtRed = new Color(1f, 0.6f, 0.6f);
        static readonly Color CalmGreen = new Color(0.6f, 1f, 0.7f);
        static readonly Color SoftText = new Color(0.78f, 0.80f, 0.88f);

        static readonly Vector2 TopLeft = new Vector2(0, 1), TopCenter = new Vector2(0.5f, 1), TopRight = new Vector2(1, 1);
        static readonly Vector2 Left = new Vector2(0, 0.5f), Center = new Vector2(0.5f, 0.5f), Right = new Vector2(1, 0.5f);

        GameManager game;

        // Things that change during the game
        RectTransform esteemFill, hand;
        Text esteemText, statsText, thoughtText, intensityText, logText, overlayText;
        Button endTurnButton;
        GameObject overlay;

        public void Build(GameManager gm)
        {
            game = gm;
            Transform root = CreateCanvas();

            Stretch(Box(root, "Background", Background));
            BuildTopBar(root);
            BuildCritic(root);
            BuildSidePanels(root);
            BuildHand(root);
            BuildGameOverScreen(root);
        }

        Transform CreateCanvas()
        {
            // Needed for clicks to work
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            if (Camera.main != null) Camera.main.backgroundColor = Background;

            var go = new GameObject("CardGameCanvas", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            go.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go.transform;
        }

        void BuildTopBar(Transform root)
        {
            var bar = Box(root, "TopBar", Panel);
            PlaceWide(bar, 1, Vector2.zero, new Vector2(0, 130));

            var title = Label(bar, "SELF-ESTEEM", 34, TextAnchor.MiddleLeft, Gold, FontStyle.Bold);
            Place(title.rectTransform, Left, new Vector2(40, 0), new Vector2(300, 60));

            var meter = Box(bar, "EsteemMeter", BarBack);
            Place(meter, Left, new Vector2(330, 0), new Vector2(800, 50));
            esteemFill = Box(meter, "Fill", Gold);
            Stretch(esteemFill); // width is set in Refresh()
            esteemText = Label(meter, "", 28, TextAnchor.MiddleCenter, TextLight, FontStyle.Bold);
            esteemText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            Stretch(esteemText.rectTransform);

            statsText = Label(bar, "", 30, TextAnchor.MiddleRight, TextLight);
            Place(statsText.rectTransform, Right, new Vector2(-40, 0), new Vector2(700, 80));
        }

        void BuildCritic(Transform root)
        {
            var critic = Box(root, "InnerCritic", CriticColor);
            Place(critic, TopCenter, new Vector2(0, -160), new Vector2(640, 250));
            critic.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(6, -6);

            var heading = Label(critic, "YOUR INNER CRITIC SAYS", 22, TextAnchor.UpperCenter, new Color(0.85f, 0.75f, 0.95f));
            PlaceWide(heading.rectTransform, 1, new Vector2(0, -18), new Vector2(0, 30));

            thoughtText = Label(critic, "", 34, TextAnchor.MiddleCenter, TextLight, FontStyle.Italic);
            Place(thoughtText.rectTransform, Center, new Vector2(0, 5), new Vector2(580, 130));

            intensityText = Label(critic, "", 30, TextAnchor.LowerCenter, ThoughtRed, FontStyle.Bold);
            PlaceWide(intensityText.rectTransform, 0, new Vector2(0, 18), new Vector2(0, 40));
        }

        void BuildSidePanels(Transform root)
        {
            // Log (left)
            var logPanel = Box(root, "Log", new Color(0, 0, 0, 0.2f));
            Place(logPanel, Left, new Vector2(30, 90), new Vector2(460, 330));
            logText = Label(logPanel, "", 22, TextAnchor.LowerLeft, SoftText);
            Place(logText.rectTransform, Center, Vector2.zero, new Vector2(430, 300));

            // How to play (right)
            var help = Label(root,
                "HOW TO PLAY\n\n" +
                "Each round the critic sends a thought.\n" +
                $"You get {GameSettings.EnergyPerTurn} Energy and your hand fills\nback up to {GameSettings.HandSize} cards.\n\n" +
                "When you End Turn, the thought's\nremaining strength hurts your\nSelf-Esteem (Resilience blocks it).\n\n" +
                $"Reach {GameSettings.MaxEsteem} Self-Esteem to win.",
                21, TextAnchor.UpperLeft, SoftText);
            Place(help.rectTransform, Right, new Vector2(-30, 150), new Vector2(400, 320));

            // End Turn button (right)
            endTurnButton = UIHelpers.Button(root, "End Turn", new Color(0.55f, 0.85f, 0.60f), game.EndTurn);
            Place((RectTransform)endTurnButton.transform, Right, new Vector2(-60, -70), new Vector2(280, 100));
        }

        void BuildHand(Transform root)
        {
            hand = new GameObject("Hand", typeof(RectTransform)).GetComponent<RectTransform>();
            hand.SetParent(root, false);
            PlaceWide(hand, 0, new Vector2(0, 30), new Vector2(0, CardView.CardSize.y));

            // Lines the cards up side by side, centred
            var row = hand.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.spacing = 24;
            row.childControlWidth = row.childControlHeight = false;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
        }

        void BuildGameOverScreen(Transform root)
        {
            var dim = Box(root, "GameOver", new Color(0, 0, 0, 0.75f));
            Stretch(dim);
            overlay = dim.gameObject;

            overlayText = Label(dim, "", 56, TextAnchor.MiddleCenter, TextLight, FontStyle.Bold);
            Place(overlayText.rectTransform, Center, new Vector2(0, 80), new Vector2(1400, 260));

            var again = UIHelpers.Button(dim, "Play Again", Gold, game.NewGame);
            Place((RectTransform)again.transform, Center, new Vector2(0, -120), new Vector2(320, 100));

            overlay.SetActive(false);
        }

        /// <summary>Redraws everything from the GameManager's current state. Called after every action.</summary>
        public void Refresh()
        {
            if (game == null) return;

            // Self-Esteem meter
            esteemFill.anchorMax = new Vector2((float)game.Esteem / GameSettings.MaxEsteem, 1);
            esteemText.text = $"{game.Esteem} / {GameSettings.MaxEsteem}";
            statsText.text = $"Round {game.Round}     Energy {game.Energy}/{GameSettings.EnergyPerTurn}     Resilience {game.Resilience}";

            // Critic's thought
            thoughtText.text = game.Thought?.Text ?? "";
            bool silenced = game.ThoughtIntensity <= 0;
            bool weakened = game.Thought != null && game.ThoughtIntensity < game.Thought.Intensity;
            intensityText.text = silenced ? "Silenced!"
                               : $"Strength {game.ThoughtIntensity}" + (weakened ? $"  (was {game.Thought.Intensity})" : "");
            intensityText.color = silenced ? CalmGreen : ThoughtRed;

            logText.text = string.Join("\n", game.Log);

            // Rebuild the hand
            for (int i = hand.childCount - 1; i >= 0; i--) Destroy(hand.GetChild(i).gameObject);
            foreach (var card in game.Hand) CardView.Create(hand, card, game);

            // Game over screen
            endTurnButton.interactable = !game.GameOver;
            overlay.SetActive(game.GameOver);
            overlayText.text = game.Won
                ? $"You believe in yourself!\n<size=32>The critic went quiet after {game.Round} rounds.</size>"
                : "The critic got loud this time.\n<size=32>Be kind to yourself and try again.</size>";
        }
    }
}
