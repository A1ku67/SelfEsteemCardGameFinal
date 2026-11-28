using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Built-in 5x7 pixel font.</summary>
    public static class PixelFont
    {
        public const int GlyphHeight = 7;
        const int LetterGap = 1;   // pixels between letters
        const int LineGap = 3;     // pixels between lines
        const int SpaceWidth = 3;

        static readonly Dictionary<char, string[]> Glyphs = new Dictionary<char, string[]>
        {
            ['A'] = new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            ['B'] = new[] { "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####." },
            ['C'] = new[] { ".###.", "#...#", "#....", "#....", "#....", "#...#", ".###." },
            ['D'] = new[] { "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####." },
            ['E'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" },
            ['F'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#...." },
            ['G'] = new[] { ".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".####" },
            ['H'] = new[] { "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            ['I'] = new[] { ".###.", "..#..", "..#..", "..#..", "..#..", "..#..", ".###." },
            ['J'] = new[] { "..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.." },
            ['K'] = new[] { "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#" },
            ['L'] = new[] { "#....", "#....", "#....", "#....", "#....", "#....", "#####" },
            ['M'] = new[] { "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#" },
            ['N'] = new[] { "#...#", "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#" },
            ['O'] = new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            ['P'] = new[] { "####.", "#...#", "#...#", "####.", "#....", "#....", "#...." },
            ['Q'] = new[] { ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#" },
            ['R'] = new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" },
            ['S'] = new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." },
            ['T'] = new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." },
            ['U'] = new[] { "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            ['V'] = new[] { "#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.." },
            ['W'] = new[] { "#...#", "#...#", "#...#", "#.#.#", "#.#.#", "#.#.#", ".#.#." },
            ['X'] = new[] { "#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#" },
            ['Y'] = new[] { "#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.." },
            ['Z'] = new[] { "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####" },

            ['0'] = new[] { ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###." },
            ['1'] = new[] { "..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###." },
            ['2'] = new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####" },
            ['3'] = new[] { "####.", "....#", "....#", ".###.", "....#", "....#", "####." },
            ['4'] = new[] { "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#." },
            ['5'] = new[] { "#####", "#....", "####.", "....#", "....#", "#...#", ".###." },
            ['6'] = new[] { ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###." },
            ['7'] = new[] { "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..." },
            ['8'] = new[] { ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###." },
            ['9'] = new[] { ".###.", "#...#", "#...#", ".####", "....#", "....#", ".###." },

            ['.'] = new[] { ".....", ".....", ".....", ".....", ".....", ".....", "..#.." },
            [','] = new[] { ".....", ".....", ".....", ".....", ".....", "..#..", ".#..." },
            ['!'] = new[] { "..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.." },
            ['?'] = new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.." },
            [':'] = new[] { ".....", "..#..", ".....", ".....", ".....", "..#..", "....." },
            ['\''] = new[] { "..#..", "..#..", ".....", ".....", ".....", ".....", "....." },
            ['"'] = new[] { ".#.#.", ".#.#.", ".....", ".....", ".....", ".....", "....." },
            ['-'] = new[] { ".....", ".....", ".....", ".###.", ".....", ".....", "....." },
            ['+'] = new[] { ".....", "..#..", "..#..", "#####", "..#..", "..#..", "....." },
            ['/'] = new[] { "....#", "...#.", "...#.", "..#..", ".#...", ".#...", "#...." },
            ['('] = new[] { "...#.", "..#..", ".#...", ".#...", ".#...", "..#..", "...#." },
            [')'] = new[] { ".#...", "..#..", "...#.", "...#.", "...#.", "..#..", ".#..." },
        };

        // Same text is drawn many times (the hand is rebuilt after every move), so reuse the pictures.
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        /// <summary>Text to pixel picture (cached).</summary>
        public static Texture2D Render(string text, int maxWidth, bool outline = false, bool leftAlign = false)
        {
            string key = maxWidth + "|" + outline + "|" + leftAlign + "|" + text;
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var texture = RenderPartial(text, maxWidth, outline, int.MaxValue, leftAlign);
            cache[key] = texture;
            return texture;
        }

        /// <summary>Letter count.</summary>
        public static int LetterCount(string text) => text.Replace(" ", "").Replace("\n", "").Length;

        /// <summary>Draws only the first few letters (not cached).</summary>
        public static Texture2D RenderPartial(string text, int maxWidth, bool outline, int visibleLetters,
                                              bool leftAlign = false)
        {
            List<string> lines = Wrap(text.ToUpperInvariant(), maxWidth);
            int pad = outline ? 1 : 0; // room for the outline around the edge
            int textWidth = 1;
            foreach (var line in lines) textWidth = Mathf.Max(textWidth, Measure(line));
            int width = textWidth + pad * 2;
            int height = Mathf.Max(1, lines.Count * (GlyphHeight + LineGap) - LineGap) + pad * 2;

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var pixels = new Color32[width * height]; // starts fully transparent
            var white = new Color32(255, 255, 255, 255);
            int drawn = 0;

            for (int l = 0; l < lines.Count && drawn < visibleLetters; l++)
            {
                int x = pad + (leftAlign ? 0 : (textWidth - Measure(lines[l])) / 2); // centre the line unless left-aligned
                int top = height - 1 - pad - l * (GlyphHeight + LineGap);

                foreach (char c in lines[l])
                {
                    if (drawn >= visibleLetters) break;
                    if (c == ' ') { x += SpaceWidth + LetterGap; continue; }
                    var glyph = GetGlyph(c, out int left, out int glyphWidth);
                    for (int row = 0; row < GlyphHeight; row++)
                        for (int col = 0; col < glyphWidth; col++)
                            if (glyph[row][left + col] == '#')
                                pixels[(top - row) * width + x + col] = white;
                    x += glyphWidth + LetterGap;
                    drawn++;
                }
            }

            if (outline) AddOutline(pixels, width, height);

            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        /// <summary>Adds a black outline.</summary>
        static void AddOutline(Color32[] pixels, int width, int height)
        {
            var black = new Color32(0, 0, 0, 255);
            var lit = new bool[pixels.Length];
            for (int i = 0; i < pixels.Length; i++) lit[i] = pixels[i].a > 0;

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    if (lit[y * width + x]) continue;
                    bool touchesLetter = false;
                    for (int dy = -1; dy <= 1 && !touchesLetter; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
                            if (lit[ny * width + nx]) { touchesLetter = true; break; }
                        }
                    if (touchesLetter) pixels[y * width + x] = black;
                }
        }

        /// <summary>Word wrap.</summary>
        static List<string> Wrap(string text, int maxWidth)
        {
            var lines = new List<string>();
            foreach (string paragraph in text.Split('\n'))
            {
                var line = new StringBuilder();
                foreach (string word in paragraph.Split(' '))
                {
                    string attempt = line.Length == 0 ? word : line + " " + word;
                    if (line.Length > 0 && Measure(attempt) > maxWidth)
                    {
                        lines.Add(line.ToString());
                        line.Clear().Append(word);
                    }
                    else
                    {
                        line.Clear().Append(attempt);
                    }
                }
                lines.Add(line.ToString());
            }
            return lines;
        }

        /// <summary>Line width.</summary>
        static int Measure(string line)
        {
            int width = 0;
            foreach (char c in line)
            {
                if (c == ' ') width += SpaceWidth + LetterGap;
                else { GetGlyph(c, out _, out int w); width += w + LetterGap; }
            }
            return Mathf.Max(0, width - LetterGap);
        }

        /// <summary>Gets a letter.</summary>
        static string[] GetGlyph(char c, out int left, out int width)
        {
            if (!Glyphs.TryGetValue(c, out var glyph)) glyph = Glyphs['?']; // unknown character

            left = glyph[0].Length;
            int right = -1;
            foreach (string row in glyph)
                for (int col = 0; col < row.Length; col++)
                    if (row[col] == '#') { left = Mathf.Min(left, col); right = Mathf.Max(right, col); }

            width = right - left + 1;
            return glyph;
        }
    }
}
