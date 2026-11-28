using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static SelfEsteem.UIHelpers;

namespace SelfEsteem
{
    /// <summary>Builds the game screen.</summary>
    public class GameUI : MonoBehaviour
    {
        static readonly Color Background = new Color(0.13f, 0.14f, 0.22f);
        static readonly Color BarBack = new Color(0.08f, 0.08f, 0.14f);
        static readonly Color DamageRed = new Color(1f, 0.55f, 0.55f);
        static readonly Color CalmGreen = new Color(0.6f, 1f, 0.7f);
        static readonly Color SoftText = new Color(0.85f, 0.87f, 0.93f);

        static readonly Vector2 TopLeft = new Vector2(0, 1), TopCenter = new Vector2(0.5f, 1);
        static readonly Vector2 Left = new Vector2(0, 0.5f), Center = new Vector2(0.5f, 0.5f), Right = new Vector2(1, 0.5f);
        static readonly Vector2 BottomLeft = Vector2.zero, BottomCenter = new Vector2(0.5f, 0), BottomRight = new Vector2(1, 0);

        const float CornerMargin = 40;

        // Self-Esteem meter at the bottom of the screen
        static readonly Vector2 MeterSize = new Vector2(900, 64);
        const float MeterFromBottom = 24;
        const int OutlinePixel = 4;    // thickness of the white pixel outline (meter and buttons)
        const int MeterTextScale = 3;

        // End-turn button, bottom-right
        const string EndTurnText = "Let it slide...";
        static readonly Color EndTurnColor = new Color(0.30f, 0.62f, 0.38f); // green
        static readonly Vector2 EndTurnSize = new Vector2(360, 88);
        const int EndTurnTextScale = 4;

        // Pixel text sizes (how many screen pixels one font pixel becomes)
        const int TurnTextScale = 9;   // big "TURN 3" in the top-left
        const int StatTextScale = 4;   // "ENERGY" and "RESILIENCE" just above the meter
        const int InsultTextScale = 4; // the phone's typed-out insult
        const int DamageTextScale = 3; // "2 DAMAGE" under it
        const float InsultWidth = 560;

        // Turn log (left) and how to play (right)
        const int SideTitleScale = 4;
        const int SideTextScale = 3;
        const float SideWidth = 460;
        const float SideTop = 200;     // from the middle of the screen
        const float SideTitleGap = 48; // title height + space under it

        // Player portrait bubble, bottom-left (sizes in art pixels; each one is BubblePixel screen pixels)
        const int BubbleArtSize = 72;
        const int BubbleCornerRadius = 12;
        const int BubblePixel = 4;

        GameManager game;

        // Things that change during the game
        RectTransform esteemFill, hand;
        RawImage esteemLabel, turnLabel, energyLabel, resilienceLabel, damageLabel, logLabel;
        RawImage overlayTitle, overlaySubtitle;
        PixelTypewriter insult;
        Button endTurnButton;
        GameObject overlay, winHeart;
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
            BuildPlayerPortrait(root);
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

        /// <summary>Background that fills the screen.</summary>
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

        /// <summary>Phone and its insult.</summary>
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

            // To the right of the phone: the insult (typed out) with the damage underneath.
            // No box - white pixel text with a black outline.
            var speech = new GameObject("PhoneSays", typeof(RectTransform)).GetComponent<RectTransform>();
            speech.SetParent(root, false);
            Place(speech, TopCenter, new Vector2(frameSize / 2 + 40 + InsultWidth / 2, -110), new Vector2(InsultWidth, 0));
            var stack = speech.gameObject.AddComponent<VerticalLayoutGroup>();
            stack.spacing = 24;
            stack.childAlignment = TextAnchor.UpperCenter;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = stack.childForceExpandHeight = false;
            speech.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var insultLabel = PixelLabel(speech, "", InsultTextScale, Color.white, InsultWidth, outline: true);
            insult = insultLabel.gameObject.AddComponent<PixelTypewriter>();
            insult.Scale = InsultTextScale;
            insult.MaxWidth = InsultWidth;
            insult.Outline = true;
            insult.LettersPerSecond = GameSettings.TypingSpeed;

            damageLabel = PixelLabel(speech, "", DamageTextScale, DamageRed, InsultWidth, outline: true);
        }

