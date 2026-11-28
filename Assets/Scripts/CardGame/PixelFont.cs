using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// A tiny built-in pixel font (5x7 letters, all capitals). It turns a string into a small white
    /// picture, which the UI then shows scaled up with sharp pixels. Use UIHelpers.PixelLabel to put
    /// pixel text on screen.
    ///
    /// To add or redraw a letter, edit its 7 rows below: '#' is a lit pixel, '.' is empty.
    /// </summary>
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

        /// <summary>
        /// Draws the text as a white picture, centred, wrapping words so no line is wider than maxWidth
        /// (measured in font pixels, before scaling up).
        /// </summary>
        public static Texture2D Render(string text, int maxWidth)
        {
            string key = maxWidth + "|" + text;
            if (cache.TryGetValue(key, out var cached) && cached != null) return cached;

            List<string> lines = Wrap(text.ToUpperInvariant(), maxWidth);
            int width = 1;
            foreach (var line in lines) width = Mathf.Max(width, Measure(line));
            int height = Mathf.Max(1, lines.Count * (GlyphHeight + LineGap) - LineGap);

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var pixels = new Color32[width * height]; // starts fully transparent
            var white = new Color32(255, 255, 255, 255);

            for (int l = 0; l < lines.Count; l++)
            {
                int x = (width - Measure(lines[l])) / 2; // centre the line
                int top = height - 1 - l * (GlyphHeight + LineGap);

                foreach (char c in lines[l])
                {
                    if (c == ' ') { x += SpaceWidth + LetterGap; continue; }
                    var glyph = GetGlyph(c, out int left, out int glyphWidth);
                    for (int row = 0; row < GlyphHeight; row++)
                        for (int col = 0; col < glyphWidth; col++)
                            if (glyph[row][left + col] == '#')
                                pixels[(top - row) * width + x + col] = white;
                    x += glyphWidth + LetterGap;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            cache[key] = texture;
            return texture;
        }

        /// <summary>Splits text into lines that fit, breaking between words. "\n" forces a new line.</summary>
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

        /// <summary>Width of one line in font pixels.</summary>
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

        /// <summary>Finds the letter's pixels and trims empty columns so thin letters take less room.</summary>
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
