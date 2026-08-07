#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    /// <summary>
    /// Scene 2's lo-fi cast uses accepted native chroma anchors. Read access is
    /// scoped to this Resources folder so the runtime preview bridge can remove
    /// the green background without changing import policy for other scenes.
    /// </summary>
    public sealed class Scene2CastTextureImporter : AssetPostprocessor
    {
        private const string Scene2CastPath =
            "Assets/_Project/Prototype/Resources/Prototype/Art/Scene2Cast/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Scene2CastPath, System.StringComparison.Ordinal))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.isReadable = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.sRGBTexture = true;
        }
    }
}
#endif