        // Turn log (left) and how to play (right)
        void BuildSidePanels(Transform root)
        {
            var logTitle = PixelLabel(root, "What happened", SideTitleScale, Gold, SideWidth, outline: true, leftAlign: true);
            Pin(logTitle, Left, TopLeft, new Vector2(CornerMargin, SideTop));
            logLabel = PixelLabel(root, "", SideTextScale, Color.white, SideWidth, outline: true, leftAlign: true);
            Pin(logLabel, Left, TopLeft, new Vector2(CornerMargin, SideTop - SideTitleGap));

            var helpTitle = PixelLabel(root, "How to play", SideTitleScale, Gold, SideWidth, outline: true, leftAlign: true);
            Pin(helpTitle, Right, TopLeft, new Vector2(-CornerMargin - SideWidth, SideTop));
            var help = PixelLabel(root,
                "Click a card to play it.\n" +
                $"Reach {GameSettings.MaxEsteem} Self-Esteem to win!\n\n" +
                $"Your phone attacks every {GameSettings.EnemyAttackEvery} turns.\n" +
                $"Block it or lose {GameSettings.EnemyMinDamage}-{GameSettings.EnemyMaxDamage} Self-Esteem.\n\n" +
                "\"Let it slide...\" ends your turn.",
                SideTextScale, Color.white, SideWidth, outline: true, leftAlign: true);
            Pin(help, Right, TopLeft, new Vector2(-CornerMargin - SideWidth, SideTop - SideTitleGap));
        }

        void BuildHand(Transform root)
        {
            hand = new GameObject("Hand", typeof(RectTransform)).GetComponent<RectTransform>();
            hand.SetParent(root, false);
            // Sits above the meter and the Energy / Resilience line
            float statLine = PixelFont.GlyphHeight * StatTextScale;
            float aboveMeter = MeterFromBottom + MeterSize.y + 12 + statLine + 24;
            PlaceWide(hand, 0, new Vector2(0, aboveMeter), new Vector2(0, CardView.CardSize.y));

            // Lines the cards up side by side, centred
            var row = hand.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.spacing = 24;
            row.childControlWidth = row.childControlHeight = false;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
        }

        /// <summary>Self-Esteem bar.</summary>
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

            // Energy (left end) and Resilience (right end) sit just on top of the bar
            energyLabel = PixelLabel(meter, "", StatTextScale, Color.white, 600);
            Pin(energyLabel, TopLeft, BottomLeft, new Vector2(0, 12));
            resilienceLabel = PixelLabel(meter, "", StatTextScale, Color.white, 600);
            Pin(resilienceLabel, new Vector2(1, 1), BottomRight, new Vector2(0, 12));

