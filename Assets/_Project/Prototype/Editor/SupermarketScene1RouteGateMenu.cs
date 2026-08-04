using System;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    internal static class SupermarketScene1RouteGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Scene 1 Gameplay")]
        public static void Validate()
        {
            if (!SupermarketScene1Controller.ValidateTheftRoutePolicy(
                    out var failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 theft-route validation failed: {failure}");
            }
            if (!SupermarketScene1Controller.ValidateCaughtFailurePolicy(
                    out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 caught-failure validation failed: {failure}");
            }

            Debug.Log(
                "[SupermarketScene1] Deterministic theft-route and caught-failure checks passed.");
        }
    }
}
