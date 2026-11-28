using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Pixel shapes.</summary>
    public static class PixelShapes
    {
        /// <summary>Rounded pixel bubble: white fill and black outline.</summary>
        public static void Bubble(int width, int height, int radius, out Texture2D fill, out Texture2D outline)
        {
            var fillPixels = new Color32[width * height];
            var outlinePixels = new Color32[width * height];
            var white = new Color32(255, 255, 255, 255);
            var black = new Color32(0, 0, 0, 255);

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    if (!Inside(x, y, width, height, radius)) continue;
                    fillPixels[y * width + x] = white;

                    // On the border if any neighbour is outside the shape
                    bool edge = !Inside(x - 1, y, width, height, radius) || !Inside(x + 1, y, width, height, radius)
                             || !Inside(x, y - 1, width, height, radius) || !Inside(x, y + 1, width, height, radius);
                    if (edge) outlinePixels[y * width + x] = black;
                }

            fill = MakeTexture(width, height, fillPixels);
            outline = MakeTexture(width, height, outlinePixels);
        }

        static bool Inside(int x, int y, int width, int height, int radius)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return false;

            // Distance from the pixel's centre to the nearest "corner circle" centre
            float px = x + 0.5f, py = y + 0.5f;
            float dx = px < radius ? radius - px : (px > width - radius ? px - (width - radius) : 0);
            float dy = py < radius ? radius - py : (py > height - radius ? py - (height - radius) : 0);
            return dx * dx + dy * dy <= radius * radius;
        }

        static Texture2D MakeTexture(int width, int height, Color32[] pixels)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        /// <summary>Texture to sprite.</summary>
        public static Sprite ToSprite(Texture2D texture, Rect? area = null)
        {
            return Sprite.Create(texture, area ?? new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }
    }
}
