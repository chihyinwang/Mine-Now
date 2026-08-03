using System;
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
        ChaseTripped
    }

    internal static class PhoneSnatchScene4MovementTiming
    {
        public const float PedestrianSpeed = 1f;
    }

    internal static class PhoneSnatchScene4AftermathTiming
    {
        public const float CryHoldDuration = 1.75f;
        public const float TrippedHoldDuration = 5f;
        public const float BlockedChaseDuration = 2.25f;
        public const float DepartureSpeed =
            PhoneSnatchScene4MovementTiming.PedestrianSpeed;

        public static bool CanRiderReturn(
            bool targetSecured,
            bool aftermathComplete) =>
            !targetSecured || aftermathComplete;
    }

    internal static class PhoneSnatchScene4CardinalMovement
    {
        public static Vector3 Step(
            Vector3 current,
            Vector3 destination,
            float maxDistance,
            bool horizontalFirst = true)
        {
            const float epsilon = 0.001f;
            var delta = destination - current;
            var moveHorizontally =
                Mathf.Abs(delta.x) > epsilon &&
                (horizontalFirst || Mathf.Abs(delta.y) <= epsilon);
            if (moveHorizontally)
            {
                current.x = Mathf.MoveTowards(
                    current.x,
                    destination.x,
                    maxDistance);
                return current;
            }

            if (Mathf.Abs(delta.y) > epsilon)
            {
                current.y = Mathf.MoveTowards(
                    current.y,
                    destination.y,
                    maxDistance);
            }
            return current;
        }
    }

    internal static class PhoneSnatchScene4TrafficGeometry
    {
        private const float RoadCentreY = 0.62f;

        public static readonly Vector3 RiderPatrolLeft =
            new(-7.2f, -1.15f, 0f);
        public static readonly Vector3 RiderPatrolRight =
            new(-4.8f, -1.15f, 0f);
        public static readonly Vector3 ImpactPoint =
            new(2.25f, 0.18f, 0f);

        public static Vector3 CarAPosition(float localTime)
        {
            var approach = ApproachProgress(localTime);
            return new Vector3(
                Mathf.Lerp(-11.5f, 1.45f, approach),
                Mathf.Lerp(
                    RoadCentreY + 0.48f,
                    RoadCentreY - 0.44f,
                    SwerveProgress(localTime)),
                0f);
        }

        public static Vector3 CarBPosition(float localTime) =>
            Vector3.Lerp(
                new Vector3(11.5f, RoadCentreY - 0.44f, 0f),
                new Vector3(3.05f, RoadCentreY - 0.44f, 0f),
                ApproachProgress(localTime));

        public static float SwerveProgress(float localTime) =>
            Mathf.InverseLerp(
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime - 1f,
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime,
                localTime);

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
            localTime >= FirstWindowEnd &&
            localTime < RecoveryEnd;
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

    /// <summary>
    /// Scene 4's authored three-segment definition. All candidate choreography
    /// is evaluated against the current segment's local clock.
    /// </summary>
    internal static class PhoneSnatchScene4Scenario
    {
        public const int SegmentCount = 3;
        public const int AmbientIdentityCount = 3;
        public const float AttentionTransitionDuration = 2.4f;
        public const float Segment3IncidentApproachStart = 0f;
        public const float Segment3IncidentImpactTime = 3f;
        public const float Segment3IncidentCrowdEnd = 16.4f;
        public const float Segment3SecondNarrowingStart = 16.4f;

        private const float StreetEdge = 10.8f;

        private static readonly PhoneSnatchScene4SegmentDefinition[] Segments =
        {
            new(
                0,
                "Stationary kerbside victim",
                PhoneSnatchScene4CandidateId.Target1,
                Array.Empty<PhoneSnatchScene4CandidateId>(),
                PhoneSnatchScene4OperativeKind.Rider,
                PhoneSnatchScene4ReactionKind.Cry,
                4,
                4f,
                6.4f,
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
                6,
                4f,
                6.4f,
                11.4f,
                17.4f,
                20.8f,
                28.8f,
                38f),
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
                PhoneSnatchScene4ReactionKind.ChaseBlocked,
                7,
                3f,
                5.4f,
                10.4f,
                16.4f,
                18.8f,
                22.7f,
                25f)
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
            var expectedCaps = new[] { 4, 6, 7 };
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

            for (var index = 1; index < Segments.Length; index++)
            {
                var segment = Segments[index];
                if (!segment.HasAbortTest ||
                    segment.RecoveryEnd - segment.FirstWindowEnd < 6f ||
                    !(segment.RecoveryEnd < segment.SecondWindowStart &&
                      segment.SecondWindowStart < segment.FinalWindowEnd))
                {
                    failure =
                        $"Scene 4 segment {index + 1} must provide a natural six-second recovery/Abort event before its second window.";
                    return false;
                }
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
                    PhoneSnatchScene4CandidateStage.Narrowing ||
                thirdTargetAtImpact.PhoneInHand ||
                !alertWitnessAtImpact.Active ||
                alertWitnessAtImpact.Stage !=
                    PhoneSnatchScene4CandidateStage.Narrowing ||
                alertWitnessAtImpact.PhoneInHand ||
                Mathf.Abs(
                    Segments[2].FirstWindowStart -
                    Segment3IncidentImpactTime -
                    AttentionTransitionDuration) > 0.001f)
            {
                failure =
                    "Scene 4 segment 3 impact must begin a visible attention-narrowing interval before the phone appears.";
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
                Segment3IncidentCrowdEnd != Segment3SecondNarrowingStart)
            {
                failure =
                    "Scene 4 segment 3 crash witnesses must sustain the recovery event until the second window.";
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
                Segments[2].Reaction != PhoneSnatchScene4ReactionKind.ChaseBlocked)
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

            if (Mathf.Abs(AuthoredDuration - 90f) > 0.001f ||
                AuthoredDuration > 90f ||
                PhoneSnatchScene4FlowOrchestrator.MaximumDuration < AuthoredDuration)
            {
                failure = "Scene 4 authored duration must finish early within 80–90 seconds.";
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
                        PhoneSnatchScene4ReactionKind.ChaseBlocked),
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert =>
                    new PhoneSnatchScene4CandidateDefinition(
                        "Recurring Pedestrian — Phone Visible / Alert",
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

            var stage = time < 4f
                ? PhoneSnatchScene4CandidateStage.Alert
                : time < Segment(0).FirstWindowStart
                    ? PhoneSnatchScene4CandidateStage.Narrowing
                : time < 14f
                    ? PhoneSnatchScene4CandidateStage.Open
                    : PhoneSnatchScene4CandidateStage.Departing;
            var position = time < 4f
                ? WalkAtPedestrianSpeed(
                    new Vector3(-8.15f, 1.92f, 0f),
                    new Vector3(-4.15f, 1.92f, 0f),
                    time)
                : time < 14f
                    ? new Vector3(-4.15f, 1.92f, 0f)
                    : WalkAtPedestrianSpeed(
                        new Vector3(-4.15f, 1.92f, 0f),
                        new Vector3(-20f, 1.92f, 0f),
                        time - 14f);
            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                stage,
                stage == PhoneSnatchScene4CandidateStage.Open,
                "WAITING NEAR KERB");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget2(float time)
        {
            if (time < 0f || time >= Segment(1).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            PhoneSnatchScene4CandidateStage stage;
            bool phoneInHand;
            if (time < 4f)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else if (time < Segment(1).FirstWindowStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Narrowing;
                phoneInHand = false;
            }
            else if (time < Segment(1).FirstWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else if (time < Segment(1).RecoveryEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Recovering;
                phoneInHand = true;
            }
            else if (time <
                Segment(1).SecondWindowStart - AttentionTransitionDuration)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else if (time < Segment(1).SecondWindowStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Narrowing;
                phoneInHand = false;
            }
            else if (time < Segment(1).FinalWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else
            {
                stage = PhoneSnatchScene4CandidateStage.Departing;
                phoneInHand = false;
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                HorizontalPatrolPosition(
                    4.6f,
                    -1.94f,
                    false,
                    time,
                    -7.2f,
                    7.2f),
                stage,
                phoneInHand,
                "WALKING BESIDE KERB");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateTarget3(float time)
        {
            if (time < 0f || time >= Segment(2).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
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
            else if (time < Segment(2).FirstWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else if (time < Segment(2).RecoveryEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Recovering;
                phoneInHand = true;
            }
            else if (time < Segment3SecondNarrowingStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = false;
            }
            else if (time < Segment(2).SecondWindowStart)
            {
                stage = PhoneSnatchScene4CandidateStage.Narrowing;
                phoneInHand = false;
            }
            else if (time < Segment(2).FinalWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Open;
                phoneInHand = true;
            }
            else
            {
                stage = PhoneSnatchScene4CandidateStage.Departing;
                phoneInHand = false;
            }

            Vector3 position;
            if (time < 2.25f)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(4.6f, 2.62f, 0f),
                    new Vector3(2.35f, 2.62f, 0f),
                    time);
            }
            else if (time < Segment3IncidentImpactTime)
            {
                position = new Vector3(2.35f, 2.62f, 0f);
            }
            else if (time < Segment3IncidentImpactTime + 0.62f)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(2.35f, 2.62f, 0f),
                    new Vector3(2.35f, 2f, 0f),
                    time - Segment3IncidentImpactTime);
            }
            else if (time < Segment(2).FinalWindowEnd)
            {
                position = new Vector3(2.35f, 2f, 0f);
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(2.35f, 2f, 0f),
                    new Vector3(20f, 2f, 0f),
                    time - Segment(2).FinalWindowEnd);
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                stage,
                phoneInHand,
                "WAITING INLAND");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment2PhoneAlert(
            float time)
        {
            if (time < 0f || time >= Segment(1).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                HorizontalPatrolPosition(
                    -4.6f,
                    1.82f,
                    true,
                    time,
                    -7.2f,
                    7.2f),
                PhoneSnatchScene4CandidateStage.Alert,
                true,
                "PHONE VISIBLE / ALERT");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment3PhoneAlert(
            float time)
        {
            const float exitTime = 25f;
            if (time < 0f || time >= exitTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            Vector3 position;
            if (time < Segment3IncidentImpactTime)
            {
                position = HorizontalPatrolPosition(
                    0.6f,
                    1.82f,
                    true,
                    time,
                    0.6f,
                    2.6f);
            }
            else if (time < Segment3IncidentImpactTime + 0.62f)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(1.6f, 1.82f, 0f),
                    new Vector3(1.6f, 1.2f, 0f),
                    time - Segment3IncidentImpactTime);
            }
            else if (time < Segment3IncidentCrowdEnd)
            {
                position = new Vector3(1.6f, 1.2f, 0f);
            }
            else if (time < Segment3IncidentCrowdEnd + 0.62f)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(1.6f, 1.2f, 0f),
                    new Vector3(1.6f, 1.82f, 0f),
                    time - Segment3IncidentCrowdEnd);
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(1.6f, 1.82f, 0f),
                    new Vector3(20f, 1.82f, 0f),
                    time - Segment3IncidentCrowdEnd - 0.62f);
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
            else if (time < Segment(2).FirstWindowEnd)
            {
                stage = PhoneSnatchScene4CandidateStage.Recovering;
                phoneInHand = true;
            }
            else
            {
                stage = PhoneSnatchScene4CandidateStage.Alert;
                phoneInHand = time < Segment3IncidentCrowdEnd;
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                stage,
                phoneInHand,
                time < Segment3IncidentImpactTime
                    ? "STROLLING NEARBY / NO PHONE"
                    : time < Segment(2).FirstWindowStart
                        ? "STEPPING TOWARD CRASH / NO PHONE"
                        : time < Segment3IncidentCrowdEnd
                            ? "FILMING CRASH / ATTENTION RETURNING"
                        : "LEAVING CRASH / NO PHONE");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment2DistractedNoPhone(
            float time)
        {
            if (time < 0f || time >= Segment(1).TotalDuration)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                HorizontalPatrolPosition(
                    8.6f,
                    2.42f,
                    false,
                    time,
                    -7.2f,
                    7.2f),
                PhoneSnatchScene4CandidateStage.Open,
                false,
                "DISTRACTED / NO PHONE");
        }

        private static PhoneSnatchScene4CandidateFrame EvaluateSegment3DistractedNoPhone(
            float time)
        {
            const float exitTime = 25f;
            if (time < 0f || time >= exitTime)
            {
                return PhoneSnatchScene4CandidateFrame.Hidden();
            }

            Vector3 position;
            if (time < Segment3IncidentImpactTime)
            {
                position = HorizontalPatrolPosition(
                    3.4f,
                    2.42f,
                    true,
                    time,
                    2.4f,
                    4.4f);
            }
            else if (time < Segment3IncidentImpactTime + 1f)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(2.4f, 2.42f, 0f),
                    new Vector3(2.4f, 1.42f, 0f),
                    time - Segment3IncidentImpactTime);
            }
            else if (time < Segment3IncidentCrowdEnd)
            {
                position = new Vector3(2.4f, 1.42f, 0f);
            }
            else if (time < Segment3IncidentCrowdEnd + 1f)
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(2.4f, 1.42f, 0f),
                    new Vector3(2.4f, 2.42f, 0f),
                    time - Segment3IncidentCrowdEnd);
            }
            else
            {
                position = WalkAtPedestrianSpeed(
                    new Vector3(2.4f, 2.42f, 0f),
                    new Vector3(20f, 2.42f, 0f),
                    time - Segment3IncidentCrowdEnd - 1f);
            }

            return PhoneSnatchScene4CandidateFrame.Visible(
                position,
                PhoneSnatchScene4CandidateStage.Open,
                false,
                time < Segment3IncidentImpactTime
                    ? "STROLLING NEARBY / NO PHONE"
                    : time < Segment3IncidentCrowdEnd
                        ? "STEPPING TOWARD CRASH / NO PHONE"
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
                                new Vector3(-9.15f, 1.92f, 0f),
                                new Vector3(-20f, 1.92f, 0f),
                                time),
                            PhoneSnatchScene4CandidateStage.Departing,
                            false,
                            "LEAVING AT WALK"),
                    PhoneSnatchScene4CandidateId.Target2 =>
                        PhoneSnatchScene4CandidateFrame.Visible(
                            WalkAtPedestrianSpeed(
                                new Vector3(8.6f, -1.94f, 0f),
                                new Vector3(-20f, -1.94f, 0f),
                                time),
                            PhoneSnatchScene4CandidateStage.Alert,
                            false,
                            "ENTERING / WALKING BESIDE KERB"),
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert =>
                        PhoneSnatchScene4CandidateFrame.Visible(
                            WalkAtPedestrianSpeed(
                                new Vector3(-8.6f, 1.82f, 0f),
                                new Vector3(20f, 1.82f, 0f),
                                time),
                            PhoneSnatchScene4CandidateStage.Alert,
                            true,
                            "ENTERING / PHONE VISIBLE / ALERT"),
                    _ => PhoneSnatchScene4CandidateFrame.Hidden()
                };
            }

            if (outgoingSegmentIndex == 1)
            {
                if (id == PhoneSnatchScene4CandidateId.Target2)
                {
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        WalkAtPedestrianSpeed(
                            new Vector3(-4.6f, -1.94f, 0f),
                            new Vector3(-20f, -1.94f, 0f),
                            time),
                        PhoneSnatchScene4CandidateStage.Departing,
                        false,
                        "LEAVING AT WALK");
                }
                if (id == PhoneSnatchScene4CandidateId.Target3)
                {
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        WalkAtPedestrianSpeed(
                            new Vector3(8.6f, 2.62f, 0f),
                            new Vector3(-20f, 2.62f, 0f),
                            time),
                        PhoneSnatchScene4CandidateStage.Alert,
                        false,
                        "ENTERING INLAND PAVEMENT");
                }
                if (id == PhoneSnatchScene4CandidateId.RecurringPhoneAlert)
                {
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        WalkAtPedestrianSpeed(
                            new Vector3(4.6f, 1.82f, 0f),
                            new Vector3(-20f, 1.82f, 0f),
                            time),
                        PhoneSnatchScene4CandidateStage.Alert,
                        false,
                        "STROLLING TOWARD INCIDENT");
                }
                if (id == PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone)
                {
                    return PhoneSnatchScene4CandidateFrame.Visible(
                        WalkAtPedestrianSpeed(
                            new Vector3(-0.6f, 2.42f, 0f),
                            new Vector3(20f, 2.42f, 0f),
                            time),
                        PhoneSnatchScene4CandidateStage.Open,
                        false,
                        "STROLLING TOWARD INCIDENT");
                }
            }

            return PhoneSnatchScene4CandidateFrame.Hidden();
        }

        private static Vector3 WalkAtPedestrianSpeed(
            Vector3 start,
            Vector3 destination,
            float elapsed)
        {
            return Vector3.MoveTowards(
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
