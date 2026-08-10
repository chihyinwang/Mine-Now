using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class HighStreetScene2SharedRulesGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Scene 2 Shared Rules")]
        public static void Validate()
        {
            if (!AttentionTransitionPolicy.ValidateBehaviour(out var failure) ||
                !NpcOrientationPolicy.ValidateBehaviour(out failure) ||
                !PrototypeCardinalMovement.ValidateBehaviour(out failure) ||
                !TheftWindowEvaluator.ValidateBehaviour(out failure) ||
                !InterventionOpportunityCatalog.Validate(out failure) ||
                !InterventionSessionState.ValidateBehaviour(out failure) ||
                !HighStreetScene2Controller.ValidateSharedRules(out failure) ||
                !ValidatePhoneAssets(out failure) ||
                !ValidateAnimationAssets(out failure) ||
                !ValidateCafePropAssets(out failure) ||
                !ValidateSnapshotAssets(out failure))
            {
                throw new UnityEditor.Build.BuildFailedException(
                    $"Scene 2 shared-rule validation failed: {failure}");
            }

            Debug.Log(
                "[HighStreetScene2] Shared theft matrix, attention phases, " +
                "orientation policy, opportunity mapping, retry isolation, " +
                "neutral selection, early completion, phone assets, target " +
                "and late-crowd animation clips, and three authored snapshots passed.");
        }

        private static bool ValidatePhoneAssets(out string failure)
        {
            foreach (var context in new[]
                     {
                         PrototypePhoneContext.HalfExposedHighContrastV3,
                         PrototypePhoneContext.PocketSideHighContrastV4,
                         Scene2SpriteActor.Npc24TablePhoneContext
                     })
            {
                var assets = PrototypePhoneAssetCatalog.Load(context);
                if (!assets.IsValid || assets.Highlight == null)
                {
                    failure = $"Shared phone context {context} is incomplete.";
                    return false;
                }

                foreach (var sprite in new[] { assets.Phone, assets.Highlight })
                {
                    var assetPath = AssetDatabase.GetAssetPath(sprite.texture);
                    if (AssetImporter.GetAtPath(assetPath) is not
                        TextureImporter importer ||
                        importer.filterMode != FilterMode.Point ||
                        importer.mipmapEnabled ||
                        importer.textureCompression !=
                        TextureImporterCompression.Uncompressed)
                    {
                        failure =
                            $"{assetPath} must use Point filtering, no mipmaps, " +
                            "and no compression.";
                        return false;
                    }
                }
            }

            var target3Phone = PrototypePhoneAssetCatalog.Load(
                Scene2SpriteActor.Npc24TablePhoneContext);
            if (target3Phone.Phone?.texture == null ||
                target3Phone.Phone.texture.name !=
                    "phone-handheld-back-case-v2" ||
                target3Phone.Highlight?.texture == null ||
                target3Phone.Highlight.texture.name !=
                    "phone-handheld-back-case-v2-highlight")
            {
                failure =
                    "Target 3 must load the white-border case-v2 phone and " +
                    "matching highlight texture at runtime.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateAnimationAssets(out string failure)
        {
            var clips = new[]
            {
                ("target-backpack-04/runtime/walking/north/frames/Start", 16),
                ("target-backpack-04/runtime/walking/north/frames/Loop", 12),
                ("target-backpack-04/runtime/walking/north/frames/Stop", 32),
                ("target-backpack-04/runtime/walking/west/frames/Loop", 10),
                ("target-backpack-04/runtime/walking-looking/west/frames/Loop", 10),
                ("target-totebag-08/runtime/walking/west/frames/Loop", 14),
                ("target-totebag-08/runtime/walking-notice/west/frames/Turn", 13),
                ("target-totebag-08/runtime/dance/south/frames/Loop", 10),
                ("target-totebag-08/runtime/walking-happy/west/frames/Loop", 11),
                ("npc-24/runtime/walking/west/frames/Loop", 10),
                ("npc-24/runtime/walking/east/frames/Loop", 10),
                ("npc-24/runtime/walking/south/frames/Loop", 10),
                ("npc-24/runtime/take-a-seat/east/frames/Action", 27),
                ("npc-24/runtime/seated-place-on-table/east/frames/Action", 29),
                ("npc-24/runtime/seated-talk/east/frames/Loop", 24),
                ("npc-24/runtime/seated-turn-to-thief/east/frames/Action", 4),
                ("npc-24/runtime/wait-and-block/east/frames/Loop", 27),
                ("npc-27/runtime/walking/west/frames/Loop", 10),
                ("npc-27/runtime/walking/east/frames/Loop", 10),
                ("npc-27/runtime/walking/north/frames/Loop", 10),
                ("npc-27/runtime/walking/south/frames/Loop", 10),
                ("npc-34/runtime/walking/west/frames/Loop", 12),
                ("npc-34/runtime/walking/east/frames/Loop", 12),
                ("npc-34/runtime/walking/north/frames/Loop", 12),
                ("npc-34/runtime/walking/south/frames/Loop", 12),
                ("npc-27/runtime/take-a-seat/west/frames/Action", 31),
                ("npc-27/runtime/seated-wait/west/frames/Loop", 10),
                ("npc-27/runtime/seated-talk/west/frames/Loop", 30),
                ("npc-27/runtime/seated-look-at-thief/west/frames/Hold", 1),
                ("street-performer-01/runtime/walking/north/frames/Loop", 12),
                ("street-performer-01/runtime/put-down-guitar/south/frames/Action", 72),
                ("street-performer-01/runtime/playing-guitar/south/frames/Loop", 72)
            };
            foreach (var (suffix, expectedCount) in clips)
            {
                var path = $"Prototype/Art/Scene2Cast/{suffix}";
                var textures = Resources.LoadAll<Texture2D>(path);
                if (textures.Length != expectedCount)
                {
                    failure =
                        $"Resources/{path} requires {expectedCount} frames; " +
                        $"found {textures.Length}.";
                    return false;
                }

                foreach (var texture in textures)
                {
                    var assetPath = AssetDatabase.GetAssetPath(texture);
                    if (AssetImporter.GetAtPath(assetPath) is not
                        TextureImporter importer ||
                        importer.alphaSource !=
                        TextureImporterAlphaSource.FromInput ||
                        !importer.alphaIsTransparency ||
                        importer.filterMode != FilterMode.Point ||
                        importer.mipmapEnabled ||
                        importer.textureCompression !=
                        TextureImporterCompression.Uncompressed)
                    {
                        failure =
                            $"{assetPath} must preserve input alpha and use " +
                            "Point filtering, no mipmaps, and no compression.";
                        return false;
                    }
                }
            }

            var lateAmbientClips = new[]
            {
                ("Prototype/Art/Scene1Ambient/npc-11/east/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-11/north/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-11/west/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-11/east/Idle", 1),
                ("Prototype/Art/Scene2Cast/npc-34/north/Idle", 1),
                ("Prototype/Art/Scene3Cast/npc-23-jacket/west/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-12/west/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-12/north/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-12/east/Loop", 10),
                ("Prototype/Art/Scene1Ambient/npc-12/west/Idle", 1)
            };
            foreach (var (path, expectedCount) in lateAmbientClips)
            {
                var textures = Resources.LoadAll<Texture2D>(path);
                if (textures.Length != expectedCount)
                {
                    failure =
                        $"Resources/{path} requires {expectedCount} late-crowd " +
                        $"animation frames; found {textures.Length}.";
                    return false;
                }

                foreach (var texture in textures)
                {
                    var assetPath = AssetDatabase.GetAssetPath(texture);
                    if (AssetImporter.GetAtPath(assetPath) is not
                        TextureImporter importer ||
                        importer.filterMode != FilterMode.Point ||
                        importer.mipmapEnabled ||
                        importer.textureCompression !=
                        TextureImporterCompression.Uncompressed)
                    {
                        failure =
                            $"{assetPath} must use Point filtering, no mipmaps, " +
                            "and no compression.";
                        return false;
                    }
                }
            }

            foreach (var direction in new[] { "south", "north", "west", "east" })
            {
                var path =
                    $"Prototype/Art/Scene2Cast/npc-14/{direction}/Idle";
                var textures = Resources.LoadAll<Texture2D>(path);
                if (textures.Length != 1)
                {
                    failure =
                        $"Resources/{path} requires the approved canonical " +
                        $"idle anchor; found {textures.Length}.";
                    return false;
                }

                var assetPath = AssetDatabase.GetAssetPath(textures[0]);
                if (AssetImporter.GetAtPath(assetPath) is not
                    TextureImporter importer ||
                    !importer.isReadable ||
                    importer.filterMode != FilterMode.Point ||
                    importer.mipmapEnabled ||
                    importer.textureCompression !=
                        TextureImporterCompression.Uncompressed)
                {
                    failure =
                        $"{assetPath} must remain readable with Point filtering, " +
                        "no mipmaps, and no compression for runtime chroma cleanup.";
                    return false;
                }
            }

            var thiefCafeClips = new[]
            {
                ("TalkingSouth/Loop", 8),
                ("StealPaperSouth/Action", 42),
                ("StealPaperSouthOverlay/Action", 42)
            };
            foreach (var (suffix, expectedCount) in thiefCafeClips)
            {
                var path = $"Prototype/Art/Thief03Scene2/{suffix}";
                var textures = Resources.LoadAll<Texture2D>(path);
                if (textures.Length != expectedCount)
                {
                    failure =
                        $"Resources/{path} requires {expectedCount} frames; " +
                        $"found {textures.Length}.";
                    return false;
                }

                foreach (var texture in textures)
                {
                    var assetPath = AssetDatabase.GetAssetPath(texture);
                    if (AssetImporter.GetAtPath(assetPath) is not
                        TextureImporter importer ||
                        importer.alphaSource !=
                        TextureImporterAlphaSource.FromInput ||
                        !importer.alphaIsTransparency ||
                        importer.filterMode != FilterMode.Point ||
                        importer.mipmapEnabled ||
                        importer.textureCompression !=
                        TextureImporterCompression.Uncompressed)
                    {
                        failure =
                            $"{assetPath} must preserve input alpha and use " +
                            "Point filtering, no mipmaps, and no compression.";
                        return false;
                    }
                }
            }

            const string thiefRunningPath =
                "Prototype/Art/Thief03Scene4/RunningWest/Loop";
            const int thiefRunningFrameCount = 10;
            var thiefRunningTextures =
                Resources.LoadAll<Texture2D>(thiefRunningPath);
            if (thiefRunningTextures.Length != thiefRunningFrameCount)
            {
                failure =
                    $"Resources/{thiefRunningPath} requires " +
                    $"{thiefRunningFrameCount} " +
                    $"frames; found {thiefRunningTextures.Length}.";
                return false;
            }

            foreach (var texture in thiefRunningTextures)
            {
                var assetPath = AssetDatabase.GetAssetPath(texture);
                if (AssetImporter.GetAtPath(assetPath) is not
                    TextureImporter importer ||
                    importer.alphaSource !=
                    TextureImporterAlphaSource.FromInput ||
                    !importer.alphaIsTransparency ||
                    importer.filterMode != FilterMode.Point ||
                    importer.mipmapEnabled ||
                    importer.textureCompression !=
                    TextureImporterCompression.Uncompressed)
                {
                    failure =
                        $"{assetPath} must preserve input alpha and use " +
                        "Point filtering, no mipmaps, and no compression.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateCafePropAssets(out string failure)
        {
            foreach (var resourcePath in new[]
                     {
                         "Prototype/Art/Scene2Props/cafe-chair-east-v2",
                         "Prototype/Art/Scene2Props/cafe-chair-west-v2",
                         "Prototype/Art/Scene2Props/cafe-square-table-v2"
                     })
            {
                var texture = Resources.Load<Texture2D>(resourcePath);
                if (texture == null)
                {
                    failure = $"Resources/{resourcePath} is missing.";
                    return false;
                }

                var assetPath = AssetDatabase.GetAssetPath(texture);
                if (AssetImporter.GetAtPath(assetPath) is not
                    TextureImporter importer ||
                    importer.alphaSource != TextureImporterAlphaSource.FromInput ||
                    !importer.alphaIsTransparency ||
                    importer.filterMode != FilterMode.Point ||
                    importer.mipmapEnabled ||
                    importer.textureCompression !=
                    TextureImporterCompression.Uncompressed)
                {
                    failure =
                        $"{assetPath} must preserve alpha and use Point " +
                        "filtering, no mipmaps, and no compression.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateSnapshotAssets(out string failure)
        {
            var paths = new[]
            {
                "Prototype/UI/JobReport/Scene2/shop-window-annotated",
                "Prototype/UI/JobReport/Scene2/street-performer-annotated",
                "Prototype/UI/JobReport/Scene2/cafe-table-annotated"
            };
            foreach (var resourcePath in paths)
            {
                var texture = Resources.Load<Texture2D>(resourcePath);
                if (texture == null ||
                    texture.width != 1920 ||
                    texture.height != 1080)
                {
                    failure =
                        $"Resources/{resourcePath}.png must be an authored " +
                        "1920x1080 snapshot.";
                    return false;
                }

                var assetPath = AssetDatabase.GetAssetPath(texture);
                if (AssetImporter.GetAtPath(assetPath) is not
                    TextureImporter importer ||
                    importer.filterMode != FilterMode.Point ||
                    importer.mipmapEnabled ||
                    importer.textureCompression !=
                    TextureImporterCompression.Uncompressed)
                {
                    failure =
                        $"{assetPath} must use Point filtering, no mipmaps, " +
                        "and no compression.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }
    }
}
