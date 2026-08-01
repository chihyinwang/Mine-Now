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

    public static class TheftWindowEvaluator
    {
        public static TheftWindowResult Evaluate(
            RiskSnapshot snapshot,
            bool hasStartedStealing,
            bool progressComplete)
        {
            if (!hasStartedStealing)
            {
                return TheftWindowResult.Safe;
            }

            if (!progressComplete)
            {
                return TheftWindowResult.Stealing;
            }

            // Outcome is sampled once, at the moment the theft finishes. SEND is
            // a commitment to attempt the theft, never an eligibility check.
            return EvaluateAtTheft(
                snapshot.PhoneExposed,
                snapshot.AttentionNarrowed);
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
