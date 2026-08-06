using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public enum AttemptPhase
    {
        Observe,
        Focus,
        Approaching,
        Stealing,
        Resolved
    }

    public enum PrototypeScenario
    {
        Stable,
        AttentionReturns,
        PhoneHidden
    }

    public enum TheftWindowResult
    {
        Safe,
        Stealing,
        Success,
        NoPhone,
        Caught
    }

    public enum AttentionPhase
    {
        Distracted,
        BecomingAlert,
        Alert,
        BecomingDistracted
    }

    public enum DistractionMovementPolicy
    {
        StopAndFaceFocus,
        ContinueAndFaceTravel
    }

    public enum AttemptResolution
    {
        None,
        Success,
        Caught,
        NoPhone,
        Aborted
    }

    [Serializable]
    public struct RiskSnapshot
    {
        public bool PhoneExposed;
        public bool AttentionNarrowed;
        public Vector2 AttentionDirection;

        public RiskSnapshot(bool phoneExposed, bool attentionNarrowed, Vector2 attentionDirection)
        {
            PhoneExposed = phoneExposed;
            AttentionNarrowed = attentionNarrowed;
            AttentionDirection = attentionDirection.sqrMagnitude > 0.001f
                ? attentionDirection.normalized
                : Vector2.right;
        }
    }

    [Serializable]
    public readonly struct AttentionSnapshot
    {
        public readonly AttentionPhase Phase;
        public readonly float Angle;
        public readonly Vector2 Facing;

        public AttentionSnapshot(
            AttentionPhase phase,
            float angle,
            Vector2 facing)
        {
            Phase = phase;
            Angle = angle;
            Facing = facing.sqrMagnitude > 0.001f
                ? facing.normalized
                : Vector2.down;
        }

        public bool IsTheftPermissive =>
            AttentionTransitionPolicy.IsTheftPermissive(Phase);
    }

    public static class AttentionTransitionPolicy
    {
        public static bool IsTheftPermissive(AttentionPhase phase) =>
            phase == AttentionPhase.Distracted ||
            phase == AttentionPhase.BecomingAlert;

        public static AttentionPhase ResolvePhase(
            bool narrowingTowardDistracted,
            bool fullyNarrowed,
            bool fullyAlert)
        {
            if (narrowingTowardDistracted)
            {
                return fullyNarrowed
                    ? AttentionPhase.Distracted
                    : AttentionPhase.BecomingDistracted;
            }

            return fullyAlert
                ? AttentionPhase.Alert
                : AttentionPhase.BecomingAlert;
        }

        public static bool ValidateBehaviour(out string failure)
        {
            if (!IsTheftPermissive(AttentionPhase.Distracted) ||
                !IsTheftPermissive(AttentionPhase.BecomingAlert) ||
                IsTheftPermissive(AttentionPhase.Alert) ||
                IsTheftPermissive(AttentionPhase.BecomingDistracted))
            {
                failure =
                    "Attention theft matrix must be 45=yes, 45→360=yes, " +
                    "360=no, 360→45=no.";
                return false;
            }

            failure = string.Empty;
            return true;
        }
    }

    public static class NpcOrientationPolicy
    {
        public static Vector2 ResolveFacing(
            DistractionMovementPolicy movementPolicy,
            Vector2 travelDirection,
            Vector2 focusDirection,
            Vector2 fallbackDirection)
        {
            var preferred = movementPolicy ==
                            DistractionMovementPolicy.ContinueAndFaceTravel
                ? travelDirection
                : focusDirection;
            if (preferred.sqrMagnitude > 0.001f)
            {
                return preferred.normalized;
            }

            if (fallbackDirection.sqrMagnitude > 0.001f)
            {
                return fallbackDirection.normalized;
            }

            return Vector2.down;
        }

        public static bool ValidateBehaviour(out string failure)
        {
            var travelFacing = ResolveFacing(
                DistractionMovementPolicy.ContinueAndFaceTravel,
                Vector2.right,
                Vector2.up,
                Vector2.left);
            var focusFacing = ResolveFacing(
                DistractionMovementPolicy.StopAndFaceFocus,
                Vector2.right,
                Vector2.up,
                Vector2.left);
            if (Vector2.Dot(travelFacing, Vector2.right) < 0.999f ||
                Vector2.Dot(focusFacing, Vector2.up) < 0.999f)
            {
                failure =
                    "NPC orientation must face travel while moving and focus " +
                    "while stopped.";
                return false;
            }

            failure = string.Empty;
            return true;
        }
    }

    public static class TheftWindowEvaluator
    {
        public static TheftWindowResult Evaluate(
            bool phoneExposed,
            AttentionPhase attentionPhase,
            bool contactActive,
            bool progressComplete)
        {
            if (!contactActive)
            {
                return TheftWindowResult.Safe;
            }

            // Contact is dangerous immediately, before the progress bar moves,
            // and remains dangerous for every frame of the theft.
            if (!AttentionTransitionPolicy.IsTheftPermissive(attentionPhase))
            {
                return TheftWindowResult.Caught;
            }

            if (!progressComplete)
            {
                return TheftWindowResult.Stealing;
            }

            return phoneExposed
                ? TheftWindowResult.Success
                : TheftWindowResult.NoPhone;
        }

        public static TheftWindowResult Evaluate(
            RiskSnapshot snapshot,
            bool hasStartedStealing,
            bool progressComplete)
        {
            return Evaluate(
                snapshot.PhoneExposed,
                snapshot.AttentionNarrowed
                    ? AttentionPhase.Distracted
                    : AttentionPhase.Alert,
                hasStartedStealing,
                progressComplete);
        }

        public static TheftWindowResult EvaluateAtTheft(
            bool phoneVisible,
            bool distracted)
        {
            if (!distracted)
            {
                return TheftWindowResult.Caught;
            }

            return phoneVisible
                ? TheftWindowResult.Success
                : TheftWindowResult.NoPhone;
        }

        public static bool ValidateBehaviour(out string failure)
        {
            if (Evaluate(
                    true,
                    AttentionPhase.Alert,
                    false,
                    false) != TheftWindowResult.Safe ||
                Evaluate(
                    true,
                    AttentionPhase.Distracted,
                    true,
                    false) != TheftWindowResult.Stealing ||
                Evaluate(
                    true,
                    AttentionPhase.Distracted,
                    true,
                    true) != TheftWindowResult.Success ||
                Evaluate(
                    false,
                    AttentionPhase.Distracted,
                    true,
                    true) != TheftWindowResult.NoPhone ||
                Evaluate(
                    true,
                    AttentionPhase.BecomingAlert,
                    true,
                    false) != TheftWindowResult.Stealing ||
                Evaluate(
                    true,
                    AttentionPhase.Alert,
                    true,
                    false) != TheftWindowResult.Caught ||
                Evaluate(
                    false,
                    AttentionPhase.Alert,
                    true,
                    true) != TheftWindowResult.Caught ||
                Evaluate(
                    true,
                    AttentionPhase.BecomingDistracted,
                    true,
                    false) != TheftWindowResult.Caught)
            {
                failure =
                    "The shared theft resolver violated contact timing or the " +
                    "two-cue result matrix.";
                return false;
            }

            failure = string.Empty;
            return true;
        }
    }

    public static class TheftAttemptPositioning
    {
        private const float DefaultAbortStepDistance = 0.82f;

        public static Vector3 ShortAbortDestination(
            Vector3 actorPosition,
            Vector3 targetPosition,
            float distance = DefaultAbortStepDistance)
        {
            var away = actorPosition - targetPosition;
            away.z = 0f;
            if (away.sqrMagnitude < 0.0001f)
            {
                away = Vector3.down;
            }

            var destination = actorPosition +
                              away.normalized * Mathf.Max(0f, distance);
            destination.z = 0f;
            return destination;
        }
    }
}
