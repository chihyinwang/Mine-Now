using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public enum AttemptPhase
    {
        Observe,
        Focus,
        Approaching,
        Resolved
    }

    public enum RiskOutcome
    {
        Success,
        Alert,
        NoPhone
    }

    public enum PrototypeScenario
    {
        Stable,
        AttentionReturns,
        PhoneHidden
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

    public static class RiskEvaluator
    {
        public static RiskOutcome Evaluate(RiskSnapshot snapshot)
        {
            // Alert takes precedence when both conditions have failed: being seen is
            // the most immediate reason the committed attempt cannot continue.
            if (!snapshot.AttentionNarrowed)
            {
                return RiskOutcome.Alert;
            }

            return snapshot.PhoneExposed ? RiskOutcome.Success : RiskOutcome.NoPhone;
        }
    }
}
