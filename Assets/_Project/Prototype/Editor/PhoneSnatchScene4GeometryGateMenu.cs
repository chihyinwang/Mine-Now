using System;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    internal static class PhoneSnatchScene4GeometryGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Scene 4 Geometry Gate")]
        private static void Validate()
        {
            if (!PhoneSnatchScene4GeometryGateChecks.Validate(out var failure))
            {
                throw new InvalidOperationException(
                    $"Scene 4 Geometry Gameplay Gate 1 failed: {failure}");
            }

            Debug.Log(
                "[PhoneSnatchScene4] Geometry Gameplay Gate 1 deterministic " +
                "checks passed (shared evaluator/orientation, session retry " +
                "isolation, shared phone assets, three 1920x1080 Job Report " +
                "snapshots, contact outcomes, scenario data, local flow, two " +
                "Abort branches, recurring NPC staging, cardinal routes, " +
                "traffic clearance, one final resolution, 105s completion).");
        }
    }
}
