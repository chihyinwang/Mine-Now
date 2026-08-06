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
            if (!SupermarketScene1Controller.ValidateCaughtRetryPolicy(
                    out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 caught-retry validation failed: {failure}");
            }
            if (!SupermarketScene1Controller.
                    ValidateTheftActionAvailabilityPolicy(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 theft-action validation failed: {failure}");
            }
            if (!SupermarketScene1Controller.
                    ValidatePostTheftTargetContinuationPolicy(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 post-theft continuation validation failed: {failure}");
            }
            if (!SupermarketScene1Controller.
                    ValidateTarget1MissingPhoneExitSequencePolicy(out failure))
            {
                throw new InvalidOperationException(
                    $"Scene 1 Target 1 checkout animation validation failed: {failure}");
            }
            if (!AttentionTransitionPolicy.ValidateBehaviour(out failure))
            {
                throw new InvalidOperationException(
                    $"Shared attention transition validation failed: {failure}");
            }
            if (!NpcOrientationPolicy.ValidateBehaviour(out failure) ||
                !TheftWindowEvaluator.ValidateBehaviour(out failure))
            {
                throw new InvalidOperationException(
                    $"Shared NPC/theft policy validation failed: {failure}");
            }
            if (!InterventionOpportunityCatalog.Validate(out failure))
            {
                throw new InvalidOperationException(
                    $"Intervention opportunity catalog validation failed: {failure}");
            }
            if (!InterventionSessionState.ValidateBehaviour(out failure))
            {
                throw new InvalidOperationException(
                    $"Intervention session validation failed: {failure}");
            }

            Debug.Log(
                "[SupermarketScene1] Deterministic route, Caught retry, early completion, " +
                "Target 1 checkout animation, and intervention-session checks passed.");
        }

    }
}
