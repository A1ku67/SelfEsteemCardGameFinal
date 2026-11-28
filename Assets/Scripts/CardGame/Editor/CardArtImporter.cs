using UnityEditor;
using UnityEngine;

namespace SelfEsteem.EditorTools
{
    /// <summary>
    /// Any image dropped anywhere inside Assets/Resources/ (cards, backgrounds, enemies...) is automatically
    /// set up as a crisp pixel-art sprite (no blurring, no compression), so you don't have to change
    /// import settings by hand.
    /// </summary>
    public class CardArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/")) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;                            // keep pixels sharp
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
        }
    }
}
