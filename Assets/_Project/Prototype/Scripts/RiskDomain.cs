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

    public static class TheftAttemptFeedback
    {
        public const string TooLateToSteal = "TOO LATE TO STEAL";
    }

    /// <summary>
    /// Shared cardinal-only movement for authored civilian routes. Keeping the
    /// axis choice in the common domain prevents scenes from reintroducing
    /// diagonal interpolation or distance-dependent walking speeds.
    /// </summary>
    public static class PrototypeCardinalMovement
    {
        private const float Epsilon = 0.001f;

        public static Vector3 Step(
            Vector3 current,
            Vector3 destination,
            float maxDistance,
            bool horizontalFirst = true)
        {
            if (horizontalFirst)
            {
                return PrototypeMovementModule.StepHorizontalFirst(
                    current,
                    destination,
                    maxDistance,
                    Epsilon);
            }

            var delta = destination - current;
            var moveHorizontally =
                Mathf.Abs(delta.x) > Epsilon &&
                (horizontalFirst || Mathf.Abs(delta.y) <= Epsilon);
            if (moveHorizontally)
            {
                current.x = Mathf.MoveTowards(
                    current.x,
                    destination.x,
                    maxDistance);
                return current;
            }

            if (Mathf.Abs(delta.y) > Epsilon)
            {
                current.y = Mathf.MoveTowards(
                    current.y,
                    destination.y,
                    maxDistance);
            }
            return current;
        }

        public static Vector3 PositionAlongPath(
            System.Collections.Generic.IReadOnlyList<Vector3> points,
            float distance)
        {
            if (points == null || points.Count == 0)
            {
                return Vector3.zero;
            }

            var remaining = Mathf.Max(0f, distance);
            for (var index = 0; index < points.Count - 1; index++)
            {
                var segmentLength = CardinalDistance(
                    points[index],
                    points[index + 1]);
                if (remaining <= segmentLength)
                {
                    return PositionAtDistance(
                        points[index],
                        points[index + 1],
                        remaining);
                }
                remaining -= segmentLength;
            }
            return points[points.Count - 1];
        }

        public static float PathLength(
            System.Collections.Generic.IReadOnlyList<Vector3> points)
        {
            if (points == null)
            {
                return 0f;
            }

            var total = 0f;
            for (var index = 0; index < points.Count - 1; index++)
            {
                total += CardinalDistance(points[index], points[index + 1]);
            }
            return total;
        }

        public static Vector2 DirectionAlongPath(
            System.Collections.Generic.IReadOnlyList<Vector3> points,
            float distance,
            Vector2 fallback)
        {
            if (points == null || points.Count < 2)
            {
                return fallback.sqrMagnitude > Epsilon
                    ? fallback.normalized
                    : Vector2.right;
            }

            var remaining = Mathf.Max(0f, distance);
            var lastDirection = fallback.sqrMagnitude > Epsilon
                ? fallback.normalized
                : Vector2.right;
            for (var index = 0; index < points.Count - 1; index++)
            {
                var segment = points[index + 1] - points[index];
                var segmentLength = CardinalDistance(
                    points[index],
                    points[index + 1]);
                if (segmentLength <= Epsilon)
                {
                    continue;
                }

                lastDirection = Mathf.Abs(segment.x) > Epsilon
                    ? new Vector2(Mathf.Sign(segment.x), 0f)
                    : new Vector2(0f, Mathf.Sign(segment.y));
                if (remaining < segmentLength)
                {
                    return lastDirection;
                }
                remaining -= segmentLength;
            }

            return lastDirection;
        }

        public static float CardinalDistance(Vector3 start, Vector3 end) =>
            Mathf.Abs(end.x - start.x) + Mathf.Abs(end.y - start.y);

        public static bool ValidateBehaviour(out string failure)
        {
            var points = new[]
            {
                Vector3.zero,
                Vector3.right,
                Vector3.right + Vector3.up
            };
            var step = Step(Vector3.zero, Vector3.one, 0.4f);
            var pathPosition = PositionAlongPath(points, 1.5f);
            var firstDirection = DirectionAlongPath(
                points,
                0.5f,
                Vector2.left);
            var cornerDirection = DirectionAlongPath(
                points,
                1f,
                Vector2.left);
            if (Vector3.Distance(step, new Vector3(0.4f, 0f, 0f)) > Epsilon ||
                Vector3.Distance(pathPosition, new Vector3(1f, 0.5f, 0f)) > Epsilon ||
                Mathf.Abs(PathLength(points) - 2f) > Epsilon ||
                Vector2.Distance(firstDirection, Vector2.right) > Epsilon ||
                Vector2.Distance(cornerDirection, Vector2.up) > Epsilon)
            {
                failure =
                    "The shared cardinal mover introduced a diagonal step or " +
                    "an incorrect authored-path position/direction.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static Vector3 PositionAtDistance(
            Vector3 start,
            Vector3 end,
            float distance)
        {
            var xDistance = Mathf.Abs(end.x - start.x);
            if (xDistance > Epsilon)
            {
                var xTravel = Mathf.Min(distance, xDistance);
                start.x += Mathf.Sign(end.x - start.x) * xTravel;
                distance -= xTravel;
            }

            if (distance > Epsilon)
            {
                var yDistance = Mathf.Abs(end.y - start.y);
                var yTravel = Mathf.Min(distance, yDistance);
                start.y += Mathf.Sign(end.y - start.y) * yTravel;
            }
            return start;
        }
    }
}
