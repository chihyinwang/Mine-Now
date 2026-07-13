using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public sealed class PrototypePixelArtImportSettings : AssetPostprocessor
    {
        private const string DanceWestRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/PasserbyNPC01DanceWest";
        private const string WalkWestRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/PasserbyNPC01WalkWest";

        private void OnPreprocessTexture()
        {
            if (!IsPasserbyNpc01Asset(assetPath))
            {
                return;
            }

            Configure((TextureImporter)assetImporter);
        }

        [MenuItem("Mine Now/Prototype/Reimport Passerby NPC 01 Sprites")]
        public static void ApplyPasserbyNpc01Settings()
        {
            var roots = new[] { DanceWestRoot, WalkWestRoot };
            var frameCount = 0;
            foreach (var root in roots)
            {
                var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { root });
                frameCount += guids.Length;
                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                    {
                        continue;
                    }

                    Configure(importer);
                    importer.SaveAndReimport();
                }
            }

            Debug.Log($"[Mine Now Prototype] Applied pixel-art settings to {frameCount} Passerby NPC 01 frames.");
        }

        private static bool IsPasserbyNpc01Asset(string path)
        {
            return path.StartsWith(DanceWestRoot) || path.StartsWith(WalkWestRoot);
        }

        private static void Configure(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Default;
            importer.spriteImportMode = SpriteImportMode.None;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 256;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.isReadable = false;
        }
    }
}
