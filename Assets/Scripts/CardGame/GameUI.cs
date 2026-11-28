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
    ///  ┌──────────────────────────────────────────────────────────────────┐
    ///  │ TURN 3                [ PHONE ]  [ phone's thought ]             │
    ///  │  Log                                                 How to play │
    ///  │                  [card] [card] [card]                            │
    ///  │ ENERGY 3/3                                                        │
    ///  │ RESILIENCE 0  [====== SELF-ESTEEM 12/30 ======]       [LET IT SLIDE] │
    ///  └──────────────────────────────────────────────────────────────────┘
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        static readonly Color Background = new Color(0.13f, 0.14f, 0.22f);
        static readonly Color ThoughtPanel = new Color(0.30f, 0.24f, 0.36f, 0.92f);
        static readonly Color BarBack = new Color(0.08f, 0.08f, 0.14f);
        static readonly Color ThoughtRed = new Color(1f, 0.6f, 0.6f);
        static readonly Color CalmGreen = new Color(0.6f, 1f, 0.7f);
        static readonly Color SoftText = new Color(0.85f, 0.87f, 0.93f);

        static readonly Vector2 TopLeft = new Vector2(0, 1), TopCenter = new Vector2(0.5f, 1);
        static readonly Vector2 Left = new Vector2(0, 0.5f), Center = new Vector2(0.5f, 0.5f), Right = new Vector2(1, 0.5f);
        static readonly Vector2 BottomCenter = new Vector2(0.5f, 0), BottomRight = new Vector2(1, 0);

        // Self-Esteem meter at the bottom of the screen
        static readonly Vector2 MeterSize = new Vector2(900, 64);
        const float MeterFromBottom = 24;
        const int OutlinePixel = 4;  // thickness of the white pixel outline (meter and button)

        // End-turn button, bottom-right
        const string EndTurnText = "Let it slide...";
        static readonly Color EndTurnColor = new Color(0.30f, 0.62f, 0.38f); // green
        static readonly Vector2 EndTurnSize = new Vector2(360, 88);
        const int EndTurnTextScale = 4;
        const int MeterTextScale = 3;

        // Pixel text sizes for the counters (how many screen pixels one font pixel becomes)
        const int TurnTextScale = 9;   // big "TURN 3" in the top-left
        const int StatTextScale = 4;   // "ENERGY" and "RESILIENCE" in the bottom-left
        const float CornerMargin = 40;

        GameManager game;

        // Things that change during the game
        RectTransform esteemFill, hand;
        RawImage esteemLabel, turnLabel, energyLabel, resilienceLabel;
        Text thoughtHeading, thoughtText, intensityText, logText, overlayText;
        Button endTurnButton;
        GameObject overlay;
        SpriteAnimator enemy;

        public void Build(GameManager gm)
        {
            game = gm;
            Transform root = CreateCanvas();

            BuildBackground(root);
            BuildEnemy(root);
            BuildSidePanels(root);
            BuildHand(root);
            BuildEsteemMeter(root);
            BuildCounters(root);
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

        /// <summary>
        /// The background picture always covers the whole screen. If the screen shape doesn't match the
        /// picture, the picture is zoomed (never stretched) and the edges are trimmed.
        /// </summary>
        void BuildBackground(Transform root)
        {
            var holder = Box(root, "Background", Background); // plain colour shows if the picture is missing
            Stretch(holder);
            holder.gameObject.AddComponent<RectMask2D>();      // trims the zoomed edges

            var sprite = Resources.Load<Sprite>($"{GameSettings.BackgroundFolder}/{GameSettings.BackgroundImage}");
            if (sprite == null) return;
            sprite.texture.filterMode = FilterMode.Point;      // keep pixel art sharp

            var picture = Box(holder, "Picture", Color.white);
            picture.GetComponent<Image>().sprite = sprite;
            picture.GetComponent<Image>().raycastTarget = false;
            var fit = picture.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = sprite.rect.width / sprite.rect.height;
        }

        /// <summary>The enemy (animated phone) across from the player, with what it's saying next to it.</summary>
        void BuildEnemy(Transform root)
        {
            // Animated phone, top centre
            var phone = Box(root, "Enemy", Color.white);
            phone.GetComponent<Image>().raycastTarget = false;
            var sheet = Resources.Load<Texture2D>(GameSettings.EnemySpriteSheet);
            float frameSize = sheet != null ? sheet.height * GameSettings.EnemyScale : 256;
            Place(phone, TopCenter, new Vector2(0, -30), new Vector2(frameSize, frameSize));
            enemy = phone.gameObject.AddComponent<SpriteAnimator>();
            if (sheet != null)
                enemy.Play(sheet, GameSettings.EnemyFrameCount, GameSettings.EnemyFramesPerSecond);

            // What the phone is saying, to its right
            var panel = Box(root, "EnemyThought", ThoughtPanel);
            Place(panel, TopCenter, new Vector2(frameSize / 2 + 300, -60), new Vector2(520, 210));
            panel.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(6, -6);

            thoughtHeading = Label(panel, "", 22, TextAnchor.UpperCenter, new Color(0.85f, 0.75f, 0.95f));
            PlaceWide(thoughtHeading.rectTransform, 1, new Vector2(0, -16), new Vector2(0, 30));

            thoughtText = Label(panel, "", 30, TextAnchor.MiddleCenter, TextLight, FontStyle.Italic);
            Place(thoughtText.rectTransform, Center, new Vector2(0, 4), new Vector2(480, 110));

            intensityText = Label(panel, "", 28, TextAnchor.LowerCenter, ThoughtRed, FontStyle.Bold);
            PlaceWide(intensityText.rectTransform, 0, new Vector2(0, 16), new Vector2(0, 36));

        }

        /// <summary>White pixel-text counters: big turn number top-left, energy and resilience bottom-left.</summary>
        void BuildCounters(Transform root)
        {
            turnLabel = PixelLabel(root, "", TurnTextScale, Color.white, 900);
            PinToCorner(turnLabel, TopLeft, new Vector2(CornerMargin, -CornerMargin));

            // Resilience sits on the very bottom, Energy just above it
            float statLineHeight = PixelFont.GlyphHeight * StatTextScale;
            resilienceLabel = PixelLabel(root, "", StatTextScale, Color.white, 600);
            PinToCorner(resilienceLabel, Vector2.zero, new Vector2(CornerMargin, MeterFromBottom));
            energyLabel = PixelLabel(root, "", StatTextScale, Color.white, 600);
            PinToCorner(energyLabel, Vector2.zero, new Vector2(CornerMargin, MeterFromBottom + statLineHeight + 16));
        }

        /// <summary>Sticks a pixel label to a screen corner so it grows away from the corner as the text changes.</summary>
        static void PinToCorner(RawImage label, Vector2 corner, Vector2 position)
        {
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = position;
        }

        void BuildSidePanels(Transform root)
        {
            // Log (left)
            var logPanel = Box(root, "Log", new Color(0, 0, 0, 0.35f));
            Place(logPanel, Left, new Vector2(30, 60), new Vector2(460, 300));
            logText = Label(logPanel, "", 22, TextAnchor.LowerLeft, SoftText);
            Place(logText.rectTransform, Center, Vector2.zero, new Vector2(430, 270));

            // How to play (right)
            var helpPanel = Box(root, "Help", new Color(0, 0, 0, 0.35f));
            Place(helpPanel, Right, new Vector2(-30, 60), new Vector2(420, 300));
            var help = Label(helpPanel,
                "HOW TO PLAY\n\n" +
                $"Every {GameSettings.EnemyAttackEvery} turns your phone sends a\nnegative thought that deals " +
                $"{GameSettings.EnemyMinDamage}-{GameSettings.EnemyMaxDamage} damage.\n\n" +
                $"You get {GameSettings.EnergyPerTurn} Energy a turn and your hand\nfills back up to {GameSettings.HandSize} cards. " +
                "Hover a card\nto see what it does.\n\n" +
                $"Reach {GameSettings.MaxEsteem} Self-Esteem to win.",
                21, TextAnchor.UpperLeft, SoftText);
            Place(help.rectTransform, Center, Vector2.zero, new Vector2(390, 270));
        }

        void BuildHand(Transform root)
        {
            hand = new GameObject("Hand", typeof(RectTransform)).GetComponent<RectTransform>();
            hand.SetParent(root, false);
            float aboveMeter = MeterFromBottom + MeterSize.y + 30;
            PlaceWide(hand, 0, new Vector2(0, aboveMeter), new Vector2(0, CardView.CardSize.y));

            // Lines the cards up side by side, centred
            var row = hand.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.spacing = 24;
            row.childControlWidth = row.childControlHeight = false;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
        }

        /// <summary>Self-Esteem bar along the bottom, with a chunky white pixel outline.</summary>
        void BuildEsteemMeter(Transform root)
        {
            var meter = new GameObject("EsteemMeter", typeof(RectTransform)).GetComponent<RectTransform>();
            meter.SetParent(root, false);
            Place(meter, BottomCenter, new Vector2(0, MeterFromBottom), MeterSize);

            // Dark inside of the bar
            var back = Box(meter, "Back", BarBack);
            Stretch(back);
            back.offsetMin = new Vector2(OutlinePixel, OutlinePixel);
            back.offsetMax = new Vector2(-OutlinePixel, -OutlinePixel);

            // Gold fill (its width is set in Refresh)
            esteemFill = Box(back, "Fill", Gold);
            Stretch(esteemFill);

            // White pixel outline with rounded pixel corners
            PixelOutline(meter, OutlinePixel, Color.white);

            // "SELF-ESTEEM 12/30" in pixel text, centred on the bar
            esteemLabel = PixelLabel(meter, "", MeterTextScale, Color.white, MeterSize.x);
            esteemLabel.rectTransform.anchorMin = esteemLabel.rectTransform.anchorMax = Center;

            // End-turn button, bottom-right, in the same pixel-art style
            endTurnButton = PixelButton(root, EndTurnText, EndTurnColor, game.EndTurn, OutlinePixel, EndTurnTextScale);
            Place((RectTransform)endTurnButton.transform, BottomRight, new Vector2(-40, MeterFromBottom), EndTurnSize);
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

        /// <summary>Called by GameManager when the phone hits you.</summary>
        public void EnemyAttacked() => enemy.Shake();

        /// <summary>Redraws everything from the GameManager's current state. Called after every action.</summary>
        public void Refresh()
        {
            if (game == null) return;

            // Self-Esteem meter
            esteemFill.anchorMax = new Vector2((float)game.Esteem / GameSettings.MaxEsteem, 1);
            SetPixelText(esteemLabel, $"Self-Esteem {game.Esteem}/{GameSettings.MaxEsteem}", MeterTextScale, MeterSize.x);
            SetPixelText(turnLabel, $"Turn {game.Round}", TurnTextScale, 900);
            SetPixelText(energyLabel, $"Energy {game.Energy}/{GameSettings.EnergyPerTurn}", StatTextScale, 600);
            SetPixelText(resilienceLabel, $"Resilience {game.Resilience}", StatTextScale, 600);

            // What the phone is doing
            if (game.EnemyAttacksThisTurn)
            {
                bool silenced = game.ThoughtIntensity <= 0;
                bool weakened = game.ThoughtIntensity < game.Thought.Intensity;
                thoughtHeading.text = "YOUR PHONE SAYS";
                thoughtText.text = game.Thought.Text;
                intensityText.text = silenced ? "Silenced!"
                                   : $"{game.ThoughtIntensity} damage" + (weakened ? $"  (was {game.Thought.Intensity})" : "");
                intensityText.color = silenced ? CalmGreen : ThoughtRed;
            }
            else
            {
                thoughtHeading.text = "YOUR PHONE IS CHARGING UP";
                thoughtText.text = "...";
                intensityText.text = "Attacks next turn";
                intensityText.color = SoftText;
            }

            logText.text = string.Join("\n", game.Log);

            // Rebuild the hand
            for (int i = hand.childCount - 1; i >= 0; i--) Destroy(hand.GetChild(i).gameObject);
            foreach (var card in game.Hand) CardView.Create(hand, card, game);

            // Game over screen
            endTurnButton.interactable = !game.GameOver;
            overlay.SetActive(game.GameOver);
            overlayText.text = game.Won
                ? $"You believe in yourself!\n<size=32>The phone went quiet after {game.Round} turns.</size>"
                : "Your phone got to you this time.\n<size=32>Be kind to yourself and try again.</size>";
        }
    }
}
