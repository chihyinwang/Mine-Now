using System;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    internal static class SupermarketScene1RouteGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Scene 1 Theft Routes")]
        public static void Validate()
        {
            if (!SupermarketScene1Controller.ValidateTheftRoutePolicy(
                    out var failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 theft-route validation failed: {failure}");
            }

            Debug.Log(
                "[SupermarketScene1] Deterministic theft-route checks passed.");
        }
    }
}
