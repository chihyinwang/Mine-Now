using System;
using UnityEngine;

namespace MineNow.Prototype
{
    internal enum PhoneSnatchScene4CandidateId
    {
        Target1,
        Target2,
        Target3,
        TopAlertWalker,
        TopDistractedNoPhone,
        LowerAlertWalker,
        LowerDistractedNoPhone,
        InnerAlertWalker,
        InnerDistractedNoPhone
    }

    internal enum PhoneSnatchScene4CandidateStage
    {
        Hidden,
        Alert,
        Narrowing,
        Open,
        Recovering,
        Departing
    }

    internal enum PhoneSnatchScene4OperativeKind
    {
        Rider,
        Runner
    }

    internal enum PhoneSnatchScene4ReactionKind
    {
        Cry,
        ChaseBlocked,
        ChaseTripped
    }

    internal readonly struct PhoneSnatchScene4CandidateDefinition
    {
        public readonly string Name;
        public readonly Vector3 InitialPosition;
        public readonly Color Color;
        public readonly bool IsTrueTarget;
        public readonly int EventIndex;
        public readonly PhoneSnatchScene4OperativeKind Operative;
        public readonly PhoneSnatchScene4ReactionKind Reaction;

        public PhoneSnatchScene4CandidateDefinition(
            string name,
            Vector3 initialPosition,
            Color color,
            bool isTrueTarget,
            int eventIndex,
            PhoneSnatchScene4OperativeKind operative,
            PhoneSnatchScene4ReactionKind reaction)
        {
            Name = name;
            InitialPosition = initialPosition;
            Color = color;
            IsTrueTarget = isTrueTarget;
            EventIndex = eventIndex;
            Operative = operative;
            Reaction = reaction;
        }
    }

    internal readonly struct PhoneSnatchScene4CandidateFrame
    {
        public readonly bool Active;
        public readonly bool MarkMissed;
        public readonly Vector3 Position;
        public readonly PhoneSnatchScene4CandidateStage Stage;
        public readonly bool PhoneInHand;
        public readonly string DefaultAction;

        private PhoneSnatchScene4CandidateFrame(
            bool active,
            bool markMissed,
            Vector3 position,
            PhoneSnatchScene4CandidateStage stage,
            bool phoneInHand,
            string defaultAction)
        {
            Active = active;
            MarkMissed = markMissed;
            Position = position;
            Stage = stage;
            PhoneInHand = phoneInHand;
            DefaultAction = defaultAction;
        }

        public static PhoneSnatchScene4CandidateFrame Hidden(bool markMissed) =>
            new(
                false,
                markMissed,
                Vector3.zero,
                PhoneSnatchScene4CandidateStage.Hidden,
                false,
                string.Empty);

        public static PhoneSnatchScene4CandidateFrame Visible(
            Vector3 position,
            PhoneSnatchScene4CandidateStage stage,
            bool phoneInHand,
            string defaultAction) =>
            new(true, false, position, stage, phoneInHand, defaultAction);
    }

    /// <summary>
    /// Owns Scene 4's authored cast and time-indexed candidate choreography.
    /// The controller asks for a candidate frame instead of knowing individual
    /// appearance windows, positions, cue phases, or departure times.
    /// </summary>
    internal static class PhoneSnatchScene4Scenario
    {
        public const float Duration = 120f;

        private const float StreetEdge = 10.6f;
        private const float StationaryTransitionDuration = 5f;

        public static float DebugSeekTime(int index)
        {
            return index switch
            {
                0 => 12f,
                1 => 39f,
                2 => 83f,
                _ => throw new ArgumentOutOfRangeException(nameof(index), index, null)
            };
        }