            // End-turn button, bottom-right, in the same pixel-art style
            endTurnButton = PixelButton(root, EndTurnText, EndTurnColor, game.EndTurn, OutlinePixel, EndTurnTextScale);
            Place((RectTransform)endTurnButton.transform, BottomRight, new Vector2(-40, MeterFromBottom), EndTurnSize);
        }

        /// <summary>Turn counter.</summary>
        void BuildCounters(Transform root)
        {
            turnLabel = PixelLabel(root, "", TurnTextScale, Color.white, 900);
            Pin(turnLabel, TopLeft, TopLeft, new Vector2(CornerMargin, -CornerMargin));
        }

        /// <summary>Player portrait in a bubble.</summary>
        void BuildPlayerPortrait(Transform root)
        {
            var sheet = Resources.Load<Texture2D>(GameSettings.PlayerPicture);
            if (sheet == null) return;
            sheet.filterMode = FilterMode.Point;
            int frame = sheet.height; // frames are square

            PixelShapes.Bubble(BubbleArtSize, BubbleArtSize, BubbleCornerRadius, out var fillTexture, out var outlineTexture);

            var bubble = new GameObject("PlayerBubble", typeof(RectTransform)).GetComponent<RectTransform>();
            bubble.SetParent(root, false);
            Place(bubble, BottomLeft, new Vector2(CornerMargin, MeterFromBottom), Vector2.one * BubbleArtSize * BubblePixel);

            // White inside. Also works as a mask so the character never pokes out of the bubble.
            var fill = Box(bubble, "Fill", Color.white);
            Stretch(fill);
            fill.GetComponent<Image>().sprite = PixelShapes.ToSprite(fillTexture);
            fill.GetComponent<Image>().raycastTarget = false;
            fill.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            // The character, standing on the bottom of the bubble
            var person = Box(fill, "Player", Color.white);
            person.GetComponent<Image>().sprite = PixelShapes.ToSprite(sheet, new Rect(0, 0, frame, frame));
            person.GetComponent<Image>().raycastTarget = false;
            Place(person, BottomCenter, Vector2.zero, Vector2.one * frame * GameSettings.PlayerScale);

            // Black pixel outline drawn on top
            var line = Box(bubble, "Outline", Color.white);
            Stretch(line);
            line.GetComponent<Image>().sprite = PixelShapes.ToSprite(outlineTexture);
            line.GetComponent<Image>().raycastTarget = false;
        }

        /// <summary>Win / lose screen.</summary>
        void BuildGameOverScreen(Transform root)
        {
            var dim = Box(root, "GameOver", new Color(0, 0, 0, 0.75f));
            Stretch(dim);
            overlay = dim.gameObject;

            var heartSprite = Resources.Load<Sprite>(GameSettings.WinHeartPicture);
            if (heartSprite != null)
            {
                heartSprite.texture.filterMode = FilterMode.Point;
                var heart = Box(dim, "WinHeart", Color.white);
                heart.GetComponent<Image>().sprite = heartSprite;
                heart.GetComponent<Image>().raycastTarget = false;
                Place(heart, Center, new Vector2(0, 40), heartSprite.rect.size * GameSettings.WinHeartScale);
                heart.gameObject.AddComponent<Pulse>();
                winHeart = heart.gameObject;
            }

            overlayTitle = PixelLabel(dim, "", 7, Color.white, 1700, outline: true);
            overlayTitle.rectTransform.anchoredPosition = new Vector2(0, 80);
            overlaySubtitle = PixelLabel(dim, "", 3, Color.white, 1400, outline: true);
            overlaySubtitle.rectTransform.anchoredPosition = new Vector2(0, -20);

            var again = PixelButton(dim, "Play again", EndTurnColor, game.NewGame, OutlinePixel, EndTurnTextScale);
            Place((RectTransform)again.transform, Center, new Vector2(0, -380), new Vector2(320, 88));

            overlay.SetActive(false);
        }

        /// <summary>Pins a label.</summary>
        static void Pin(RawImage label, Vector2 anchor, Vector2 pivot, Vector2 position)
        {
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
        }

        /// <summary>Shakes the phone.</summary>
        public void EnemyAttacked() => enemy.Shake();

        /// <summary>Updates the screen.</summary>
        public void Refresh()
        {
            if (game == null) return;

            // Meter and counters
            esteemFill.anchorMax = new Vector2((float)game.Esteem / GameSettings.MaxEsteem, 1);
            SetPixelText(esteemLabel, $"Self-Esteem {game.Esteem}/{GameSettings.MaxEsteem}", MeterTextScale, MeterSize.x);
            SetPixelText(turnLabel, $"Turn {game.Round}", TurnTextScale, 900);
            SetPixelText(energyLabel, $"Energy {game.Energy}/{GameSettings.EnergyPerTurn}", StatTextScale, 600);
            SetPixelText(resilienceLabel, $"Resilience {game.Resilience}", StatTextScale, 600);

            // What the phone is saying (typed out) and how much it will hurt
            if (game.EnemyAttacksThisTurn)
            {
                insult.Type(game.Thought.Text);
                bool blocked = game.ThoughtIntensity <= 0;
                SetPixelText(damageLabel, blocked ? "Blocked!" : $"{game.ThoughtIntensity} damage", DamageTextScale, InsultWidth, outline: true);
                damageLabel.color = blocked ? CalmGreen : DamageRed;
            }
            else
            {
                insult.Type("Charging up...");
                SetPixelText(damageLabel, "Attacks next turn", DamageTextScale, InsultWidth, outline: true);
                damageLabel.color = SoftText;
            }

            SetPixelText(logLabel, string.Join("\n", game.Log), SideTextScale, SideWidth, outline: true, leftAlign: true);

            // Rebuild the hand
            for (int i = hand.childCount - 1; i >= 0; i--) Destroy(hand.GetChild(i).gameObject);
            foreach (var card in game.Hand) CardView.Create(hand, card, game);

            // Game over screen
            endTurnButton.interactable = !game.GameOver;
            overlay.SetActive(game.GameOver);
            if (winHeart != null) winHeart.SetActive(game.Won);
            if (game.GameOver)
            {
                SetPixelText(overlayTitle, game.Won ? "You believe in yourself!" : "Your phone got to you",
                             7, 1700, outline: true);
                SetPixelText(overlaySubtitle, game.Won ? $"The phone went quiet after {game.Round} turns."
                                                       : "Be kind to yourself and try again.",
                             3, 1400, outline: true);
            }
        }
    }
}
