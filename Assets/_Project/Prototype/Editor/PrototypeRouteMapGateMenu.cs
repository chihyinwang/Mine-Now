using System;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class PrototypeRouteMapGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Movement and Route Maps")]
        public static void Validate()
        {
            if (!PrototypeMovementModule.ValidateLegacyParity(out var failure))
            {
                throw new InvalidOperationException(
                    $"Shared movement parity failed: {failure}");
            }
            if (!PrototypeCardinalMovement.ValidateBehaviour(out failure))
            {
                throw new InvalidOperationException(
                    $"Shared cardinal movement failed: {failure}");
            }
            if (!PrototypeRouteMapCatalog.Validate(out failure))
            {
                throw new InvalidOperationException(
                    $"Route Map validation failed: {failure}");
            }
            if (!SupermarketScene1Controller.ValidateTheftRoutePolicy(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 route policy failed: {failure}");
            }
            if (!HighStreetScene2Controller.ValidateSharedRules(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 2 route policy failed: {failure}");
            }
            if (!BusStopScene3Controller.ValidateSharedRules(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 3 route policy failed: {failure}");
            }
            if (!PhoneSnatchScene4GeometryGateChecks.Validate(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 4 geometry policy failed: {failure}");
            }

            Debug.Log(
                "[Mine Now] Shared movement parity and Scene 1-4 named " +
                "Route Map validation passed.");
        }
    }
}
