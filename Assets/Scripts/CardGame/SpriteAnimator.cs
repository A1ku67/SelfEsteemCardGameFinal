using UnityEngine;
using UnityEngine.UI;

namespace SelfEsteem
{
    /// <summary>
    /// Plays a sprite sheet (frames side by side, left to right) on a UI Image, looping forever.
    /// Also has a little Shake() for when the enemy attacks.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class SpriteAnimator : MonoBehaviour
    {
        Sprite[] frames;
        float framesPerSecond;
        Image image;
        float timer;

        RectTransform rect;
        Vector2 homePosition;
        float shakeTimeLeft;
        const float ShakeDuration = 0.4f;
        const float ShakeStrength = 12f;

        /// <summary>Cuts the sheet into equal frames and starts playing them.</summary>
        public void Play(Texture2D sheet, int frameCount, float fps)
        {
            sheet.filterMode = FilterMode.Point; // keep pixel art sharp
            int frameWidth = sheet.width / frameCount;

            frames = new Sprite[frameCount];
            for (int i = 0; i < frameCount; i++)
                frames[i] = Sprite.Create(sheet, new Rect(i * frameWidth, 0, frameWidth, sheet.height), new Vector2(0.5f, 0.5f));

            framesPerSecond = fps;
            image = GetComponent<Image>();
            image.sprite = frames[0];
            image.color = Color.white;
        }

        public void Shake() => shakeTimeLeft = ShakeDuration;

        void Start()
        {
            rect = (RectTransform)transform;
            homePosition = rect.anchoredPosition;
        }

        void Update()
        {
            // Animation
            if (frames != null && frames.Length > 0)
            {
                timer += Time.deltaTime;
                int frame = (int)(timer * framesPerSecond) % frames.Length;
                image.sprite = frames[frame];
            }

            // Shake (gets weaker as it finishes)
            if (shakeTimeLeft > 0)
            {
                shakeTimeLeft -= Time.deltaTime;
                float strength = ShakeStrength * Mathf.Clamp01(shakeTimeLeft / ShakeDuration);
                rect.anchoredPosition = homePosition + Random.insideUnitCircle * strength;
                if (shakeTimeLeft <= 0) rect.anchoredPosition = homePosition;
            }
        }
    }
}
