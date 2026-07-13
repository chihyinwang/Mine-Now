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
            bool progressComplete,
            bool fullyAlert)
        {
            // The expanding awareness shape is the entire reaction window. The
            // first frame it reaches 360 degrees, the committed attempt is caught.
            if (fullyAlert)
            {
                return TheftWindowResult.Caught;
            }

            if (!hasStartedStealing)
            {
                return TheftWindowResult.Safe;
            }

            if (!progressComplete)
            {
                return TheftWindowResult.Stealing;
            }

            return snapshot.PhoneExposed
                ? TheftWindowResult.Success
                : TheftWindowResult.NoPhone;
        }
    }
}
