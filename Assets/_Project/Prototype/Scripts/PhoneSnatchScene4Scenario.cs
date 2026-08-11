using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    internal enum PhoneSnatchScene4CandidateId
    {
        Target1,
        Target2,
        Target3,
        RecurringPhoneAlert,
        RecurringDistractedNoPhone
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
        ChaseTripped,
        ShockCryRun
    }

    internal static class PhoneSnatchScene4MovementTiming
    {
        public const float PedestrianSpeed = 1f;
    }

    internal static class PhoneSnatchScene4AftermathTiming
    {
        public const float CryLeadInDuration = 0.5f;
        public const float CryHoldDuration = 2.5f;
        public const float TrippedHoldDuration = 5f;
        public const float BlockedChaseDuration = 2.25f;
        public const float DepartureSpeed =
            PhoneSnatchScene4MovementTiming.PedestrianSpeed;

        public static bool CanRiderReturn(
            bool targetSecured,
            bool aftermathComplete) =>
            !targetSecured || aftermathComplete;

        public static bool UsesTargetOneDistressedWalk(
            bool targetSecured,
            bool departing) =>
            targetSecured && departing;
    }

    internal static class PhoneSnatchScene4TrafficGeometry
    {
        private const float RoadCentreY = 0.62f;
        internal const float PostImpactRetreatDistance = 0.05f;
        internal const float PostImpactRetreatDuration = 0.35f;

        public static readonly Vector3 ImpactPoint =
            new(2.25f, 0.18f, 0f);

        public static Vector3 CarAPosition(float localTime)
        {
            var approach = ApproachProgress(localTime);
            var retreat = RetreatProgress(localTime);
            return new Vector3(
                Mathf.Lerp(-11.5f, 1.45f, approach) -
                    PostImpactRetreatDistance * retreat,
                Mathf.Lerp(
                    RoadCentreY + 0.48f,
                    RoadCentreY - 0.44f,
                    SwerveProgress(localTime)),
                0f);
        }

        public static Vector3 CarBPosition(float localTime)
        {
            var position = Vector3.Lerp(
                new Vector3(11.5f, RoadCentreY - 0.44f, 0f),
                new Vector3(3.05f, RoadCentreY - 0.44f, 0f),
                ApproachProgress(localTime));
            position.x += PostImpactRetreatDistance * RetreatProgress(localTime);
            return position;
        }

        public static float SwerveProgress(float localTime) =>
            Mathf.InverseLerp(
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime - 1f,
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime,
                localTime);

        internal static float RetreatProgress(float localTime) =>
            Mathf.SmoothStep(
                0f,
                1f,
                Mathf.InverseLerp(
                    PhoneSnatchScene4Scenario.Segment3IncidentImpactTime,
                    PhoneSnatchScene4Scenario.Segment3IncidentImpactTime +
                        PostImpactRetreatDuration,
                    localTime));

        private static float ApproachProgress(float localTime) =>
            Mathf.InverseLerp(
                PhoneSnatchScene4Scenario.Segment3IncidentApproachStart,
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime,
                localTime);
    }

    internal static class PhoneSnatchScene4RiderGeometry
    {
        public const float CameraHalfWidth = 8.35f;
        public const float VisualHalfWidth = 0.6f;
        public const float PatrolLimitX = 7.2f;
        public const float ExitX = 10.6f;

        public static bool PatrolRigRemainsVisible =>
            PatrolLimitX + VisualHalfWidth < CameraHalfWidth;
    }

    internal readonly struct PhoneSnatchScene4SegmentDefinition
    {
        public readonly int Index;
        public readonly string Name;
        public readonly PhoneSnatchScene4CandidateId Target;
        public readonly PhoneSnatchScene4CandidateId[] Decoys;
        public readonly PhoneSnatchScene4OperativeKind Operative;
        public readonly PhoneSnatchScene4ReactionKind Reaction;
        public readonly int PopulationCap;
        public readonly float EntryEnd;
        public readonly float FirstWindowStart;
        public readonly float FirstWindowEnd;
        public readonly float RecoveryEnd;
        public readonly float SecondWindowStart;
        public readonly float FinalWindowEnd;
        public readonly float TotalDuration;

        public PhoneSnatchScene4SegmentDefinition(
            int index,
            string name,
            PhoneSnatchScene4CandidateId target,
            PhoneSnatchScene4CandidateId[] decoys,
            PhoneSnatchScene4OperativeKind operative,
            PhoneSnatchScene4ReactionKind reaction,
            int populationCap,
            float entryEnd,
            float firstWindowStart,
            float firstWindowEnd,
            float recoveryEnd,
            float secondWindowStart,
            float finalWindowEnd,
            float totalDuration)
        {
            Index = index;
            Name = name;
            Target = target;
            Decoys = decoys;
            Operative = operative;
            Reaction = reaction;
            PopulationCap = populationCap;
            EntryEnd = entryEnd;
            FirstWindowStart = firstWindowStart;
            FirstWindowEnd = firstWindowEnd;
            RecoveryEnd = recoveryEnd;
            SecondWindowStart = secondWindowStart;
            FinalWindowEnd = finalWindowEnd;
            TotalDuration = totalDuration;
        }

        public bool HasSecondWindow => SecondWindowStart >= 0f;

        public bool HasAbortTest => HasSecondWindow;

        public bool IsCorrectAbortMoment(float localTime) =>
            HasAbortTest &&
            (Index == 1
                ? localTime >= FirstWindowEnd &&
                  localTime <
                      PhoneSnatchScene4Scenario.Target2FirstStopTime ||
                  localTime >= FinalWindowEnd &&
                  localTime <
                      PhoneSnatchScene4Scenario.Target2FinalStopTime
                : localTime >= FirstWindowEnd &&
                  localTime < RecoveryEnd);
    }

    internal readonly struct PhoneSnatchScene4CandidateDefinition
    {
        public readonly string Name;
        public readonly Vector3 InitialPosition;
        public readonly Color Color;
        public readonly bool IsTrueTarget;
        public readonly int SegmentIndex;
        public readonly PhoneSnatchScene4OperativeKind Operative;
        public readonly PhoneSnatchScene4ReactionKind Reaction;

        public PhoneSnatchScene4CandidateDefinition(
            string name,
            Vector3 initialPosition,
            Color color,
            bool isTrueTarget,
            int segmentIndex,
            PhoneSnatchScene4OperativeKind operative,
            PhoneSnatchScene4ReactionKind reaction)
        {
            Name = name;
            InitialPosition = initialPosition;
            Color = color;
            IsTrueTarget = isTrueTarget;
            SegmentIndex = segmentIndex;
            Operative = operative;
            Reaction = reaction;
        }
    }

    internal readonly struct PhoneSnatchScene4CandidateFrame
    {
        public readonly bool Active;
        public readonly Vector3 Position;
        public readonly PhoneSnatchScene4CandidateStage Stage;
        public readonly bool PhoneInHand;
        public readonly string DefaultAction;

        private PhoneSnatchScene4CandidateFrame(
            bool active,
            Vector3 position,
            PhoneSnatchScene4CandidateStage stage,
            bool phoneInHand,
            string defaultAction)
        {
            Active = active;
            Position = position;
            Stage = stage;
            PhoneInHand = phoneInHand;
            DefaultAction = defaultAction;
        }

        public static PhoneSnatchScene4CandidateFrame Hidden() =>
            new(
                false,
                Vector3.zero,
                PhoneSnatchScene4CandidateStage.Hidden,
                false,
                string.Empty);

        public static PhoneSnatchScene4CandidateFrame Visible(
            Vector3 position,
            PhoneSnatchScene4CandidateStage stage,
            bool phoneInHand,
            string defaultAction) =>
            new(true, position, stage, phoneInHand, defaultAction);
    }

    internal readonly struct PhoneSnatchScene4AmbientPathPoint
    {
        public readonly float Time;
        public readonly Vector3 Position;

        public PhoneSnatchScene4AmbientPathPoint(
            float time,
            Vector3 position)
        {
            Time = time;
            Position = position;
        }
    }

    internal readonly struct PhoneSnatchScene4AmbientDefinition
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string SpriteId;
        public readonly Color Color;
        public readonly bool ReuseScene1Walking;
        public readonly bool SupportsPhone;
        public readonly Vector2 FocusDirection;
        public readonly float PhoneStart;
        public readonly float PhoneEnd;
        public readonly float DistractedStart;
        public readonly float DistractedEnd;
        public readonly PhoneSnatchScene4AmbientPathPoint[] Path;

        public PhoneSnatchScene4AmbientDefinition(
            string id,
            string name,
            string spriteId,
            Color color,
            bool reuseScene1Walking,
            bool supportsPhone,
            Vector2 focusDirection,
            float phoneStart,
            float phoneEnd,
            float distractedStart,
            float distractedEnd,
            params PhoneSnatchScene4AmbientPathPoint[] path)
        {
            Id = id;
            Name = name;
            SpriteId = spriteId;
            Color = color;
            ReuseScene1Walking = reuseScene1Walking;
            SupportsPhone = supportsPhone;
            FocusDirection = focusDirection;
            PhoneStart = phoneStart;
            PhoneEnd = phoneEnd;
            DistractedStart = distractedStart;
            DistractedEnd = distractedEnd;
            Path = path ?? Array.Empty<PhoneSnatchScene4AmbientPathPoint>();
        }

        public float ActiveStart => Path.Length == 0 ? 0f : Path[0].Time;
        public float ActiveEnd => Path.Length == 0 ? 0f : Path[^1].Time;
        public Vector3 InitialPosition =>
            Path.Length == 0 ? Vector3.zero : Path[0].Position;
    }

    /// <summary>
    /// Scene 4's authored three-segment definition. All candidate choreography
    /// is evaluated against the current segment's local clock.
    /// </summary>
    internal static class PhoneSnatchScene4Scenario
    {
        public const int SegmentCount = 3;
        public const int CandidateCount = 5;
        public const int AmbientIdentityCount = 6;
        public const int AmbientDefinitionCount = 21;
        public const int AmbientPeakConcurrentCount = 6;
        public const int AmbientLateUpperWalkwayCap = 2;
        public const float AttentionTransitionDuration = 2.4f;
        internal const float Target1ArrivalTime = 4.8f;
        internal const float Target1PhoneRaiseStart = 5f;
        public const float Segment3IncidentApproachStart = 0f;
        public const float Segment3IncidentImpactTime = 3f;
        public const float Segment3IncidentWitnessStopTime =
            Segment3IncidentImpactTime + 1f;
        public const int Segment3TargetShockFrameCount = 19;
        public const int Segment3TargetShockLoopCount = 2;
        public const float Segment3TargetShockFramesPerSecond = 10f;
        public const float Segment3TargetShockDuration =
            Segment3TargetShockFrameCount * Segment3TargetShockLoopCount /
            Segment3TargetShockFramesPerSecond;
        public const float Segment3TargetPhoneRaiseStart =
            Segment3IncidentWitnessStopTime + Segment3TargetShockDuration;
        public const float Segment3TargetPhoneFramesPerSecond = 10f;
        public const int Segment3TargetPhoneActionLastFrame = 23;
        public const int Segment3TargetPhoneRevealFrame = 5;
        public const float Segment3TargetPhoneRevealTime =
            Segment3TargetPhoneRaiseStart +
            Segment3TargetPhoneRevealFrame /
            Segment3TargetPhoneFramesPerSecond;
        public const float Segment3IncidentCrowdEnd = 24.8f;
        public const float Segment3CombinedWindowEnd = 20.2f;
        public const float Segment3RecoveryEnd =
            Segment3CombinedWindowEnd + AttentionTransitionDuration;

        internal static readonly Vector3 Segment3TargetStop =
            new(1.45f, 2.62f, 0f);
        internal static readonly Vector3 Segment3TargetSegmentEntry =
            new(5.45f, Segment3TargetStop.y, 0f);
        internal static readonly Vector3 Segment3TargetTransitionEntry =
            new(9.45f, Segment3TargetStop.y, 0f);
        internal static readonly Vector3 Segment3PhoneAlertStop =
            new(1f, 1.82f, 0f);
        internal static readonly Vector3 Segment3DistractedStop =
            new(3.55f, 2.14f, 0f);

        internal const float Target2TransitionEntryX = 10.2f;
        internal const float Target2PhoneRaiseDuration = 1f;
        internal const float Target2PhoneStowDuration = 1f;
        internal const int Target2PhoneRevealFrame = 4;
        internal const int Target2PhoneReadyFrame = 11;
        internal const float Target2TransitionRaiseStart = -1f;
        internal const float Target2FirstRecoveryStart = 2f;
        internal const float Target2FirstStopTime = 4.4f;
        internal const float Target2FirstResumeTime = 8.4f;
        internal const float Target2SecondNarrowingStart =
            Target2FirstResumeTime;
        internal const float Target2SecondRaiseStart = 9.8f;
        internal const float Target2FinalRecoveryStart = 15f;
        internal const float Target2FinalStopTime = 17.4f;
        internal const float Target2FinalResumeTime = 20.4f;
        internal const float Target2RetireTime = 24f;

        private const float StreetEdge = 10.8f;

        private static readonly PhoneSnatchScene4AmbientDefinition[]
            AmbientDefinitions =
        {
            new(
                "U1",
                "Upper U1 — Alert Commuter",
                "npc-25-jacket",
                new Color(0.3f, 0.64f, 0.88f, 1f),
                true,
                true,
                Vector2.down,
                0f,
                17f,
                -1f,
                -1f,
                new(0f, new Vector3(-5.8f, 3.33f, 0f)),
                new(16.4f, new Vector3(10.6f, 3.33f, 0f)),
                new(17f, new Vector3(10.6f, 3.33f, 0f))),
            new(
                "U2",
                "Upper U2 — Window Watcher",
                "npc-13",
                new Color(0.66f, 0.42f, 0.74f, 1f),
                true,
                false,
                Vector2.down,
                -1f,
                -1f,
                2f,
                6f,
                new(0f, new Vector3(4.8f, 3.33f, 0f)),
                new(2f, new Vector3(2.8f, 3.33f, 0f)),
                new(6f, new Vector3(2.8f, 3.33f, 0f)),
                new(13.8f, new Vector3(10.6f, 3.33f, 0f)),
                new(14.5f, new Vector3(10.6f, 3.33f, 0f))),
            new(
                "U3",
                "Upper U3 — Address Checker",
                "npc-14",
                new Color(0.32f, 0.74f, 0.54f, 1f),
                true,
                false,
                Vector2.down,
                -1f,
                -1f,
                19f,
                22.5f,
                new(12f, new Vector3(-10.6f, 3.33f, 0f)),
                new(19f, new Vector3(-3.6f, 3.33f, 0f)),
                new(22.5f, new Vector3(-3.6f, 3.33f, 0f)),
                new(36.7f, new Vector3(10.6f, 3.33f, 0f)),
                new(37.2f, new Vector3(10.6f, 3.33f, 0f))),
            new(
                "U4",
                "Upper U4 — Two-second Message",
                "npc-10",
                new Color(0.38f, 0.72f, 0.52f, 1f),
                true,
                true,
                Vector2.down,
                31f,
                33f,
                31f,
                33f,
                new(25f, new Vector3(-10.6f, 3.33f, 0f)),
                new(31f, new Vector3(-4.6f, 3.33f, 0f)),
                new(33f, new Vector3(-4.6f, 3.33f, 0f)),
                new(48.2f, new Vector3(10.6f, 3.33f, 0f)),
                new(48.8f, new Vector3(10.6f, 3.33f, 0f))),
            new(
                "U5",
                "Upper U5 — Missed-turn Pedestrian",
                "npc-13",
                new Color(0.66f, 0.42f, 0.74f, 1f),
                true,
                false,
                Vector2.down,
                -1f,
                -1f,
                43.6f,
                48.6f,
                new(38f, new Vector3(-10.6f, 3.33f, 0f)),
                new(43.6f, new Vector3(-5f, 3.33f, 0f)),
                new(48.6f, new Vector3(-5f, 3.33f, 0f)),
                new(54.2f, new Vector3(-10.6f, 3.33f, 0f))),
            new(
                "U6",
                "Upper U6 — Alert Westbound Commuter",
                "npc-25-jacket",
                new Color(0.3f, 0.64f, 0.88f, 1f),
                true,
                true,
                Vector2.down,
                49f,
                70.3f,
                -1f,
                -1f,
                new(49f, new Vector3(10.6f, 3.33f, 0f)),
                new(70.2f, new Vector3(-10.6f, 3.33f, 0f)),
                new(70.3f, new Vector3(-10.6f, 3.33f, 0f))),
            new(
                "U7",
                "Upper U7 — Brief Landmark Check",
                "npc-10",
                new Color(0.38f, 0.72f, 0.52f, 1f),
                true,
                false,
                Vector2.down,
                -1f,
                -1f,
                61.3f,
                63.5f,
                new(58.5f, new Vector3(-10.6f, 3.33f, 0f)),
                new(61.3f, new Vector3(-7.8f, 3.33f, 0f)),
                new(63.5f, new Vector3(-7.8f, 3.33f, 0f)),
                new(66.3f, new Vector3(-10.6f, 3.33f, 0f))),
            new(
                "U8",
                "Upper U8 — Incident-blocked Turnaround",
                "npc-13",
                new Color(0.66f, 0.42f, 0.74f, 1f),
                true,
                false,
                Vector2.down,
                -1f,
                -1f,
                82.7f,
                87.2f,
                new(70.3f, new Vector3(-10.6f, 3.33f, 0f)),
                new(82.7f, new Vector3(1.8f, 3.33f, 0f)),
                new(87.2f, new Vector3(1.8f, 3.33f, 0f)),
                new(99.6f, new Vector3(-10.6f, 3.33f, 0f)),
                new(99.7f, new Vector3(-10.6f, 3.33f, 0f))),
            new(
                "U9",
                "Upper U9 — Late Alert Commuter",
                "npc-25-jacket",
                new Color(0.3f, 0.64f, 0.88f, 1f),
                true,
                true,
                Vector2.down,
                95.5f,
                117f,
                -1f,
                -1f,
                new(95.5f, new Vector3(10.6f, 3.33f, 0f)),
                new(116.7f, new Vector3(-10.6f, 3.33f, 0f)),
                new(117f, new Vector3(-10.6f, 3.33f, 0f))),
            new(
                "U10",
                "Upper U10 — Late Two-second Message",
                "npc-10",
                new Color(0.38f, 0.72f, 0.52f, 1f),
                true,
                true,
                Vector2.down,
                103f,
                105f,
                103f,
                105f,
                new(101f, new Vector3(-10.6f, 3.33f, 0f)),
                new(103f, new Vector3(-8.6f, 3.33f, 0f)),
                new(105f, new Vector3(-8.6f, 3.33f, 0f)),
                new(124.2f, new Vector3(10.6f, 3.33f, 0f)),
                new(124.3f, new Vector3(10.6f, 3.33f, 0f))),
            new(
                "L1",
                "Lower L1 — Ride-hail Watcher",
                "npc-10",
                new Color(0.38f, 0.72f, 0.52f, 1f),
                true,
                false,
                Vector2.up,
                -1f,
                -1f,
                3.2f,
                10.2f,
                new(0f, new Vector3(6.4f, -3.05f, 0f)),
                new(3.2f, new Vector3(3.2f, -3.05f, 0f)),
                new(10.2f, new Vector3(3.2f, -3.05f, 0f)),
                new(11.4f, new Vector3(4.4f, -3.05f, 0f)),
                new(17.6f, new Vector3(10.6f, -3.05f, 0f)),
                new(17.7f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L2",
                "Lower L2 — Alert Eastbound Commuter",
                "npc-12",
                new Color(0.34f, 0.76f, 0.54f, 1f),
                true,
                true,
                Vector2.up,
                0f,
                20f,
                -1f,
                -1f,
                new(0f, new Vector3(-6.5f, -3.05f, 0f)),
                new(4f, new Vector3(-2.5f, -3.05f, 0f)),
                new(6f, new Vector3(-2.5f, -3.05f, 0f)),
                new(19.1f, new Vector3(10.6f, -3.05f, 0f)),
                new(20f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L3",
                "Lower L3 — Alert Jacket Commuter",
                "npc-23-jacket",
                new Color(0.92f, 0.58f, 0.2f, 1f),
                false,
                true,
                Vector2.up,
                11f,
                33f,
                -1f,
                -1f,
                new(11f, new Vector3(-10.6f, -3.05f, 0f)),
                new(32.2f, new Vector3(10.6f, -3.05f, 0f)),
                new(33f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L4",
                "Lower L4 — Two-second Message",
                "npc-25-jacket",
                new Color(0.3f, 0.64f, 0.88f, 1f),
                true,
                true,
                Vector2.up,
                26f,
                28f,
                26f,
                28f,
                new(20f, new Vector3(-10.6f, -3.05f, 0f)),
                new(26f, new Vector3(-4.6f, -3.05f, 0f)),
                new(28f, new Vector3(-4.6f, -3.05f, 0f)),
                new(43.2f, new Vector3(10.6f, -3.05f, 0f)),
                new(44f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L5",
                "Lower L5 — Missed-turn Pedestrian",
                "npc-12",
                new Color(0.34f, 0.76f, 0.54f, 1f),
                true,
                false,
                Vector2.up,
                -1f,
                -1f,
                37.6f,
                42.6f,
                new(32f, new Vector3(-10.6f, -3.05f, 0f)),
                new(37.6f, new Vector3(-5f, -3.05f, 0f)),
                new(42.6f, new Vector3(-5f, -3.05f, 0f)),
                new(48.2f, new Vector3(-10.6f, -3.05f, 0f))),
            new(
                "L6",
                "Lower L6 — Brief Kerb Check",
                "npc-14",
                new Color(0.32f, 0.74f, 0.54f, 1f),
                true,
                false,
                Vector2.up,
                -1f,
                -1f,
                50f,
                52f,
                new(44.5f, new Vector3(10.6f, -3.05f, 0f)),
                new(48f, new Vector3(7.1f, -3.05f, 0f)),
                new(52f, new Vector3(7.1f, -3.05f, 0f)),
                new(55.5f, new Vector3(10.6f, -3.05f, 0f)),
                new(56.5f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L7",
                "Lower L7 — Alert Westbound Commuter",
                "npc-23-jacket",
                new Color(0.92f, 0.58f, 0.2f, 1f),
                false,
                true,
                Vector2.up,
                56.5f,
                78.3f,
                -1f,
                -1f,
                new(56.5f, new Vector3(10.6f, -3.05f, 0f)),
                new(77.7f, new Vector3(-10.6f, -3.05f, 0f)),
                new(78.3f, new Vector3(-10.6f, -3.05f, 0f))),
            new(
                "L8",
                "Lower L8 — Brief Return",
                "npc-12",
                new Color(0.34f, 0.76f, 0.54f, 1f),
                true,
                false,
                Vector2.up,
                -1f,
                -1f,
                68.9f,
                71.2f,
                new(66.3f, new Vector3(-10.6f, -3.05f, 0f)),
                new(68.9f, new Vector3(-8f, -3.05f, 0f)),
                new(71.2f, new Vector3(-8f, -3.05f, 0f)),
                new(73.8f, new Vector3(-10.6f, -3.05f, 0f))),
            new(
                "L9",
                "Lower L9 — Address Checker",
                "npc-14",
                new Color(0.32f, 0.74f, 0.54f, 1f),
                true,
                false,
                Vector2.up,
                -1f,
                -1f,
                85.3f,
                88.3f,
                new(78.3f, new Vector3(-10.6f, -3.05f, 0f)),
                new(85.3f, new Vector3(-3.6f, -3.05f, 0f)),
                new(88.3f, new Vector3(-3.6f, -3.05f, 0f)),
                new(102.5f, new Vector3(10.6f, -3.05f, 0f)),
                new(103.2f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L10",
                "Lower L10 — Short Alert Return",
                "npc-23-jacket",
                new Color(0.92f, 0.58f, 0.2f, 1f),
                false,
                true,
                Vector2.up,
                94f,
                101.1f,
                -1f,
                -1f,
                new(94f, new Vector3(10.6f, -3.05f, 0f)),
                new(96.2f, new Vector3(8.4f, -3.05f, 0f)),
                new(98.8f, new Vector3(8.4f, -3.05f, 0f)),
                new(101f, new Vector3(10.6f, -3.05f, 0f)),
                new(101.1f, new Vector3(10.6f, -3.05f, 0f))),
            new(
                "L11",
                "Lower L11 — Late Two-second Message",
                "npc-12",
                new Color(0.34f, 0.76f, 0.54f, 1f),
                true,
                true,
                Vector2.up,
                103f,
                105f,
                103f,
                105f,
                new(100.5f, new Vector3(-10.6f, -3.05f, 0f)),
                new(103f, new Vector3(-8.1f, -3.05f, 0f)),
                new(105f, new Vector3(-8.1f, -3.05f, 0f)),
                new(123.7f, new Vector3(10.6f, -3.05f, 0f)),
                new(123.8f, new Vector3(10.6f, -3.05f, 0f)))
        };

        private static readonly PhoneSnatchScene4SegmentDefinition[] Segments =
        {
            new(
                0,
                "Stationary kerbside victim",
                PhoneSnatchScene4CandidateId.Target1,
                Array.Empty<PhoneSnatchScene4CandidateId>(),
                PhoneSnatchScene4OperativeKind.Rider,
                PhoneSnatchScene4ReactionKind.Cry,
                7,
                Target1ArrivalTime,
                7.4f,
                14f,
                14f,
                -1f,
                14f,
                19f),
            new(
                1,
                "Moving kerbside victim",
                PhoneSnatchScene4CandidateId.Target2,
                new[]
                {
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                    PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone
                },
                PhoneSnatchScene4OperativeKind.Rider,
                PhoneSnatchScene4ReactionKind.ChaseTripped,
                8,
                0f,
                0f,
                Target2FirstRecoveryStart,
                Target2FirstResumeTime,
                10.8f,
                Target2FinalRecoveryStart,
                43f),
            new(
                2,
                "Stationary inland victim",
                PhoneSnatchScene4CandidateId.Target3,
                new[]
                {
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                    PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone
                },
                PhoneSnatchScene4OperativeKind.Runner,
                PhoneSnatchScene4ReactionKind.ShockCryRun,
                7,
                3f,
                10.2f,
                Segment3CombinedWindowEnd,
                Segment3RecoveryEnd,
                -1f,
                24.6f,
                35f)
        };

        public static float AuthoredDuration =>
            Segments[0].TotalDuration +
            PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
            Segments[1].TotalDuration +
            PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
            Segments[2].TotalDuration;

        public static PhoneSnatchScene4SegmentDefinition Segment(int index)
        {
            if (index < 0 || index >= Segments.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, null);
            }

            return Segments[index];
        }

        public static PhoneSnatchScene4AmbientDefinition Ambient(int index)
        {
            if (index < 0 || index >= AmbientDefinitions.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, null);
            }

            return AmbientDefinitions[index];
        }

        public static PhoneSnatchScene4CandidateFrame EvaluateAmbient(
            int index,
            float sceneTime)
        {
            var definition = Ambient(index);
            if (sceneTime < definition.ActiveStart ||
                sceneTime >= definition.ActiveEnd)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            var phoneInHand =
                sceneTime >= definition.PhoneStart &&
                sceneTime < definition.PhoneEnd;
            var distracted =
                sceneTime >= definition.DistractedStart &&
                sceneTime < definition.DistractedEnd;
            var action = distracted
                ? phoneInHand
                    ? "CHECKING ONE MESSAGE / TWO SECONDS"
                    : definition.Id switch
                    {
                        "U2" => "LOOKING THROUGH WINDOW / NO PHONE",
                        "U3" => "CHECKING DOOR NUMBER / NO PHONE",
                        "L9" => "CHECKING DOOR NUMBER / NO PHONE",
                        "U5" => "REALISING WRONG DIRECTION / NO PHONE",
                        "L5" => "REALISING WRONG DIRECTION / NO PHONE",
                        "U7" => "CHECKING LANDMARK / NO PHONE",
                        "U8" => "BLOCKED BY INCIDENT / NO PHONE",
                        "L1" => "LOOKING FOR RIDE / NO PHONE",
                        "L6" => "CHECKING KERB / NO PHONE",
                        "L8" => "BRIEF SECOND THOUGHT / NO PHONE",
                        _ => "DISTRACTED / NO PHONE"
                    }
                : phoneInHand
                    ? "PHONE VISIBLE / ALERT"
                    : "PASSING THROUGH / ALERT";
            return PhoneSnatchScene4CandidateFrame.Visible(
                AmbientPathPosition(definition, sceneTime),
                distracted
                    ? PhoneSnatchScene4CandidateStage.Open
                    : PhoneSnatchScene4CandidateStage.Alert,
                phoneInHand,
                action);
        }

        public static bool AmbientIsMoving(int index, float sceneTime)
        {
            var current = EvaluateAmbient(index, sceneTime);
            var previous = EvaluateAmbient(index, sceneTime - 0.05f);
            return current.Active && previous.Active &&
                   Vector3.Distance(current.Position, previous.Position) >
                       0.001f;
        }

        public static int AmbientActiveCount(float sceneTime)
        {
            var count = 0;
            for (var index = 0; index < AmbientDefinitions.Length; index++)
            {
                if (EvaluateAmbient(index, sceneTime).Active)
                {
                    count++;
                }
            }

            return count;
        }

        private static Vector3 AmbientPathPosition(
            PhoneSnatchScene4AmbientDefinition definition,
            float sceneTime)
        {
            for (var index = 1; index < definition.Path.Length; index++)
            {
                var next = definition.Path[index];
                if (sceneTime > next.Time)
                {
                    continue;
                }

                var previous = definition.Path[index - 1];
                return Vector3.Lerp(
                    previous.Position,
                    next.Position,
                    Mathf.InverseLerp(previous.Time, next.Time, sceneTime));
            }

            return definition.Path[^1].Position;
        }

        public static float DebugSeekTime(int index)
        {
            return index switch
            {
                0 => 8f,
                1 => 29.5f,
                2 => 70.5f,
                _ => throw new ArgumentOutOfRangeException(nameof(index), index, null)
            };
        }

        public static bool Validate(out string failure)
        {
            if (!ValidateAmbientDefinitions(out failure))
            {
                return false;
            }
            if (Segments.Length != SegmentCount)
            {
                failure = "Scene 4 must contain exactly three segments.";
                return false;
            }

            var expectedTargets = new[]
            {
                PhoneSnatchScene4CandidateId.Target1,
                PhoneSnatchScene4CandidateId.Target2,
                PhoneSnatchScene4CandidateId.Target3
            };
            var expectedCaps = new[] { 7, 8, 7 };
            for (var index = 0; index < Segments.Length; index++)
            {
                var segment = Segments[index];
                if (segment.Index != index || segment.Target != expectedTargets[index])
                {
                    failure = $"Scene 4 segment {index + 1} order or target is invalid.";
                    return false;
                }
                if (segment.PopulationCap != expectedCaps[index])
                {
                    failure = $"Scene 4 segment {index + 1} population cap is invalid.";
                    return false;
                }
                if (!(segment.EntryEnd <= segment.FirstWindowStart &&
                      segment.FirstWindowStart < segment.FirstWindowEnd &&
                      segment.FirstWindowEnd <= segment.RecoveryEnd &&
                      segment.FinalWindowEnd < segment.TotalDuration))
                {
                    failure = $"Scene 4 segment {index + 1} local timing order is invalid.";
                    return false;
                }
            }

            if (Segments[0].Decoys.Length != 0 ||
                Segments[1].Decoys.Length != 2 ||
                Segments[2].Decoys.Length != 2 ||
                Segments[1].Decoys[0] != Segments[2].Decoys[0] ||
                Segments[1].Decoys[1] != Segments[2].Decoys[1])
            {
                failure = "Scene 4 must reuse exactly two progressive decoy identities.";
                return false;
            }

            var target2Segment = Segments[1];
            if (!target2Segment.HasAbortTest ||
                target2Segment.RecoveryEnd - target2Segment.FirstWindowEnd < 6f ||
                !(target2Segment.RecoveryEnd <
                      target2Segment.SecondWindowStart &&
                  target2Segment.SecondWindowStart <
                      target2Segment.FinalWindowEnd))
            {
                failure =
                    "Scene 4 segment 2 must provide a natural six-second " +
                    "recovery/Abort event before its second window.";
                return false;
            }

            var target3Segment = Segments[2];
            if (target3Segment.HasSecondWindow ||
                Mathf.Abs(
                    target3Segment.FirstWindowEnd -
                    target3Segment.FirstWindowStart - 10f) > 0.001f ||
                Mathf.Abs(
                    target3Segment.RecoveryEnd -
                    target3Segment.FirstWindowEnd -
                    AttentionTransitionDuration) > 0.001f)
            {
                failure =
                    "Scene 4 target 3 must use one continuous ten-second " +
                    "45-degree window followed by one return to 360 degrees.";
                return false;
            }

            var thirdImpactTime = Segment3IncidentImpactTime;
            var thirdTargetAtImpact = Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                thirdImpactTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var alertWitnessAtImpact = Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                thirdImpactTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (!thirdTargetAtImpact.Active ||
                thirdTargetAtImpact.Stage !=
                    PhoneSnatchScene4CandidateStage.Alert ||
                thirdTargetAtImpact.PhoneInHand ||
                !alertWitnessAtImpact.Active ||
                alertWitnessAtImpact.Stage !=
                    PhoneSnatchScene4CandidateStage.Narrowing ||
                alertWitnessAtImpact.PhoneInHand ||
                Mathf.Abs(
                    Segments[2].FirstWindowStart -
                    Segment3TargetPhoneRaiseStart -
                    AttentionTransitionDuration) > 0.001f)
            {
                failure =
                    "Scene 4 segment 3 must finish two shock loops before " +
                    "the phone-raise attention interval begins.";
                return false;
            }

            var thirdIncidentTime =
                (Segments[2].FirstWindowStart + Segments[2].FirstWindowEnd) * 0.5f;
            var thirdTargetWatchingIncident = Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                thirdIncidentTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var secondIncidentWitness = Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                2,
                thirdIncidentTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (!thirdTargetWatchingIncident.Active ||
                thirdTargetWatchingIncident.Stage !=
                    PhoneSnatchScene4CandidateStage.Open ||
                !thirdTargetWatchingIncident.PhoneInHand ||
                !secondIncidentWitness.Active ||
                secondIncidentWitness.Stage !=
                    PhoneSnatchScene4CandidateStage.Open ||
                secondIncidentWitness.PhoneInHand ||
                Segment3DistractedStop.x - Segment3TargetStop.x < 1.2f ||
                target3Segment.RecoveryEnd >= Segment3IncidentCrowdEnd ||
                Segments[2].FinalWindowEnd > Segment3IncidentCrowdEnd)
            {
                failure =
                    "Scene 4 segment 3 theft windows must remain inside the stopped crash-witness event.";
                return false;
            }

            var target1ExitStart = Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                15f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var target1ExitNext = Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                16f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var firstWitnessApproach = Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                1f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var firstWitnessApproachNext = Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                2f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var secondWitnessApproach = Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                2,
                3.2f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var secondWitnessApproachNext = Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                2,
                3.7f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (!IsCardinalDisplacement(
                    target1ExitStart.Position,
                    target1ExitNext.Position) ||
                !IsCardinalDisplacement(
                    firstWitnessApproach.Position,
                    firstWitnessApproachNext.Position) ||
                !IsCardinalDisplacement(
                    secondWitnessApproach.Position,
                    secondWitnessApproachNext.Position))
            {
                failure =
                    "Scene 4 civilian choreography must use cardinal-only route legs.";
                return false;
            }

            if (Segments[0].Reaction != PhoneSnatchScene4ReactionKind.Cry ||
                Segments[1].Reaction != PhoneSnatchScene4ReactionKind.ChaseTripped ||
                Segments[2].Reaction != PhoneSnatchScene4ReactionKind.ShockCryRun)
            {
                failure = "Scene 4 target aftermath order is invalid.";
                return false;
            }
            if (Definition(PhoneSnatchScene4CandidateId.Target1).Reaction !=
                    Segments[0].Reaction ||
                Definition(PhoneSnatchScene4CandidateId.Target2).Reaction !=
                    Segments[1].Reaction ||
                Definition(PhoneSnatchScene4CandidateId.Target3).Reaction !=
                    Segments[2].Reaction)
            {
                failure =
                    "Scene 4 target runtime aftermath must match its segment definition.";
                return false;
            }

            if (Mathf.Abs(AuthoredDuration - 105f) > 0.001f ||
                AuthoredDuration > 105f ||
                PhoneSnatchScene4FlowOrchestrator.MaximumDuration < AuthoredDuration)
            {
                failure = "Scene 4 authored duration must be exactly 1:45 (105 seconds).";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool IsCardinalDisplacement(Vector3 from, Vector3 to)
        {
            const float epsilon = 0.001f;
            var delta = to - from;
            return Mathf.Abs(delta.x) <= epsilon ||
                   Mathf.Abs(delta.y) <= epsilon;
        }

        public static PhoneSnatchScene4CandidateDefinition Definition(
            PhoneSnatchScene4CandidateId id)
        {
            return id switch
            {
                PhoneSnatchScene4CandidateId.Target1 =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Victim 1 — Upper Kerb",
                        new Vector3(-4.15f, 1.92f, 0f),
                        new Color(0.28f, 0.68f, 0.84f, 1f),
                        true,
                        0,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.Target2 =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Victim 2 — Moving Lower Kerb",
                        new Vector3(5.5f, -1.94f, 0f),
                        new Color(0.64f, 0.48f, 0.84f, 1f),
                        true,
                        1,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.ChaseTripped),
                PhoneSnatchScene4CandidateId.Target3 =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Victim 3 — Inland Pavement",
                        new Vector3(2.35f, 2.62f, 0f),
                        new Color(0.26f, 0.72f, 0.58f, 1f),
                        true,
                        2,
                        PhoneSnatchScene4OperativeKind.Runner,
                        PhoneSnatchScene4ReactionKind.ShockCryRun),
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Recurring Pedestrian — Crash Witness",
                        new Vector3(-StreetEdge, -2.75f, 0f),
                        new Color(0.82f, 0.5f, 0.3f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.Cry),
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Recurring Pedestrian — Distracted / No Phone",
                        new Vector3(4.9f, 2.42f, 0f),
                        new Color(0.76f, 0.42f, 0.68f, 1f),
                        false,
                        -1,
                        PhoneSnatchScene4OperativeKind.Rider,
                        PhoneSnatchScene4ReactionKind.Cry),
                _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
            };
        }

        public static PhoneSnatchScene4CandidateFrame Evaluate(
            PhoneSnatchScene4CandidateId id,
            int segmentIndex,
            float localTime,
            PhoneSnatchScene4FlowPhase phase,
            float transitionElapsed)
        {
            if (phase == PhoneSnatchScene4FlowPhase.Transition)
            {
                return EvaluateTransition(id, segmentIndex, transitionElapsed);
            }
            if (phase != PhoneSnatchScene4FlowPhase.Segment)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            return id switch
            {
                PhoneSnatchScene4CandidateId.Target1 when segmentIndex == 0 =>
                    EvaluateTarget1(localTime),
                PhoneSnatchScene4CandidateId.Target2 when segmentIndex == 1 =>
                    EvaluateTarget2(localTime),
                PhoneSnatchScene4CandidateId.Target3 when segmentIndex == 2 =>
                    EvaluateTarget3(localTime),
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert when segmentIndex == 1 =>
                    EvaluateSegment2PhoneAlert(localTime),
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert when segmentIndex == 2 =>
                    EvaluateSegment3PhoneAlert(localTime),
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone
                    when segmentIndex == 1 => EvaluateSegment2DistractedNoPhone(localTime),
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone
                    when segmentIndex == 2 => EvaluateSegment3DistractedNoPhone(localTime),
                _ => PhoneSnatchScene4CandidateFrame.Hidden()
            };
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget1(float time)
        {
            if (time < 0f || time >= Segment(0).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            var stage = time < Target1PhoneRaiseStart
                ? PhoneSnatchScene4CandidateStage.Alert
                : time < Segment(0).FirstWindowStart
                    ? PhoneSnatchScene4CandidateStage.Narrowing
                : time < 14f
                    ? PhoneSnatchScene4CandidateStage.Open
                : time < 14f + AttentionTransitionDuration
                    ? PhoneSnatchScene4CandidateStage.Recovering
                    : PhoneSnatchScene4CandidateStage.Departing;
            var stop = new Vector3(-4.15f, 1.92f, 0f);
            var position = time < Target1ArrivalTime
                ? WalkAtPedestrianSpeed(
                    new Vector3(-8.95f, stop.y, 0f),
                    stop,
                    time)
                : time < 14f + AttentionTransitionDuration
                    ? stop
                : WalkAtPedestrianSpeed(
                    stop,
                    new Vector3(-20f, stop.y, 0f),
                    time - 14f - AttentionTransitionDuration);
            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                stage,
                stage == PhoneSnatchScene4CandidateStage.Narrowing ||
                stage == PhoneSnatchScene4CandidateStage.Open,
                time < Target1ArrivalTime
                    ? "WALKING TO KERB"
                    : time < Target1PhoneRaiseStart
                        ? "WAITING NEAR KERB"
                        : "USING PHONE NEAR KERB");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget2(float time)
        {
            if (time < 0f || time >= Target2RetireTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            PhoneSnatchScene4CandidateStage stage;
            bool phoneInHand;
            if (time < Target2FirstRecoveryStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else if (time < Target2FirstStopTime)
            {
                stage = PhoneSnatchScene4CandidateStage.Recovering;
                phoneInHand = true;
            }
            else if (time < Target2FirstResumeTime)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else if (time < Segment(1).SecondWindowStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Narrowing;
                phoneInHand = false;
            }
            else if (time < Target2FinalRecoveryStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else if (time < Target2FinalStopTime)
            {
                stage = PhoneSnatchScene4CandidateStage.Recovering;
                phoneInHand = true;
            }
            else if (time < Target2FinalResumeTime)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else
            {
                stage = PhoneSnatchScene4CandidateStage.Departing;
                phoneInHand = false;
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                Target2RoutePosition(time),
                stage,
                phoneInHand,
                time >= Target2FirstStopTime &&
                time < Target2FirstResumeTime ||
                time >= Target2FinalStopTime &&
                time < Target2FinalResumeTime
                    ? "WAITING / PHONE POCKETED"
                    : time >= Target2FinalResumeTime
                        ? "LEAVING / PHONE POCKETED"
                        : "WALKING BESIDE KERB");
        }

        internal static bool Target2PhoneRaiseIsActive(float localTime)
        {
            return localTime >= Target2TransitionRaiseStart &&
                   localTime < 0f ||
                   localTime >= Target2SecondRaiseStart &&
                   localTime < Segment(1).SecondWindowStart;
        }

        internal static bool Target2PhoneIsVisibleDuringRaise(float localTime)
        {
            return localTime >= 0f &&
                       localTime < Target2FirstStopTime ||
                   localTime >= Segment(1).SecondWindowStart &&
                       localTime < Target2FinalStopTime;
        }

        internal static bool Target2PhoneStowIsActive(float localTime) =>
            localTime >=
                Target2FirstStopTime - Target2PhoneStowDuration &&
            localTime < Target2FirstStopTime ||
            localTime >=
                Target2FinalStopTime - Target2PhoneStowDuration &&
            localTime < Target2FinalStopTime;

        internal static int Target2PhoneStowFrame(float localTime)
        {
            var start = localTime < Target2FirstStopTime
                ? Target2FirstStopTime - Target2PhoneStowDuration
                : Target2FinalStopTime - Target2PhoneStowDuration;
            var progress = Mathf.InverseLerp(
                start,
                start + Target2PhoneStowDuration,
                localTime);
            return Mathf.Clamp(
                Target2PhoneReadyFrame -
                    Mathf.FloorToInt(progress *
                        (Target2PhoneReadyFrame + 1)),
                0,
                Target2PhoneReadyFrame);
        }

        internal static bool Target2IsWalking(float localTime)
        {
            if (localTime <= 0f)
            {
                return false;
            }

            return Vector3.Distance(
                       Target2RoutePosition(localTime),
                       Target2RoutePosition(Mathf.Max(0f, localTime - 0.05f))) >
                   0.001f;
        }

        internal static bool Target3PhoneStowIsActive(float localTime) =>
            localTime >= Segment3CombinedWindowEnd &&
            localTime < Segment3RecoveryEnd;

        internal static int Target3PhonePresentationFrame(float localTime)
        {
            if (Target3PhoneStowIsActive(localTime))
            {
                var progress = Mathf.InverseLerp(
                    Segment3CombinedWindowEnd,
                    Segment3RecoveryEnd,
                    localTime);
                return Mathf.Clamp(
                    Segment3TargetPhoneActionLastFrame -
                        Mathf.FloorToInt(progress *
                            (Segment3TargetPhoneActionLastFrame + 1)),
                    0,
                    Segment3TargetPhoneActionLastFrame);
            }

            var elapsed = Mathf.Max(
                0f,
                localTime - Segment3TargetPhoneRaiseStart);
            return Mathf.Clamp(
                Mathf.FloorToInt(
                    elapsed * Segment3TargetPhoneFramesPerSecond +
                    0.0001f),
                0,
                Segment3TargetPhoneActionLastFrame);
        }

        internal static bool Target3PhoneIsVisible(float localTime)
        {
            if (localTime < Segment3TargetPhoneRevealTime ||
                localTime >= Segment3RecoveryEnd)
            {
                return false;
            }

            return !Target3PhoneStowIsActive(localTime) ||
                   Target3PhonePresentationFrame(localTime) >=
                       Segment3TargetPhoneRevealFrame;
        }

        private static Vector3 Target2RoutePosition(float time)
        {
            var y = -1.94f;
            var segmentStartX = Target2TransitionEntryX -
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration *
                PhoneSnatchScene4MovementTiming.PedestrianSpeed;
            var firstStopX = segmentStartX -
                Target2FirstStopTime *
                PhoneSnatchScene4MovementTiming.PedestrianSpeed;
            if (time < Target2FirstStopTime)
            {
                return WalkAtPedestrianSpeed(
                    new Vector3(segmentStartX, y, 0f),
                    new Vector3(firstStopX, y, 0f),
                    time);
            }
            if (time < Target2FirstResumeTime)
            {
                return new Vector3(firstStopX, y, 0f);
            }

            var finalStopX = firstStopX -
                (Target2FinalStopTime - Target2FirstResumeTime) *
                PhoneSnatchScene4MovementTiming.PedestrianSpeed;
            if (time < Target2FinalStopTime)
            {
                return WalkAtPedestrianSpeed(
                    new Vector3(firstStopX, y, 0f),
                    new Vector3(finalStopX, y, 0f),
                    time - Target2FirstResumeTime);
            }
            if (time < Target2FinalResumeTime)
            {
                return new Vector3(finalStopX, y, 0f);
            }

            return WalkAtPedestrianSpeed(
                new Vector3(finalStopX, y, 0f),
                new Vector3(-20f, y, 0f),
                time - Target2FinalResumeTime);
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget3(float time)
        {
            if (time < 0f || time >= Segment(2).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            PhoneSnatchScene4CandidateStage stage;
            bool phoneInHand;
            if (time < Segment3TargetPhoneRaiseStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else if (time < Segment(2).FirstWindowStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Narrowing;
                // After exactly two shock loops, use-phone starts at t=7.8.
                // Its separate phone prop appears with authored frame 5.
                phoneInHand = Target3PhoneIsVisible(time);
            }
            else if (time < Segment(2).FirstWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else if (time < Segment(2).RecoveryEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Recovering;
                phoneInHand = Target3PhoneIsVisible(time);
            }
            else if (time < Segment(2).FinalWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else
            {
                stage = PhoneSnatchScene4CandidateStage.Departing;
                phoneInHand = false;
            }

            Vector3 position;
            if (time < Segment3IncidentWitnessStopTime)
            {
                position = WalkAtPedestrianSpeed(
                    Segment3TargetSegmentEntry,
                    Segment3TargetStop,
                    time);
            }
            else if (time < Segment(2).FinalWindowEnd)
            {
                position = Segment3TargetStop;
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    Segment3TargetStop,
                    new Vector3(20f, Segment3TargetStop.y, 0f),
                    time - Segment(2).FinalWindowEnd);
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                stage,
                phoneInHand,
                time < Segment3IncidentWitnessStopTime
                    ? "WALKING TOWARD CRASH"
                    : "WATCHING CRASH");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment2PhoneAlert(
            float time)
        {
            if (time < 0f || time >= Segment(1).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            const float firstPauseStart = 6f;
            const float firstPauseEnd = 8f;
            const float firstExitTime = 19.4f;
            const float reentryTime = 39.4f;
            var laneY = Segment3PhoneAlertStop.y;
            Vector3 position;
            string action;
            if (time < firstPauseStart)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(6.8f, laneY, 0f),
                    new Vector3(0.8f, laneY, 0f),
                    time);
                action = "STROLLING WEST / NO PHONE VISIBLE";
            }
            else if (time < firstPauseEnd)
            {
                position = new Vector3(0.8f, laneY, 0f);
                action = "CHECKING TRAFFIC / NO PHONE VISIBLE";
            }
            else if (time < firstExitTime)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(0.8f, laneY, 0f),
                    new Vector3(-10.6f, laneY, 0f),
                    time - firstPauseEnd);
                action = "CONTINUING WEST / NO PHONE VISIBLE";
            }
            else if (time < reentryTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(-10.6f, laneY, 0f),
                    new Vector3(20f, laneY, 0f),
                    time - reentryTime);
                action = "RE-ENTERING TOWARD INCIDENT";
            }
            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                PhoneSnatchScene4CandidateStage.Alert,
                false,
                action);
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment3PhoneAlert(
            float time)
        {
            var exitTime = Segment(2).TotalDuration;
            if (time < 0f || time >= exitTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            Vector3 position;
            if (time < Segment3IncidentWitnessStopTime)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(-3f, Segment3PhoneAlertStop.y, 0f),
                    Segment3PhoneAlertStop,
                    time);
            }
            else if (time < Segment3IncidentCrowdEnd)
            {
                position = Segment3PhoneAlertStop;
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    Segment3PhoneAlertStop,
                    new Vector3(-20f, Segment3PhoneAlertStop.y, 0f),
                    time - Segment3IncidentCrowdEnd);
            }

            PhoneSnatchScene4CandidateStage stage;
            bool phoneInHand;
            if (time < Segment3IncidentImpactTime)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else if (time < Segment(2).FirstWindowStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Narrowing;
                phoneInHand = false;
            }
            else if (time < Segment3IncidentCrowdEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = false;
            }
            else
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                stage,
                phoneInHand,
                time < Segment3IncidentImpactTime
                    ? "STROLLING NEARBY / NO PHONE"
                    : time < Segment3IncidentWitnessStopTime
                        ? "WALKING ONE MORE SECOND / NO PHONE"
                    : time < Segment(2).FirstWindowStart
                        ? "STOPPED BY CRASH / SHOCKED / NO PHONE"
                    : time < Segment3IncidentCrowdEnd
                        ? "WATCHING CRASH / DISTRACTED / NO PHONE"
                        : "LEAVING CRASH / NO PHONE");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment2DistractedNoPhone(
            float time)
        {
            if (time < 0f || time >= Segment(1).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            const float entryTime = 6.5f;
            const float pauseStart = 18.95f;
            const float pauseEnd = 22.95f;
            const float exitTime = 35.4f;
            const float laneY = 3.14f;
            if (time < entryTime || time >= exitTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            Vector3 position;
            string action;
            if (time < pauseStart)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(-10.6f, laneY, 0f),
                    new Vector3(1.85f, laneY, 0f),
                    time - entryTime);
                action = "DISTRACTED WALK EAST / NO PHONE";
            }
            else if (time < pauseEnd)
            {
                position = new Vector3(1.85f, laneY, 0f);
                action = "DISTRACTED PAUSE / NO PHONE";
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(1.85f, laneY, 0f),
                    new Vector3(-10.6f, laneY, 0f),
                    time - pauseEnd);
                action = "TURNING BACK WEST / NO PHONE";
            }
            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                PhoneSnatchScene4CandidateStage.Open,
                false,
                action);
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment3DistractedNoPhone(
            float time)
        {
            var exitTime = Segment(2).TotalDuration;
            if (time < 0f || time >= exitTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            Vector3 position;
            if (time < Segment3IncidentWitnessStopTime)
            {
                // Keep npc-11 on the inland pavement lane while Target 3
                // crosses below. At impact, npc-11 is already horizontally
                // aligned and takes one full South step toward the crash.
                var pavementApproachStart = new Vector3(6.55f, 3.14f, 0f);
                var impactPosition = new Vector3(3.55f, 3.14f, 0f);
                var kerbStepPosition = new Vector3(3.55f, 2.94f, 0f);
                if (time < Segment3IncidentImpactTime)
                {
                    position = WalkAtPedestrianSpeed(
                        pavementApproachStart,
                        impactPosition,
                        time);
                }
                else if (time < Segment3IncidentImpactTime + 0.2f)
                {
                    position = WalkAtPedestrianSpeed(
                        impactPosition,
                        kerbStepPosition,
                        time - Segment3IncidentImpactTime);
                }
                else
                {
                    position = WalkAtPedestrianSpeed(
                        kerbStepPosition,
                        Segment3DistractedStop,
                        time - Segment3IncidentImpactTime - 0.2f);
                }
            }
            else if (time < Segment3IncidentCrowdEnd)
            {
                position = Segment3DistractedStop;
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    Segment3DistractedStop,
                    new Vector3(20f, Segment3DistractedStop.y, 0f),
                    time - Segment3IncidentCrowdEnd);
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                PhoneSnatchScene4CandidateStage.Open,
                false,
                time < Segment3IncidentImpactTime
                    ? "STROLLING NEARBY / NO PHONE"
                    : time < Segment3IncidentWitnessStopTime
                        ? "WALKING ONE MORE SECOND / NO PHONE"
                    : time < Segment3IncidentCrowdEnd
                        ? "WATCHING CRASH / NO PHONE"
                        : "LEAVING CRASH / NO PHONE");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTransition(
            PhoneSnatchScene4CandidateId id,
            int outgoingSegmentIndex,
            float transitionElapsed)
        {
            var time = Mathf.Clamp(
                transitionElapsed,
                0f,
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration);

            if (outgoingSegmentIndex == 0)
            {
                return id switch
                {
                    PhoneSnatchScene4CandidateId.Target1 =>
                        PhoneSnatchScene4CandidateFrame.Visible(
                            WalkAtPedestrianSpeed(
                                new Vector3(-6.75f, 1.92f, 0f),
                                new Vector3(-20f, 1.92f, 0f),
                                time),
                            PhoneSnatchScene4CandidateStage.Departing,
                            false,
                            "LEAVING AT WALK"),
                    PhoneSnatchScene4CandidateId.Target2 =>
                        PhoneSnatchScene4CandidateFrame.Visible(
                            WalkAtPedestrianSpeed(
                                new Vector3(
                                    Target2TransitionEntryX,
                                    -1.94f,
                                    0f),
                                new Vector3(-20f, -1.94f, 0f),
                                time),
                            time >=
                                PhoneSnatchScene4FlowOrchestrator.
                                    TransitionDuration -
                                AttentionTransitionDuration
                                ? PhoneSnatchScene4CandidateStage.Narrowing
                                : PhoneSnatchScene4CandidateStage.Alert,
                            false,
                            time >=
                                PhoneSnatchScene4FlowOrchestrator.
                                    TransitionDuration -
                                Target2PhoneRaiseDuration
                                ? "WALKING / TAKING PHONE OUT"
                                : "ENTERING / WALKING BESIDE KERB"),
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert =>
                        PhoneSnatchScene4CandidateFrame.Visible(
                            WalkAtPedestrianSpeed(
                                new Vector3(10.8f, 1.82f, 0f),
                                new Vector3(-20f, 1.82f, 0f),
                                time),
                            PhoneSnatchScene4CandidateStage.Alert,
                            false,
                            "ENTERING / NO PHONE VISIBLE"),
                    _ => PhoneSnatchScene4CandidateFrame.Hidden()
                };
            }

            if (outgoingSegmentIndex == 1)
            {
                if (id == PhoneSnatchScene4CandidateId.Target2)
                {
                    return PhoneSnatchScene4CandidateFrame.Hidden();
                }
                if (id == PhoneSnatchScene4CandidateId.Target3)
                {
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        WalkAtPedestrianSpeed(
                            Segment3TargetTransitionEntry,
                            new Vector3(-20f, Segment3TargetStop.y, 0f),
                            time),
                        PhoneSnatchScene4CandidateStage.Alert,
                        false,
                        "ENTERING INLAND PAVEMENT");
                }
                if (id == PhoneSnatchScene4CandidateId.RecurringPhoneAlert)
                {
                    var transitionPosition = WalkAtPedestrianSpeed(
                        new Vector3(-7f, 1.82f, 0f),
                        new Vector3(20f, 1.82f, 0f),
                        time);
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        transitionPosition,
                        PhoneSnatchScene4CandidateStage.Alert,
                        false,
                        "RE-ENTERING TOWARD INCIDENT");
                }
                if (id == PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone)
                {
                    var transitionPosition = WalkAtPedestrianSpeed(
                        new Vector3(10.55f, 3.14f, 0f),
                        new Vector3(-20f, 3.14f, 0f),
                        time);
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        transitionPosition,
                        PhoneSnatchScene4CandidateStage.Open,
                        false,
                        "ENTERING DISTRACTED / NO PHONE");
                }
            }

            return PhoneSnatchScene4CandidateFrame.Hidden();
        }

        private static bool ValidateAmbientDefinitions(out string failure)
        {
            if (AmbientDefinitions.Length != AmbientDefinitionCount)
            {
                failure =
                    "Scene 4 must retain all 21 approved ambient route events.";
                return false;
            }

            var forbiddenTargetSprites = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                "target-backpocket-03",
                "target-backpack-01",
                "npc-28-coat",
                "target-backpack-04",
                "target-totebag-08",
                "npc-24",
                "npc-22",
                "npc-26-jacket",
                "target-totebag-02",
                "npc-32",
                "npc-06",
                "target-backpocket-05"
            };
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (var definitionIndex = 0;
                 definitionIndex < AmbientDefinitions.Length;
                 definitionIndex++)
            {
                var definition = AmbientDefinitions[definitionIndex];
                if (string.IsNullOrWhiteSpace(definition.Id) ||
                    !ids.Add(definition.Id) ||
                    forbiddenTargetSprites.Contains(definition.SpriteId))
                {
                    failure =
                        $"Scene 4 ambient {definition.Id} has a duplicate id " +
                        $"or reuses a Scene 1–4 target sprite " +
                        $"({definition.SpriteId}).";
                    return false;
                }
                if (definition.Path.Length < 2)
                {
                    failure =
                        $"Scene 4 ambient {definition.Id} needs a route.";
                    return false;
                }
                if (definition.ActiveStart > 0f &&
                    Mathf.Abs(definition.InitialPosition.x) < 8.35f ||
                    Mathf.Abs(definition.Path[^1].Position.x) < 8.35f)
                {
                    failure =
                        $"Scene 4 ambient {definition.Id} must enter or leave " +
                        "at a horizontal map edge.";
                    return false;
                }

                for (var pointIndex = 0;
                     pointIndex < definition.Path.Length;
                     pointIndex++)
                {
                    var point = definition.Path[pointIndex];
                    var onUpperPavement =
                        point.Position.y >= 3.2f &&
                        point.Position.y <= 3.55f;
                    var onLowerPavement =
                        point.Position.y <= -2.85f &&
                        point.Position.y >= -3.3f;
                    if (!onUpperPavement && !onLowerPavement)
                    {
                        failure =
                            $"Scene 4 ambient {definition.Id} leaves the " +
                            $"safe pavement band at {point.Position}.";
                        return false;
                    }
                    if (pointIndex == 0)
                    {
                        continue;
                    }

                    var previous = definition.Path[pointIndex - 1];
                    var duration = point.Time - previous.Time;
                    var distance = Vector3.Distance(
                        previous.Position,
                        point.Position);
                    if (duration <= 0f ||
                        distance >
                            PhoneSnatchScene4MovementTiming.PedestrianSpeed *
                            duration + 0.001f)
                    {
                        failure =
                            $"Scene 4 ambient {definition.Id} has a " +
                            "non-monotonic or too-fast route segment.";
                        return false;
                    }
                }
            }

            for (var sceneTime = 0f;
                 sceneTime <= AuthoredDuration;
                 sceneTime += 0.05f)
            {
                var activeCount = 0;
                var upperCount = 0;
                var lowerCount = 0;
                var activeSpriteIds = new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);
                for (var definitionIndex = 0;
                     definitionIndex < AmbientDefinitions.Length;
                     definitionIndex++)
                {
                    var frame = EvaluateAmbient(definitionIndex, sceneTime);
                    if (!frame.Active)
                    {
                        continue;
                    }

                    activeCount++;
                    if (frame.Position.y > 0f)
                    {
                        upperCount++;
                    }
                    else
                    {
                        lowerCount++;
                    }
                    if (!activeSpriteIds.Add(
                            AmbientDefinitions[definitionIndex].SpriteId))
                    {
                        failure =
                            "Scene 4 repeats one ambient identity on screen " +
                            $"at {sceneTime:0.00}s.";
                        return false;
                    }
                }

                if (activeCount > AmbientPeakConcurrentCount)
                {
                    failure =
                        $"Scene 4 ambient population exceeds " +
                        $"{AmbientPeakConcurrentCount} at " +
                        $"{sceneTime:0.00}s.";
                    return false;
                }
                if (upperCount == 0 || lowerCount == 0)
                {
                    failure =
                        "Scene 4 must keep both pavements populated at " +
                        $"{sceneTime:0.00}s.";
                    return false;
                }
                if (sceneTime >= 49f &&
                    upperCount > AmbientLateUpperWalkwayCap)
                {
                    failure =
                        "Scene 4 narrow upper pavement exceeds its late " +
                        $"capacity at {sceneTime:0.00}s.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static Vector3 WalkAtPedestrianSpeed(
            Vector3 start,
            Vector3 destination,
            float elapsed)
        {
            return PrototypeMovementModule.StepRouteSegment(
                start,
                destination,
                Mathf.Max(0f, elapsed) *
                PhoneSnatchScene4MovementTiming.PedestrianSpeed);
        }

        private static Vector3 HorizontalPatrolPosition(
            float initialX,
            float y,
            bool movingRight,
            float elapsed,
            float leftX,
            float rightX)
        {
            var distance = Mathf.Max(0f, elapsed) *
                PhoneSnatchScene4MovementTiming.PedestrianSpeed;
            if (movingRight && initialX < leftX)
            {
                var entryDistance = leftX - initialX;
                if (distance <= entryDistance)
                {
                    return new Vector3(initialX + distance, y, 0f);
                }
                distance -= entryDistance;
                initialX = leftX;
            }
            else if (!movingRight && initialX > rightX)
            {
                var entryDistance = initialX - rightX;
                if (distance <= entryDistance)
                {
                    return new Vector3(initialX - distance, y, 0f);
                }
                distance -= entryDistance;
                initialX = rightX;
            }

            var width = rightX - leftX;
            var phase = movingRight
                ? initialX - leftX
                : width + rightX - initialX;
            var x = leftX + Mathf.PingPong(phase + distance, width);
            return new Vector3(x, y, 0f);
        }
    }
}
