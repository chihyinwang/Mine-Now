#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    /// <summary>
    /// Scene 2 keeps chroma anchors readable for runtime cleanup and imports
    /// normalized runtime animation frames with their authored transparency.
    /// The rule is scoped to this Resources folder only.
    /// </summary>
    public sealed class Scene2CastTextureImporter : AssetPostprocessor
    {
        private const string Scene2CastPath =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Scene2Cast/";
        private const string Scene2PropsPath =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Scene2Props/";

        [MenuItem("Tools/Mine Now/Reimport Scene 2 Cast")]
        public static void ReimportScene2Cast()
        {
            var guids = AssetDatabase.FindAssets(
                "t:Texture2D",
                new[]
                {
                    Scene2CastPath.TrimEnd('/'),
                    Scene2PropsPath.TrimEnd('/')
                });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                AssetDatabase.ImportAsset(
                    path,
                    ImportAssetOptions.ForceUpdate);
            }

            AssetDatabase.SaveAssets();
            Debug.Log(
                $"[HighStreetScene2] Reimported {guids.Length} Scene 2 cast and " +
                "prop textures with Point filtering, uncompressed pixels, and alpha.");
        }

        private void OnPreprocessTexture()
        {
            var isCast = assetPath.StartsWith(
                Scene2CastPath,
                System.StringComparison.Ordinal);
            var isProp = assetPath.StartsWith(
                Scene2PropsPath,
                System.StringComparison.Ordinal);
            if (!isCast && !isProp)
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.isReadable = isCast;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaSource = isProp || assetPath.Contains(
                "/runtime/",
                System.StringComparison.Ordinal)
                ? TextureImporterAlphaSource.FromInput
                : TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = importer.alphaSource ==
                TextureImporterAlphaSource.FromInput;
            importer.sRGBTexture = true;
        }
    }
}
#endif
