using UnityEngine;
using UnityEngine.UI;

namespace SelfEsteem
{
    /// <summary>Types text out letter by letter.</summary>
    [RequireComponent(typeof(RawImage))]
    public class PixelTypewriter : MonoBehaviour
    {
        public int Scale = 4;
        public float MaxWidth = 600;
        public bool Outline = true;
        public float LettersPerSecond = 30;

        RawImage label;
        string text = null;
        int totalLetters, shownLetters;
        float timer;
        Texture2D ownTexture; // the picture we made, so we can clean it up

        void Awake() => label = GetComponent<RawImage>();

        public void Type(string newText)
        {
            if (newText == text) return; // already typing / typed this one
            text = newText;
            totalLetters = PixelFont.LetterCount(text);
            shownLetters = 0;
            timer = 0;
            Redraw();
        }

        void Update()
        {
            if (text == null || shownLetters >= totalLetters) return;

            timer += Time.deltaTime;
            int letters = Mathf.Min(totalLetters, (int)(timer * LettersPerSecond));
            if (letters != shownLetters)
            {
                shownLetters = letters;
                Redraw();
            }
        }

        void Redraw()
        {
            if (label == null) label = GetComponent<RawImage>();
            var texture = PixelFont.RenderPartial(text, UIHelpers.PixelWidth(MaxWidth, Scale), Outline, shownLetters);
            UIHelpers.ShowPixelTexture(label, texture, Scale);

            if (ownTexture != null) Destroy(ownTexture);
            ownTexture = texture;
        }

        void OnDestroy()
        {
            if (ownTexture != null) Destroy(ownTexture);
        }
    }
}
