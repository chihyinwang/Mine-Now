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
        private const string ThiefWalkRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Thief01Walking";
        private const string ThiefStealRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Thief01Stealing";
        private const string Target02Root =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Target02";
        private const string Target03Root =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Target03";
        private const string Target01Root =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Target01";
        private const string StreetPerformerRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/StreetPerformer01";
        private const string Scene3CastRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Scene3Cast";
        private const string Thief03Scene134Root =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Thief03Scene134";
        private const string Thief03Scene2Root =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Thief03Scene2";
        private const string PhoneRoot =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Phone";
        private const string JobReportSnapshotRoot =
            "Assets/_Project/Prototype/Resources/Prototype/UI/JobReport";

        private void OnPreprocessTexture()
        {
            if (assetPath.StartsWith(JobReportSnapshotRoot))
            {
                Configure((TextureImporter)assetImporter, 2048);
                return;
            }

            if (!IsAnimatedPixelArtAsset(assetPath))
            {
                return;
            }

            Configure((TextureImporter)assetImporter, 256);
        }

        [MenuItem("Mine Now/Prototype/Reimport Animated Pixel Art")]
        public static void ApplyAnimatedPixelArtSettings()
        {
            var roots = new[]
            {
                DanceWestRoot,
                WalkWestRoot,
                ThiefWalkRoot,
                ThiefStealRoot,
                Target01Root,
                Target02Root,
                Target03Root,
                StreetPerformerRoot,
                Scene3CastRoot,
                Thief03Scene134Root,
                Thief03Scene2Root,
                PhoneRoot
            };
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

                    Configure(importer, 256);
                    importer.SaveAndReimport();
                }
            }

            Debug.Log($"[Mine Now Prototype] Applied pixel-art settings to {frameCount} animated frames.");
        }

        [MenuItem("Mine Now/Prototype/Reimport Job Report Snapshots")]
        public static void ApplyJobReportSnapshotSettings()
        {
            var guids = AssetDatabase.FindAssets(
                "t:Texture2D",
                new[] { JobReportSnapshotRoot });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                {
                    continue;
                }

                Configure(importer, 2048);
                importer.SaveAndReimport();
            }

            Debug.Log(
                $"[Mine Now Prototype] Applied point-filtered, uncompressed " +
                $"settings to {guids.Length} Job Report snapshots.");
        }

        private static bool IsAnimatedPixelArtAsset(string path)
        {
            return path.StartsWith(DanceWestRoot) ||
                   path.StartsWith(WalkWestRoot) ||
                   path.StartsWith(ThiefWalkRoot) ||
                   path.StartsWith(ThiefStealRoot) ||
                   path.StartsWith(Target01Root) ||
                   path.StartsWith(Target02Root) ||
                   path.StartsWith(Target03Root) ||
                   path.StartsWith(StreetPerformerRoot) ||
                   path.StartsWith(Scene3CastRoot) ||
                   path.StartsWith(Thief03Scene134Root) ||
                   path.StartsWith(Thief03Scene2Root) ||
                   path.StartsWith(PhoneRoot);
        }

        private static void Configure(TextureImporter importer, int maxTextureSize)
        {
            importer.textureType = TextureImporterType.Default;
            importer.spriteImportMode = SpriteImportMode.None;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = maxTextureSize;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.isReadable = false;
            foreach (var platform in new[]
                     {
                         "DefaultTexturePlatform",
                         "Standalone",
                         "WebGL"
                     })
            {
                var settings = importer.GetPlatformTextureSettings(platform);
                settings.name = platform;
                settings.maxTextureSize = maxTextureSize;
                settings.textureCompression =
                    TextureImporterCompression.Uncompressed;
                importer.SetPlatformTextureSettings(settings);
            }
        }
    }
}
