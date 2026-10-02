using System;
using System.Collections.Generic;
using MineNow.Navigation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public sealed class BusStopScene3Controller : MonoBehaviour
    {
        private const float SceneDuration = 110f;
        private const float PersonScale = 0.58f;
        private const float ApproachSpeed = 1.4f;
        private const float RetreatSpeed = 2.15f;
        private const float NpcWalkSpeed = 1.4f;
        private const float AccompliceQueueRunSpeed = 1.8f;
        private const float SceneLeft = -9f;
        private const float SceneRight = 9f;
        private const float BusStopCentreX = -4.8f;
        private const float BusStopY = 2.25f;
        private const float ArrivalPause = 0.3f;
        private const float StealDuration = ThiefController.StealDurationSeconds;
        private const float NpcNameLabelY = 2.12f;
        private const float MotionSqrEpsilon = 0.0000000001f;
        private const float FootAreaWidth = 1.05f;
        private const float FootAreaDepth = 0.5f;
        private const float ThiefNoGoClearance = 0.12f;
        private static readonly Vector3 Event3ContactOffset =
            new(0.48f, -0.28f, 0f);
        private const float ThiefSafeLaneY = -2.45f;
        private const float RetreatStallReleaseDuration = 0.35f;
        private const float Event2PocketContactDistance = 0.32f;
        private const float Npc23ApproachStagingY = -0.42f;
        private const float BusStopShelterBottomY = 0.14f;
        private static readonly Vector3 Npc23AttemptContactOffset =
            new(-0.55f, -0.12f, 0f);
        private const float Event2TargetAppearTime = 44f;
        private const float Event2TargetArrivalTime = 51f;
        private const float Event2LookingForBusStartTime =
            Event2TargetArrivalTime + 5f;
        private const float Event2DistractionStartTime =
            Event2LookingForBusStartTime;
        private const float Event2OpenStartTime = 60f;
        private const float Event2OpenEndTime = 88f;
        private const float Event2TargetDepartureTime = 91f;
        private const float Event2TargetDisappearTime = 94f;
        private const float FalseConversationStart = 52.1f;
        private const float Npc23PhoneHiddenTime =
            FalseConversationStart + 13f / 8f;
        private const float Npc23StowEndTime =
            FalseConversationStart + 26f / 8f;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color WarningColor = new(1f, 0.62f, 0.2f, 1f);
        private static readonly Vector2 ThiefFootprint =
            new(FootAreaWidth, FootAreaDepth);
        private static readonly Rect BusStopSignNoGoRect =
            Rect.MinMaxRect(-2.95f, 0.05f, -2.25f, 2.1f);
        private static readonly NoGoMap AccompliceQueueNoGoMap = new(
            new NoGoZone("BUS STOP SIGN", BusStopSignNoGoRect));
        private static readonly NoGoMap SceneNoGoMap = new(
            new NoGoZone(
                "BUS STOP SHELTER",
                Rect.MinMaxRect(-1.75f, 0f, 3.05f, 2.15f)),
            new NoGoZone(
                "LOWER LEFT BUILDING",
                Rect.MinMaxRect(-9.5f, -5.2f, -3.2f, -3f)),
            new NoGoZone(
                "LOWER RIGHT BUILDING",
                Rect.MinMaxRect(3.2f, -5.2f, 9.5f, -3f)),
            new NoGoZone(
                "LEFT PLANTER",
                Rect.MinMaxRect(-8.85f, 0.5f, -7.65f, 1.8f)),
            new NoGoZone(
                "RIGHT PLANTER",
                Rect.MinMaxRect(7.65f, 0.5f, 8.85f, 1.8f)));
        private static readonly float AccompliceClearsQueueTime = 102.3f;
        private static readonly float FirstQueueMoveTime =
            AccompliceClearsQueueTime + 2f;
        private const float QueueFullyFormedTime = 78f;
        private const float QueueAdvanceStartTime = 75f;
        private const float QueueAdvanceStartInterval = 0.5f;
        private const float QueueAdvanceDuration = 1f;
        private const float QueueAdvanceDistance = 0.4f;
        private const float AccompliceQueueBlockArrivalTime =
            QueueAdvanceStartTime + QueueAdvanceDuration;
        private const float Event3TargetDistractionStartTime = 81.5f;
        private const float Event3TargetOpenStartTime = 84f;
        private static readonly float Event3TargetBoardStartTime =
            FirstQueueMoveTime + 3.6f;
        private static readonly float AccompliceSearchStartTime =
            AccompliceQueueBlockArrivalTime +
            Scene3SpriteActor.UnhappyCutInLineDurationSeconds(
                "npc-25-jacket");
        private const float AccompliceSearchEndTime = 101.4f;
        private static readonly float QueueRecurringAngerStartTime =
            AccompliceSearchStartTime + 2f;

        private static readonly Vector3 ThiefStart = new(2.5f, -3.35f, 0f);
        private static readonly Vector3 AccompliceStandby = new(4.3f, -2.15f, 0f);
        private static readonly Vector3 WarmPartner = new(3.65f, 0.2f, 0f);
        private static readonly Vector3 WarmDecoyAnchor = new(4.75f, 0.2f, 0f);
        private static readonly Vector3 Event1Partner = new(2.05f, -0.15f, 0f);
        private static readonly Vector3 Event2Partner = new(-0.1f, -0.55f, 0f);
        private static readonly Vector3 AccompliceQueueWaitAnchor =
            new(-2.6f, -0.55f, 0f);
        private static readonly Vector3 AccompliceQueueLeftTurn =
            new(-4.45f, -0.55f, 0f);
        private static readonly Vector3 BusFrontDoorApproach =
            new(BusStopCentreX - 1.55f, 0.75f, 0f);
        private static readonly Vector3 BusFrontDoorInside =
            new(BusStopCentreX - 1.55f, 1.95f, 0f);
        private static readonly Vector3 BusRearDoorInside =
            new(BusStopCentreX + 1.55f, 1.75f, 0f);
        private static readonly Vector3 BusRearDoorExit =
            new(BusStopCentreX + 1.55f, 0.75f, 0f);
        private static readonly Vector3 BoardingPartner =
            new(BusFrontDoorApproach.x, 1.1f, 0f);
        private static readonly Vector3 Event1TargetAnchor = new(3.2f, -0.15f, 0f);
        private static readonly Vector3 Event1DecoyAnchor = new(4.35f, 0.65f, 0f);
        // npc-26 waits at the right edge of the authored waiting area. This
        // leaves room for the upcoming bus-checking animation without placing
        // the character back in the through-pedestrian lane.
        private static readonly Vector3 Event2TargetAnchor = new(4.1f, 1.05f, 0f);
        private static readonly Vector3 Event2BusArrivalFocus =
            new(7.05f, 1.05f, 0f);
        private static readonly Vector3 Event2SafeAnchor =
            new(-2.65f, -1.35f, 0f);
        private static readonly Vector3 Event2HandAnchor = new(-1.35f, -0.05f, 0f);
        private static readonly Vector3 Event2HiddenAnchor = new(-1.65f, -1.05f, 0f);
        private static readonly Vector3 AccompliceExitCorner =
            new(BusStopCentreX - 0.35f, 0.75f, 0f);
        private static readonly Vector3 AccompliceExitLane =
            new(BusStopCentreX - 0.35f, -2.15f, 0f);
        private static readonly Vector3 BusWatchAnchor = new(7f, 0f, 0f);
        private static readonly Vector3 QueueTargetAnchor = new(-6.35f, -2.25f, 0f);
        private static readonly Vector3 QueueRearAnchor = new(-6.35f, -1.45f, 0f);
        private static readonly Vector3 QueueMiddleAnchor = new(-6.35f, -0.65f, 0f);
        private static readonly Vector3 QueueFrontAnchor = new(-6.35f, 0.15f, 0f);
        private static readonly Vector3 QueueFrontAdvancedAnchor =
            QueueFrontAnchor + Vector3.up * QueueAdvanceDistance;
        private static readonly Vector3 QueueMiddleAdvancedAnchor =
            QueueMiddleAnchor + Vector3.up * QueueAdvanceDistance;
        private static readonly Vector3 QueueRearAdvancedAnchor =
            QueueRearAnchor + Vector3.up * QueueAdvanceDistance;
        private static readonly Vector3 QueueTargetAdvancedAnchor =
            QueueTargetAnchor + Vector3.up * QueueAdvanceDistance;
        private static readonly Vector3 AccompliceQueueBlockAnchor =
            BoardingPartner;
        private static readonly Vector3 AccompliceQueueNorthTurn =
            new(
                AccompliceQueueLeftTurn.x,
                AccompliceQueueBlockAnchor.y,
                0f);
        private static readonly float AccompliceQueueRunStartTime =
            AccompliceQueueBlockArrivalTime -
            CardinalDistance(
                AccompliceQueueNorthTurn,
                AccompliceQueueBlockAnchor) /
            AccompliceQueueRunSpeed;
        private static readonly float AccompliceQueueCutInStartTime =
            AccompliceQueueRunStartTime -
            (CardinalDistance(
                 AccompliceQueueWaitAnchor,
                 AccompliceQueueLeftTurn) +
             CardinalDistance(
                 AccompliceQueueLeftTurn,
                 AccompliceQueueNorthTurn)) /
            NpcWalkSpeed;
        private static readonly PrototypeSceneRouteMap SceneRouteMap =
            CreateRouteMap();
        private static readonly InterventionOpportunityId[] Scene3Opportunities =
        {
            InterventionOpportunityId.Scene3AnsweringDirections,
            InterventionOpportunityId.Scene3WatchingForBus,
            InterventionOpportunityId.Scene3BoardingBus
        };

        private enum CandidateStage
        {
            Hidden,
            Alert,
            Narrowing,
            Open,
            Recovering,
            Departing
        }

        private enum PhoneStage
        {
            Hidden,
            Exposed,
            Stolen
        }

        private enum FlowState
        {
            Observe,
            Focus,
            Approaching,
            ArrivalPause,
            Stealing,
            Retreating,
            Ended
        }

        private sealed class CandidateSlot
        {
            public int EventIndex;
            public TutorialGeometryPerson Person;
            public Scene3SpriteActor SpriteActor;
            public string SpriteId = string.Empty;
            public CandidateStage Stage;
            public PhoneStage Phone;
            public Vector2 AttentionDirection = Vector2.up;
            public Vector3 MotionDirection;
            public string Action = string.Empty;
            public Vector3 SafeAnchor;
            public bool IsTrueTarget;
            public bool CanCarryPhone;
            public bool Active;
            public bool Secured;
            public bool Missed;
            public bool QueueAngerWasPlaying;
        }

        private sealed class AmbientWalker
        {
            public CandidateSlot Candidate;
            public Vector3[] Path;
            public float StartTime;
            public float EndTime;
            public float PhoneStart = float.PositiveInfinity;
            public float PhoneEnd = float.NegativeInfinity;
            public bool IsCentral;
            public float DistanceTravelled;
            public float LastUpdateTime;
            public float TotalDistance;
        }

        private readonly List<CandidateSlot> _candidates = new();
        private readonly List<AmbientWalker> _ambientWalkers = new();
        private readonly Dictionary<TutorialGeometryPerson, TextMesh>
            _npcNameLabels = new();
        private readonly HashSet<ulong> _reportedOverlapPairs = new();
        private readonly HashSet<int> _reportedNoGoActors = new();
        private CandidateSlot[] _trueTargets;
        private CandidateSlot _warmDecoy;
        private CandidateSlot _event1Target;
        private CandidateSlot _event1Decoy;
        private CandidateSlot _event2Target;
        private CandidateSlot _event2SecuredPhoneDecoy;
        private CandidateSlot _event2HiddenDecoy;
        private CandidateSlot _busWatchDecoy;
        private CandidateSlot _event3Target;
        private CandidateSlot _queueRearDecoy;
        private CandidateSlot _queueMiddleDecoy;
        private CandidateSlot _queueFrontDecoy;
        private CandidateSlot _alighterA;
        private CandidateSlot _alighterB;
        private CandidateSlot _alighterB2;
        private CandidateSlot _alighterC;
        private CandidateSlot _alighterC2;
        private TutorialGeometryPerson _thief;
        private TutorialGeometryPerson _accomplice;
        private Scene3SpriteActor _thiefSpriteActor;
        private Scene3SpriteActor _accompliceSpriteActor;
        private GameObject _bus;
        private BusMotionPhase _busMotionPhase = BusMotionPhase.Absent;
        private float _busPhaseElapsed;
        private float _busPhaseDuration;
        private BusStopScene3HUD _hud;
        private BusStopScene3Audio _audio;
        private PrototypeTimelineDebugModule _timelineDebug;
        private CandidateSlot _selectedCandidate;
        private CandidateSlot _activeTarget;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _arrivalElapsed;
        private float _stealElapsed;
        private float _retreatStallElapsed;
        private float _feedbackUntil;
        private int _stars;
        private bool _introActive;
        private bool _endAfterRetreat;
        private bool _npc23FinalApproachStarted;
        private bool _preserveNpc23AttemptWindow;
        private bool _npcNamesVisible;
        private Vector3 _accompliceMotionDirection;
        private Vector3 _returnAnchor = ThiefStart;

        public void Initialize(Transform root, BusStopScene3Audio audio)
        {
            _audio = audio;
            ValidateAuthoredNpcSpacing();
            BuildPeople(root);
            BuildBus(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<BusStopScene3HUD>();
            _hud.Initialize(
                canvas,
                Send,
                CancelSelection,
                Abort,
                RestartWithAudio,
                NextJob,
                StartScene);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(
                canvas,
                SceneDuration,
                SeekToTime,
                SetDebugPlaybackSpeed);

            Restart();
        }

        private static void ValidateAuthoredNpcSpacing()
        {
            var standingGroups = new[]
            {
                new[] { WarmPartner, WarmDecoyAnchor },
                new[] { Event1Partner, Event1TargetAnchor, Event1DecoyAnchor },
                new[] { Event2Partner, Event2HandAnchor, Event2HiddenAnchor },
                new[] { Event1DecoyAnchor, Event2TargetAnchor, BusWatchAnchor },
                new[]
                {
                    QueueFrontAnchor,
                    QueueMiddleAnchor,
                    QueueRearAnchor,
                    QueueTargetAnchor
                },
                new[]
                {
                    AccompliceQueueBlockAnchor,
                    QueueFrontAdvancedAnchor,
                    QueueMiddleAdvancedAnchor,
                    QueueRearAdvancedAnchor,
                    QueueTargetAdvancedAnchor
                }
            };

            foreach (var group in standingGroups)
            {
                for (var first = 0; first < group.Length; first++)
                {
                    for (var second = first + 1; second < group.Length; second++)
                    {
                        if (FootAreasOverlap(group[first], group[second]))
                        {
                            Debug.LogError(
                                "[BusStopScene3] Authored NPC foot areas overlap: " +
                                $"{group[first]} and {group[second]}.");
                        }
                    }
                }
            }

            if (FirstQueueMoveTime < AccompliceClearsQueueTime + 2f)
            {
                Debug.LogError(
                    "[BusStopScene3] Queue does not wait two seconds after " +
                    "npc-15 clears the line.");
            }

            var sharedPathSpacing = NpcWalkSpeed * 1f;
            if (sharedPathSpacing < FootAreaWidth)
            {
                Debug.LogError(
                    "[BusStopScene3] Boarding start intervals are too close " +
                    "for the authored foot area width.");
            }
        }

        private static bool FootAreasOverlap(Vector3 first, Vector3 second)
        {
            return PrototypeMovementModule.FootAreasOverlap(
                first,
                second,
                ThiefFootprint);
        }

        public static PrototypeSceneRouteMap DescribeRouteMap() =>
            SceneRouteMap;

        private static PrototypeSceneRouteMap CreateRouteMap()
        {
            PrototypeNamedRoute Route(
                string name,
                string actorId,
                PrototypeRouteRole role,
                float spawnTime,
                string specialRules,
                params PrototypeRoutePoint[] points) =>
                new(
                    name,
                    actorId,
                    role,
                    spawnTime,
                    NpcWalkSpeed,
                    "依事件設定",
                    specialRules,
                    points);

            return new PrototypeSceneRouteMap(
                "scene-3",
                "Scene 3 — Bus Stop",
                "Authored cardinal routes use the shared No-go map. The thief " +
                "selects direct, L-shaped, or safe-lane waypoints from their " +
                "actual current position.",
                new[]
                {
                    Route(
                        "ambient.lower-east",
                        "npc-07 / npc-12 / npc-28-coat",
                        PrototypeRouteRole.Ambient,
                        2f,
                        "Yield to occupied NPC foot areas; the thief may pass through",
                        new("LowerEast.Entry", new Vector3(-10.6f, -1.15f, 0f)),
                        new("LowerEast.LeftDrop", new Vector3(-8.8f, -1.15f, 0f)),
                        new("LowerEast.LeftUnderpass", new Vector3(-8.8f, -2.9f, 0f)),
                        new("LowerEast.RightUnderpass", new Vector3(-5.1f, -2.9f, 0f)),
                        new("LowerEast.RightRise", new Vector3(-5.1f, -1.15f, 0f)),
                        new("LowerEast.Exit", new Vector3(10.6f, -1.15f, 0f))),
                    Route(
                        "ambient.lower-west",
                        "npc-11 / npc-10 / npc-07",
                        PrototypeRouteRole.Ambient,
                        14f,
                        "Yield to occupied NPC foot areas; the thief may pass through",
                        new("LowerWest.Entry", new Vector3(10.6f, -1.75f, 0f)),
                        new("LowerWest.RightDrop", new Vector3(-5.1f, -1.75f, 0f)),
                        new("LowerWest.RightUnderpass", new Vector3(-5.1f, -2.9f, 0f)),
                        new("LowerWest.LeftUnderpass", new Vector3(-8.8f, -2.9f, 0f)),
                        new("LowerWest.LeftRise", new Vector3(-8.8f, -1.75f, 0f)),
                        new("LowerWest.Exit", new Vector3(-10.6f, -1.75f, 0f))),
                    Route(
                        "ambient.central-west",
                        "central-passage group",
                        PrototypeRouteRole.Ambient,
                        8f,
                        "Yield to occupied NPC foot areas; the thief may pass through",
                        new("CentralWest.Entry", new Vector3(0f, -5.5f, 0f)),
                        new("CentralWest.SafeLane", new Vector3(0f, ThiefSafeLaneY, 0f)),
                        new("CentralWest.Turn", new Vector3(-4.1f, ThiefSafeLaneY, 0f)),
                        new("CentralWest.Rise", new Vector3(-4.1f, -0.65f, 0f)),
                        new("CentralWest.Exit", new Vector3(SceneLeft, -0.65f, 0f))),
                    Route(
                        "ambient.central-east",
                        "central-passage group",
                        PrototypeRouteRole.Ambient,
                        32f,
                        "Yield to occupied NPC foot areas; the thief may pass through",
                        new("CentralEast.Entry", new Vector3(0f, -5.5f, 0f)),
                        new("CentralEast.SafeLane", new Vector3(0f, ThiefSafeLaneY, 0f)),
                        new("CentralEast.Turn", new Vector3(6.8f, ThiefSafeLaneY, 0f)),
                        new("CentralEast.Rise", new Vector3(6.8f, -0.65f, 0f)),
                        new("CentralEast.Exit", new Vector3(SceneRight, -0.65f, 0f))),
                    Route(
                        "queue.boarding-line",
                        "queue targets / npc-15",
                        PrototypeRouteRole.Queue,
                        QueueAdvanceStartTime,
                        "The queue shuffles forward two steps at 0.5-second " +
                        "intervals, then stops behind npc-15 before boarding",
                        new("Queue.Target", QueueTargetAnchor),
                        new("Queue.Rear", QueueRearAnchor),
                        new("Queue.Middle", QueueMiddleAnchor),
                        new("Queue.Front", QueueFrontAnchor),
                        new("Queue.TargetAdvanced", QueueTargetAdvancedAnchor),
                        new("Queue.RearAdvanced", QueueRearAdvancedAnchor),
                        new("Queue.MiddleAdvanced", QueueMiddleAdvancedAnchor),
                        new("Queue.FrontAdvanced", QueueFrontAdvancedAnchor),
                        new("Bus.FrontDoorApproach", BusFrontDoorApproach),
                        new("Bus.FrontDoorInside", BusFrontDoorInside)),
                    Route(
                        "special.accomplice-cut-in",
                        "npc-15",
                        PrototypeRouteRole.Special,
                        AccompliceQueueCutInStartTime,
                        "Waits below the bus-stop sign, walks left then north " +
                        "around it, and runs the final west segment at 1.8 " +
                        "units/second to arrive exactly when npc-25 stops",
                        new("Accomplice.Event2Partner", Event2Partner),
                        new(
                            "Accomplice.BelowBusStopSign",
                            AccompliceQueueWaitAnchor),
                        new(
                            "Accomplice.LeftOfBusStopSign",
                            AccompliceQueueLeftTurn),
                        new(
                            "Accomplice.CutInNorthTurn",
                            AccompliceQueueNorthTurn),
                        new(
                            "Accomplice.QueueBlock",
                            AccompliceQueueBlockAnchor)),
                    Route(
                        "special.accomplice-clear-queue",
                        "npc-15",
                        PrototypeRouteRole.Special,
                        AccompliceSearchEndTime,
                        "Leaves the front of the queue before the line advances",
                        new("Accomplice.QueueBlock", AccompliceQueueBlockAnchor),
                        new("Accomplice.ExitCorner", AccompliceExitCorner),
                        new("Accomplice.ExitLane", AccompliceExitLane),
                        new("Accomplice.Standby", AccompliceStandby)),
                    Route(
                        "thief.safe-lane-template",
                        "thief-03",
                        PrototypeRouteRole.Thief,
                        0f,
                        "Dynamic destination; safe lane is used only when direct/L routes are blocked",
                        new("Thief.Start", ThiefStart),
                        new("Thief.SafeLaneDrop", new Vector3(ThiefStart.x, ThiefSafeLaneY, 0f)),
                        new("Thief.SafeLaneWest", new Vector3(SceneLeft, ThiefSafeLaneY, 0f)))
                },
                new[]
                {
                    new PrototypeRouteZone(
                        "BusStop.Sign",
                        BusStopSignNoGoRect),
                    new PrototypeRouteZone("BusStop.Shelter", Rect.MinMaxRect(-1.75f, 0f, 3.05f, 2.15f)),
                    new PrototypeRouteZone("Building.LowerLeft", Rect.MinMaxRect(-9.5f, -5.2f, -3.2f, -3f)),
                    new PrototypeRouteZone("Building.LowerRight", Rect.MinMaxRect(3.2f, -5.2f, 9.5f, -3f)),
                    new PrototypeRouteZone("Planter.Left", Rect.MinMaxRect(-8.85f, 0.5f, -7.65f, 1.8f)),
                    new PrototypeRouteZone("Planter.Right", Rect.MinMaxRect(7.65f, 0.5f, 8.85f, 1.8f))
                });
        }

        private void BuildPeople(Transform root)
        {
            _warmDecoy = CreateCandidate(
                root,
                "Warm-up Decoy — No Phone",
                WarmDecoyAnchor,
                new Color(0.35f, 0.62f, 0.82f, 1f),
                false,
                -1,
                new Vector3(3.2f, -1.2f, 0f));
            ConfigureCandidateSprite(_warmDecoy, "npc-10", true, false);
            _warmDecoy.Person.SetFocusCardSide(PrototypeFocusCardSide.East);

            _event1Target = CreateCandidate(
                root,
                "Event 1 Candidate — Exposed Phone",
                Event1TargetAnchor,
                new Color(0.3f, 0.67f, 0.78f, 1f),
                true,
                0,
                new Vector3(-0.65f, -1.35f, 0f));
            ConfigureCandidateSprite(_event1Target, "npc-22", false, false);
            _event1Decoy = CreateCandidate(
                root,
                "Event 1 Candidate — Secures Phone",
                Event1DecoyAnchor,
                new Color(0.78f, 0.5f, 0.38f, 1f),
                false,
                0,
                new Vector3(-0.65f, -1.35f, 0f));
            ConfigureCandidateSprite(
                _event1Decoy,
                "target-totebag-05",
                false,
                true);

            _event2Target = CreateCandidate(
                root,
                "Event 2 Candidate — Exposed Phone",
                Event2TargetAnchor,
                new Color(0.62f, 0.48f, 0.82f, 1f),
                true,
                1,
                Event2SafeAnchor);
            ConfigureCandidateSprite(
                _event2Target,
                "npc-26-jacket",
                false,
                false);
            _event2SecuredPhoneDecoy = CreateCandidate(
                root,
                "Event 2 False Distraction — No Phone",
                Event2HandAnchor,
                new Color(0.3f, 0.7f, 0.52f, 1f),
                false,
                1,
                new Vector3(-2.65f, -1.35f, 0f));
            ConfigureCandidateSprite(
                _event2SecuredPhoneDecoy,
                "npc-23-jacket",
                false,
                false);
            _event2HiddenDecoy = CreateCandidate(
                root,
                "Event 2 False Distraction — No Phone",
                Event2HiddenAnchor,
                new Color(0.84f, 0.58f, 0.3f, 1f),
                false,
                1,
                new Vector3(-2.65f, -1.35f, 0f));
            ConfigureCandidateSprite(
                _event2HiddenDecoy,
                "target-totebag-06",
                false,
                true);
            _busWatchDecoy = CreateCandidate(
                root,
                "Bus Watcher — Distracted / No Phone",
                BusWatchAnchor,
                new Color(0.66f, 0.57f, 0.38f, 1f),
                false,
                1,
                new Vector3(2.7f, -1.55f, 0f));
            ConfigureCandidateSprite(
                _busWatchDecoy,
                "npc-25-jacket",
                true,
                false);

            _event3Target = CreateCandidate(
                root,
                "Event 3 Candidate — Exposed + Distracted",
                QueueTargetAnchor,
                new Color(0.28f, 0.66f, 0.84f, 1f),
                true,
                2,
                new Vector3(2.7f, -1.55f, 0f));
            ConfigureCandidateSprite(
                _event3Target,
                "target-totebag-02",
                false,
                true);
            _queueRearDecoy = CreateCandidate(
                root,
                "Queue Decoy — Exposed Phone / Alert",
                QueueRearAnchor,
                new Color(0.74f, 0.44f, 0.76f, 1f),
                false,
                2,
                new Vector3(2.7f, -1.55f, 0f));
            ConfigureCandidateSprite(
                _queueRearDecoy,
                "npc-28-coat",
                true,
                false);
            _queueMiddleDecoy = CreateCandidate(
                root,
                "Queue Decoy — Distracted / No Phone",
                QueueMiddleAnchor,
                new Color(0.28f, 0.72f, 0.58f, 1f),
                false,
                2,
                new Vector3(2.7f, -1.55f, 0f));
            ConfigureCandidateSprite(_queueMiddleDecoy, "npc-13", true, false);
            _queueFrontDecoy = CreateCandidate(
                root,
                "Queue Decoy — Exposed Phone / Alert",
                QueueFrontAnchor,
                new Color(0.86f, 0.56f, 0.3f, 1f),
                false,
                2,
                new Vector3(2.7f, -1.55f, 0f));
            ConfigureCandidateSprite(
                _queueFrontDecoy,
                "npc-25-jacket",
                true,
                false);

            _alighterA = CreateCandidate(
                root,
                "Bus A Alighting Passenger",
                new Vector3(3.9f, 2.8f, 0f),
                new Color(0.4f, 0.62f, 0.82f, 1f),
                false,
                -2,
                ThiefStart);
            ConfigureCandidateSprite(_alighterA, "npc-28-coat", true, false);
            _alighterB = CreateCandidate(
                root,
                "Bus B Alighting Passenger",
                new Vector3(3.9f, 2.8f, 0f),
                new Color(0.78f, 0.48f, 0.58f, 1f),
                false,
                -2,
                ThiefStart);
            ConfigureCandidateSprite(_alighterB, "npc-11", true, false);
            _alighterB2 = CreateCandidate(
                root,
                "Bus B Alighting Passenger 2",
                BusRearDoorInside,
                new Color(0.45f, 0.65f, 0.84f, 1f),
                false,
                -2,
                ThiefStart);
            ConfigureCandidateSprite(_alighterB2, "npc-12", true, false);
            _alighterC = CreateCandidate(
                root,
                "Bus C Alighting Passenger",
                new Vector3(3.9f, 2.8f, 0f),
                new Color(0.37f, 0.7f, 0.55f, 1f),
                false,
                -2,
                ThiefStart);
            ConfigureCandidateSprite(_alighterC, "npc-07", true, false);
            _alighterC2 = CreateCandidate(
                root,
                "Bus C Alighting Passenger 2",
                BusRearDoorInside,
                new Color(0.82f, 0.55f, 0.3f, 1f),
                false,
                -2,
                ThiefStart);
            ConfigureCandidateSprite(_alighterC2, "npc-10", true, false);

            _trueTargets = new[] { _event1Target, _event2Target, _event3Target };

            _accomplice = CreatePerson(
                root,
                "Player Accomplice",
                "ACCOMPLICE",
                AccompliceStandby,
                new Color(1f, 0.58f, 0.16f, 1f),
                false,
                false);
            _accompliceSpriteActor = ConfigureSpriteActor(
                _accomplice,
                "npc-15",
                true,
                false,
                false);
            CreateNpcNameLabel(_accomplice, "npc-15");
            _accomplice.SetCrewRole(PrototypeCrewRole.Accomplice);
            _accomplice.EnsureClickCollider();
            _accomplice.SetActionLabel("STANDBY");

            _thief = CreatePerson(
                root,
                "Crew Thief",
                string.Empty,
                ThiefStart,
                new Color(0.94f, 0.25f, 0.27f, 1f),
                false,
                false);
            _thiefSpriteActor =
                _thief.gameObject.AddComponent<Scene3SpriteActor>();
            _thiefSpriteActor.InitializeThief03(_thief, false);
            CreateNpcNameLabel(_thief, "thief-03");
            _thief.SetCrewRoleAboveVisibleSprite(
                PrototypeCrewRole.Operative);
            _thief.EnsureClickCollider();

            BuildAmbientFlow(root);
        }

        private void BuildAmbientFlow(Transform root)
        {
            var eastPath = SceneRouteMap.Route("ambient.lower-east").Positions();
            var westPath = SceneRouteMap.Route("ambient.lower-west").Positions();
            var horizontalStarts = new[]
            {
                2f, 14f, 22f, 32f, 44f, 54f,
                66f, 76f, 88f, 98f, 110f
            };
            var horizontalSprites = new[]
            {
                "npc-07", "npc-11", "npc-12", "npc-10",
                "npc-28-coat", "npc-07", "npc-11", "npc-12",
                "npc-10", "npc-28-coat", "npc-07"
            };

            for (var index = 0; index < horizontalStarts.Length; index++)
            {
                AddAmbientWalker(
                    root,
                    $"Through Pedestrian {index + 1}",
                    index % 2 == 0 ? eastPath : westPath,
                    horizontalStarts[index],
                    new Color(0.38f + index % 3 * 0.12f, 0.55f, 0.72f, 1f),
                    horizontalSprites[index],
                    false);
            }

            var centralStarts = new[] { 8f, 32f, 56f, 80f, 107f };
            var centralSprites = new[]
            {
                "npc-23-jacket", "target-totebag-04", "target-totebag-04",
                "npc-26-jacket", "target-totebag-05"
            };
            for (var index = 0; index < centralStarts.Length; index++)
            {
                var turnsWest = index % 2 == 0;
                var path = SceneRouteMap.Route(
                    turnsWest
                        ? "ambient.central-west"
                        : "ambient.central-east").Positions();
                var alertPhone = index == 1;
                AddAmbientWalker(
                    root,
                    $"Central Passage Pedestrian {index + 1}",
                    path,
                    centralStarts[index],
                    new Color(0.48f, 0.64f + index % 2 * 0.12f, 0.74f, 1f),
                    centralSprites[index],
                    true,
                    alertPhone ? 30f : float.PositiveInfinity,
                    alertPhone ? 42f : float.NegativeInfinity);
            }
        }

        private CandidateSlot CreateCandidate(
            Transform root,
            string name,
            Vector3 position,
            Color color,
            bool trueTarget,
            int eventIndex,
            Vector3 safeAnchor)
        {
            var slot = new CandidateSlot
            {
                Person = CreatePerson(root, name, string.Empty, position, color, true, true),
                IsTrueTarget = trueTarget,
                EventIndex = eventIndex,
                SafeAnchor = safeAnchor
            };
            _candidates.Add(slot);
            return slot;
        }

        private static TutorialGeometryPerson CreatePerson(
            Transform root,
            string name,
            string role,
            Vector3 position,
            Color color,
            bool showAwareness,
            bool selectable)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(root, false);
            personObject.transform.position = position;
            personObject.transform.localScale = Vector3.one * PersonScale;
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(role, color, showAwareness, selectable);
            person.SetWorldLabelsVisible(false);
            return person;
        }

        private void ConfigureCandidateSprite(
            CandidateSlot candidate,
            string spriteId,
            bool reuseScene1Walking,
            bool totePhone)
        {
            candidate.SpriteId = spriteId;
            candidate.CanCarryPhone = Scene3SpriteActor.CanCarryPhone(spriteId);
            if (candidate.IsTrueTarget && !candidate.CanCarryPhone)
            {
                Debug.LogError(
                    $"[BusStopScene3] True target {spriteId} is not allowed " +
                    "to carry a phone.");
            }
            candidate.SpriteActor = ConfigureSpriteActor(
                candidate.Person,
                spriteId,
                reuseScene1Walking,
                totePhone,
                false);
            CreateNpcNameLabel(candidate.Person, spriteId);
        }

        private void CreateNpcNameLabel(
            TutorialGeometryPerson person,
            string spriteId)
        {
            var label = TutorialGeometryFactory.Label(
                "NPC Sprite Name",
                person.transform,
                new Vector3(0f, NpcNameLabelY, 0f),
                spriteId,
                new Color(0.22f, 0.95f, 1f, 1f),
                0.115f,
                90);
            TutorialGeometryFactory.Quad(
                "NPC Sprite Name Background",
                label.transform,
                Vector3.zero,
                new Vector2(1.45f, 0.38f),
                new Color(0.015f, 0.035f, 0.045f, 0.86f),
                89);
            label.gameObject.SetActive(_npcNamesVisible);
            _npcNameLabels[person] = label;
        }

        private void SetNpcNamesVisible(bool visible)
        {
            _npcNamesVisible = visible;
            foreach (var label in _npcNameLabels.Values)
            {
                if (label != null)
                {
                    label.gameObject.SetActive(visible);
                }
            }
        }

        private static Scene3SpriteActor ConfigureSpriteActor(
            TutorialGeometryPerson person,
            string spriteId,
            bool reuseScene1Walking,
            bool totePhone,
            bool showWorldLabels)
        {
            var actor = person.gameObject.AddComponent<Scene3SpriteActor>();
            actor.Initialize(
                person,
                spriteId,
                reuseScene1Walking,
                totePhone,
                showWorldLabels);
            return actor;
        }

        private void AddAmbientWalker(
            Transform root,
            string name,
            Vector3[] path,
            float startTime,
            Color color,
            string spriteId,
            bool isCentral,
            float phoneStart = float.PositiveInfinity,
            float phoneEnd = float.NegativeInfinity)
        {
            if (path == null || path.Length < 2)
            {
                throw new ArgumentException("Ambient route needs at least two points.");
            }

            var candidate = CreateCandidate(
                root,
                name,
                path[0],
                color,
                false,
                -2,
                ThiefStart);
            var totePhone = spriteId.StartsWith(
                "target-totebag-",
                StringComparison.OrdinalIgnoreCase);
            ConfigureCandidateSprite(
                candidate,
                spriteId,
                !isCentral,
                totePhone);
            candidate.Person.ClearActionLabel();
            var distance = PathDistance(path);
            _ambientWalkers.Add(new AmbientWalker
            {
                Candidate = candidate,
                Path = path,
                StartTime = startTime,
                EndTime = startTime + distance / NpcWalkSpeed + 8f,
                PhoneStart = phoneStart,
                PhoneEnd = phoneEnd,
                IsCentral = isCentral,
                TotalDistance = distance
            });
        }

        private void BuildBus(Transform root)
        {
            _bus = new GameObject("Low-fi Bus");
            _bus.transform.SetParent(root, false);
            _bus.transform.position = new Vector3(10.5f, BusStopY, 0f);

            var busDepth = Scene3DepthSorting.FromBottomY(
                BusStopY - 1.08f * 0.5f);
            TutorialGeometryFactory.Quad(
                "Bus Body",
                _bus.transform,
                Vector3.zero,
                new Vector2(4.3f, 1.08f),
                new Color(0.9f, 0.42f, 0.12f, 1f),
                busDepth);
            TutorialGeometryFactory.Quad(
                "Bus Window",
                _bus.transform,
                new Vector3(-0.55f, 0.12f, 0f),
                new Vector2(2.65f, 0.5f),
                new Color(0.17f, 0.28f, 0.34f, 1f),
                busDepth + 1);
            TutorialGeometryFactory.Quad(
                "Bus Front Boarding Door",
                _bus.transform,
                new Vector3(-1.55f, -0.05f, 0f),
                new Vector2(0.65f, 0.82f),
                new Color(0.1f, 0.16f, 0.2f, 1f),
                busDepth + 1);
            TutorialGeometryFactory.Quad(
                "Bus Rear Alighting Door",
                _bus.transform,
                new Vector3(1.55f, -0.05f, 0f),
                new Vector2(0.65f, 0.82f),
                new Color(0.1f, 0.16f, 0.2f, 1f),
                busDepth + 1);
            TutorialGeometryFactory.Label(
                "Bus Label",
                _bus.transform,
                new Vector3(-1.55f, 0.08f, 0f),
                "BUS",
                Color.white,
                0.055f,
                busDepth + 2);
            _bus.SetActive(false);
        }

        private void Restart()
        {
            _timelineDebug?.SetPlaybackSpeed(1f);
            ResetState(true);
        }

        private void RestartWithAudio()
        {
            _audio?.PlayRestart();
            Restart();
        }

        private void ResetState(bool showIntro)
        {
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.ResetForGameplay();
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene3BusStop);
            _sceneElapsed = 0f;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _retreatStallElapsed = 0f;
            _feedbackUntil = 0f;
            _stars = 0;
            _endAfterRetreat = false;
            _npc23FinalApproachStarted = false;
            _preserveNpc23AttemptWindow = false;
            _accompliceMotionDirection = Vector3.zero;
            _reportedOverlapPairs.Clear();
            _reportedNoGoActors.Clear();
            _selectedCandidate = null;
            _activeTarget = null;
            _hud.SetActionTarget(null);
            _returnAnchor = ThiefStart;

            foreach (var candidate in _candidates)
            {
                candidate.Stage = CandidateStage.Hidden;
                candidate.Phone = PhoneStage.Hidden;
                candidate.Active = false;
                candidate.Secured = false;
                candidate.Missed = false;
                candidate.QueueAngerWasPlaying = false;
                candidate.Person.gameObject.SetActive(false);
                candidate.Person.SetSelected(false);
                candidate.Person.SetPhoneExposed(false);
                candidate.Person.SetCarryingPhone(false);
                candidate.Person.SetReaching(false);
                candidate.Person.SetAngry(false);
                candidate.Person.SetAttention(
                    false,
                    candidate.AttentionDirection,
                    true);
                candidate.Person.SetAwarenessVisible(false);
                candidate.Person.ClearActionLabel();
            }

            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.right, true);
            _thiefSpriteActor?.SetMotion(Vector2.right, false, true);
            _thief.SetCarryingPhone(false);
            _thief.SetReaching(false);
            _thief.SetAngry(false);
            _thief.SetActionLabel("SAFE POSITION");

            _accomplice.gameObject.SetActive(true);
            _accomplice.transform.position = AccompliceStandby;
            _accomplice.SetFacing(Vector2.left, true);
            _accomplice.SetTalking(false, Vector2.left);
            _accomplice.SetGreeting(false);
            _accomplice.SetReaching(false);
            _accomplice.SetActionLabel("STANDBY");
            _accompliceSpriteActor?.SetMotion(Vector2.left, false, true);

            _bus.SetActive(false);
            _busMotionPhase = BusMotionPhase.Absent;
            _busPhaseElapsed = 0f;
            _busPhaseDuration = 0f;
            foreach (var walker in _ambientWalkers)
            {
                walker.DistanceTravelled = 0f;
                walker.LastUpdateTime = 0f;
                walker.Candidate.Person.gameObject.SetActive(false);
            }

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _hud.HideJobReport();
            _timelineDebug.SetTime(0f);
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateTracker();

            _introActive = showIntro;
            _hud.SetIntroVisible(showIntro);
            Time.timeScale = showIntro
                ? 0f
                : _timelineDebug?.PlaybackSpeed ?? 1f;
        }

        private void StartScene()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.PlayStart();
            _accomplice.PulseCrewMarker();
            SetFlow(FlowState.Observe);
        }

        private void NextJob()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Scene4PhoneSnatch");
        }

        private void SeekToTime(float seconds)
        {
            ResetState(false);
            var targetTime = Mathf.Clamp(seconds, 0f, SceneDuration);
            const float simulationStep = 0.1f;
            for (var time = simulationStep; time < targetTime; time += simulationStep)
            {
                _sceneElapsed = time;
                UpdateTimeline();
                UpdateBackgroundLife();
                ValidateRuntimeNpcSpacing();
            }
            _sceneElapsed = targetTime;
            UpdateTimeline();
            UpdateBackgroundLife();
            ValidateRuntimeNpcSpacing();
            UpdateTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);
            ShowFeedback(
                $"DEBUG TIME  {Mathf.FloorToInt(_sceneElapsed) / 60:00}:" +
                $"{Mathf.FloorToInt(_sceneElapsed) % 60:00}",
                new Color(0.45f, 0.9f, 0.84f, 1f),
                2f);
        }

        private void Update()
        {
            UpdateKeyboardShortcuts();
            if (_introActive || _flow == FlowState.Ended)
            {
                return;
            }

            _sceneElapsed = Mathf.Min(SceneDuration, _sceneElapsed + Time.deltaTime);
            UpdateTimeline();
            UpdateBackgroundLife();
            _audio?.UpdateWorld(
                _busMotionPhase,
                _busPhaseElapsed,
                _busPhaseDuration,
                _bus.activeSelf ? _bus.transform.position.x : 0f);
            UpdateAttempt();
            ValidateRuntimeNpcSpacing();
            UpdateTracker();
            UpdateContextInstruction();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);

            if (_feedbackUntil > 0f && _sceneElapsed >= _feedbackUntil)
            {
                _feedbackUntil = 0f;
                _hud.SetFeedback(string.Empty, Color.white);
            }

            if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                Mouse.current != null)
            {
                UpdateSelectionInput();
            }

            if (_sceneElapsed >= SceneDuration)
            {
                if (IsAttemptInProgress())
                {
                    _endAfterRetreat = true;
                    Abort();
                }
                else if (_flow != FlowState.Retreating)
                {
                    EndScene();
                }
            }
        }

        private void UpdateKeyboardShortcuts()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartWithAudio();
                return;
            }

            if (Keyboard.current.oKey.wasPressedThisFrame)
            {
                SetNpcNamesVisible(!_npcNamesVisible);
                _timelineDebug.Toggle();
            }

            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(30f);
            }
            else if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(62f);
            }
            else if (Keyboard.current.f7Key.wasPressedThisFrame)
            {
                SeekToTime(76f);
            }
            else if (Keyboard.current.f8Key.wasPressedThisFrame)
            {
                SeekToTime(92f);
            }
            else if (Keyboard.current.f9Key.wasPressedThisFrame)
            {
                SeekToTime(104f);
            }
            else if (Keyboard.current.f10Key.wasPressedThisFrame)
            {
                SeekToTime(109f);
            }
            else if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Send();
            }
            else if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                Abort();
            }
            else if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (IsAttemptInProgress())
                {
                    Abort();
                }
                else
                {
                    CancelSelection();
                }
            }
        }

        private void SetDebugPlaybackSpeed(float speed)
        {
            Time.timeScale = _introActive || _flow == FlowState.Ended
                ? 0f
                : speed;
        }

        private void UpdateTimeline()
        {
            UpdateWarmDecoy();
            UpdateEvent1();
            UpdateEvent2();
            UpdateEvent3();
            UpdateAlightingPassengers();
            UpdateAccomplice();

            foreach (var candidate in _candidates)
            {
                ApplyCandidateVisuals(candidate);
            }

            if (_selectedCandidate != null &&
                !_selectedCandidate.Active &&
                !IsAttemptInProgress())
            {
                CancelSelection();
            }
        }

        private void UpdateWarmDecoy()
        {
            if (_sceneElapsed >= 24f)
            {
                SetInactive(_warmDecoy, false);
                return;
            }

            CandidateStage stage;
            Vector3 position;
            string action;
            if (_sceneElapsed < 4f)
            {
                stage = CandidateStage.Alert;
                position = WarmDecoyAnchor;
                action = "WAITING / ALERT / NO PHONE";
            }
            else if (_sceneElapsed < 6.5f)
            {
                stage = CandidateStage.Narrowing;
                position = WarmDecoyAnchor;
                action = "CONVERSATION STARTS / GETTING DISTRACTED";
            }
            else if (_sceneElapsed < 12f)
            {
                stage = CandidateStage.Open;
                position = WarmDecoyAnchor;
                action = "DISTRACTED / NO PHONE";
            }
            else if (_sceneElapsed < 21.35f)
            {
                stage = CandidateStage.Departing;
                position = WalkPath(
                    _sceneElapsed,
                    12f,
                    WarmDecoyAnchor,
                    new Vector3(WarmDecoyAnchor.x, -0.65f, 0f),
                    new Vector3(BusFrontDoorApproach.x, -0.65f, 0f),
                    BusFrontDoorApproach);
                action = "JOINING BUS A";
            }
            else if (_sceneElapsed < 22.2f)
            {
                stage = CandidateStage.Departing;
                position = WalkPath(
                    _sceneElapsed,
                    21.35f,
                    BusFrontDoorApproach,
                    BusFrontDoorInside);
                action = "BOARDING BUS A";
            }
            else
            {
                stage = CandidateStage.Departing;
                position = BusFrontDoorInside;
                action = "ON BUS A";
            }

            SetCandidate(
                _warmDecoy,
                position,
                stage,
                PhoneStage.Hidden,
                stage == CandidateStage.Departing
                    ? Vector2.right
                    : _sceneElapsed < 4f
                        ? Vector2.down
                        : DirectionTo(position, WarmPartner),
                action);
        }

        private void UpdateEvent1()
        {
            if (_sceneElapsed < 18f || _sceneElapsed >= 50f)
            {
                SetInactive(_event1Target, _sceneElapsed >= 50f);
            }
            else
            {
                var targetStage = StageFor(_sceneElapsed, 24.5f, 27f, 41f, 44f);
                var targetPosition = EventPosition(
                    _sceneElapsed,
                    18f,
                    24f,
                    44f,
                    50f,
                    new Vector3(SceneRight, Event1TargetAnchor.y, 0f),
                    Event1TargetAnchor,
                    new Vector3(SceneLeft, Event1TargetAnchor.y, 0f));
                SetCandidate(
                    _event1Target,
                    targetPosition,
                    targetStage,
                    _event1Target.Secured
                        ? PhoneStage.Stolen
                        : PhoneStage.Exposed,
                    Event1TargetFacingFor(targetStage),
                    EventAction(targetStage));
            }

            if (_sceneElapsed < 18.5f || _sceneElapsed >= 50f)
            {
                SetInactive(_event1Decoy, false);
                return;
            }

            CandidateStage decoyStage;
            if (_sceneElapsed < 26f)
            {
                decoyStage = CandidateStage.Alert;
            }
            else if (_sceneElapsed < 28.5f)
            {
                decoyStage = CandidateStage.Narrowing;
            }
            else if (_sceneElapsed < 41f)
            {
                decoyStage = CandidateStage.Open;
            }
            else if (_sceneElapsed < 44f)
            {
                decoyStage = CandidateStage.Recovering;
            }
            else
            {
                decoyStage = CandidateStage.Departing;
            }

            Vector3 decoyPosition;
            if (_sceneElapsed < 26f)
            {
                decoyPosition = WalkPath(
                    _sceneElapsed,
                    18.5f,
                    new Vector3(SceneRight, -2.45f, 0f),
                    new Vector3(5.7f, -2.45f, 0f),
                    new Vector3(5.7f, Event1DecoyAnchor.y, 0f),
                    Event1DecoyAnchor);
            }
            else if (_sceneElapsed < 44f)
            {
                decoyPosition = Event1DecoyAnchor;
            }
            else
            {
                decoyPosition = WalkBetween(
                    Event1DecoyAnchor,
                    new Vector3(SceneRight, Event1DecoyAnchor.y, 0f),
                    44f,
                    _sceneElapsed);
            }

            var decoyPhone = _sceneElapsed < 27.3f
                ? PhoneStage.Exposed
                : PhoneStage.Hidden;
            SetCandidate(
                _event1Decoy,
                decoyPosition,
                decoyStage,
                decoyPhone,
                DirectionTo(decoyPosition, Event1Partner),
                _sceneElapsed >= 27.3f && _sceneElapsed < 28.5f
                    ? "SECURING PHONE"
                    : decoyStage == CandidateStage.Open
                        ? "DISTRACTED / PHONE SECURED"
                        : EventAction(decoyStage));
        }

        private void UpdateEvent2()
        {
            if (_sceneElapsed < Event2TargetAppearTime ||
                _sceneElapsed >= Event2TargetDisappearTime)
            {
                SetInactive(
                    _event2Target,
                    _sceneElapsed >= Event2TargetDisappearTime);
            }
            else
            {
                var targetStage = StageFor(
                    _sceneElapsed,
                    Event2DistractionStartTime,
                    Event2OpenStartTime,
                    Event2OpenEndTime,
                    Event2TargetDepartureTime);
                var targetPosition = EventPosition(
                    _sceneElapsed,
                    Event2TargetAppearTime,
                    Event2TargetArrivalTime,
                    Event2TargetDepartureTime,
                    Event2TargetDisappearTime,
                    new Vector3(SceneRight, Event2TargetAnchor.y, 0f),
                    Event2TargetAnchor,
                    new Vector3(SceneRight, Event2TargetAnchor.y, 0f));

                SetCandidate(
                    _event2Target,
                    targetPosition,
                    targetStage,
                    _event2Target.Secured
                        ? PhoneStage.Stolen
                        : PhoneStage.Exposed,
                    Vector2.right,
                    targetStage is CandidateStage.Narrowing or
                        CandidateStage.Open or CandidateStage.Recovering
                        ? "LOOKING FOR BUS / PHONE IN POCKET"
                        : "WAITING FOR BUS / PHONE IN POCKET");
            }

            UpdateNpc23FalseDistraction();
            UpdateTotebag06FalseDistraction();

            if (_sceneElapsed < 50f || _sceneElapsed >= 82f)
            {
                SetInactive(_busWatchDecoy, false);
            }
            else
            {
                var watcherPosition = EventPosition(
                    _sceneElapsed,
                    50f,
                    56f,
                    76f,
                    82f,
                    new Vector3(SceneRight, BusWatchAnchor.y, 0f),
                    BusWatchAnchor,
                    new Vector3(SceneRight, BusWatchAnchor.y, 0f));
                SetCandidate(
                    _busWatchDecoy,
                    watcherPosition,
                    CandidateStage.Alert,
                    PhoneStage.Hidden,
                    Vector2.left,
                    "IGNORES ACCOMPLICE / ALERT");
            }
        }

        private void UpdateNpc23FalseDistraction()
        {
            const float appearTime = 46f;
            const float arriveTime = 49.9f;
            const float leaveTime = 70f;
            const float disappearTime = 79f;
            if (_sceneElapsed < appearTime || _sceneElapsed >= disappearTime)
            {
                SetInactive(_event2SecuredPhoneDecoy, false);
                return;
            }

            var stage = StageFor(
                _sceneElapsed,
                FalseConversationStart,
                54.6f,
                68f,
                leaveTime);
            var position = EventPosition(
                _sceneElapsed,
                appearTime,
                arriveTime,
                leaveTime,
                disappearTime,
                new Vector3(Event2HandAnchor.x, -5.5f, 0f),
                Event2HandAnchor,
                new Vector3(SceneRight, Event2HandAnchor.y, 0f));
            var action = _sceneElapsed < FalseConversationStart
                ? "USING PHONE"
                : _sceneElapsed < Npc23StowEndTime
                    ? "SECURING PHONE"
                    : stage == CandidateStage.Open
                        ? "DISTRACTED / PHONE SECURED"
                        : EventAction(stage);
            SetCandidate(
                _event2SecuredPhoneDecoy,
                position,
                stage,
                _sceneElapsed < Npc23PhoneHiddenTime
                    ? PhoneStage.Exposed
                    : PhoneStage.Hidden,
                DirectionTo(position, Event2Partner),
                action);
        }

        private void UpdateTotebag06FalseDistraction()
        {
            const float appearTime = 46.5f;
            const float arriveTime = 51.8f;
            const float leaveTime = 70f;
            const float disappearTime = 80f;
            if (_sceneElapsed < appearTime || _sceneElapsed >= disappearTime)
            {
                SetInactive(_event2HiddenDecoy, false);
                return;
            }

            var stage = StageFor(
                _sceneElapsed,
                FalseConversationStart,
                54.6f,
                68f,
                leaveTime);
            var position = EventPosition(
                _sceneElapsed,
                appearTime,
                arriveTime,
                leaveTime,
                disappearTime,
                new Vector3(SceneLeft, Event2HiddenAnchor.y, 0f),
                Event2HiddenAnchor,
                new Vector3(SceneRight, Event2HiddenAnchor.y, 0f));
            SetCandidate(
                _event2HiddenDecoy,
                position,
                stage,
                _sceneElapsed < FalseConversationStart
                    ? PhoneStage.Exposed
                    : PhoneStage.Hidden,
                Vector2.right,
                _sceneElapsed < FalseConversationStart
                    ? "PHONE EXPOSED"
                    : stage == CandidateStage.Open
                        ? "DISTRACTED / PHONE SECURED"
                        : EventAction(stage));
        }

        private void UpdateEvent3()
        {
            var queueDecoyStage = StageFor(
                _sceneElapsed,
                Event3TargetDistractionStartTime,
                Event3TargetOpenStartTime,
                98f,
                101f);
            UpdateQueueCandidate(
                _queueFrontDecoy,
                new Vector3(-7.5f, QueueFrontAnchor.y, 0f),
                QueueFrontAnchor,
                64f,
                75f,
                FirstQueueMoveTime,
                114f,
                CandidateStage.Alert,
                PhoneStage.Exposed);
            UpdateQueueCandidate(
                _queueMiddleDecoy,
                new Vector3(-7.7f, QueueMiddleAnchor.y, 0f),
                QueueMiddleAnchor,
                67f,
                76f,
                FirstQueueMoveTime + 1.2f,
                116f,
                queueDecoyStage,
                PhoneStage.Hidden);
            UpdateQueueCandidate(
                _queueRearDecoy,
                new Vector3(-7.5f, QueueRearAnchor.y, 0f),
                QueueRearAnchor,
                70f,
                77f,
                FirstQueueMoveTime + 2.4f,
                118f,
                CandidateStage.Alert,
                PhoneStage.Exposed);
            UpdateQueueCandidate(
                _event3Target,
                new Vector3(-7.7f, QueueTargetAnchor.y, 0f),
                QueueTargetAnchor,
                73f,
                QueueFullyFormedTime,
                Event3TargetBoardStartTime,
                120f,
                Event3TargetStageAt(_sceneElapsed),
                _event3Target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed);
        }

        private void UpdateQueueCandidate(
            CandidateSlot candidate,
            Vector3 waitingAnchor,
            Vector3 anchor,
            float appearTime,
            float queueTime,
            float boardStart,
            float boardEnd,
            CandidateStage stage,
            PhoneStage phone)
        {
            var advanceStart = QueueAdvanceStartTimeFor(candidate.SpriteId);
            var boardingAnchor = anchor + Vector3.up * QueueAdvanceDistance;
            var boardingDistance =
                CardinalDistance(
                    boardingAnchor,
                    new Vector3(
                        BusFrontDoorApproach.x,
                        boardingAnchor.y,
                        0f)) +
                CardinalDistance(
                    new Vector3(
                        BusFrontDoorApproach.x,
                        boardingAnchor.y,
                        0f),
                    BusFrontDoorApproach) +
                CardinalDistance(BusFrontDoorApproach, BusFrontDoorInside);
            var actualBoardEnd = Mathf.Min(
                boardEnd,
                boardStart + boardingDistance / NpcWalkSpeed + 0.05f);
            if (_sceneElapsed < appearTime || _sceneElapsed >= actualBoardEnd)
            {
                SetInactive(
                    candidate,
                    candidate.IsTrueTarget && _sceneElapsed >= actualBoardEnd);
                return;
            }

            var entry = new Vector3(SceneLeft, waitingAnchor.y, 0f);
            var arrivalTime = appearTime +
                              CardinalDistance(entry, waitingAnchor) /
                              NpcWalkSpeed;

            Vector3 position;
            if (_sceneElapsed < arrivalTime)
            {
                position = WalkBetween(
                    entry,
                    waitingAnchor,
                    appearTime,
                    _sceneElapsed);
            }
            else if (_sceneElapsed < queueTime - 3f)
            {
                position = waitingAnchor;
            }
            else if (_sceneElapsed < advanceStart)
            {
                position = WalkBetween(
                    waitingAnchor,
                    anchor,
                    queueTime - 3f,
                    _sceneElapsed);
            }
            else if (_sceneElapsed < boardStart)
            {
                position = QueueAdvancePositionAt(
                    anchor,
                    boardingAnchor,
                    advanceStart,
                    _sceneElapsed);
            }
            else
            {
                position = WalkPath(
                    _sceneElapsed,
                    boardStart,
                    boardingAnchor,
                    new Vector3(
                        BusFrontDoorApproach.x,
                        boardingAnchor.y,
                        0f),
                    BusFrontDoorApproach,
                    BusFrontDoorInside);
            }

            var effectiveStage = stage;
            var angryAboutCutIn = IsQueueCutInAngryPlayback(
                candidate,
                _sceneElapsed);
            if (angryAboutCutIn && !candidate.QueueAngerWasPlaying)
            {
                _audio?.PlayQueueAnnoyance(
                    candidate.SpriteId,
                    position.x);
            }
            candidate.QueueAngerWasPlaying = angryAboutCutIn;
            SetCandidate(
                candidate,
                position,
                effectiveStage,
                phone,
                Vector2.up,
                angryAboutCutIn
                    ? "ANGRY ABOUT CUT-IN"
                    : effectiveStage == CandidateStage.Open
                    ? phone == PhoneStage.Exposed
                        ? "DISTRACTED"
                        : "DISTRACTED / NO PHONE"
                    : effectiveStage == CandidateStage.Departing
                        ? "BOARDING BUS"
                        : phone == PhoneStage.Exposed
                            ? "PHONE EXPOSED / ALERT"
                            : "WAITING");
        }

        internal static float QueueAdvanceStartTimeFor(string spriteId) =>
            spriteId switch
            {
                "npc-25-jacket" => QueueAdvanceStartTime,
                "npc-13" =>
                    QueueAdvanceStartTime + QueueAdvanceStartInterval,
                "npc-28-coat" =>
                    QueueAdvanceStartTime + QueueAdvanceStartInterval * 2f,
                "target-totebag-02" =>
                    QueueAdvanceStartTime + QueueAdvanceStartInterval * 3f,
                _ => float.PositiveInfinity
            };

        private static Vector3 QueueAdvancePositionAt(
            Vector3 start,
            Vector3 end,
            float startTime,
            float time)
        {
            var progress = Mathf.InverseLerp(
                startTime,
                startTime + QueueAdvanceDuration,
                time);
            return Vector3.Lerp(start, end, progress);
        }

        private bool IsQueueCutInAngryPlayback(
            CandidateSlot candidate,
            float time)
        {
            if (candidate == null)
            {
                return false;
            }

            if (candidate == _queueFrontDecoy &&
                IsInitialQueueFrontAngerTime(time))
            {
                return true;
            }

            return IsRecurringQueueAngerTime(candidate.SpriteId, time);
        }

        internal static bool IsInitialQueueFrontAngerTime(float time)
        {
            var start = AccompliceQueueBlockArrivalTime;
            return time >= start &&
                   time < start +
                   Scene3SpriteActor.UnhappyCutInLineDurationSeconds(
                       "npc-25-jacket");
        }

        internal static bool IsRecurringQueueAngerTime(
            string spriteId,
            float time)
        {
            var offset = QueueAngerStartOffset(spriteId);
            var idleGap = QueueAngerIdleGap(spriteId);
            var duration =
                Scene3SpriteActor.UnhappyCutInLineDurationSeconds(spriteId);
            if (duration <= 0f || idleGap <= 0f)
            {
                return false;
            }

            var localTime = time - QueueRecurringAngerStartTime - offset;
            if (localTime < 0f || time >= AccompliceClearsQueueTime)
            {
                return false;
            }

            return Mathf.Repeat(localTime, duration + idleGap) < duration;
        }

        private static float QueueAngerStartOffset(string spriteId) =>
            spriteId switch
            {
                "npc-13" => 0f,
                "npc-25-jacket" => 0.6f,
                "npc-28-coat" => 1.2f,
                _ => float.PositiveInfinity
            };

        internal static float QueueAngerIdleGap(string spriteId) =>
            spriteId switch
            {
                "npc-13" => 1f,
                "npc-25-jacket" => 2f,
                "npc-28-coat" => 3f,
                _ => 0f
            };

        private void UpdateAlightingPassengers()
        {
            UpdateAlightingPassenger(_alighterA, 13f, 24f);
            UpdateAlightingPassenger(_alighterB, 43f, 54f);
            UpdateAlightingPassenger(_alighterB2, 44.3f, 55.3f);
            UpdateAlightingPassenger(_alighterC, 73f, 84f);
            UpdateAlightingPassenger(_alighterC2, 74.3f, 85.3f);
        }

        private void UpdateAlightingPassenger(
            CandidateSlot candidate,
            float appearTime,
            float disappearTime)
        {
            var belowSign = new Vector3(
                BusRearDoorExit.x,
                -2.35f,
                0f);
            var exitPathDistance =
                CardinalDistance(BusRearDoorInside, BusRearDoorExit) +
                CardinalDistance(BusRearDoorExit, belowSign) +
                CardinalDistance(
                    belowSign,
                    new Vector3(SceneRight, belowSign.y, 0f));
            var actualDisappearTime = Mathf.Min(
                disappearTime,
                appearTime + exitPathDistance / NpcWalkSpeed + 0.05f);
            if (_sceneElapsed < appearTime ||
                _sceneElapsed >= actualDisappearTime)
            {
                SetInactive(candidate, false);
                return;
            }

            var position = WalkPath(
                _sceneElapsed,
                appearTime,
                BusRearDoorInside,
                BusRearDoorExit,
                belowSign,
                new Vector3(SceneRight, belowSign.y, 0f));

            SetCandidate(
                candidate,
                position,
                CandidateStage.Departing,
                PhoneStage.Hidden,
                Vector2.right,
                "LEAVING BUS");
        }

        private void SetCandidate(
            CandidateSlot candidate,
            Vector3 position,
            CandidateStage stage,
            PhoneStage phone,
            Vector2 attention,
            string action)
        {
            var currentPosition = candidate.Person.transform.position;
            if (candidate.Active)
            {
                position = EnforceCardinalStep(
                    currentPosition,
                    position,
                    candidate.MotionDirection);
            }

            candidate.Active = true;
            candidate.Stage = candidate.Missed ? CandidateStage.Departing : stage;
            candidate.Phone = candidate.Secured
                ? PhoneStage.Stolen
                : candidate.CanCarryPhone
                    ? phone
                    : PhoneStage.Hidden;
            candidate.AttentionDirection = attention.sqrMagnitude > 0.001f
                ? attention.normalized
                : Vector2.up;
            candidate.MotionDirection = position - currentPosition;
            candidate.Action = action ?? string.Empty;
            candidate.Person.gameObject.SetActive(true);
            candidate.Person.transform.position = position;
            var movementPolicy = candidate.MotionDirection.sqrMagnitude >
                                 MotionSqrEpsilon
                ? DistractionMovementPolicy.ContinueAndFaceTravel
                : DistractionMovementPolicy.StopAndFaceFocus;
            candidate.Person.SetFacing(NpcOrientationPolicy.ResolveFacing(
                movementPolicy,
                candidate.MotionDirection,
                candidate.AttentionDirection,
                candidate.Person.Facing));
            candidate.Person.SetActionLabel(
                candidate.Secured ? "PHONE SECURED  ★" :
                candidate.Missed ? "MISSED / ALERT" : action);
        }

        private static Vector3 EnforceCardinalStep(
            Vector3 current,
            Vector3 desired,
            Vector3 previousMotion)
        {
            var delta = desired - current;
            if (Mathf.Abs(delta.x) <= 0.00001f ||
                Mathf.Abs(delta.y) <= 0.00001f)
            {
                return desired;
            }

            var wasHorizontal = Mathf.Abs(previousMotion.x) >
                                Mathf.Abs(previousMotion.y);
            var wasVertical = Mathf.Abs(previousMotion.y) >
                              Mathf.Abs(previousMotion.x);
            if (wasHorizontal)
            {
                desired.y = current.y;
            }
            else if (wasVertical)
            {
                desired.x = current.x;
            }
            else if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
            {
                desired.y = current.y;
            }
            else
            {
                desired.x = current.x;
            }

            return desired;
        }

        private void SetInactive(CandidateSlot candidate, bool markMissed)
        {
            candidate.Active = false;
            candidate.Stage = CandidateStage.Hidden;
            candidate.QueueAngerWasPlaying = false;
            candidate.Person.SetAttention(
                false,
                candidate.AttentionDirection,
                true);
            candidate.Person.gameObject.SetActive(false);
            if (markMissed && candidate.IsTrueTarget && !candidate.Secured)
            {
                candidate.Missed = true;
            }
        }

        private void ApplyCandidateVisuals(CandidateSlot candidate)
        {
            if (!candidate.Active)
            {
                return;
            }

            candidate.Person.SetReaching(false);
            candidate.Person.SetPhoneExposed(
                candidate.CanCarryPhone &&
                candidate.Phone == PhoneStage.Exposed);
            candidate.Person.SetCarryingPhone(false);

            switch (candidate.Stage)
            {
                case CandidateStage.Narrowing:
                    candidate.Person.SetAttention(true, candidate.AttentionDirection, false);
                    break;
                case CandidateStage.Open:
                    candidate.Person.SetAttention(true, candidate.AttentionDirection, false);
                    break;
                case CandidateStage.Recovering:
                    candidate.Person.SetAttention(false, candidate.AttentionDirection, false);
                    break;
                default:
                    candidate.Person.SetAttention(false, candidate.AttentionDirection, false);
                    break;
            }

            var inspected = candidate == _selectedCandidate ||
                            candidate == _activeTarget && IsAttemptInProgress();
            candidate.Person.SetAwarenessVisible(inspected);

            if (candidate.Secured)
            {
                candidate.Person.SetPhoneExposed(false);
                candidate.Person.SetCarryingPhone(false);
            }

            ApplyCandidateSprite(candidate);
            ApplyWorldDepthSorting(candidate.Person);
        }

        private void ApplyCandidateSprite(CandidateSlot candidate)
        {
            if (candidate?.SpriteActor == null)
            {
                return;
            }

            var walking =
                candidate.MotionDirection.sqrMagnitude > MotionSqrEpsilon;
            var facing = walking
                ? ((Vector2)candidate.MotionDirection).normalized
                : candidate.AttentionDirection;

            if (!walking &&
                IsQueueCutInAngryPlayback(candidate, _sceneElapsed) &&
                candidate.SpriteActor.PlayAction(
                    Scene3SpriteActor.QueueCutInAngerActionFolder,
                    "Action",
                    Vector2.up,
                    false))
            {
                return;
            }

            if (!walking &&
                candidate == _event2Target &&
                IsEvent2LookingForBusTime(_sceneElapsed))
            {
                if (candidate.SpriteActor.PlayAction(
                        "LookingForBusEast",
                        "Loop",
                        Vector2.right,
                        true))
                {
                    return;
                }

                candidate.SpriteActor.SetMotion(Vector2.right, false);
                return;
            }

            if (!walking && candidate.SpriteId == "npc-23-jacket")
            {
                if (candidate.Action == "USING PHONE" &&
                    candidate.Phone == PhoneStage.Exposed)
                {
                    if (candidate.SpriteActor.PlayAction(
                            "PhoneUseEast",
                            "Loop",
                            Vector2.right,
                            true))
                    {
                        return;
                    }
                }

                if (candidate.Action == "SECURING PHONE" &&
                    candidate.SpriteActor.PlayAction(
                        "PhoneStowSoutheast",
                        "Action",
                        Vector2.right,
                        false))
                {
                    return;
                }

                if (_sceneElapsed >= Npc23StowEndTime &&
                    _sceneElapsed < 70f &&
                    candidate.SpriteActor.ShowActionFrame(
                        "PhoneStowSoutheast",
                        "Action",
                        new Vector2(1f, -1f),
                        25))
                {
                    return;
                }
            }

            if (!walking &&
                candidate.SpriteId == "target-totebag-06" &&
                _sceneElapsed >= FalseConversationStart &&
                _sceneElapsed < 70f &&
                candidate.SpriteActor.ShowActionFrame(
                    "IdleNortheast",
                    "Idle",
                    new Vector2(1f, 1f),
                    0))
            {
                return;
            }

            if (!walking && candidate.SpriteId == "npc-22")
            {
                if (candidate.Person.IsAngry)
                {
                    if (candidate.SpriteActor.PlayAction(
                            "AngryWest",
                            "Action",
                            Vector2.left,
                            false))
                    {
                        return;
                    }
                }
                else if (candidate.Stage == CandidateStage.Narrowing)
                {
                    if (candidate.SpriteActor.PlayAction(
                            "GreetingEast",
                            "Loop",
                            Event1TargetFacingFor(candidate.Stage),
                            true))
                    {
                        return;
                    }
                }
                else if (candidate.Stage == CandidateStage.Open)
                {
                    if (candidate.SpriteActor.PlayAction(
                            "TalkingEast",
                            "Loop",
                            Event1TargetFacingFor(candidate.Stage),
                            true))
                    {
                        return;
                    }
                }
            }

            if (!walking &&
                candidate.SpriteId == "target-totebag-02" &&
                (candidate.Stage == CandidateStage.Narrowing ||
                 candidate.Stage == CandidateStage.Open))
            {
                if (candidate.SpriteActor.PlayAction(
                        "LookingNorth",
                        "Loop",
                        Vector2.up,
                        true))
                {
                    return;
                }
            }

            // target-totebag-05 intentionally falls back to its authored
            // West idle while the exposed phone attachment disappears. Its
            // secure-phone-and-turn runtime has not been normalized yet.
            if (!walking &&
                candidate.SpriteId == "target-totebag-05" &&
                candidate.Action == "SECURING PHONE")
            {
                candidate.SpriteActor.SetMotion(Vector2.left, false);
                return;
            }

            candidate.SpriteActor.SetMotion(facing, walking);
        }

        private void UpdateAccomplice()
        {
            _accomplice.gameObject.SetActive(true);
            Vector3 position;
            Vector3 focus;
            string action;
            var talking = false;
            var reaching = false;

            if (_sceneElapsed < 1.5f)
            {
                position = AccompliceStandby;
                focus = position + Vector3.left;
                action = "STANDBY";
            }
            else if (_sceneElapsed < 4f)
            {
                position = WalkBetween(
                    AccompliceStandby,
                    WarmPartner,
                    1.5f,
                    _sceneElapsed);
                focus = WarmDecoyAnchor;
                action = "MOVING";
            }
            else if (_sceneElapsed < 12f)
            {
                position = WarmPartner;
                focus = _warmDecoy.Person.transform.position;
                action = "CHATTING";
                talking = true;
            }
            else if (_sceneElapsed < 15f)
            {
                position = WalkPath(
                    _sceneElapsed,
                    12f,
                    WarmPartner,
                    new Vector3(
                        WarmPartner.x,
                        AccompliceStandby.y,
                        0f),
                    AccompliceStandby);
                focus = AccompliceStandby;
                action = "RETURNING";
            }
            else if (_sceneElapsed < 21.4f)
            {
                position = AccompliceStandby;
                focus = position + Vector3.left;
                action = "STANDBY";
            }
            else if (_sceneElapsed < 24.5f)
            {
                position = WalkPath(
                    _sceneElapsed,
                    21.4f,
                    AccompliceStandby,
                    new Vector3(
                        Event1Partner.x,
                        AccompliceStandby.y,
                        0f),
                    Event1Partner);
                focus = Event1TargetAnchor;
                action = "MOVING";
            }
            else if (_sceneElapsed < 41f)
            {
                position = Event1Partner;
                focus = Event1TargetAnchor;
                action = "ASKING DIRECTIONS";
                talking = true;
            }
            else if (_sceneElapsed < 44.1f)
            {
                position = WalkBetween(
                    Event1Partner,
                    AccompliceStandby,
                    41f,
                    _sceneElapsed);
                focus = AccompliceStandby;
                action = "RETURNING";
            }
            else if (_sceneElapsed < 47.4f)
            {
                position = AccompliceStandby;
                focus = position + Vector3.left;
                action = "STANDBY";
            }
            else if (_sceneElapsed < 52.1f)
            {
                position = WalkBetween(
                    AccompliceStandby,
                    Event2Partner,
                    47.4f,
                    _sceneElapsed);
                focus = Event2HandAnchor;
                action = "MOVING";
            }
            else if (_sceneElapsed < 68f)
            {
                position = Event2Partner;
                focus = (Event2HandAnchor + Event2HiddenAnchor) * 0.5f;
                action = "ASKING DIRECTIONS";
                talking = true;
            }
            else if (_sceneElapsed < AccompliceQueueCutInStartTime)
            {
                position = WalkBetween(
                    Event2Partner,
                    AccompliceQueueWaitAnchor,
                    68f,
                    _sceneElapsed);
                focus = AccompliceQueueWaitAnchor;
                action = position == AccompliceQueueWaitAnchor
                    ? "WAITING BELOW BUS STOP SIGN"
                    : "MOVING BELOW BUS STOP SIGN";
            }
            else if (_sceneElapsed < AccompliceSearchStartTime)
            {
                position = AccompliceQueueCutInPositionAt(_sceneElapsed);
                focus = AccompliceQueueBlockAnchor;
                action = _sceneElapsed < AccompliceQueueRunStartTime
                    ? "CUTTING INTO QUEUE"
                    : _sceneElapsed < AccompliceQueueBlockArrivalTime
                        ? "RUNNING TO FRONT"
                        : "BLOCKING THE QUEUE";
            }
            else if (_sceneElapsed < AccompliceSearchEndTime)
            {
                position = AccompliceQueueBlockAnchor;
                focus = AccompliceQueueBlockAnchor + Vector3.up;
                action = "SEARCHING FOR TRAVEL CARD";
                reaching = true;
            }
            else
            {
                position = WalkPath(
                    _sceneElapsed,
                    AccompliceSearchEndTime,
                    AccompliceQueueBlockAnchor,
                    AccompliceExitCorner,
                    AccompliceExitLane,
                    AccompliceStandby);
                focus = AccompliceStandby;
                action = position == AccompliceStandby
                    ? "STANDING BY"
                    : "CLEARING THE QUEUE";
            }

            var currentPosition = _accomplice.transform.position;
            position = EnforceCardinalStep(
                currentPosition,
                position,
                _accompliceMotionDirection);
            var moveDelta = position - currentPosition;
            var moving = moveDelta.sqrMagnitude > MotionSqrEpsilon;
            _accompliceMotionDirection = moveDelta;
            _accomplice.transform.position = position;
            _accomplice.SetTalking(talking, focus - position);
            _accomplice.SetReaching(reaching);
            _accomplice.SetFacing(
                moving ? moveDelta.normalized : focus - position,
                true);
            _accomplice.SetActionLabel(action);
            ApplyAccompliceSprite(
                moveDelta,
                focus - position,
                talking,
                reaching);
            ApplyWorldDepthSorting(_accomplice);
        }

        private void ApplyAccompliceSprite(
            Vector3 moveDelta,
            Vector3 focusDirection,
            bool talking,
            bool reaching)
        {
            if (_accompliceSpriteActor == null)
            {
                return;
            }

            if (talking)
            {
                var greetingBeat =
                    _sceneElapsed >= 4f && _sceneElapsed < 5.5f ||
                    _sceneElapsed >= 24.5f && _sceneElapsed < 26f ||
                    _sceneElapsed >= 52.1f && _sceneElapsed < 53.6f;
                _accompliceSpriteActor.PlayAction(
                    greetingBeat ? "GreetingWest" : "TalkingWest",
                    "Loop",
                    focusDirection.sqrMagnitude > 0.0001f
                        ? (Vector2)focusDirection
                        : Vector2.left,
                    true);
                return;
            }

            if (reaching)
            {
                if (_accompliceSpriteActor.PlayAction(
                        "FindThingsInPocketNorth",
                        "Action",
                        Vector2.up,
                        ShouldLoopAccompliceSearch(reaching),
                        false,
                        1))
                {
                    return;
                }
            }

            var runningQueueCutIn =
                _sceneElapsed >= AccompliceQueueRunStartTime &&
                _sceneElapsed < AccompliceSearchStartTime &&
                moveDelta.x < -MotionSqrEpsilon &&
                Mathf.Abs(moveDelta.y) <= MotionSqrEpsilon;
            if (runningQueueCutIn &&
                _accompliceSpriteActor.PlayAction(
                    Scene3SpriteActor.AccompliceQueueRunActionFolder,
                    "Loop",
                    Vector2.left,
                    true))
            {
                return;
            }

            if (moveDelta.sqrMagnitude > MotionSqrEpsilon)
            {
                _accompliceSpriteActor.SetMotion(
                    ((Vector2)moveDelta).normalized,
                    true);
                return;
            }

            var idleFacing = reaching && focusDirection.sqrMagnitude > 0.0001f
                ? (Vector2)focusDirection
                : Vector2.left;
            _accompliceSpriteActor.SetMotion(idleFacing, false);
        }

        internal static bool ShouldLoopAccompliceSearch(bool reaching) =>
            reaching;

        private static Vector3 AccompliceQueueCutInPositionAt(float time)
        {
            if (time < AccompliceQueueRunStartTime)
            {
                return WalkPath(
                    time,
                    AccompliceQueueCutInStartTime,
                    AccompliceQueueWaitAnchor,
                    AccompliceQueueLeftTurn,
                    AccompliceQueueNorthTurn);
            }

            return CardinalPositionAtDistance(
                AccompliceQueueNorthTurn,
                AccompliceQueueBlockAnchor,
                Mathf.Max(0f, time - AccompliceQueueRunStartTime) *
                AccompliceQueueRunSpeed);
        }

        private static Vector2 Event1TargetFacingFor(CandidateStage stage) =>
            stage == CandidateStage.Narrowing ||
            stage == CandidateStage.Open
                ? Vector2.left
                : Vector2.right;

        private void UpdateBackgroundLife()
        {
            foreach (var walker in _ambientWalkers)
            {
                var deltaTime = Mathf.Max(
                    0f,
                    _sceneElapsed - walker.LastUpdateTime);
                walker.LastUpdateTime = _sceneElapsed;
                if (_sceneElapsed < walker.StartTime)
                {
                    SetInactive(walker.Candidate, false);
                    continue;
                }

                var proposedDistance = Mathf.Min(
                    walker.TotalDistance,
                    walker.DistanceTravelled + deltaTime * NpcWalkSpeed);
                var proposedPosition = CardinalPositionAlongPath(
                    walker.Path,
                    proposedDistance);
                var yielding = ShouldAmbientWalkerYield(
                    walker.Candidate,
                    proposedPosition);
                if (!yielding)
                {
                    walker.DistanceTravelled = proposedDistance;
                }

                if (walker.DistanceTravelled >= walker.TotalDistance - 0.001f ||
                    _sceneElapsed >= walker.EndTime)
                {
                    SetInactive(walker.Candidate, false);
                    continue;
                }

                var position = CardinalPositionAlongPath(
                    walker.Path,
                    walker.DistanceTravelled);
                var lookAhead = CardinalPositionAlongPath(
                    walker.Path,
                    Mathf.Min(
                        walker.TotalDistance,
                        walker.DistanceTravelled + 0.08f));
                Vector3 motionDirection = yielding
                    ? (Vector3)walker.Candidate.AttentionDirection
                    : lookAhead - position;
                var phone = _sceneElapsed >= walker.PhoneStart &&
                            _sceneElapsed < walker.PhoneEnd
                    ? PhoneStage.Exposed
                    : PhoneStage.Hidden;
                SetCandidate(
                    walker.Candidate,
                    position,
                    CandidateStage.Alert,
                    phone,
                    motionDirection,
                    yielding
                        ? "YIELDING TO PEDESTRIANS"
                        : phone == PhoneStage.Exposed
                            ? "PHONE EXPOSED / ALERT"
                            : walker.IsCentral
                                ? "CROSSING FROM SIDE STREET"
                                : "PASSING THROUGH");
                ApplyCandidateVisuals(walker.Candidate);
            }

            if (TryGetAuthoredBusState(
                    _sceneElapsed,
                    out var busPosition,
                    out _busMotionPhase,
                    out _busPhaseElapsed,
                    out _busPhaseDuration))
            {
                _bus.SetActive(true);
                _bus.transform.position = busPosition;
            }
            else
            {
                _bus.SetActive(false);
                _busMotionPhase = BusMotionPhase.Absent;
                _busPhaseElapsed = 0f;
                _busPhaseDuration = 0f;
            }
        }

        private static bool TryGetAuthoredBusState(
            float time,
            out Vector3 position,
            out BusMotionPhase phase,
            out float phaseElapsed,
            out float phaseDuration)
        {
            return TryGetBusPosition(
                       time,
                       8f,
                       12f,
                       24f,
                       28f,
                       out position,
                       out phase,
                       out phaseElapsed,
                       out phaseDuration) ||
                   TryGetBusPosition(
                       time,
                       36f,
                       42f,
                       62f,
                       66f,
                       out position,
                       out phase,
                       out phaseElapsed,
                       out phaseDuration) ||
                   TryGetBusPosition(
                       time,
                       66f,
                       72f,
                       116f,
                       120f,
                       out position,
                       out phase,
                       out phaseElapsed,
                       out phaseDuration);
        }

        private static bool TryGetBusPosition(
            float time,
            float approachStart,
            float stopTime,
            float leaveTime,
            float disappearTime,
            out Vector3 position,
            out BusMotionPhase phase,
            out float phaseElapsed,
            out float phaseDuration)
        {
            var entry = new Vector3(10.5f, BusStopY, 0f);
            var stop = new Vector3(BusStopCentreX, BusStopY, 0f);
            var exit = new Vector3(-10.5f, BusStopY, 0f);
            if (time < approachStart || time >= disappearTime)
            {
                position = default;
                phase = BusMotionPhase.Absent;
                phaseElapsed = 0f;
                phaseDuration = 0f;
                return false;
            }

            if (time < stopTime)
            {
                phase = BusMotionPhase.Approaching;
                phaseElapsed = time - approachStart;
                phaseDuration = stopTime - approachStart;
                position = Vector3.Lerp(
                    entry,
                    stop,
                    Mathf.InverseLerp(approachStart, stopTime, time));
            }
            else if (time < leaveTime)
            {
                phase = BusMotionPhase.Stopped;
                phaseElapsed = time - stopTime;
                phaseDuration = leaveTime - stopTime;
                position = stop;
            }
            else
            {
                phase = BusMotionPhase.Departing;
                phaseElapsed = time - leaveTime;
                phaseDuration = disappearTime - leaveTime;
                position = Vector3.Lerp(
                    stop,
                    exit,
                    Mathf.InverseLerp(leaveTime, disappearTime, time));
            }

            return true;
        }

        private void UpdateTracker()
        {
            UpdateEventRow(0, _event1Target, "DIRECTIONS", 24.5f, 27f, 41f, 50f);
            UpdateEventRow(1, _event2Target, "STREET DISTRACTION", 57.5f, 60f, 88f, 94f);
            UpdateEventRow(
                2,
                _event3Target,
                "BOARDING",
                Event3TargetDistractionStartTime,
                Event3TargetOpenStartTime,
                Event3TargetBoardStartTime,
                SceneDuration);
        }

        private void UpdateEventRow(
            int index,
            CandidateSlot target,
            string label,
            float eventStart,
            float openStart,
            float openEnd,
            float end)
        {
            if (target.Secured)
            {
                _hud.SetEventStatus(index, $"{label}  •  ★ SECURED", StarColor);
            }
            else if (target.Missed || _sceneElapsed >= end)
            {
                _hud.SetEventStatus(index, $"{label}  •  MISSED", MissedColor);
            }
            else if (_sceneElapsed < eventStart)
            {
                _hud.SetEventStatus(
                    index,
                    $"{label}  •  STARTS IN {Seconds(eventStart - _sceneElapsed)}s",
                    WaitingColor);
            }
            else if (_sceneElapsed < openStart)
            {
                _hud.SetEventStatus(index, $"{label}  •  ATTENTION NARROWING", WaitingColor);
            }
            else if (_sceneElapsed < openEnd)
            {
                _hud.SetEventStatus(
                    index,
                    $"{label}  •  CUES ACTIVE {Seconds(openEnd - _sceneElapsed)}s",
                    OpenColor);
            }
            else
            {
                _hud.SetEventStatus(index, $"{label}  •  CLOSING", MissedColor);
            }
        }

        private void UpdateContextInstruction()
        {
            if (_flow != FlowState.Observe)
            {
                return;
            }

            _hud.SetInstruction(BusStopScene3HUD.ObserveInstruction);
        }

        private void UpdateSelectionInput()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame ||
                EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            var screen = Mouse.current.position.ReadValue();
            var world = camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f));
            var hit = Physics2D.OverlapPoint(world);
            var person = hit != null
                ? hit.GetComponentInParent<TutorialGeometryPerson>()
                : null;
            if (person == _thief || person == _accomplice)
            {
                _hud.SetContextFeedback(
                    person == _accomplice
                        ? "Crew accomplice — select a civilian to inspect."
                        : "Your thief — select a civilian to inspect.",
                    screen);
                return;
            }
            var candidate = FindCandidate(person);

            if (candidate == null ||
                !CanOfferTheftAction(
                    candidate.Active,
                    _flow == FlowState.Observe || _flow == FlowState.Focus))
            {
                CancelSelection();
                return;
            }

            SelectCandidate(candidate);
        }

        private void SelectCandidate(CandidateSlot candidate)
        {
            if (_flow != FlowState.Observe && _flow != FlowState.Focus)
            {
                return;
            }

            if (_selectedCandidate != null)
            {
                _selectedCandidate.Person.SetSelected(false);
                _selectedCandidate.Person.SetAwarenessVisible(false);
            }

            _selectedCandidate = candidate;
            candidate.Person.SetSelected(true);
            candidate.Person.SetAwarenessVisible(true);
            _hud.SetActionTarget(candidate.Person);
            _audio?.PlaySelection();
            SetFlow(FlowState.Focus);
        }

        private void CancelSelection()
        {
            if (_flow != FlowState.Focus && _flow != FlowState.Observe)
            {
                return;
            }

            var hadSelection = _selectedCandidate != null;
            if (hadSelection)
            {
                _selectedCandidate.Person.SetSelected(false);
                _selectedCandidate.Person.SetAwarenessVisible(false);
            }
            _selectedCandidate = null;
            _hud.SetActionTarget(null);
            if (hadSelection)
            {
                _audio?.PlayCancel();
            }
            SetFlow(FlowState.Observe);
        }

        private void Send()
        {
            if (_flow != FlowState.Focus || _selectedCandidate == null)
            {
                return;
            }

            _activeTarget = _selectedCandidate;
            _npc23FinalApproachStarted = false;
            _preserveNpc23AttemptWindow =
                ShouldPreserveNpc23AttemptWindow(
                    _activeTarget == _event2SecuredPhoneDecoy,
                    _activeTarget.Stage);
            _returnAnchor = _activeTarget.SafeAnchor;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("APPROACHING FROM BEHIND");
            _thief.PulseCrewMarker();
            _audio?.PlayConfirm();
            _audio?.StartFootsteps();
            SetFlow(FlowState.Approaching);
            ShowFeedback(
                "Attempt in progress — keep watching the target.",
                WaitingColor,
                2f);
        }

        private void Abort()
        {
            if (!IsAttemptInProgress())
            {
                return;
            }

            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _audio?.StopInteraction();
            _audio?.PlayCancel();
            _returnAnchor = ReachableRetreatDestination(
                _thief.transform.position,
                _activeTarget != null
                    ? _activeTarget.Person.transform.position
                    : _thief.transform.position + Vector3.up);
            BeginRetreat("ABORTED — stepped back and holding position.", WaitingColor);
        }

        private void UpdateAttempt()
        {
            if (_flow == FlowState.Retreating)
            {
                UpdateRetreat();
                return;
            }

            if (!IsAttemptInProgress() || _activeTarget == null)
            {
                return;
            }

            if (!_activeTarget.Active)
            {
                _thief.SetReaching(false);
                _thief.SetCarryingPhone(false);
                _audio?.StopInteraction();
                _audio?.PlayCancel();
                BeginRetreat(
                    TheftAttemptFeedback.TooLateToSteal,
                    MissedColor);
                return;
            }

            var contact = ContactPoint(_activeTarget);
            switch (_flow)
            {
                case FlowState.Approaching:
                    MoveThiefTowardAttemptContact(contact, ApproachSpeed);
                    if (Vector3.Distance(_thief.transform.position, contact) <= 0.08f)
                    {
                        _arrivalElapsed = 0f;
                        _thief.SetActionLabel("BEHIND TARGET / HOLD");
                        _audio?.StopFootsteps();
                        _thiefSpriteActor?.SetIdleAnchor();
                        SetFlow(FlowState.ArrivalPause);
                    }
                    break;

                case FlowState.ArrivalPause:
                    MoveThiefTowardAttemptContact(contact, ApproachSpeed);
                    _arrivalElapsed += Time.deltaTime;
                    if (_arrivalElapsed >= ArrivalPause)
                    {
                        _stealElapsed = 0f;
                        _thief.SetReaching(true);
                        _thief.SetActionLabel("REACHING");
                        _audio?.StartTheft();
                        SetFlow(FlowState.Stealing);
                        ResolveActiveTheft(false);
                    }
                    break;

                case FlowState.Stealing:
                    if (ResolveActiveTheft(false))
                    {
                        break;
                    }

                    MoveThiefTowardAttemptContact(contact, ApproachSpeed);
                    _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                    _hud.SetStealProgress(_stealElapsed / StealDuration);
                    _thiefSpriteActor?.SetThiefStealProgress(
                        _activeTarget.Person.transform.position -
                        _thief.transform.position,
                        _stealElapsed / StealDuration);
                    if (_stealElapsed >= StealDuration)
                    {
                        ResolveActiveTheft(true);
                    }
                    break;
            }
        }

        private bool ResolveActiveTheft(bool progressComplete)
        {
            if (_activeTarget == null)
            {
                return false;
            }

            switch (TheftWindowEvaluator.Evaluate(
                        _activeTarget.Phone == PhoneStage.Exposed,
                        AttemptAttentionForResolution(
                            _preserveNpc23AttemptWindow,
                            _activeTarget.Person.CurrentAttentionPhase),
                        true,
                        progressComplete))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    return true;
                case TheftWindowResult.NoPhone:
                    _thief.SetReaching(false);
                    _thief.SetCarryingPhone(false);
                    _audio?.PlayNoPhone();
                    BeginRetreat(
                        "NO PHONE — the person was distracted, but no phone was exposed.",
                        WaitingColor);
                    return true;
                case TheftWindowResult.Caught:
                    ResolveCaught();
                    return true;
                default:
                    return false;
            }
        }

        private void ResolveSuccess()
        {
            if (_activeTarget == null || _activeTarget.Secured)
            {
                return;
            }

            _activeTarget.Secured = true;
            _activeTarget.Phone = PhoneStage.Stolen;
            _activeTarget.Person.SetPhoneExposed(false);
            _activeTarget.Person.SetSelected(false);
            if (_activeTarget.EventIndex >= 0 &&
                _activeTarget.EventIndex < Scene3Opportunities.Length)
            {
                InterventionSession.Current.RecordSecured(
                    Scene3Opportunities[_activeTarget.EventIndex]);
            }
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene3BusStop);
            _hud.SetStars(_stars);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            _audio?.PlayPhoneSecured();
            _endAfterRetreat = ShouldCompleteAfterRetreat(_stars);
            _returnAnchor = ReachableAuthoredRetreatDestination(
                _thief.transform.position,
                _activeTarget.SafeAnchor,
                _activeTarget.Person.transform.position);
            BeginRetreat($"EVENT {_activeTarget.EventIndex + 1} SECURED  ★", StarColor);
        }

        private void ResolveCaught()
        {
            if (_activeTarget == null)
            {
                return;
            }

            var phoneExposed = _activeTarget.Phone == PhoneStage.Exposed;
            _activeTarget.Person.SetAngry(true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _audio?.PlayCaught();
            _selectedCandidate?.Person.SetSelected(false);
            _selectedCandidate?.Person.SetAwarenessVisible(false);
            _selectedCandidate = null;
            _hud.SetActionTarget(null);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _audio?.StopInteraction();
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene3BusStop);
            _stars = 0;
            _hud.SetStars(0);
            SetFlow(FlowState.Ended);
            _hud.ShowCaught(phoneExposed);
            Time.timeScale = 0f;
        }

        private void BeginRetreat(string feedback, Color color)
        {
            if (_selectedCandidate != null)
            {
                _selectedCandidate.Person.SetSelected(false);
                _selectedCandidate.Person.SetAwarenessVisible(false);
            }
            _selectedCandidate = null;
            _hud.SetActionTarget(null);
            _thief.SetActionLabel("RETREATING TO SAFETY");
            _retreatStallElapsed = 0f;
            _audio?.StartFootsteps();
            SetFlow(FlowState.Retreating);
            ShowFeedback(feedback, color, 3f);
        }

        private void UpdateRetreat()
        {
            var previous = _thief.transform.position;
            MoveThiefToward(_returnAnchor, RetreatSpeed);
            var remaining = Vector3.Distance(
                _thief.transform.position,
                _returnAnchor);
            if (remaining > 0.03f)
            {
                var moved = Vector3.Distance(
                    previous,
                    _thief.transform.position);
                _retreatStallElapsed = moved <= 0.0001f
                    ? _retreatStallElapsed + Time.deltaTime
                    : 0f;
                if (_retreatStallElapsed < RetreatStallReleaseDuration)
                {
                    return;
                }

                // A moving scene should never permanently lock selection just
                // because an authored retreat point became unreachable. The
                // thief holds the nearest safe position and Observe resumes.
                Debug.LogWarning(
                    "[BusStopScene3] Retreat route stalled; releasing input " +
                    "from the nearest reachable position.");
                _returnAnchor = _thief.transform.position;
            }

            _thief.transform.position = _returnAnchor;
            _audio?.StopFootsteps();
            _thiefSpriteActor?.SetIdleAnchor();
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("SAFE POSITION");
            if (_activeTarget != null)
            {
                _activeTarget.Person.SetAwarenessVisible(false);
            }
            _activeTarget = null;
            _npc23FinalApproachStarted = false;
            _preserveNpc23AttemptWindow = false;

            if (_endAfterRetreat || _sceneElapsed >= SceneDuration)
            {
                EndScene();
            }
            else
            {
                SetFlow(FlowState.Observe);
            }
        }

        private static Vector3 ReachableRetreatDestination(
            Vector3 actorPosition,
            Vector3 targetPosition)
        {
            var desired = TheftAttemptPositioning.ShortAbortDestination(
                actorPosition,
                targetPosition);
            if (IsReachableRetreatDestination(actorPosition, desired))
            {
                return desired;
            }

            var away = actorPosition - targetPosition;
            away.z = 0f;
            if (away.sqrMagnitude <= 0.0001f)
            {
                away = Vector3.down;
            }

            const float retreatDistance = 0.82f;
            var horizontal = actorPosition + new Vector3(
                Mathf.Sign(away.x) * retreatDistance,
                0f,
                0f);
            var vertical = actorPosition + new Vector3(
                0f,
                Mathf.Sign(away.y) * retreatDistance,
                0f);
            if (Mathf.Abs(away.y) > Mathf.Abs(away.x))
            {
                (horizontal, vertical) = (vertical, horizontal);
            }

            if (IsReachableRetreatDestination(actorPosition, horizontal))
            {
                return horizontal;
            }
            if (IsReachableRetreatDestination(actorPosition, vertical))
            {
                return vertical;
            }

            return actorPosition;
        }

        private static Vector3 ReachableAuthoredRetreatDestination(
            Vector3 actorPosition,
            Vector3 authoredSafeAnchor,
            Vector3 targetPosition)
        {
            return IsReachableRetreatDestination(
                    actorPosition,
                    authoredSafeAnchor)
                ? authoredSafeAnchor
                : ReachableRetreatDestination(actorPosition, targetPosition);
        }

        private static bool IsReachableRetreatDestination(
            Vector3 actorPosition,
            Vector3 destination)
        {
            if (SceneNoGoMap.TryFindZone(
                    destination,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out _))
            {
                return false;
            }

            return Vector3.Distance(actorPosition, destination) <= 0.0001f ||
                   Vector3.Distance(
                       actorPosition,
                       SelectThiefWaypoint(actorPosition, destination)) >
                   0.0001f;
        }

        private void MoveThiefToward(Vector3 destination, float speed)
        {
            var current = _thief.transform.position;
            var currentInsideNoGo = SceneNoGoMap.TryFindZone(
                current,
                ThiefFootprint,
                ThiefNoGoClearance,
                out _);
            var waypoint = SelectThiefWaypoint(current, destination);
            var next = PrototypeMovementModule.StepShortestAxisFirst(
                current,
                waypoint,
                speed * Time.deltaTime);
            if (SceneNoGoMap.TryFindZone(
                    next,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out _) &&
                !currentInsideNoGo)
            {
                // This is a hard safety boundary, not merely a diagnostic.
                // Authored targets may move, but the thief may never enter a
                // shelter, planter, or building footprint to reach them.
                next = current;
            }
            ApplyThiefStep(current, next);
        }

        private void MoveThiefTowardAttemptContact(
            Vector3 destination,
            float speed)
        {
            if (_activeTarget != _event2SecuredPhoneDecoy)
            {
                MoveThiefToward(destination, speed);
                return;
            }

            var current = _thief.transform.position;
            if (!_npc23FinalApproachStarted)
            {
                var staging = Npc23ApproachStagingPoint(destination);
                var waypoint = Mathf.Abs(current.x - staging.x) > 0.03f
                    ? new Vector3(staging.x, current.y, staging.z)
                    : staging;
                var next = PrototypeMovementModule.StepShortestAxisFirst(
                    current,
                    waypoint,
                    speed * Time.deltaTime);
                ApplyThiefStep(current, next);
                if (Vector3.Distance(next, staging) <= 0.03f)
                {
                    _npc23FinalApproachStarted = true;
                }
                return;
            }

            var contactStep = PrototypeMovementModule.StepShortestAxisFirst(
                current,
                destination,
                speed * Time.deltaTime);
            ApplyThiefStep(current, contactStep);
        }

        private void ApplyThiefStep(Vector3 current, Vector3 next)
        {
            var movement = next - current;
            if (movement.sqrMagnitude > 0.000001f)
            {
                _thief.SetFacing(movement, true);
                _thiefSpriteActor?.SetMotion(movement, true);
            }
            else
            {
                _thiefSpriteActor?.SetIdleAnchor(_thief.Facing);
            }
            _thief.transform.position = next;
            ApplyWorldDepthSorting(_thief);
            if (_activeTarget == _event2SecuredPhoneDecoy &&
                IsAttemptInProgress())
            {
                _thief.SetWorldSortingOrder(
                    Npc23AttemptSortingOrder(next.y));
            }
        }

        private static Vector3 SelectThiefWaypoint(
            Vector3 current,
            Vector3 destination)
        {
            if (SceneNoGoMap.TryFindZone(
                    current,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out var occupiedZone))
            {
                var exit = SceneNoGoMap.ClosestExit(current, occupiedZone);
                return new Vector3(exit.x, exit.y, current.z);
            }

            var sameX = Mathf.Abs(current.x - destination.x) <= 0.0001f;
            var sameY = Mathf.Abs(current.y - destination.y) <= 0.0001f;
            if ((sameX || sameY) &&
                IsThiefSegmentClear(current, destination))
            {
                return destination;
            }

            var xFirstCorner = new Vector3(
                destination.x,
                current.y,
                destination.z);
            var yFirstCorner = new Vector3(
                current.x,
                destination.y,
                destination.z);
            var xFirstClear =
                IsThiefSegmentClear(current, xFirstCorner) &&
                IsThiefSegmentClear(xFirstCorner, destination);
            var yFirstClear =
                IsThiefSegmentClear(current, yFirstCorner) &&
                IsThiefSegmentClear(yFirstCorner, destination);

            if (xFirstClear && yFirstClear)
            {
                return Mathf.Abs(destination.x - current.x) <=
                       Mathf.Abs(destination.y - current.y)
                    ? xFirstCorner
                    : yFirstCorner;
            }
            if (xFirstClear)
            {
                return xFirstCorner;
            }
            if (yFirstClear)
            {
                return yFirstCorner;
            }

            // Targets to the right of the lower building need a three-leg
            // route on return: up to the clear pavement, across, then down.
            var laneEntry = new Vector3(current.x, ThiefSafeLaneY, destination.z);
            var laneExit = new Vector3(destination.x, ThiefSafeLaneY, destination.z);
            if (IsThiefSegmentClear(current, laneEntry) &&
                IsThiefSegmentClear(laneEntry, laneExit) &&
                IsThiefSegmentClear(laneExit, destination))
            {
                if ((current - laneEntry).sqrMagnitude > 0.000001f)
                {
                    return laneEntry;
                }
                if ((current - laneExit).sqrMagnitude > 0.000001f)
                {
                    return laneExit;
                }
            }

            // No valid authored route: remain outside the hard boundary.
            return current;
        }

        private static bool IsThiefSegmentClear(Vector3 start, Vector3 end)
        {
            return SceneNoGoMap.IsSegmentClear(
                start,
                end,
                ThiefFootprint,
                ThiefNoGoClearance);
        }

        private static bool IsAccompliceQueueSegmentClear(
            Vector3 start,
            Vector3 end)
        {
            return AccompliceQueueNoGoMap.IsSegmentClear(
                start,
                end,
                ThiefFootprint,
                ThiefNoGoClearance);
        }

        private static void ApplyWorldDepthSorting(
            TutorialGeometryPerson person)
        {
            if (person == null || !person.gameObject.activeInHierarchy)
            {
                return;
            }

            person.SetWorldSortingOrder(
                Scene3DepthSorting.FromBottomY(person.transform.position.y));
        }

        private Vector3 ContactPoint(CandidateSlot candidate)
        {
            if (candidate == _event2Target)
            {
                var pocketContact = candidate.Person.transform.position +
                    Vector3.left * Event2PocketContactDistance;
                if (IsReachableThiefContact(pocketContact))
                {
                    return pocketContact;
                }
            }

            if (candidate == _event2SecuredPhoneDecoy)
            {
                return Npc23AttemptContactPoint(
                    candidate.Person.transform.position);
            }

            if (candidate == _event3Target)
            {
                var lowerRightContact =
                    Event3ContactPoint(candidate.Person.transform.position);
                if (IsReachableThiefContact(lowerRightContact))
                {
                    return lowerRightContact;
                }
            }

            var facing = candidate.Person.Facing.sqrMagnitude > 0.001f
                ? candidate.Person.Facing.normalized
                : Vector2.up;
            var targetPosition = candidate.Person.transform.position;
            var behind = targetPosition - (Vector3)(facing * 0.55f);
            if (IsReachableThiefContact(behind))
            {
                return behind;
            }

            var perpendicular = new Vector2(-facing.y, facing.x);
            var firstSide = targetPosition + (Vector3)(perpendicular * 0.55f);
            var secondSide = targetPosition - (Vector3)(perpendicular * 0.55f);
            if (Vector3.Distance(_thief.transform.position, secondSide) <
                Vector3.Distance(_thief.transform.position, firstSide))
            {
                (firstSide, secondSide) = (secondSide, firstSide);
            }

            if (IsReachableThiefContact(firstSide))
            {
                return firstSide;
            }
            if (IsReachableThiefContact(secondSide))
            {
                return secondSide;
            }

            var inFront = targetPosition + (Vector3)(facing * 0.55f);
            return IsReachableThiefContact(inFront)
                ? inFront
                : targetPosition;
        }

        internal static Vector3 Event3ContactPoint(Vector3 targetPosition) =>
            targetPosition + Event3ContactOffset;

        internal static Vector3 Npc23AttemptContactPoint(
            Vector3 targetPosition) =>
            targetPosition + Npc23AttemptContactOffset;

        private static int Npc23AttemptSortingOrder(float thiefBottomY) =>
            Mathf.Max(
                Scene3DepthSorting.FromBottomY(thiefBottomY),
                Scene3DepthSorting.FromBottomY(BusStopShelterBottomY) + 1);

        private static Vector3 Npc23ApproachStagingPoint(
            Vector3 contactPoint) =>
            new(contactPoint.x, Npc23ApproachStagingY, contactPoint.z);

        private bool IsReachableThiefContact(Vector3 contact)
        {
            return IsReachableThiefContact(
                _thief.transform.position,
                contact);
        }

        private static bool IsReachableThiefContact(
            Vector3 current,
            Vector3 contact)
        {
            if (SceneNoGoMap.TryFindZone(
                    contact,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out _))
            {
                return false;
            }

            return (contact - current).sqrMagnitude <= 0.000001f ||
                   (SelectThiefWaypoint(current, contact) - current)
                   .sqrMagnitude > 0.000001f;
        }

        private bool IsAttemptInProgress()
        {
            return _flow == FlowState.Approaching ||
                   _flow == FlowState.ArrivalPause ||
                   _flow == FlowState.Stealing;
        }

        private void SetFlow(FlowState flow)
        {
            _flow = flow;
            var phase = flow switch
            {
                FlowState.Focus => AttemptPhase.Focus,
                FlowState.Approaching => AttemptPhase.Approaching,
                FlowState.ArrivalPause => AttemptPhase.Approaching,
                FlowState.Stealing => AttemptPhase.Stealing,
                FlowState.Retreating => AttemptPhase.Resolved,
                _ => AttemptPhase.Observe
            };
            _hud?.SetPhase(phase);
        }

        private void EndScene()
        {
            if (_flow == FlowState.Ended)
            {
                return;
            }

            _flow = FlowState.Ended;
            _selectedCandidate = null;
            _activeTarget = null;
            _hud.SetActionTarget(null);
            _thief.SetReaching(false);
            foreach (var candidate in _candidates)
            {
                candidate.Person.SetSelected(false);
                candidate.Person.SetAwarenessVisible(false);
            }
            _hud.SetFeedback(string.Empty, Color.white);
            InterventionSession.Current.CloseScene(
                InterventionSceneId.Scene3BusStop);
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene3BusStop);
            _hud.SetClock(Mathf.Max(0f, SceneDuration - _sceneElapsed));
            _hud.ShowJobReport(InterventionSession.Current);
            _audio?.EnterSummary(_stars);
            Time.timeScale = 0f;
        }

        private CandidateSlot FindCandidate(TutorialGeometryPerson person)
        {
            if (person == null)
            {
                return null;
            }

            foreach (var candidate in _candidates)
            {
                if (candidate.Person == person)
                {
                    return candidate;
                }
            }
            return null;
        }

        private void ShowFeedback(string message, Color color, float duration)
        {
            _hud.SetFeedback(message, color);
            _feedbackUntil = _sceneElapsed + duration;
        }

        private static CandidateStage StageFor(
            float time,
            float narrowingStart,
            float openStart,
            float openEnd,
            float recoveryEnd)
        {
            if (time < narrowingStart)
            {
                return CandidateStage.Alert;
            }
            if (time < openStart)
            {
                return CandidateStage.Narrowing;
            }
            if (time < openEnd)
            {
                return CandidateStage.Open;
            }
            if (time < recoveryEnd)
            {
                return CandidateStage.Recovering;
            }
            return CandidateStage.Departing;
        }

        private static CandidateStage Event3TargetStageAt(float time) =>
            StageFor(
                time,
                Event3TargetDistractionStartTime,
                Event3TargetOpenStartTime,
                Event3TargetBoardStartTime,
                SceneDuration);

        private static bool IsEvent2LookingForBusTime(float time) =>
            time >= Event2LookingForBusStartTime &&
            time < Event2TargetDepartureTime;

        private static Vector3 EventPosition(
            float time,
            float entryStart,
            float entryEnd,
            float exitStart,
            float exitEnd,
            Vector3 entry,
            Vector3 anchor,
            Vector3 exit)
        {
            if (time < entryEnd)
            {
                return WalkBetween(
                    entry,
                    anchor,
                    entryStart,
                    time);
            }
            if (time < exitStart)
            {
                return anchor;
            }
            return WalkBetween(
                anchor,
                exit,
                exitStart,
                time);
        }

        private static Vector3 WalkBetween(
            Vector3 start,
            Vector3 end,
            float startTime,
            float time)
        {
            return CardinalPositionAtDistance(
                start,
                end,
                Mathf.Max(0f, time - startTime) * NpcWalkSpeed);
        }

        private static Vector3 WalkPath(
            float time,
            float startTime,
            params Vector3[] points)
        {
            if (points == null || points.Length == 0)
            {
                return Vector3.zero;
            }
            if (points.Length == 1)
            {
                return points[0];
            }

            var remaining = Mathf.Max(0f, time - startTime) * NpcWalkSpeed;
            for (var index = 0; index < points.Length - 1; index++)
            {
                var segmentDistance = CardinalDistance(
                    points[index],
                    points[index + 1]);
                if (remaining <= segmentDistance)
                {
                    return CardinalPositionAtDistance(
                        points[index],
                        points[index + 1],
                        remaining);
                }
                remaining -= segmentDistance;
            }

            return points[^1];
        }

        private bool ShouldAmbientWalkerYield(
            CandidateSlot walker,
            Vector3 proposedPosition)
        {
            if (SceneNoGoMap.TryFindZone(
                    proposedPosition,
                    Vector2.zero,
                    0f,
                    out _))
            {
                return true;
            }

            foreach (var candidate in _candidates)
            {
                if (candidate == walker || !candidate.Active)
                {
                    continue;
                }

                if (FootAreasOverlap(
                        proposedPosition,
                        candidate.Person.transform.position))
                {
                    return true;
                }
            }

            if (_accomplice != null &&
                _accomplice.gameObject.activeInHierarchy &&
                FootAreasOverlap(
                    proposedPosition,
                    _accomplice.transform.position))
            {
                return true;
            }

            return false;
        }

        private void ValidateRuntimeNpcSpacing()
        {
            for (var first = 0; first < _candidates.Count; first++)
            {
                var firstCandidate = _candidates[first];
                if (!firstCandidate.Active)
                {
                    continue;
                }

                for (var second = first + 1; second < _candidates.Count; second++)
                {
                    var secondCandidate = _candidates[second];
                    if (!secondCandidate.Active ||
                        !FootAreasOverlap(
                            firstCandidate.Person.transform.position,
                            secondCandidate.Person.transform.position))
                    {
                        continue;
                    }

                    ReportRuntimeOverlap(
                        firstCandidate.Person,
                        secondCandidate.Person);
                }

                if (_accomplice != null &&
                    _accomplice.gameObject.activeInHierarchy &&
                    FootAreasOverlap(
                        firstCandidate.Person.transform.position,
                        _accomplice.transform.position))
                {
                    ReportRuntimeOverlap(firstCandidate.Person, _accomplice);
                }

                ValidateNoGoPosition(firstCandidate.Person);
            }

            ValidateNoGoPosition(_accomplice);
            ValidateNoGoPosition(_thief);
        }

        private void ValidateNoGoPosition(TutorialGeometryPerson person)
        {
            if (person == null || !person.gameObject.activeInHierarchy ||
                !SceneNoGoMap.TryFindZone(
                    person.transform.position,
                    Vector2.zero,
                    0f,
                    out var hit))
            {
                return;
            }

            if (!_reportedNoGoActors.Add(person.GetInstanceID()))
            {
                return;
            }

            Debug.LogError(
                $"[BusStopScene3] {person.name} entered no-go zone " +
                $"{hit.Zone.Name} at t={_sceneElapsed:0.0}s, " +
                $"position={person.transform.position}.");
        }

        private void ReportRuntimeOverlap(
            TutorialGeometryPerson first,
            TutorialGeometryPerson second)
        {
            var firstId = (uint)first.GetInstanceID();
            var secondId = (uint)second.GetInstanceID();
            var low = Math.Min(firstId, secondId);
            var high = Math.Max(firstId, secondId);
            var key = ((ulong)low << 32) | high;
            if (!_reportedOverlapPairs.Add(key))
            {
                return;
            }

            Debug.LogError(
                $"[BusStopScene3] Runtime NPC foot areas overlap at " +
                $"t={_sceneElapsed:0.0}s: " +
                $"{first.name} at {first.transform.position} and " +
                $"{second.name} at {second.transform.position}.");
        }

        private static Vector3 CardinalPositionAlongPath(
            Vector3[] points,
            float travel)
        {
            if (points == null || points.Length == 0)
            {
                return Vector3.zero;
            }

            travel = Mathf.Max(0f, travel);
            for (var index = 0; index < points.Length - 1; index++)
            {
                var segmentDistance = CardinalDistance(
                    points[index],
                    points[index + 1]);
                if (travel <= segmentDistance)
                {
                    return CardinalPositionAtDistance(
                        points[index],
                        points[index + 1],
                        travel);
                }
                travel -= segmentDistance;
            }

            return points[^1];
        }

        private static float PathDistance(Vector3[] points)
        {
            if (points == null || points.Length < 2)
            {
                return 0f;
            }

            var distance = 0f;
            for (var index = 0; index < points.Length - 1; index++)
            {
                distance += CardinalDistance(points[index], points[index + 1]);
            }
            return distance;
        }

        private static float CardinalDistance(Vector3 start, Vector3 end)
        {
            return Mathf.Abs(end.x - start.x) + Mathf.Abs(end.y - start.y);
        }

        private static Vector3 CardinalPositionAtDistance(
            Vector3 start,
            Vector3 end,
            float travel)
        {
            var xDistance = Mathf.Abs(end.x - start.x);
            var yDistance = Mathf.Abs(end.y - start.y);
            var totalDistance = xDistance + yDistance;
            if (totalDistance <= 0.0001f)
            {
                return end;
            }

            travel = Mathf.Clamp(travel, 0f, totalDistance);
            var xFirst = xDistance <= yDistance;
            var position = start;
            if (xFirst)
            {
                var xTravel = Mathf.Min(travel, xDistance);
                position.x = Mathf.MoveTowards(start.x, end.x, xTravel);
                var yTravel = Mathf.Max(0f, travel - xDistance);
                position.y = Mathf.MoveTowards(start.y, end.y, yTravel);
            }
            else
            {
                var yTravel = Mathf.Min(travel, yDistance);
                position.y = Mathf.MoveTowards(start.y, end.y, yTravel);
                var xTravel = Mathf.Max(0f, travel - yDistance);
                position.x = Mathf.MoveTowards(start.x, end.x, xTravel);
            }

            position.z = Mathf.Lerp(start.z, end.z, travel / totalDistance);
            return position;
        }

        private static Vector2 DirectionTo(Vector3 from, Vector3 to)
        {
            var direction = (Vector2)(to - from);
            return direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.up;
        }

        private static string EventAction(CandidateStage stage)
        {
            return stage switch
            {
                CandidateStage.Alert => "ALERT",
                CandidateStage.Narrowing => "GETTING DISTRACTED",
                CandidateStage.Open => "DISTRACTED",
                CandidateStage.Recovering => "RECOVERING",
                _ => "LEAVING"
            };
        }

        private static int Seconds(float value)
        {
            return Mathf.Max(0, Mathf.CeilToInt(value));
        }

        private static bool CanOfferTheftAction(
            bool personActive,
            bool selectionPhase) =>
            personActive && selectionPhase;

        private static bool ShouldPreserveNpc23AttemptWindow(
            bool isNpc23,
            CandidateStage stageAtDispatch) =>
            isNpc23 && stageAtDispatch == CandidateStage.Open;

        private static AttentionPhase AttemptAttentionForResolution(
            bool preserveNpc23AttemptWindow,
            AttentionPhase currentAttention) =>
            preserveNpc23AttemptWindow
                ? AttentionPhase.Distracted
                : currentAttention;

        private static bool ShouldCompleteAfterRetreat(int securedCount) =>
            securedCount >= 3;

        public static bool ValidateSharedRules(out string failure)
        {
            var observeInstruction = BusStopScene3HUD.ObserveInstruction;
            if (observeInstruction !=
                "Besides watching your accomplice, also look for chances to steal " +
                "from other people nearby.")
            {
                failure =
                    "Scene 3's bottom instruction must tell the player to " +
                    "watch the accomplice and check other nearby people.";
                return false;
            }

            if (Scene3Opportunities.Length != 3)
            {
                failure = "Scene 3 must map exactly three authored opportunities.";
                return false;
            }

            for (var index = 0; index < Scene3Opportunities.Length; index++)
            {
                if (!InterventionOpportunityCatalog.TryGet(
                        Scene3Opportunities[index],
                        out var identity) ||
                    identity.Scene != InterventionSceneId.Scene3BusStop ||
                    identity.Ordinal != index + 1)
                {
                    failure =
                        $"Scene 3 opportunity {index + 1} is not mapped to its " +
                        "authored session identity.";
                    return false;
                }
            }

            if (!CanOfferTheftAction(true, true) ||
                CanOfferTheftAction(false, true) ||
                CanOfferTheftAction(true, false))
            {
                failure =
                    "Every active civilian must offer the same theft action " +
                    "during selection; cue correctness cannot change the button.";
                return false;
            }

            if (ShouldCompleteAfterRetreat(2) ||
                !ShouldCompleteAfterRetreat(3))
            {
                failure =
                    "Only three secured opportunities may end Scene 3 early " +
                    "after the thief retreats.";
                return false;
            }

            if (Mathf.Abs(SceneDuration - 110f) > 0.001f ||
                Mathf.Abs(AccompliceClearsQueueTime - 102.3f) > 0.001f ||
                Mathf.Abs(FirstQueueMoveTime - 104.3f) > 0.001f)
            {
                failure =
                    "Scene 3 must end fifteen seconds earlier while the " +
                    "accomplice keeps searching ten seconds longer and the " +
                    "queue waits two seconds before moving.";
                return false;
            }

            var cutInStart =
                AccompliceQueueCutInPositionAt(AccompliceQueueCutInStartTime);
            var runStart = AccompliceQueueCutInPositionAt(
                AccompliceQueueRunStartTime);
            var justBeforeCutInArrival = AccompliceQueueCutInPositionAt(
                AccompliceQueueBlockArrivalTime - 0.01f);
            var cutInArrival =
                AccompliceQueueCutInPositionAt(
                    AccompliceQueueBlockArrivalTime + 0.01f);
            if (Mathf.Abs(QueueFullyFormedTime - 78f) > 0.001f ||
                Mathf.Abs(QueueAdvanceStartTime - 75f) > 0.001f ||
                Mathf.Abs(QueueAdvanceStartInterval - 0.5f) > 0.001f ||
                Mathf.Abs(QueueAdvanceDuration - 1f) > 0.001f ||
                Mathf.Abs(QueueAdvanceDistance - 0.4f) > 0.001f ||
                Mathf.Abs(AccompliceQueueRunSpeed - 1.8f) > 0.001f ||
                AccompliceQueueRunSpeed <= NpcWalkSpeed ||
                AccompliceQueueRunSpeed > NpcWalkSpeed * 1.35f ||
                Mathf.Abs(
                    QueueAdvanceStartTimeFor("npc-25-jacket") - 75f) >
                    0.001f ||
                Mathf.Abs(
                    QueueAdvanceStartTimeFor("npc-13") - 75.5f) > 0.001f ||
                Mathf.Abs(
                    QueueAdvanceStartTimeFor("npc-28-coat") - 76f) >
                    0.001f ||
                Mathf.Abs(
                    QueueAdvanceStartTimeFor("target-totebag-02") - 76.5f) >
                    0.001f ||
                AccompliceQueueCutInStartTime >=
                    QueueAdvanceStartTime ||
                AccompliceQueueRunStartTime <=
                    AccompliceQueueCutInStartTime ||
                AccompliceQueueRunStartTime >=
                    AccompliceQueueBlockArrivalTime ||
                Mathf.Abs(
                    AccompliceQueueBlockArrivalTime -
                    (QueueAdvanceStartTime + QueueAdvanceDuration)) > 0.001f ||
                Mathf.Abs(
                    Event3TargetDistractionStartTime - 81.5f) > 0.001f ||
                Mathf.Abs(
                    AccompliceSearchStartTime -
                    (AccompliceQueueBlockArrivalTime +
                     Scene3SpriteActor.UnhappyCutInLineDurationSeconds(
                         "npc-25-jacket"))) > 0.001f ||
                Vector3.Distance(
                    cutInStart,
                    AccompliceQueueWaitAnchor) > 0.001f ||
                Vector3.Distance(
                    runStart,
                    AccompliceQueueNorthTurn) > 0.001f ||
                Vector3.Distance(
                    justBeforeCutInArrival,
                    AccompliceQueueBlockAnchor) <= 0.001f ||
                Vector3.Distance(
                    cutInArrival,
                    AccompliceQueueBlockAnchor) > 0.001f ||
                !IsAccompliceQueueSegmentClear(
                    AccompliceQueueWaitAnchor,
                    AccompliceQueueLeftTurn) ||
                !IsAccompliceQueueSegmentClear(
                    AccompliceQueueLeftTurn,
                    AccompliceQueueNorthTurn) ||
                !IsAccompliceQueueSegmentClear(
                    AccompliceQueueNorthTurn,
                    AccompliceQueueBlockAnchor) ||
                FootAreasOverlap(
                    QueueFrontAdvancedAnchor,
                    AccompliceQueueBlockAnchor) ||
                FootAreasOverlap(
                    QueueFrontAdvancedAnchor,
                    QueueMiddleAdvancedAnchor) ||
                FootAreasOverlap(
                    QueueMiddleAdvancedAnchor,
                    QueueRearAdvancedAnchor) ||
                FootAreasOverlap(
                    QueueRearAdvancedAnchor,
                    QueueTargetAdvancedAnchor) ||
                Vector3.Distance(
                    QueueAdvancePositionAt(
                        QueueFrontAnchor,
                        QueueFrontAdvancedAnchor,
                        QueueAdvanceStartTime,
                        QueueAdvanceStartTime),
                    QueueFrontAnchor) > 0.001f ||
                Vector3.Distance(
                    QueueAdvancePositionAt(
                        QueueFrontAnchor,
                        QueueFrontAdvancedAnchor,
                        QueueAdvanceStartTime,
                        QueueAdvanceStartTime + QueueAdvanceDuration),
                    QueueFrontAdvancedAnchor) > 0.001f)
            {
                failure =
                    "Scene 3's queue must make equal two-step advances at " +
                    "0.5-second intervals; npc-15 must wait below the bus-stop " +
                    "sign, walk left/north around it, then run West at a " +
                    "moderately faster speed and reach the non-overlapping " +
                    "block point exactly when npc-25 stops. " +
                    "Target 3 keeps its authored 81.5-second distraction.";
                return false;
            }

            foreach (var spriteId in new[]
                     {
                         "npc-13",
                         "npc-25-jacket",
                         "npc-28-coat"
                     })
            {
                var start = QueueRecurringAngerStartTime +
                            QueueAngerStartOffset(spriteId);
                var duration =
                    Scene3SpriteActor.UnhappyCutInLineDurationSeconds(
                        spriteId);
                var idleGap = QueueAngerIdleGap(spriteId);
                if (!IsRecurringQueueAngerTime(spriteId, start + 0.01f) ||
                    IsRecurringQueueAngerTime(
                        spriteId,
                        start + duration + 0.01f) ||
                    !IsRecurringQueueAngerTime(
                        spriteId,
                        start + duration + idleGap + 0.01f))
                {
                    failure =
                        $"Scene 3 {spriteId} must play the cut-in anger " +
                        $"action, rest for {idleGap:0.#} seconds, then replay.";
                    return false;
                }
            }

            if (!IsInitialQueueFrontAngerTime(
                    AccompliceQueueBlockArrivalTime + 0.01f) ||
                IsInitialQueueFrontAngerTime(
                    AccompliceQueueBlockArrivalTime +
                    Scene3SpriteActor.UnhappyCutInLineDurationSeconds(
                        "npc-25-jacket") + 0.01f))
            {
                failure =
                    "Scene 3 npc-25 must react once immediately after the " +
                    "blocked forward step, before npc-15 starts searching.";
                return false;
            }

            if (!IsBusPhaseAt(7.99f, BusMotionPhase.Absent) ||
                !IsBusPhaseAt(8f, BusMotionPhase.Approaching) ||
                !IsBusPhaseAt(12f, BusMotionPhase.Stopped) ||
                !IsBusPhaseAt(24f, BusMotionPhase.Departing) ||
                !IsBusPhaseAt(28f, BusMotionPhase.Absent) ||
                !IsBusPhaseAt(36f, BusMotionPhase.Approaching) ||
                !IsBusPhaseAt(42f, BusMotionPhase.Stopped) ||
                !IsBusPhaseAt(62f, BusMotionPhase.Departing) ||
                !IsBusPhaseAt(66f, BusMotionPhase.Approaching) ||
                !IsBusPhaseAt(72f, BusMotionPhase.Stopped) ||
                !IsBusPhaseAt(SceneDuration, BusMotionPhase.Stopped))
            {
                failure =
                    "Scene 3 bus audio phases must follow the authored bus " +
                    "approach, stop, and departure positions.";
                return false;
            }

            if (Mathf.Abs(
                    Event2LookingForBusStartTime -
                    (Event2TargetArrivalTime + 5f)) > 0.001f ||
                Mathf.Abs(
                    Event2DistractionStartTime -
                    Event2LookingForBusStartTime) > 0.001f ||
                IsEvent2LookingForBusTime(
                    Event2LookingForBusStartTime - 0.01f) ||
                !IsEvent2LookingForBusTime(
                    Event2LookingForBusStartTime) ||
                StageFor(
                    Event2DistractionStartTime - 0.01f,
                    Event2DistractionStartTime,
                    Event2OpenStartTime,
                    Event2OpenEndTime,
                    Event2TargetDepartureTime) != CandidateStage.Alert ||
                StageFor(
                    Event2DistractionStartTime,
                    Event2DistractionStartTime,
                    Event2OpenStartTime,
                    Event2OpenEndTime,
                    Event2TargetDepartureTime) != CandidateStage.Narrowing)
            {
                failure =
                    "Scene 3 target 2 must wait at the authored anchor for " +
                    "five seconds, then start its looking-for-bus animation " +
                    "and narrowing attention on the same frame.";
                return false;
            }

            if (Event3TargetStageAt(
                    Event3TargetOpenStartTime - 0.01f) !=
                    CandidateStage.Narrowing ||
                Event3TargetStageAt(Event3TargetOpenStartTime) !=
                    CandidateStage.Open ||
                Event3TargetStageAt(
                    Event3TargetBoardStartTime - 0.01f) !=
                    CandidateStage.Open ||
                Event3TargetStageAt(Event3TargetBoardStartTime) !=
                    CandidateStage.Recovering ||
                StageFor(
                    99f,
                    Event3TargetDistractionStartTime,
                    Event3TargetOpenStartTime,
                    98f,
                    101f) != CandidateStage.Recovering)
            {
                failure =
                    "Scene 3 target 3 must remain fully distracted until " +
                    "boarding movement starts, without extending the queue " +
                    "decoy's authored distraction window.";
                return false;
            }

            if (!Scene3SpriteActor.UsesScene3QueueWhiteBorderHandset(
                    "npc-25-jacket") ||
                !Scene3SpriteActor.UsesScene3QueueWhiteBorderHandset(
                    "npc-28-coat") ||
                Scene3SpriteActor.UsesScene3QueueWhiteBorderHandset(
                    "npc-13") ||
                Scene3SpriteActor.ResolvePhoneContext(
                    true,
                    false,
                    false) !=
                    PrototypePhoneContext.HandheldBackHighContrastV2 ||
                Scene3SpriteActor.ResolvePhoneContext(
                    true,
                    false,
                    true) !=
                    PrototypePhoneContext.HandheldSideHighContrastV2 ||
                !PrototypePhoneAssetCatalog.UsesResourcePaths(
                    PrototypePhoneContext.HandheldBackHighContrastV2,
                    PrototypePhoneAssetCatalog.
                        WhiteBorderTabletopPhoneResource,
                    PrototypePhoneAssetCatalog.
                        WhiteBorderTabletopHighlightResource) ||
                !PrototypePhoneAssetCatalog.UsesResourcePaths(
                    PrototypePhoneContext.HandheldSideHighContrastV2,
                    PrototypePhoneAssetCatalog.
                        WhiteBorderHandheldSidePhoneResource,
                    PrototypePhoneAssetCatalog.
                        WhiteBorderHandheldSideHighlightResource))
            {
                failure =
                    "Scene 3's two exposed-phone queue decoys must use the " +
                    "new white-border case-v2 handset in back and side " +
                    "presentations.";
                return false;
            }

            if (!ShouldLoopAccompliceSearch(true) ||
                ShouldLoopAccompliceSearch(false) ||
                AccompliceSearchEndTime <= AccompliceSearchStartTime)
            {
                failure =
                    "Scene 3 npc-15 must keep the pocket-search action " +
                    "animating until departure begins.";
                return false;
            }

            if (Event1TargetFacingFor(CandidateStage.Alert) != Vector2.right ||
                Event1TargetFacingFor(CandidateStage.Narrowing) != Vector2.left ||
                Event1TargetFacingFor(CandidateStage.Open) != Vector2.left)
            {
                failure =
                    "Scene 3 target 1 npc-22 must face East while waiting, " +
                    "then turn West when the accomplice arrives so greeting " +
                    "and talking face the accomplice.";
                return false;
            }

            var warmAbort = ReachableRetreatDestination(
                ThiefStart,
                WarmDecoyAnchor);
            if (!IsReachableRetreatDestination(ThiefStart, warmAbort))
            {
                failure =
                    "Scene 3 npc-10 Abort must always resolve to a reachable " +
                    "retreat point so civilian selection cannot stay locked.";
                return false;
            }

            var pocketContact = Event2TargetAnchor +
                Vector3.left * Event2PocketContactDistance;
            if (pocketContact.x >= Event2TargetAnchor.x ||
                SceneNoGoMap.TryFindZone(
                    pocketContact,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out _) ||
                (SelectThiefWaypoint(ThiefStart, pocketContact) - ThiefStart)
                .sqrMagnitude <= 0.000001f)
            {
                failure =
                    "Scene 3 target 2 pocket contact must remain reachable on " +
                    "the target's left side.";
                return false;
            }

            var npc23Contact = Npc23AttemptContactPoint(Event2HandAnchor);
            var npc23ContactDistance = Vector3.Distance(
                Event2HandAnchor,
                npc23Contact);
            var npc23AttemptSortingOrder =
                Npc23AttemptSortingOrder(npc23Contact.y);
            var shelterSortingOrder =
                Scene3DepthSorting.FromBottomY(BusStopShelterBottomY);
            var npc23Staging = Npc23ApproachStagingPoint(npc23Contact);
            var npc23FirstCorner = new Vector3(
                npc23Staging.x,
                ThiefStart.y,
                npc23Staging.z);
            var npc23AttemptBeforeCompletion = TheftWindowEvaluator.Evaluate(
                phoneExposed: false,
                attentionPhase: AttentionPhase.Distracted,
                contactActive: true,
                progressComplete: false);
            var npc23AttemptAtCompletion = TheftWindowEvaluator.Evaluate(
                phoneExposed: false,
                attentionPhase: AttemptAttentionForResolution(
                    preserveNpc23AttemptWindow: true,
                    currentAttention: AttentionPhase.Alert),
                contactActive: true,
                progressComplete: true);
            if (npc23Contact.x >= Event2HandAnchor.x ||
                npc23Contact.y > Event2HandAnchor.y - 0.08f ||
                npc23Contact.y < Event2HandAnchor.y - 0.2f ||
                npc23ContactDistance < 0.45f ||
                npc23ContactDistance > 0.62f ||
                npc23AttemptSortingOrder <= shelterSortingOrder ||
                SceneNoGoMap.TryFindZone(
                    npc23Staging,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out _) ||
                !IsThiefSegmentClear(ThiefStart, npc23FirstCorner) ||
                !IsThiefSegmentClear(npc23FirstCorner, npc23Staging) ||
                Vector3.Distance(npc23Staging, npc23Contact) > 0.62f ||
                !ShouldPreserveNpc23AttemptWindow(
                    isNpc23: true,
                    stageAtDispatch: CandidateStage.Open) ||
                ShouldPreserveNpc23AttemptWindow(
                    isNpc23: true,
                    stageAtDispatch: CandidateStage.Alert) ||
                ShouldPreserveNpc23AttemptWindow(
                    isNpc23: false,
                    stageAtDispatch: CandidateStage.Open) ||
                npc23AttemptBeforeCompletion != TheftWindowResult.Stealing ||
                npc23AttemptAtCompletion != TheftWindowResult.NoPhone)
            {
                failure =
                    "Scene 3 npc-23-jacket must remain selectable after " +
                    "stowing the phone, receive thief-03 at the authored " +
                    "close left/lower contact above the bus shelter, complete " +
                    "the attempt, then resolve NoPhone.";
                return false;
            }

            var event3Contact = Event3ContactPoint(QueueTargetAnchor);
            if (event3Contact.x <= QueueTargetAnchor.x ||
                event3Contact.y >= QueueTargetAnchor.y ||
                !IsThiefSegmentClear(ThiefStart, event3Contact))
            {
                failure =
                    "Scene 3 target 3 theft contact must stay reachable at " +
                    "the target's lower-right, not directly beside them.";
                return false;
            }

            if (SceneNoGoMap.TryFindZone(
                    Event2SafeAnchor,
                    ThiefFootprint,
                    ThiefNoGoClearance,
                    out _) ||
                !IsReachableRetreatDestination(
                    pocketContact,
                    Event2SafeAnchor) ||
                ReachableAuthoredRetreatDestination(
                    pocketContact,
                    Event2SafeAnchor,
                    Event2TargetAnchor) != Event2SafeAnchor)
            {
                failure =
                    "Scene 3 target 2 success must return thief-03 to the " +
                    "authored pavement safe anchor instead of stopping in " +
                    "the road.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool IsBusPhaseAt(
            float time,
            BusMotionPhase expectedPhase)
        {
            var active = TryGetAuthoredBusState(
                time,
                out _,
                out var actualPhase,
                out _,
                out _);
            return expectedPhase == BusMotionPhase.Absent
                ? !active
                : active && actualPhase == expectedPhase;
        }

#if UNITY_EDITOR
        public void PreviewJobReport()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene3BusStop);
            InterventionSession.Current.RecordSecured(Scene3Opportunities[0]);
            InterventionSession.Current.RecordSecured(Scene3Opportunities[2]);
            _stars = 2;
            _hud.SetStars(_stars);
            _sceneElapsed = SceneDuration;
            _flow = FlowState.Observe;
            EndScene();
        }

        public GameObject PrepareJobReportSnapshot(int opportunityIndex)
        {
            if (opportunityIndex < 0 ||
                opportunityIndex >= _trueTargets.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(opportunityIndex));
            }

            var moment = opportunityIndex switch
            {
                0 => 30f,
                1 => 62f,
                _ => 88f
            };
            SeekToTime(moment);
            _introActive = false;
            _hud.SetIntroVisible(false);

            var target = _trueTargets[opportunityIndex];
            _selectedCandidate = null;
            _activeTarget = target;
            target.Person.SetSelected(false);
            target.Person.SetAwarenessVisible(false);
            ApplyCandidateVisuals(target);

            _thief.transform.position = ContactPoint(target);
            _thief.SetFacing(
                target.Person.transform.position - _thief.transform.position,
                true);
            _thief.SetReaching(true);
            _thief.SetActionLabel("REACHING");
            _thiefSpriteActor?.SetThiefStealProgress(
                target.Person.transform.position - _thief.transform.position,
                0.32f);
            ApplyWorldDepthSorting(_thief);

            var phone = FindDescendant(
                target.Person.transform,
                "Accessible Phone Sprite");
            var phonePosition = phone != null
                ? phone.position
                : target.Person.transform.position + Vector3.up * 0.55f;
            var focusPosition = opportunityIndex switch
            {
                0 => Event1Partner,
                1 => Event2BusArrivalFocus,
                _ => BoardingPartner
            };
            var focusLabel = opportunityIndex switch
            {
                0 => "ATTENTION: DIRECTIONS",
                1 => "ATTENTION: CHECKING FOR BUS",
                _ => "ATTENTION: BOARDING"
            };

            Time.timeScale = 0f;
            return CreateSnapshotAnnotations(
                opportunityIndex,
                phonePosition,
                target.Person.transform.position,
                focusPosition,
                focusLabel);
        }

        private GameObject CreateSnapshotAnnotations(
            int opportunityIndex,
            Vector3 phonePosition,
            Vector3 targetPosition,
            Vector3 focusPosition,
            string focusLabel)
        {
            var root = new GameObject("Scene 3 Job Report Snapshot Annotations");
            root.transform.SetParent(transform, false);
            var phoneColor = MineNowUITheme.Orange;
            var attentionColor = MineNowUITheme.Orange;
            var focusAnnotationPosition = focusPosition + Vector3.up * 0.56f;
            CreateAnnotationCircle(root.transform, phonePosition, 0.33f, phoneColor);
            CreateAnnotationCircle(root.transform, focusAnnotationPosition, 0.68f, attentionColor);
            PrototypeJobReportAnnotationStyle.Line(
                "Attention Sightline",
                root.transform,
                new[]
                {
                    targetPosition + Vector3.up * 0.62f,
                    focusAnnotationPosition
                },
                attentionColor,
                0.035f,
                246,
                false);

            var phoneLabelOffset = opportunityIndex == 2
                ? new Vector3(1.35f, -0.58f, 0f)
                : new Vector3(0f, -0.92f, 0f);
            var focusLabelOffset = opportunityIndex == 2
                ? new Vector3(2.05f, 0f, 0f)
                : new Vector3(0f, 0.92f, 0f);
            CreateAnnotationLabel(
                root.transform,
                phonePosition + phoneLabelOffset,
                "EXPOSED PHONE",
                phoneColor,
                2.55f);
            CreateAnnotationLabel(
                root.transform,
                focusAnnotationPosition + focusLabelOffset,
                focusLabel,
                attentionColor,
                opportunityIndex == 1 ? 3.75f : 3.25f);
            return root;
        }

        private static void CreateAnnotationCircle(
            Transform parent,
            Vector3 centre,
            float radius,
            Color color)
        {
            const int segments = 48;
            var points = new Vector3[segments];
            for (var index = 0; index < segments; index++)
            {
                var angle = index / (float)segments * Mathf.PI * 2f;
                points[index] = centre + new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f);
            }

            PrototypeJobReportAnnotationStyle.Line(
                "Annotation Circle",
                parent,
                points,
                color,
                0.075f,
                248,
                true);
        }

        private static void CreateAnnotationLabel(
            Transform parent,
            Vector3 position,
            string value,
            Color color,
            float width)
        {
            var isPhoneLabel = value == "EXPOSED PHONE" ||
                               value == "PHONE UNDER NEWSPAPER";
            var background = isPhoneLabel ? MineNowUITheme.Orange : MineNowUITheme.Ink;
            var foreground = isPhoneLabel ? MineNowUITheme.Ink : MineNowUITheme.Paper;
            TutorialGeometryFactory.Quad(
                $"{value} Background",
                parent,
                position,
                new Vector2(width, 0.48f),
                background,
                249);
            var label = TutorialGeometryFactory.Label(
                value,
                parent,
                position,
                value,
                foreground,
                0.055f,
                250);
            // Snapshot labels are UI: use the same bundled Barlow weight as
            // the report, while keeping every authored world anchor and crop.
            var font = MineNowUITheme.GetLegacyBodyFont(700);
            label.font = font;
            label.fontStyle = FontStyle.Normal;
            if (font != null)
            {
                font.RequestCharactersInTexture(value, label.fontSize, FontStyle.Normal);
                label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }
            // TextMesh vertex colour uses the legacy font shader; supply
            // linear colour in a Linear project so captured text matches the
            // Canvas palette rather than receiving a second gamma transform.
            label.color = QualitySettings.activeColorSpace == ColorSpace.Linear
                ? foreground.linear
                : foreground;
            _ = color;
        }

        private static Transform FindDescendant(Transform root, string name)
        {
            foreach (Transform child in root)
            {
                if (child.name == name)
                {
                    return child;
                }

                var nested = FindDescendant(child, name);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
#endif
    }
}
