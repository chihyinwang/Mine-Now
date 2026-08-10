using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class BusStopScene3SharedRulesGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Scene 3 Shared Rules")]
        public static void Validate()
        {
            if (!AttentionTransitionPolicy.ValidateBehaviour(out var failure) ||
                !NpcOrientationPolicy.ValidateBehaviour(out failure) ||
                !TheftWindowEvaluator.ValidateBehaviour(out failure) ||
                !InterventionOpportunityCatalog.Validate(out failure) ||
                !InterventionSessionState.ValidateBehaviour(out failure) ||
                !BusStopScene3Controller.ValidateSharedRules(out failure) ||
                !ValidateLookingForBusAssets(out failure) ||
                !ValidateAccompliceQueueRunningAssets(out failure) ||
                !ValidateQueueAngerAssets(out failure) ||
                !ValidateSnapshotAssets(out failure))
            {
                throw new UnityEditor.Build.BuildFailedException(
                    $"Scene 3 shared-rule validation failed: {failure}");
            }

            Debug.Log(
                "[BusStopScene3] Shared theft matrix, attention phases, " +
                "orientation policy, opportunity mapping, retry isolation, " +
                "selection neutrality, target-2 looking-for-bus animation, " +
                "accomplice queue-cut running timing and runtime clip, " +
                "queue cut-in anger timing and runtime clips, " +
                "early-completion policy, and three authored 1920x1080 " +
                "snapshots passed.");
        }

        private static bool ValidateAccompliceQueueRunningAssets(
            out string failure)
        {
            const string resourcePath =
                "Prototype/Art/Scene3Cast/npc-15/Actions/RunningWest/Loop";
            var frames = Resources.LoadAll<Texture2D>(resourcePath);
            if (frames.Length != 10 ||
                Mathf.Abs(
                    Scene3SpriteActor.AccompliceQueueRunFramesPerSecond -
                    12f) > 0.001f)
            {
                failure =
                    $"Resources/{resourcePath} requires the approved " +
                    $"10-frame, 12-FPS running loop; found {frames.Length} " +
                    "frames.";
                return false;
            }

            foreach (var frame in frames)
            {
                var assetPath = AssetDatabase.GetAssetPath(frame);
                if (frame.width != 160 ||
                    frame.height != 160 ||
                    AssetImporter.GetAtPath(assetPath) is not
                        TextureImporter importer ||
                    importer.filterMode != FilterMode.Point ||
                    importer.mipmapEnabled ||
                    importer.textureCompression !=
                        TextureImporterCompression.Uncompressed)
                {
                    failure =
                        $"{assetPath} must remain an uncompressed 160x160 " +
                        "running frame with Point filtering and no mipmaps.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateQueueAngerAssets(out string failure)
        {
            var expectedClips = new[]
            {
                (SpriteId: "npc-13", FrameCount: 23),
                (SpriteId: "npc-25-jacket", FrameCount: 26),
                (SpriteId: "npc-28-coat", FrameCount: 22)
            };
            foreach (var expected in expectedClips)
            {
                var resourcePath =
                    $"Prototype/Art/Scene3Cast/{expected.SpriteId}/Actions/" +
                    $"{Scene3SpriteActor.QueueCutInAngerActionFolder}/Action";
                var frames = Resources.LoadAll<Texture2D>(resourcePath);
                if (frames.Length != expected.FrameCount)
                {
                    failure =
                        $"Resources/{resourcePath} requires " +
                        $"{expected.FrameCount} approved runtime frames; " +
                        $"found {frames.Length}.";
                    return false;
                }

                foreach (var frame in frames)
                {
                    var assetPath = AssetDatabase.GetAssetPath(frame);
                    if (frame.width != 160 ||
                        frame.height != 160 ||
                        AssetImporter.GetAtPath(assetPath) is not
                            TextureImporter importer ||
                        importer.filterMode != FilterMode.Point ||
                        importer.mipmapEnabled ||
                        importer.textureCompression !=
                            TextureImporterCompression.Uncompressed)
                    {
                        failure =
                            $"{assetPath} must remain an uncompressed " +
                            "160x160 runtime frame with Point filtering and " +
                            "no mipmaps.";
                        return false;
                    }
                }
            }

            const string angerAnimation =
                "action/UnhappyCutInLineNorth/Action";
            foreach (var spriteId in new[]
                     {
                         "npc-25-jacket",
                         "npc-28-coat"
                     })
            {
                if (!PrototypePhoneSocketCatalog.TryGetPositions(
                        spriteId,
                        angerAnimation,
                        out var phoneSockets) ||
                    phoneSockets.Length != 1 ||
                    !phoneSockets[0].Visible)
                {
                    failure =
                        $"Scene 3 {spriteId} must keep one stable visible " +
                        "white-border phone socket during the cut-in anger " +
                        "animation.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateLookingForBusAssets(out string failure)
        {
            const string resourcePath =
                "Prototype/Art/Scene3Cast/npc-26-jacket/Actions/" +
                "LookingForBusEast/Loop";
            var frames = Resources.LoadAll<Texture2D>(resourcePath);
            if (frames.Length != 62)
            {
                failure =
                    $"Resources/{resourcePath} requires 62 approved frames; " +
                    $"found {frames.Length}.";
                return false;
            }

            foreach (var frame in frames)
            {
                var assetPath = AssetDatabase.GetAssetPath(frame);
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

            var socketAlias = Scene3SpriteActor.PhoneSocketAnimationAlias(
                "npc-26-jacket",
                "action/LookingForBusEast/Loop");
            if (socketAlias != "idle/east/Idle" ||
                !PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-26-jacket",
                    socketAlias,
                    out var pocketSockets) ||
                pocketSockets.Length == 0 ||
                !pocketSockets[0].Visible)
            {
                failure =
                    "Scene 3 target 2 looking-for-bus loop must reuse the " +
                    "approved east-facing coat-pocket phone socket.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateSnapshotAssets(out string failure)
        {
            var paths = new[]
            {
                "Prototype/UI/JobReport/Scene3/directions-annotated",
                "Prototype/UI/JobReport/Scene3/street-distraction-annotated",
                "Prototype/UI/JobReport/Scene3/boarding-annotated"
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
