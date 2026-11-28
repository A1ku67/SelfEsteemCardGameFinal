using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SelfEsteem
{
    /// <summary>Builds the whole UI in code so the game runs in any empty scene.</summary>
    public class GameUI : MonoBehaviour
    {
        static readonly Color Background = new Color(0.13f, 0.14f, 0.22f);
        static readonly Color Panel = new Color(0.20f, 0.21f, 0.32f);
        static readonly Color CriticColor = new Color(0.30f, 0.24f, 0.36f);
        static readonly Color BarBack = new Color(0.08f, 0.08f, 0.14f);
        static readonly Color BarFill = new Color(0.99f, 0.78f, 0.40f);
        static readonly Color TextLight = new Color(0.95f, 0.95f, 0.98f);
        static readonly Color TextDark = new Color(0.12f, 0.12f, 0.18f);

        GameManager game;
        Font font;

        RectTransform esteemFill;
        Text esteemText, statsText, thoughtText, intensityText, logText, pileText, overlayText;
        RectTransform hand;
        GameObject overlay;
        Button endTurnButton;

        public void Build(GameManager gm)
        {
            game = gm;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            if (Camera.main != null) Camera.main.backgroundColor = Background;

            var canvasGo = new GameObject("CardGameCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            var root = canvasGo.transform;

            Stretch(MakeImage(root, "Background", Background));

            // --- Top bar: self-esteem meter and stats ---
            var top = MakeImage(root, "TopBar", Panel);
            Place(top, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 130));

            var title = MakeText(top, "SELF-ESTEEM", 34, TextAnchor.MiddleLeft, BarFill);
            title.fontStyle = FontStyle.Bold;
            Place(title.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(300, 60));

            var barBack = MakeImage(top, "EsteemBar", BarBack);
            Place(barBack, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(330, 0), new Vector2(800, 50));
            esteemFill = MakeImage(barBack, "Fill", BarFill);
            esteemFill.anchorMin = Vector2.zero;
            esteemFill.anchorMax = new Vector2(0.5f, 1);
            esteemFill.offsetMin = esteemFill.offsetMax = Vector2.zero;
            esteemText = MakeText(barBack, "", 28, TextAnchor.MiddleCenter, TextLight);
            esteemText.fontStyle = FontStyle.Bold;
            esteemText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            Stretch(esteemText.rectTransform);

            statsText = MakeText(top, "", 30, TextAnchor.MiddleRight, TextLight);
            Place(statsText.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(700, 80));

            // --- Inner Critic's thought ---
            var critic = MakeImage(root, "InnerCritic", CriticColor);
            Place(critic, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -170), new Vector2(640, 270));
            critic.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(6, -6);

            var criticLabel = MakeText(critic, "YOUR INNER CRITIC SAYS", 22, TextAnchor.UpperCenter, new Color(0.85f, 0.75f, 0.95f));
            Place(criticLabel.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(0, 30));

            thoughtText = MakeText(critic, "", 34, TextAnchor.MiddleCenter, TextLight);
            thoughtText.fontStyle = FontStyle.Italic;
            Place(thoughtText.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(-60, -120));

            intensityText = MakeText(critic, "", 30, TextAnchor.LowerCenter, new Color(1f, 0.6f, 0.6f));
            intensityText.fontStyle = FontStyle.Bold;
            Place(intensityText.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 18), new Vector2(0, 40));

            // --- Log (left) ---
            var logPanel = MakeImage(root, "Log", new Color(0, 0, 0, 0.2f));
            Place(logPanel, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(30, 110), new Vector2(460, 330));
            logText = MakeText(logPanel, "", 22, TextAnchor.LowerLeft, new Color(0.8f, 0.82f, 0.9f));
            Place(logText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-30, -30));

            // --- Help (right) ---
            var help = MakeText(root,
                "HOW TO PLAY\n\nEach round the critic sends a thought.\nSpend Energy to play cards.\n\nWhen you End Turn, the thought's\nremaining strength hurts your\nSelf-Esteem (Resilience blocks it).\n\nReach " + GameManager.MaxEsteem + " Self-Esteem to win.",
                21, TextAnchor.UpperLeft, new Color(0.75f, 0.77f, 0.86f));
            Place(help.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-30, 160), new Vector2(400, 300));

            // --- End turn button (right) ---
            endTurnButton = MakeButton(root, "End Turn", new Color(0.55f, 0.85f, 0.60f), game.EndTurn);
            Place((RectTransform)endTurnButton.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-60, -60), new Vector2(280, 100));

            pileText = MakeText(root, "", 22, TextAnchor.MiddleRight, new Color(0.75f, 0.77f, 0.86f));
            Place(pileText.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-60, -140), new Vector2(400, 40));

            // --- Hand (bottom) ---
            hand = new GameObject("Hand", typeof(RectTransform)).GetComponent<RectTransform>();
            hand.SetParent(root, false);
            Place(hand, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(0, 340));
            var layout = hand.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 24;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            // --- Game over overlay ---
            var overlayRect = MakeImage(root, "Overlay", new Color(0, 0, 0, 0.75f));
            Stretch(overlayRect);
            overlay = overlayRect.gameObject;
            overlayText = MakeText(overlayRect, "", 56, TextAnchor.MiddleCenter, TextLight);
            overlayText.fontStyle = FontStyle.Bold;
            Place(overlayText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(1400, 260));
            var again = MakeButton(overlayRect, "Play Again", BarFill, game.NewGame);
            Place((RectTransform)again.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(320, 100));
            overlay.SetActive(false);
        }

        public void Refresh()
        {
            if (game == null) return;

            float pct = (float)game.Esteem / GameManager.MaxEsteem;
            esteemFill.anchorMax = new Vector2(pct, 1);
            esteemText.text = $"{game.Esteem} / {GameManager.MaxEsteem}";

            statsText.text = $"Round {game.Round}     Energy {game.Energy}/{GameManager.EnergyPerTurn}     Resilience {game.Resilience}";

            thoughtText.text = game.Thought != null ? game.Thought.Text : "";
            intensityText.text = game.ThoughtIntensity > 0
                ? $"Strength {game.ThoughtIntensity}" + (game.ThoughtIntensity < game.Thought.Intensity ? $"  (was {game.Thought.Intensity})" : "")
                : "Silenced!";
            intensityText.color = game.ThoughtIntensity > 0 ? new Color(1f, 0.6f, 0.6f) : new Color(0.6f, 1f, 0.7f);

            logText.text = string.Join("\n", game.Log);
            pileText.text = $"Draw pile {game.DrawPile.Count}   Discard {game.DiscardPile.Count}";

            for (int i = hand.childCount - 1; i >= 0; i--) Destroy(hand.GetChild(i).gameObject);
            foreach (var card in game.Hand) MakeCard(card);

            endTurnButton.interactable = !game.GameOver;
            overlay.SetActive(game.GameOver);
            if (game.GameOver)
                overlayText.text = game.Won
                    ? $"You believe in yourself!\n<size=32>The critic went quiet after {game.Round} rounds.</size>"
                    : "The critic got loud this time.\n<size=32>Be kind to yourself and try again.</size>";
            overlay.transform.SetAsLastSibling();
        }

        void MakeCard(CardData card)
        {
            bool playable = game.CanPlay(card);

            var rect = MakeImage(hand, card.Title, card.Color);
            rect.sizeDelta = new Vector2(220, 310);
            rect.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(5, -5);
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = playable ? 1f : 0.45f;

            var button = rect.gameObject.AddComponent<Button>();
            button.interactable = playable;
            button.onClick.AddListener(() => game.Play(card));
            if (playable) rect.gameObject.AddComponent<CardHover>();

            var cost = MakeImage(rect, "Cost", TextDark);
            Place(cost, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f), new Vector2(26, -26), new Vector2(46, 46));
            var costText = MakeText(cost, card.Cost.ToString(), 30, TextAnchor.MiddleCenter, BarFill);
            costText.fontStyle = FontStyle.Bold;
            Stretch(costText.rectTransform);

            var title = MakeText(rect, card.Title, 25, TextAnchor.MiddleCenter, TextDark);
            title.fontStyle = FontStyle.Bold;
            Place(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(-24, 70));

            var rules = MakeText(rect, card.RulesText(), 21, TextAnchor.MiddleCenter, TextDark);
            Place(rules.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -5), new Vector2(-24, 110));

            var flavor = MakeText(rect, card.Flavor, 18, TextAnchor.LowerCenter, new Color(0.12f, 0.12f, 0.18f, 0.7f));
            flavor.fontStyle = FontStyle.Italic;
            Place(flavor.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 16), new Vector2(-24, 60));
        }

        // ---------- helpers ----------

        RectTransform MakeImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = color;
            return (RectTransform)go.transform;
        }

        Text MakeText(Transform parent, string content, int size, TextAnchor anchor, Color color)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.text = content;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = color;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        Button MakeButton(Transform parent, string label, Color color, UnityEngine.Events.UnityAction onClick)
        {
            var rect = MakeImage(parent, label, color);
            rect.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(4, -4);
            var button = rect.gameObject.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            rect.gameObject.AddComponent<CardHover>();
            var text = MakeText(rect, label, 34, TextAnchor.MiddleCenter, TextDark);
            text.fontStyle = FontStyle.Bold;
            Stretch(text.rectTransform);
            return button;
        }

        static void Place(RectTransform r, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
        {
            r.anchorMin = anchorMin;
            r.anchorMax = anchorMax;
            r.pivot = pivot;
            r.anchoredPosition = position;
            r.sizeDelta = size;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }

    /// <summary>Little scale-up when the mouse is over a card or button.</summary>
    public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        Vector3 target = Vector3.one;

        void Update() => transform.localScale = Vector3.Lerp(transform.localScale, target, Time.unscaledDeltaTime * 15f);
        public void OnPointerEnter(PointerEventData e) => target = Vector3.one * 1.08f;
        public void OnPointerExit(PointerEventData e) => target = Vector3.one;
    }
}