        public static PhoneSnatchScene4CandidateDefinition Definition(
            PhoneSnatchScene4CandidateId id)
        {
            return id switch
            {
                PhoneSnatchScene4CandidateId.Target1 =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Target 1 — Upper Kerb / Crying Outcome",
                        new Vector3(-4.15f, 1.92f, 0f),
                        new Color(0.28f, 0.68f, 0.84f, 1f),
                        true,
                        0,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.Target2 =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Target 2 — Lower Kerb / Chase Blocked",
                        new Vector3(5.5f, -1.94f, 0f),
                        new Color(0.64f, 0.48f, 0.84f, 1f),
                        true,
                        1,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.ChaseBlocked),
                PhoneSnatchScene4CandidateId.Target3 =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Target 3 — Inland Pavement / Runner / Chase Tripped",
                        new Vector3(2.35f, 2.62f, 0f),
                        new Color(0.26f, 0.72f, 0.58f, 1f),
                        true,
                        2,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.ChaseTripped),
                PhoneSnatchScene4CandidateId.TopAlertWalker =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Decoy — Upper Pavement / Alert Walker",
                        new Vector3(0.1f, 2.72f, 0f),
                        new Color(0.82f, 0.5f, 0.3f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.TopDistractedNoPhone =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Decoy — Upper Pavement / Distracted / No Phone",
                        new Vector3(4.9f, 2.42f, 0f),
                        new Color(0.76f, 0.42f, 0.68f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.LowerAlertWalker =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Decoy — Lower Pavement / Alert Walker",
                        new Vector3(-0.4f, -2.85f, 0f),
                        new Color(0.78f, 0.66f, 0.34f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.LowerDistractedNoPhone =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Decoy — Lower Kerb / Distracted / No Phone",
                        new Vector3(-4.5f, -2.05f, 0f),
                        new Color(0.38f, 0.58f, 0.88f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.InnerAlertWalker =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Decoy — Lower Inner Pavement / Alert Walker",
                        new Vector3(3.9f, -3.05f, 0f),
                        new Color(0.84f, 0.48f, 0.54f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.InnerDistractedNoPhone =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Decoy — Upper Inner Pavement / Distracted / No Phone",
                        new Vector3(5.7f, 2.7f, 0f),
                        new Color(0.45f, 0.72f, 0.5f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.Cry),
                _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
            };
        }

        public static PhoneSnatchScene4CandidateFrame Evaluate(
            PhoneSnatchScene4CandidateId id,
            float time)
        {
            return id switch
            {
                PhoneSnatchScene4CandidateId.Target1 => EvaluateTarget1(time),
                PhoneSnatchScene4CandidateId.Target2 => EvaluateTarget2(time),
                PhoneSnatchScene4CandidateId.Target3 => EvaluateTarget3(time),
                PhoneSnatchScene4CandidateId.TopAlertWalker => EvaluateMovingDecoy(
                    time,
                    4f,
                    46f,
                    new Vector3(StreetEdge, 2.55f, 0f),
                    new Vector3(-StreetEdge, 2.55f, 0f),
                    0f),
                PhoneSnatchScene4CandidateId.TopDistractedNoPhone =>
                    EvaluateStationaryNoPhoneDecoy(
                        time,
                        7f,
                        43f,
                        new Vector3(4.9f, 2.42f, 0f)),
                PhoneSnatchScene4CandidateId.LowerAlertWalker => EvaluateMovingDecoy(
                    time,
                    27f,
                    74f,
                    new Vector3(-StreetEdge, -2.55f, 0f),
                    new Vector3(StreetEdge, -2.55f, 0f),
                    6f),
                PhoneSnatchScene4CandidateId.LowerDistractedNoPhone =>
                    EvaluateStationaryNoPhoneDecoy(
                        time,
                        30f,
                        72f,
                        new Vector3(-4.5f, -2.08f, 0f)),
                PhoneSnatchScene4CandidateId.InnerAlertWalker => EvaluateMovingDecoy(
                    time,
                    63f,
                    113f,
                    new Vector3(StreetEdge, -2.82f, 0f),
                    new Vector3(-StreetEdge, -2.82f, 0f),
                    12f),
                PhoneSnatchScene4CandidateId.InnerDistractedNoPhone =>
                    EvaluateStationaryNoPhoneDecoy(
                        time,
                        67f,
                        112f,
                        new Vector3(5.65f, 2.7f, 0f)),
                _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
            };
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget1(float time)
        {
            if (time < 5f || time >= 40f)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden(time >= 40f);
            }

            var stage = StageFor(time, 9f, 12f, 30f, 33f);
            return PhoneSnatchScene4CandidateFrame.Visible(
                AnchoredPosition(
                    time,
                    5f,
                    9f,
                    33f,
                    40f,
                    new Vector3(-StreetEdge, 1.92f, 0f),
                    new Vector3(-4.15f, 1.92f, 0f),
                    new Vector3(StreetEdge, 2.2f, 0f)),
                stage,
                HasPhoneInHand(stage),
                "WAITING NEAR KERB");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget2(float time)
        {
            if (time < 30f || time >= 67f)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden(time >= 67f);
            }

            var stage = StageFor(time, 36f, 39f, 57f, 60f);
            return PhoneSnatchScene4CandidateFrame.Visible(
                Vector3.Lerp(
                    new Vector3(StreetEdge, -1.94f, 0f),
                    new Vector3(-StreetEdge, -1.94f, 0f),
                    Mathf.InverseLerp(30f, 67f, time)),
                stage,
                HasPhoneInHand(stage),
                "WALKING BESIDE KERB");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget3(float time)
        {
            if (time < 65f || time >= 110f)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden(time >= 110f);
            }

            var stage = StageFor(time, 80f, 83f, 100f, 103f);
            return PhoneSnatchScene4CandidateFrame.Visible(
                AnchoredPosition(
                    time,
                    65f,
                    73f,
                    103f,
                    110f,
                    new Vector3(StreetEdge, 2.62f, 0f),
                    new Vector3(2.35f, 2.62f, 0f),
                    new Vector3(-StreetEdge, 2.78f, 0f)),
                stage,
                HasPhoneInHand(stage),
                "WALKING INLAND");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateMovingDecoy(
            float time,
            float start,
            float end,
            Vector3 entry,
            Vector3 exit,
            float phoneCueOffset)
        {
            if (time < start || time >= end)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden(false);
            }

            var phoneInHand = PhoneOnlyCue(time, phoneCueOffset);
            return PhoneSnatchScene4CandidateFrame.Visible(
                Vector3.Lerp(entry, exit, Mathf.InverseLerp(start, end, time)),
                PhoneSnatchScene4CandidateStage.Alert,
                phoneInHand,
                phoneInHand
                    ? "PHONE AT SIDE / ALERT / NOT USING"
                    : "ALERT PEDESTRIAN");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateStationaryNoPhoneDecoy(
            float time,
            float start,
            float end,
            Vector3 anchor)
        {
            if (time < start || time >= end)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden(false);
            }

            var stage = time < start + StationaryTransitionDuration
                ? PhoneSnatchScene4CandidateStage.Alert
                : time >= end - StationaryTransitionDuration
                    ? PhoneSnatchScene4CandidateStage.Recovering
                    : PhoneSnatchScene4CandidateStage.Open;
            return PhoneSnatchScene4CandidateFrame.Visible(
                AnchoredPosition(
                    time,
                    start,
                    start + StationaryTransitionDuration,
                    end - StationaryTransitionDuration,
                    end,
                    new Vector3(StreetEdge, anchor.y, 0f),
                    anchor,
                    new Vector3(-StreetEdge, anchor.y, 0f)),
                stage,
                false,
                stage == PhoneSnatchScene4CandidateStage.Open
                    ? "DISTRACTED / NO PHONE"
                    : "PASSING THROUGH");
        }

        private static bool PhoneOnlyCue(float time, float offset)
        {
            var phase = Mathf.Repeat(time + offset, 18f);
            return phase >= 3f && phase < 9f;
        }

        private static bool HasPhoneInHand(PhoneSnatchScene4CandidateStage stage)
        {
            return stage == PhoneSnatchScene4CandidateStage.Narrowing ||
                   stage == PhoneSnatchScene4CandidateStage.Open;
        }

        private static PhoneSnatchScene4CandidateStage StageFor(
            float time,
            float narrowingStart,
            float openStart,
            float openEnd,
            float recoveryEnd)
        {
            if (time < narrowingStart)
            {
                return PhoneSnatchScene4CandidateStage.Alert;
            }
            if (time < openStart)
            {
                return PhoneSnatchScene4CandidateStage.Narrowing;
            }
            if (time < openEnd)
            {
                return PhoneSnatchScene4CandidateStage.Open;
            }
            if (time < recoveryEnd)
            {
                return PhoneSnatchScene4CandidateStage.Recovering;
            }
            return PhoneSnatchScene4CandidateStage.Departing;
        }

        private static Vector3 AnchoredPosition(
            float time,
            float enterStart,
            float settleTime,
            float leaveStart,
            float leaveEnd,
            Vector3 entry,
            Vector3 anchor,
            Vector3 exit)
        {
            if (time < settleTime)
            {
                return Vector3.Lerp(
                    entry,
                    anchor,
                    Mathf.InverseLerp(enterStart, settleTime, time));
            }
            if (time < leaveStart)
            {
                return anchor;
            }
            return Vector3.Lerp(
                anchor,
                exit,
                Mathf.InverseLerp(leaveStart, leaveEnd, time));
        }
    }
}
