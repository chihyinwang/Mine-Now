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
                !ValidateSnapshotAssets(out failure))
            {
                throw new UnityEditor.Build.BuildFailedException(
                    $"Scene 3 shared-rule validation failed: {failure}");
            }

            Debug.Log(
                "[BusStopScene3] Shared theft matrix, attention phases, " +
                "orientation policy, opportunity mapping, retry isolation, " +
                "selection neutrality, target-2 looking-for-bus animation, " +
                "early-completion policy, and three authored 1920x1080 " +
                "snapshots passed.");
        }

        private static bool ValidateLookingForBusAssets(out string failure)
        {
            const string resourcePath =
                "Prototype/Art/Scene3Cast/npc-26-jacket/Actions/" +
                "LookingForBusEast/Loop";
            var frames = Resources.LoadAll<Texture2D>(resourcePath);
            if (frames.Length != 35)
            {
                failure =
                    $"Resources/{resourcePath} requires 35 approved frames; " +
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
