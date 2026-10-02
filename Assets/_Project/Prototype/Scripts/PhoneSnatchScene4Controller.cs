using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using AgentKind = MineNow.Prototype.PhoneSnatchScene4OperativeKind;
using CandidateStage = MineNow.Prototype.PhoneSnatchScene4CandidateStage;
using FinalResolution = MineNow.Prototype.PhoneSnatchScene4FinalResolution;
using ReactionKind = MineNow.Prototype.PhoneSnatchScene4ReactionKind;
using ScenarioCandidateId = MineNow.Prototype.PhoneSnatchScene4CandidateId;

namespace MineNow.Prototype
{
    internal enum PhoneSnatchScene4NpcMotionSignal
    {
        Walking,
        SoftStop
    }

    /// <summary>
    /// THROWAWAY PROTOTYPE QUESTION:
    /// Can one two-cue rule (phone in hand + 45-degree distraction) stay readable
    /// across a broad two-sided street when the nearby snatcher may be a rider or runner?
    /// </summary>
    public sealed class PhoneSnatchScene4Controller : MonoBehaviour
    {
        private static float DisplayDuration =>
            PhoneSnatchScene4Scenario.AuthoredDuration;
        private const float PersonScale = 0.56f;
        internal const float NpcFootAreaWidth = 1.05f;
        internal const float NpcFootAreaDepth = 0.5f;
        internal const float RiderRoadY = 1.2f;
        internal const float RiderLowerRoadY = -1.35f;
        internal const float RiderPatrolSpeed = 2.25f;
        internal const float RiderTransitionSpeed = RiderPatrolSpeed;
        internal const float RiderInterceptSpeed = RiderPatrolSpeed * 1.5f;
        internal const float RunnerPatrolSpeed =
            PhoneSnatchScene4MovementTiming.PedestrianSpeed;
        internal const float RunnerEndpointPauseDuration = 3.43f;
        private const float RunnerPatrolPhaseOffset = 0f;
        private const float RunnerInterceptSpeed = 1.35f;
        internal const float RiderEscapeSpeed = RiderInterceptSpeed;
        internal const float Target2RiderGuardLeftX = -1.5f;
        internal const float Target2RiderGuardRightX = 4.55f;
        internal static readonly float RiderCrewMarkerHeight =
            PrototypeCrewMarkerLayout.LocalHeightAboveVisibleTop(
                (138f - 9f) / 160f *
                Scene4RiderSpriteActor.TargetCanvasHeight,
                1f,
                PrototypeCrewRole.Operative);
        internal const float RiderInitialX =
            -PhoneSnatchScene4RiderGeometry.ExitX;
        private const float RunnerEscapeSpeed = 3.8f;
        private const float ReturnSpeed = 3.1f;
        internal const float VictimChaseSpeed = 1.2f;
        internal const float BlockerSpeed =
            PhoneSnatchScene4MovementTiming.PedestrianSpeed;
        private const float RespawnDelay = 2.2f;
        private const float ReadableChaseDuration = 3.4f;
        private const float ContactResolutionDistance = 0.08f;
        private const float VictimExitX = 11.35f;
        private const string Target2PhoneAction = "WalkingWithPhoneWest";
        private const string Target2ReactionAction =
            "SurprisedRunAndFallWest";
        private const string Target2DepartureAction = "WalkingUpsetWest";
        private const string PhoneAlertShockAction = "ShockFaceSouth";
        private const string DistractedShockAction = "ShockFaceSouth";
        private static readonly InterventionOpportunityId[] Scene4Opportunities =
        {
            InterventionOpportunityId.Scene4WaitingByKerb,
            InterventionOpportunityId.Scene4WalkingByKerb,
            InterventionOpportunityId.Scene4WatchingTrafficIncident
        };
        private const int Target2ReactionLastFrame = 59;
        internal const int Target2FallStartFrame = 55;
        internal const float Target2FallInertiaDistance = 0.1f;
        internal const float Target2FallAnimationDuration =
            (Target2ReactionLastFrame - Target2FallStartFrame) / 12f;
        internal const float Target2SurpriseLeadInDuration = 15f / 12f;
        internal const float Target2UpsetStartDuration = 43f / 12f;
        private const string Target1PhoneAction = "PhoneUseSouth";
        private const string Target3PhoneAction = "UsePhoneSouth";
        private const string Target3ShockAction = "ShockFaceSouth";
        private const string Target3CryAction = "CryingSouth";
        private const string Target3DepartureAction = "RunningCryingWest";
        private const float Target3ShockDuration = 1.9f;
        private const float Target3CryDuration = 2.5f;
        internal const float RoadBlockerLookoutPauseDuration = 0.75f;
        internal const int BlueIncidentCrashContactFrame = 33;
        internal const int RedIncidentCrashContactFrame = 19;
        internal const float BlueIncidentCrashPresentationScale = 1.375f;
        internal const float RedIncidentCrashPresentationScale = 1.0357143f;
        private const string Target1SpriteId = "npc-32";
        private const string Target2SpriteId = "npc-06";
        private const string Target3SpriteId = "target-backpocket-05";
        private const string PhoneAlertSpriteId = "npc-26-jacket";
        private const string DistractedNoPhoneSpriteId = "npc-11";
        private const string AccompliceSpriteId = "npc-15";
        private static readonly Vector2 Target1PhoneSocketPreviewPixelOffset =
            Vector2.zero;
        private static readonly Vector2 Target3PhoneSocketPreviewPixelOffset =
            new(11f, -9f);

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color WarningColor = new(1f, 0.54f, 0.2f, 1f);

        private static readonly Vector3 RiderLeft =
            new(-PhoneSnatchScene4RiderGeometry.ExitX, RiderRoadY, 0f);
        private static readonly Vector3 RiderRight =
            new(PhoneSnatchScene4RiderGeometry.ExitX, RiderRoadY, 0f);
        private static readonly Vector3 RiderPatrolLeft =
            new(-PhoneSnatchScene4RiderGeometry.PatrolLimitX, RiderRoadY, 0f);
        private static readonly Vector3 RiderPatrolRight =
            new(PhoneSnatchScene4RiderGeometry.PatrolLimitX, RiderRoadY, 0f);
        private static readonly Vector3 RunnerHome = new(-2.8f, 2.6f, 0f);
        private static readonly Vector3 RunnerRespawn = new(-10.6f, 2.6f, 0f);
        private static readonly Vector3 RunnerPatrolEnd = new(0.2f, 2.6f, 0f);
        internal static float RunnerEntryDuration =>
            Vector3.Distance(RunnerRespawn, RunnerHome) / RunnerPatrolSpeed;
        private static readonly Vector3 RoadBlockerStaging =
            new(-7.2f, -2.44f, 0f);
        private static readonly Vector3 RoadBlockerLookout =
            new(-4.2f, -2.44f, 0f);
        private static readonly Vector3 RoadBlockerStandby =
            RoadBlockerStaging;
        private static readonly Vector3 RoadBlockerEntry =
            new(-PhoneSnatchScene4RiderGeometry.ExitX, -2.44f, 0f);
        private static readonly Vector3 TripBlockerStandby = new(-2.6f, 2.92f, 0f);
        private static readonly Vector3 TripBlockerEntry = new(-10.6f, 2.92f, 0f);
        private static readonly PrototypeSceneRouteMap SceneRouteMap =
            CreateRouteMap();

        private enum ReactionState
        {
            None,
            Crying,
            ShockCrying,
            Chasing,
            Falling,
            Blocked,
            Tripped,
            Departing,
            Complete
        }

        private enum FlowState
        {
            Observe,
            Focus,
            Intercepting,
            Snatching,
            Returning,
            Escaping,
            Respawning,
            Ended
        }

        private sealed class CandidateSlot
        {
            public ScenarioCandidateId? ScenarioId;
            public TutorialGeometryPerson Person;
            public Scene3SpriteActor SpriteActor;
            public GameObject Tears;
            public CandidateStage Stage;
            public ReactionKind ReactionKind;
            public ReactionState Reaction;
            public bool IsTrueTarget;
            public bool PhoneInHand;
            public bool Active;
            public bool Secured;
            public bool Missed;
            public bool AttentionInitialized;
            public bool IsAmbient;
            public int AmbientDefinitionIndex = -1;
            public Vector2 AmbientFocusDirection;
            public float ReactionAt;
            public Vector3 ReactionPosition;
            public Vector3 ReactionDestination;
        }

        private sealed class AmbientWalker
        {
            public CandidateSlot Candidate;
            public int DefinitionIndex;
            public float YieldDelay;
            public float BlockedDuration;
            public float LastSceneElapsed;
        }

        private readonly List<CandidateSlot> _candidates = new();
        private readonly List<AmbientWalker> _ambientWalkers = new();
        private readonly List<TextMesh> _spriteNameLabels = new();
        private readonly CandidateSlot[] _targets = new CandidateSlot[3];
        private readonly PhoneSnatchScene4FlowOrchestrator _sceneFlow = new();

        private CandidateSlot _target1;
        private CandidateSlot _target2;
        private CandidateSlot _target3;
        private CandidateSlot _recurringPhoneAlert;
        private CandidateSlot _recurringDistractedNoPhone;

        private GameObject _rider;
        private TutorialGeometryPerson _runner;
        private IPrototypeTheftOperative _riderOperative;
        private IPrototypeTheftOperative _runnerOperative;
        private Scene4RiderSpriteActor _riderSpriteActor;
        private Scene3SpriteActor _runnerSpriteActor;
        private Scene3SpriteActor _roadBlockerSpriteActor;
        private Scene3SpriteActor _tripBlockerSpriteActor;
        private IPrototypeTheftOperative _activeOperative;
        private TutorialGeometryPerson _roadBlocker;
        private TutorialGeometryPerson _tripBlocker;
        private TutorialGeometryPerson _activeBlocker;
        private GameObject _trafficIncident;
        private GameObject _incidentCarA;
        private GameObject _incidentCarB;
        private Scene4VehicleSpriteActor _incidentCarASprite;
        private Scene4VehicleSpriteActor _incidentCarBSprite;
        private PhoneSnatchScene4HUD _hud;
        private PhoneSnatchScene4Audio _audio;
        private PrototypeTimelineDebugModule _timelineDebug;

        private CandidateSlot _selectedCandidate;
        private CandidateSlot _activeTarget;
        private CandidateSlot _reactionTarget;
        private AgentKind _activeAgent;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _feedbackUntil;
        private float _interceptStartDistance;
        private float _snatchElapsed;
        private bool _snatchContactCommitted;
        private float _respawnAt;
        private int _stars;
        private bool _riderMovingRight = true;
        private bool _riderPatrolUpper = true;
        private bool _riderCompletedOutwardLeg;
        private bool _riderPatrolRebased;
        private float _riderPatrolRebasedAt;
        private Vector3 _riderPatrolRebasePosition;
        private bool _riderPatrolRebaseMovingRight;
        private bool _riderPatrolRebaseUpper;
        private bool _runnerMovingRight = true;
        private bool _runnerEntering = true;
        private float _runnerPauseUntil;
        private bool _roadBlockerLeaving;
        private bool _roadBlockerRetired;
        private bool _roadBlockerLeavingRight;
        private bool _tripBlockerStaging;
        private bool _tripBlockerReady;
        private bool _introActive;
        private bool _spriteNamesVisible;
        private Vector3 _returnDestination;
        private Vector3 _escapeDestination;
        private Vector3 _blockPoint;
        private Vector3 _blockerStandPoint;

        public static PrototypeSceneRouteMap DescribeRouteMap() =>
            SceneRouteMap;

        private static PrototypeSceneRouteMap CreateRouteMap()
        {
            return new PrototypeSceneRouteMap(
                "scene-4",
                "Scene 4 — Phone Snatch",
                "Scene 4 scenario remains the single owner of time-indexed " +
                "candidate choreography. Pedestrians use the shared cardinal " +
                "movement Adapter; the rider keeps its road-lane Adapter.",
                new[]
                {
                    new PrototypeNamedRoute(
                        "rider.road-patrol",
                        "rider operative",
                        PrototypeRouteRole.Rider,
                        0f,
                        RiderPatrolSpeed,
                        "依 theft 狀態",
                        "Road Adapter only; never reroute onto pedestrian pavement",
                        new("Rider.LeftExit", RiderLeft),
                        new("Rider.LeftPatrol", RiderPatrolLeft),
                        new("Rider.RightPatrol", RiderPatrolRight),
                        new("Rider.RightExit", RiderRight)),
                    new PrototypeNamedRoute(
                        "runner.upper-pavement-patrol",
                        "runner operative",
                        PrototypeRouteRole.Thief,
                        0f,
                        RunnerPatrolSpeed,
                        "依 theft 狀態",
                        "May pass through pedestrians; still follows the authored pavement route",
                        new("Runner.Respawn", RunnerRespawn),
                        new("Runner.Home", RunnerHome),
                        new("Runner.PatrolEnd", RunnerPatrolEnd)),
                    CreateAmbientNamedRoute(0),
                    CreateAmbientNamedRoute(1),
                    CreateAmbientNamedRoute(2),
                    CreateAmbientNamedRoute(3),
                    CreateAmbientNamedRoute(4),
                    CreateAmbientNamedRoute(5),
                    new PrototypeNamedRoute(
                        "special.road-blocker",
                        "road blocker",
                        PrototypeRouteRole.Special,
                        0f,
                        BlockerSpeed,
                        "收起",
                        "One-shot staging-to-lookout walk; never reverses into a short patrol",
                        new("RoadBlocker.Entry", RoadBlockerEntry),
                        new("RoadBlocker.Staging", RoadBlockerStaging),
                        new("RoadBlocker.Lookout", RoadBlockerLookout)),
                    new PrototypeNamedRoute(
                        "special.trip-blocker-entry",
                        "trip blocker",
                        PrototypeRouteRole.Special,
                        0f,
                        BlockerSpeed,
                        "收起",
                        "Scenario-controlled upper pavement entry",
                        new("TripBlocker.Entry", TripBlockerEntry),
                        new("TripBlocker.Standby", TripBlockerStandby)),
                    new PrototypeNamedRoute(
                        "target-1.upper-kerb",
                        "npc-32",
                        PrototypeRouteRole.Target,
                        0f,
                        PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                        "手持／依 scenario stage",
                        "Exact cue timing remains in PhoneSnatchScene4Scenario",
                        new("Target1.WestEntry", new Vector3(-8.95f, 1.92f, 0f)),
                        new("Target1.KerbStop", new Vector3(-4.15f, 1.92f, 0f))),
                    new PrototypeNamedRoute(
                        "target-2.lower-kerb",
                        "npc-06",
                        PrototypeRouteRole.Target,
                        0f,
                        PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                        "手持／依 scenario stage",
                        "Two authored stops; exact cue timing remains in PhoneSnatchScene4Scenario",
                        new(
                            "Target2.SegmentEntry",
                            new Vector3(
                                PhoneSnatchScene4Scenario.Target2TransitionEntryX -
                                PhoneSnatchScene4FlowOrchestrator.TransitionDuration *
                                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                                -1.94f,
                                0f)),
                        new(
                            "Target2.FirstStop",
                            new Vector3(
                                PhoneSnatchScene4Scenario.Target2TransitionEntryX -
                                PhoneSnatchScene4FlowOrchestrator.TransitionDuration *
                                PhoneSnatchScene4MovementTiming.PedestrianSpeed -
                                PhoneSnatchScene4Scenario.Target2FirstStopTime *
                                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                                -1.94f,
                                0f)),
                        new(
                            "Target2.FinalStop",
                            new Vector3(
                                PhoneSnatchScene4Scenario.Target2TransitionEntryX -
                                PhoneSnatchScene4FlowOrchestrator.TransitionDuration *
                                PhoneSnatchScene4MovementTiming.PedestrianSpeed -
                                PhoneSnatchScene4Scenario.Target2FirstStopTime *
                                PhoneSnatchScene4MovementTiming.PedestrianSpeed -
                                (PhoneSnatchScene4Scenario.Target2FinalStopTime -
                                 PhoneSnatchScene4Scenario.Target2FirstResumeTime) *
                                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                                -1.94f,
                                0f)),
                        new("Target2.WestExit", new Vector3(-20f, -1.94f, 0f))),
                    new PrototypeNamedRoute(
                        "target-3.inland-pavement",
                        "target-backpocket-05",
                        PrototypeRouteRole.Target,
                        0f,
                        PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                        "手持／依 scenario stage",
                        "Exact cue timing remains in PhoneSnatchScene4Scenario",
                        new(
                            "Target3.TransitionEntry",
                            PhoneSnatchScene4Scenario.Segment3TargetTransitionEntry),
                        new(
                            "Target3.SegmentEntry",
                            PhoneSnatchScene4Scenario.Segment3TargetSegmentEntry),
                        new(
                            "Target3.InlandStop",
                            PhoneSnatchScene4Scenario.Segment3TargetStop),
                        new(
                            "Target3.EastExit",
                            new Vector3(
                                20f,
                                PhoneSnatchScene4Scenario.Segment3TargetStop.y,
                                0f)))
                });
        }

        private static PrototypeNamedRoute CreateAmbientNamedRoute(int index)
        {
            var definition = PhoneSnatchScene4Scenario.Ambient(index);
            var points = new PrototypeRoutePoint[definition.Path.Length];
            for (var pointIndex = 0;
                 pointIndex < definition.Path.Length;
                 pointIndex++)
            {
                var stopSeconds = 0f;
                if (pointIndex < definition.Path.Length - 1 &&
                    Vector3.Distance(
                        definition.Path[pointIndex].Position,
                        definition.Path[pointIndex + 1].Position) <= 0.001f)
                {
                    stopSeconds =
                        definition.Path[pointIndex + 1].Time -
                        definition.Path[pointIndex].Time;
                }
                points[pointIndex] = new PrototypeRoutePoint(
                    $"Ambient.{definition.Id}.{pointIndex + 1}",
                    definition.Path[pointIndex].Position,
                    stopSeconds,
                    definition.FocusDirection,
                    "Authored one-shot pavement route");
            }

            var phoneState = definition.PhoneStart < 0f
                ? "無手機"
                : definition.PhoneEnd - definition.PhoneStart <= 2.01f
                    ? "手機可見 2 秒"
                    : "手機可見／保持警覺";
            return new PrototypeNamedRoute(
                $"ambient-{definition.Id.ToLowerInvariant()}",
                definition.SpriteId,
                PrototypeRouteRole.Ambient,
                definition.ActiveStart,
                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                phoneState,
                "One-shot route; yields to occupied foot areas on the narrow pavement",
                points);
        }

        public void Initialize(Transform root, PhoneSnatchScene4Audio audio)
        {
            _audio = audio;
            if (!PhoneSnatchScene4GeometryGateChecks.Validate(out var failure))
            {
                Debug.LogError($"[PhoneSnatchScene4] Geometry gate check failed: {failure}");
            }

            BuildCandidates(root);
            BuildRider(root);
            BuildRunnerAndBlocker(root);
            BuildTrafficIncident(root);
            BuildAmbientWalkers(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<PhoneSnatchScene4HUD>();
            _hud.Initialize(
                canvas,
                Send,
                CancelSelection,
                Abort,
                RestartWithAudio,
                Finish,
                StartScene);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(
                canvas,
                DisplayDuration,
                SeekToTime,
                SetDebugPlaybackSpeed);

            Restart();
        }

        private void BuildCandidates(Transform root)
        {
            _target1 = CreateScenarioCandidate(root, ScenarioCandidateId.Target1);
            _target2 = CreateScenarioCandidate(root, ScenarioCandidateId.Target2);
            _target3 = CreateScenarioCandidate(root, ScenarioCandidateId.Target3);
            _recurringPhoneAlert = CreateScenarioCandidate(
                root,
                ScenarioCandidateId.RecurringPhoneAlert);
            _recurringDistractedNoPhone = CreateScenarioCandidate(
                root,
                ScenarioCandidateId.RecurringDistractedNoPhone);

            _targets[0] = _target1;
            _targets[1] = _target2;
            _targets[2] = _target3;
        }

        private CandidateSlot CreateScenarioCandidate(
            Transform root,
            ScenarioCandidateId scenarioId)
        {
            var definition = PhoneSnatchScene4Scenario.Definition(scenarioId);
            var spriteId = scenarioId switch
            {
                ScenarioCandidateId.Target1 => Target1SpriteId,
                ScenarioCandidateId.Target2 => Target2SpriteId,
                ScenarioCandidateId.Target3 => Target3SpriteId,
                ScenarioCandidateId.RecurringPhoneAlert => PhoneAlertSpriteId,
                _ => DistractedNoPhoneSpriteId
            };
            var candidate = CreateCandidate(
                root,
                definition.Name,
                definition.InitialPosition,
                definition.Color,
                definition.IsTrueTarget,
                definition.Reaction,
                spriteId,
                spriteId == DistractedNoPhoneSpriteId,
                spriteId.StartsWith("target-totebag-"),
                scenarioId == ScenarioCandidateId.Target1 ||
                scenarioId == ScenarioCandidateId.Target2,
                scenarioId == ScenarioCandidateId.RecurringPhoneAlert);
            candidate.ScenarioId = scenarioId;
            return candidate;
        }

        private CandidateSlot CreateCandidate(
            Transform root,
            string name,
            Vector3 position,
            Color color,
            bool trueTarget,
            ReactionKind reaction,
            string spriteId,
            bool reuseScene1Walking,
            bool totePhone,
            bool forcePhoneSupport = false,
            bool disablePhoneSupport = false)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(root, false);
            personObject.transform.position = position;
            personObject.transform.localScale = Vector3.one * PersonScale;
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(string.Empty, color, true, true);
            person.SetWorldLabelsVisible(false);
            ConfigureNpcFootArea(person);
            var spriteActor = personObject.AddComponent<Scene3SpriteActor>();
            spriteActor.Initialize(
                person,
                spriteId,
                reuseScene1Walking,
                totePhone,
                false,
                forcePhoneSupport,
                disablePhoneSupport,
                spriteId == Target1SpriteId
                    ? Target1PhoneSocketPreviewPixelOffset
                    : spriteId == Target3SpriteId
                        ? Target3PhoneSocketPreviewPixelOffset
                        : Vector2.zero);
            CreateSpriteNameLabel(person.transform, spriteId);

            var tears = new GameObject($"{name} Tears");
            tears.transform.SetParent(person.transform, false);
            TutorialGeometryFactory.Disc(
                "Left Tear",
                tears.transform,
                new Vector3(-0.15f, 0.92f, 0f),
                0.075f,
                new Color(0.2f, 0.7f, 1f, 1f),
                67);
            TutorialGeometryFactory.Disc(
                "Right Tear",
                tears.transform,
                new Vector3(0.15f, 0.86f, 0f),
                0.075f,
                new Color(0.2f, 0.7f, 1f, 1f),
                67);
            tears.SetActive(false);

            var candidate = new CandidateSlot
            {
                Person = person,
                SpriteActor = spriteActor,
                Tears = tears,
                IsTrueTarget = trueTarget,
                ReactionKind = reaction
            };
            _candidates.Add(candidate);
            return candidate;
        }

        private void BuildRider(Transform root)
        {
            _rider = new GameObject("Player Road Rider");
            _rider.transform.SetParent(root, false);
            _rider.transform.position = new Vector3(RiderInitialX, RiderRoadY, 0f);
            _rider.transform.localScale = Vector3.one * 0.72f;

            var dark = new Color(0.035f, 0.05f, 0.06f, 1f);
            var metal = new Color(0.2f, 0.8f, 0.82f, 1f);
            TutorialGeometryFactory.Disc(
                "Rear Wheel", _rider.transform, new Vector3(-0.48f, -0.16f, 0f),
                0.27f, dark, 40);
            TutorialGeometryFactory.Disc(
                "Rear Hub", _rider.transform, new Vector3(-0.48f, -0.16f, 0f),
                0.13f, metal, 41);
            TutorialGeometryFactory.Disc(
                "Front Wheel", _rider.transform, new Vector3(0.48f, -0.16f, 0f),
                0.27f, dark, 40);
            TutorialGeometryFactory.Disc(
                "Front Hub", _rider.transform, new Vector3(0.48f, -0.16f, 0f),
                0.13f, metal, 41);
            TutorialGeometryFactory.Quad(
                "Bike Frame", _rider.transform, Vector3.zero,
                new Vector2(1.02f, 0.1f), metal, 43);
            TutorialGeometryFactory.Quad(
                "Rider Body", _rider.transform, new Vector3(0f, 0.37f, 0f),
                new Vector2(0.34f, 0.58f),
                new Color(1f, 0.48f, 0.12f, 1f), 45);
            TutorialGeometryFactory.Disc(
                "Rider Head", _rider.transform, new Vector3(0f, 0.78f, 0f),
                0.2f, new Color(1f, 0.7f, 0.45f, 1f), 46);
            var riderPointer = TutorialGeometryFactory.Quad(
                "Rider Direction", _rider.transform, new Vector3(0.2f, 0.78f, 0f),
                new Vector2(0.45f, 0.08f), dark, 48).transform;
            var riderPhone = TutorialGeometryFactory.Quad(
                "Rider Snatched Phone", _rider.transform, new Vector3(-0.26f, 0.44f, 0f),
                new Vector2(0.16f, 0.3f),
                new Color(1f, 0.08f, 0.52f, 1f), 50);
            riderPhone.SetActive(false);
            var riderRole = TutorialGeometryFactory.Label(
                "Rider Role", _rider.transform, new Vector3(0f, -0.58f, 0f),
                "RIDER", Color.white, 0.055f, 60);
            riderRole.gameObject.SetActive(false);
            var riderAction = TutorialGeometryFactory.Label(
                "Rider Action", _rider.transform, new Vector3(0f, -0.84f, 0f),
                "PATROLLING ROAD",
                new Color(1f, 0.84f, 0.22f, 1f), 0.045f, 62);
            riderAction.gameObject.SetActive(false);
            var riderMarker = _rider.AddComponent<PrototypeCrewMarker>();
            // 160 px source, top alpha y=9, foot anchor y=138. At the
            // 1.82 world-height presentation this leaves roughly 10 source
            // pixels between the rider's head and the triangle tip.
            riderMarker.Initialize(
                PrototypeCrewRole.Operative,
                RiderCrewMarkerHeight);
            var riderCollider = _rider.AddComponent<BoxCollider2D>();
            riderCollider.size = new Vector2(1.5f, 1.55f);
            riderCollider.offset = new Vector2(0f, 0.24f);
            _riderSpriteActor = _rider.AddComponent<Scene4RiderSpriteActor>();
            _riderSpriteActor.Initialize();
            CreateSpriteNameLabel(_rider.transform, "thief-07-rider");
            SetRiderGeometryVisible(false);
            _riderOperative = new PrototypeRiderTheftOperative(
                _rider,
                riderPointer,
                riderPhone,
                riderAction,
                riderMarker,
                _riderSpriteActor);
            _riderOperative.Face(Vector2.right, true);
        }

        private void SetRiderGeometryVisible(bool visible)
        {
            var geometryNames = new[]
            {
                "Rear Wheel",
                "Rear Hub",
                "Front Wheel",
                "Front Hub",
                "Bike Frame",
                "Rider Body",
                "Rider Head",
                "Rider Direction"
            };
            foreach (var geometryName in geometryNames)
            {
                var child = _rider.transform.Find(geometryName);
                if (child != null)
                {
                    child.gameObject.SetActive(visible);
                }
            }
        }

        private void BuildRunnerAndBlocker(Transform root)
        {
            _runner = CreateAgentPerson(
                root,
                "Player Pavement Runner",
                string.Empty,
                RunnerRespawn,
                new Color(1f, 0.42f, 0.18f, 1f));
            _runner.EnsureClickCollider();
            _runner.SetActionLabel("PACING PAVEMENT");
            _runnerSpriteActor =
                _runner.gameObject.AddComponent<Scene3SpriteActor>();
            _runnerSpriteActor.InitializeThief03(_runner, false);
            _runner.SetCrewRoleAboveVisibleSprite(
                PrototypeCrewRole.Operative);
            CreateSpriteNameLabel(_runner.transform, "thief-03");
            _runnerOperative = new PrototypeGeometryTheftOperative(_runner);

            _roadBlocker = CreateAgentPerson(
                root,
                "Road Getaway Accomplice",
                string.Empty,
                RoadBlockerEntry,
                new Color(1f, 0.72f, 0.18f, 1f));
            _roadBlocker.SetCrewRole(PrototypeCrewRole.Accomplice);
            _roadBlocker.EnsureClickCollider();
            _roadBlocker.SetActionLabel("WAITING");
            _roadBlocker.SetFacing(Vector2.left, true);
            _roadBlockerSpriteActor = ConfigureSpriteActor(
                _roadBlocker,
                AccompliceSpriteId,
                true);
            CreateSpriteNameLabel(
                _roadBlocker.transform,
                AccompliceSpriteId);

            _tripBlocker = CreateAgentPerson(
                root,
                "Runner Getaway Accomplice",
                string.Empty,
                TripBlockerStandby,
                new Color(0.96f, 0.62f, 0.16f, 1f));
            _tripBlocker.SetCrewRole(PrototypeCrewRole.Accomplice);
            _tripBlocker.EnsureClickCollider();
            _tripBlocker.SetActionLabel("WAITING BY RUNNER ROUTE");
            _tripBlocker.SetFacing(Vector2.left, true);
            _tripBlockerSpriteActor = ConfigureSpriteActor(
                _tripBlocker,
                AccompliceSpriteId,
                true);
            CreateSpriteNameLabel(
                _tripBlocker.transform,
                AccompliceSpriteId);
        }

        private void CreateSpriteNameLabel(Transform actor, string spriteId)
        {
            var label = TutorialGeometryFactory.Label(
                "NPC Sprite Name",
                actor,
                new Vector3(0f, 2.12f, 0f),
                spriteId,
                new Color(0.22f, 0.95f, 1f, 1f),
                0.115f,
                90);
            TutorialGeometryFactory.Quad(
                "NPC Sprite Name Background",
                label.transform,
                Vector3.zero,
                new Vector2(1.7f, 0.38f),
                new Color(0.015f, 0.035f, 0.045f, 0.86f),
                89);
            label.gameObject.SetActive(_spriteNamesVisible);
            _spriteNameLabels.Add(label);
        }

        private void SetSpriteNamesVisible(bool visible)
        {
            _spriteNamesVisible = visible;
            foreach (var label in _spriteNameLabels)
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
            bool reuseScene1Walking)
        {
            var actor = person.gameObject.AddComponent<Scene3SpriteActor>();
            actor.Initialize(
                person,
                spriteId,
                reuseScene1Walking,
                false,
                false);
            return actor;
        }

        private void BuildTrafficIncident(Transform root)
        {
            _trafficIncident = new GameObject("Segment 3 Traffic Incident");
            _trafficIncident.transform.SetParent(root, false);
            _incidentCarA = CreateIncidentCar(
                _trafficIncident.transform,
                "Incident Car A",
                "Prototype/Art/Scene4Vehicles/scene4-car-a-blue/MoveEast/Loop",
                "Prototype/Art/Scene4Vehicles/scene4-car-a-blue/CrashEast/Crash",
                BlueIncidentCrashContactFrame,
                BlueIncidentCrashPresentationScale,
                out _incidentCarASprite);
            _incidentCarB = CreateIncidentCar(
                _trafficIncident.transform,
                "Incident Car B",
                "Prototype/Art/Scene4Vehicles/scene4-car-b-red/MoveWest/Loop",
                "Prototype/Art/Scene4Vehicles/scene4-car-b-red/CrashWest/Crash",
                RedIncidentCrashContactFrame,
                RedIncidentCrashPresentationScale,
                out _incidentCarBSprite);
            _trafficIncident.SetActive(false);
        }

        private static GameObject CreateIncidentCar(
            Transform parent,
            string name,
            string moveResourcePath,
            string crashResourcePath,
            int crashContactFrame,
            float crashPresentationScale,
            out Scene4VehicleSpriteActor spriteActor)
        {
            var car = new GameObject(name);
            car.transform.SetParent(parent, false);
            spriteActor = car.AddComponent<Scene4VehicleSpriteActor>();
            spriteActor.Initialize(
                moveResourcePath,
                crashResourcePath,
                crashContactFrame,
                crashPresentationScale);
            return car;
        }

        private void BuildAmbientWalkers(Transform root)
        {
            for (var index = 0;
                 index < PhoneSnatchScene4Scenario.AmbientDefinitionCount;
                 index++)
            {
                AddAmbientWalker(root, index);
            }

            Debug.Assert(
                _ambientWalkers.Count ==
                PhoneSnatchScene4Scenario.AmbientDefinitionCount,
                "Scene 4 must create every authored ambient route event.");
        }

        private static TutorialGeometryPerson CreateAgentPerson(
            Transform root,
            string name,
            string role,
            Vector3 position,
            Color color)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(root, false);
            personObject.transform.position = position;
            personObject.transform.localScale = Vector3.one * PersonScale;
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(role, color, false, false);
            person.SetWorldLabelsVisible(false);
            ConfigureNpcFootArea(person);
            return person;
        }

        private static void ConfigureNpcFootArea(
            TutorialGeometryPerson person)
        {
            var area = new GameObject("NPC Foot Collision Area");
            area.transform.SetParent(person.transform, false);
            area.transform.localPosition = Vector3.zero;
            var collider = area.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(
                NpcFootAreaWidth / PersonScale,
                NpcFootAreaDepth / PersonScale);
        }

        private void AddAmbientWalker(
            Transform root,
            int definitionIndex)
        {
            var definition =
                PhoneSnatchScene4Scenario.Ambient(definitionIndex);
            var candidate = CreateCandidate(
                root,
                definition.Name,
                definition.InitialPosition,
                definition.Color,
                false,
                ReactionKind.Cry,
                definition.SpriteId,
                definition.ReuseScene1Walking,
                false,
                definition.SupportsPhone);
            candidate.IsAmbient = true;
            candidate.AmbientDefinitionIndex = definitionIndex;
            candidate.AmbientFocusDirection = definition.FocusDirection;
            candidate.Person.ClearActionLabel();
            _ambientWalkers.Add(new AmbientWalker
            {
                Candidate = candidate,
                DefinitionIndex = definitionIndex
            });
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

        private void Finish()
        {
            _audio?.PlayConfirm();
            Time.timeScale = 1f;
            SceneManager.LoadScene(MineNowEndingBootstrap.SceneName);
        }

        private void ResetState(bool showIntro)
        {
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.ResetForGameplay();
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene4PhoneSnatching);
            _sceneFlow.Reset();
            _sceneElapsed = 0f;
            _feedbackUntil = 0f;
            _interceptStartDistance = 0f;
            _snatchElapsed = 0f;
            _snatchContactCommitted = false;
            _respawnAt = 0f;
            _stars = 0;
            _selectedCandidate = null;
            _activeTarget = null;
            _reactionTarget = null;
            _hud.SetActionTarget(null);
            foreach (var candidate in _candidates)
            {
                candidate.Stage = CandidateStage.Hidden;
                candidate.Reaction = ReactionState.None;
                candidate.PhoneInHand = false;
                candidate.Active = false;
                candidate.Secured = false;
                candidate.Missed = false;
                candidate.AttentionInitialized = false;
                candidate.ReactionAt = 0f;
                candidate.ReactionDestination = Vector3.zero;
                candidate.Person.gameObject.SetActive(false);
                candidate.Person.transform.rotation = Quaternion.identity;
                SetPersonLabelRotation(candidate.Person, Quaternion.identity);
                candidate.Person.SetSelected(false);
                candidate.Person.SetPhoneExposed(false);
                candidate.Person.SetCarryingPhone(false);
                candidate.Person.SetPhoneAttachmentVisible(true);
                candidate.Person.SetAngry(false);
                candidate.Person.SetAwarenessVisible(false);
                candidate.Person.ClearActionLabel();
                candidate.Tears.SetActive(false);
            }

            _riderOperative.Visible = true;
            _riderOperative.Position = new Vector3(RiderInitialX, RiderRoadY, 0f);
            _riderMovingRight = true;
            _riderPatrolUpper = true;
            _riderCompletedOutwardLeg = false;
            _riderPatrolRebased = false;
            _riderPatrolRebasedAt = 0f;
            _riderPatrolRebasePosition = Vector3.zero;
            _riderPatrolRebaseMovingRight = true;
            _riderPatrolRebaseUpper = true;
            _riderOperative.SetCarryingPhone(false);
            _riderOperative.SetAction("PATROLLING ROAD");
            _riderOperative.Face(Vector2.right, true);

            _runnerOperative.Visible = true;
            _runnerOperative.Position = RunnerRespawn;
            _runner.transform.rotation = Quaternion.identity;
            _runnerMovingRight = true;
            _runnerEntering = true;
            _runnerPauseUntil = 0f;
            _runnerOperative.SetCarryingPhone(false);
            _runnerOperative.SetAction("ENTERING FROM LEFT");
            _runnerOperative.Face(Vector2.right, true);
            _runnerSpriteActor.SetMotion(Vector2.right, true, true);

            ResetBlocker(
                _roadBlocker,
                _roadBlockerSpriteActor,
                RoadBlockerEntry,
                "WAITING OFFSCREEN");
            ResetBlocker(
                _tripBlocker,
                _tripBlockerSpriteActor,
                TripBlockerStandby,
                "WAITING BY RUNNER ROUTE");
            _tripBlocker.gameObject.SetActive(false);
            _tripBlockerStaging = false;
            _tripBlockerReady = false;
            _activeBlocker = null;
            _roadBlockerLeaving = false;
            _roadBlockerRetired = false;
            _roadBlockerLeavingRight = false;
            _blockerStandPoint = Vector3.zero;

            foreach (var walker in _ambientWalkers)
            {
                walker.YieldDelay = 0f;
                walker.BlockedDuration = 0f;
                walker.LastSceneElapsed = 0f;
            }

            SetFlow(FlowState.Observe);
            _hud.SetClock(DisplayDuration);
            _hud.SetStars(0);
            _hud.SetInterceptProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _hud.HideJobReport();
            _timelineDebug.SetTime(0f);
            UpdateTimeline();
            UpdateTrafficIncident();
            UpdateAmbientLife();
            ApplyWorldDepthSorting();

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
            _riderOperative.PulseMarker();
            _runnerOperative.PulseMarker();
            SetFlow(FlowState.Observe);
        }

        private void SetDebugPlaybackSpeed(float speed)
        {
            Time.timeScale = _introActive ? 0f : speed;
        }

        private void HandlePassiveMiss()
        {
            // Passive Missed is recorded only after the target's authored
            // presence is over. While the target is active, the shared focus
            // action stays available and the live phone/attention cues decide
            // Success, No Phone, or Caught at contact.
        }

        private void PrepareSegmentWorld()
        {
            var selectedSegmentIndex =
                _selectedCandidate?.ScenarioId is ScenarioCandidateId id
                    ? PhoneSnatchScene4Scenario.Definition(id).SegmentIndex
                    : -1;
            var preserveSelection = _selectedCandidate != null &&
                ShouldPreserveSelectionAtSegmentStart(
                    _selectedCandidate.IsAmbient,
                    selectedSegmentIndex,
                    _sceneFlow.SegmentIndex,
                    _selectedCandidate.Active,
                    _selectedCandidate.Secured,
                    _selectedCandidate.Missed);
            if (!preserveSelection)
            {
                ClearSelection();
            }
            _reactionTarget = null;
            _activeBlocker = null;
            if (_sceneFlow.SegmentIndex == 1)
            {
                if (!_roadBlockerRetired)
                {
                    _roadBlocker.gameObject.SetActive(true);
                }
                _tripBlocker.gameObject.SetActive(false);
                _tripBlockerStaging = false;
                _tripBlockerReady = false;
                _riderOperative.Visible = true;
                _riderOperative.SetAction("PATROLLING ROAD");
            }
            else if (_sceneFlow.SegmentIndex == 2)
            {
                // The upper-pavement npc-15 placement was removed. Segment 3
                // now reads as the runner simply escaping the witness rather
                // than introducing a second visible accomplice.
                _tripBlocker.gameObject.SetActive(false);
                _tripBlockerStaging = false;
                _tripBlockerReady = false;
                _riderOperative.Visible = true;
                _riderOperative.SetAction("PATROLLING ROAD");
            }
            if (!IsAgentBusy())
            {
                SetFlow(preserveSelection
                    ? FlowState.Focus
                    : FlowState.Observe);
            }
        }

        private void SeekToTime(float seconds)
        {
            ResetState(false);
            _sceneFlow.SeekAuthoredTime(seconds);
            _sceneElapsed = _sceneFlow.SceneElapsed;
            PlaceAgentsForTime(_sceneElapsed);
            UpdateTimeline();
            UpdateTrafficIncident();
            UpdateAmbientLife();
            UpdateReactions();
            ApplyWorldDepthSorting();
            _hud.SetClock(Mathf.Max(0f, DisplayDuration - _sceneElapsed));
            _timelineDebug.SetTime(_sceneElapsed);
            if (_sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Complete)
            {
                EndScene();
                return;
            }
            ShowFeedback(
                $"DEBUG TIME  {Clock(_sceneElapsed)}",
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

            var flowUpdate = _sceneFlow.Tick(
                Time.deltaTime,
                IsWorldReadyForFlowAdvance(),
                _flow == FlowState.Intercepting ||
                _flow == FlowState.Snatching);
            _sceneElapsed = _sceneFlow.SceneElapsed;
            if (flowUpdate.PassiveMissed)
            {
                HandlePassiveMiss();
                RefreshActionHud();
            }
            if (flowUpdate.SegmentStarted)
            {
                PrepareSegmentWorld();
            }

            UpdateTimeline();
            UpdateTrafficIncident();
            UpdateAmbientLife();
            UpdateAgents();
            UpdateReactions();
            ApplyWorldDepthSorting();
            _hud.SetClock(Mathf.Max(0f, DisplayDuration - _sceneElapsed));
            _timelineDebug.SetTime(_sceneElapsed);

            if (_feedbackUntil > 0f && _sceneElapsed >= _feedbackUntil)
            {
                _feedbackUntil = 0f;
                _hud.SetFeedback(string.Empty, Color.white);
            }

            if (ShouldCompleteAfterAftermath(
                    _stars,
                    _sceneFlow.SegmentIndex,
                    IsWorldReadyForFlowAdvance(),
                    _flow))
            {
                EndScene();
                return;
            }

            if (CanSelectNextCandidate(
                    IsAgentBusy(),
                    _activeTarget?.Secured == true) &&
                Mouse.current != null)
            {
                UpdateSelectionInput();
            }

            if (!flowUpdate.Completed)
            {
                return;
            }

            EndScene();
        }

        private bool IsWorldReadyForFlowAdvance()
        {
            if (IsAgentBusy())
            {
                return false;
            }

            foreach (var target in _targets)
            {
                if (target.Secured &&
                    target.Reaction != ReactionState.Complete)
                {
                    return false;
                }
            }

            return true;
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
                SetSpriteNamesVisible(!_spriteNamesVisible);
                _timelineDebug.Toggle();
            }

#if UNITY_EDITOR
            if (Keyboard.current.f8Key.wasPressedThisFrame)
            {
                PreviewEnding();
                return;
            }
#endif

            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(PhoneSnatchScene4Scenario.DebugSeekTime(0));
            }
            else if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(PhoneSnatchScene4Scenario.DebugSeekTime(1));
            }
            else if (Keyboard.current.f7Key.wasPressedThisFrame)
            {
                SeekToTime(PhoneSnatchScene4Scenario.DebugSeekTime(2));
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
                if (_flow == FlowState.Intercepting)
                {
                    Abort();
                }
                else
                {
                    CancelSelection();
                }
            }
        }

        private void UpdateTimeline()
        {
            foreach (var candidate in _candidates)
            {
                if (!candidate.ScenarioId.HasValue)
                {
                    continue;
                }

                UpdateScenarioCandidate(candidate);
                ApplyCandidateVisuals(candidate);
            }

            if (_selectedCandidate != null &&
                (!_selectedCandidate.Active ||
                 _selectedCandidate.Secured ||
                 _selectedCandidate.Missed))
            {
                var agentBusy = IsAgentBusy();
                ClearSelection();
                if (agentBusy)
                {
                    RefreshActionHud();
                }
                else
                {
                    SetFlow(FlowState.Observe);
                }
            }

        }

        private void UpdateTrafficIncident()
        {
            if (_trafficIncident == null)
            {
                return;
            }

            var active =
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment &&
                _sceneFlow.SegmentIndex == 2 &&
                _sceneFlow.SegmentElapsed >=
                    PhoneSnatchScene4Scenario.Segment3IncidentApproachStart;
            _trafficIncident.SetActive(active);
            if (!active)
            {
                return;
            }

            var localTime = _sceneFlow.SegmentElapsed;
            var impactTime =
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime;
            _incidentCarA.transform.localPosition =
                PhoneSnatchScene4TrafficGeometry.CarAPosition(localTime);
            _incidentCarB.transform.localPosition =
                PhoneSnatchScene4TrafficGeometry.CarBPosition(localTime);
            // Direction and crash rotation are authored into the runtime art.
            // Keeping the roots unrotated avoids doubling the crash tilt.
            _incidentCarA.transform.localRotation = Quaternion.identity;
            _incidentCarB.transform.localRotation = Quaternion.identity;
            _incidentCarASprite.SetPresentation(localTime, impactTime);
            _incidentCarBSprite.SetPresentation(localTime, impactTime);
            _audio?.UpdateTrafficIncident(active, localTime, impactTime);
        }

        private void UpdateScenarioCandidate(CandidateSlot candidate)
        {
            var definition = PhoneSnatchScene4Scenario.Definition(
                candidate.ScenarioId.Value);
            if (candidate.IsTrueTarget && candidate.Secured)
            {
                KeepReactionVisible(candidate);
                return;
            }

            var frame = PhoneSnatchScene4Scenario.Evaluate(
                candidate.ScenarioId.Value,
                _sceneFlow.SegmentIndex,
                _sceneFlow.SegmentElapsed,
                _sceneFlow.Phase,
                _sceneFlow.TransitionElapsed);
            if (!frame.Active)
            {
                SetInactive(candidate);
                return;
            }

            SetCandidate(
                candidate,
                frame.Position,
                frame.Stage,
                frame.PhoneInHand,
                frame.DefaultAction);
        }

        private void SetCandidate(
            CandidateSlot candidate,
            Vector3 position,
            CandidateStage stage,
            bool phoneInHand,
            string defaultAction,
            Vector2? authoredTravelDirection = null)
        {
            var wasActive = candidate.Active &&
                candidate.Person.gameObject.activeSelf;
            var previousPosition = candidate.Person.transform.position;
            if (wasActive)
            {
                var maxDistance = candidate.IsAmbient
                    ? PhoneSnatchScene4MovementTiming.PedestrianSpeed *
                      Time.deltaTime
                    : Vector3.Distance(previousPosition, position);
                position = PrototypeMovementModule.StepHorizontalFirst(
                    previousPosition,
                    position,
                    maxDistance);
            }
            candidate.Active = true;
            candidate.Stage = candidate.Missed ? CandidateStage.Departing : stage;
            candidate.PhoneInHand = !candidate.Secured && phoneInHand;
            candidate.Person.gameObject.SetActive(true);
            candidate.Person.transform.position = position;
            candidate.Person.transform.rotation = Quaternion.identity;
            SetPersonLabelRotation(candidate.Person, Quaternion.identity);
            candidate.Person.SetPhoneAttachmentVisible(true);

            var focusDirection = candidate.IsAmbient
                ? candidate.AmbientFocusDirection
                : ScenarioDefaultFacing(
                    candidate.ScenarioId,
                    defaultAction);
            var motionSignal = ResolveAmbientMotionSignal(
                candidate.SpriteActor?.SpriteId,
                Vector3.Distance(position, previousPosition) > 0.001f,
                authoredTravelDirection.HasValue);
            var walking = motionSignal ==
                PhoneSnatchScene4NpcMotionSignal.Walking;
            var travelDirection = authoredTravelDirection ?? CardinalDirection(
                position - previousPosition,
                focusDirection);
            var facing = NpcOrientationPolicy.ResolveFacing(
                walking
                    ? DistractionMovementPolicy.ContinueAndFaceTravel
                    : DistractionMovementPolicy.StopAndFaceFocus,
                travelDirection,
                focusDirection,
                candidate.Person.Facing);
            candidate.Person.SetFacing(facing);
            var incidentCrowdStopped = IsIncidentCrowdStopped(candidate);
            if (incidentCrowdStopped)
            {
                facing = Vector2.down;
                walking = false;
                candidate.Person.SetFacing(facing, true);
            }
            if (!UsesScenarioSpriteAction(candidate))
            {
                candidate.SpriteActor?.SetMotion(facing, walking);
            }
            ApplyScenarioCandidateSpriteAction(candidate);
            candidate.Person.SetActionLabel(
                candidate.Missed
                    ? "ALERT / MISSED"
                    : candidate.Stage switch
                    {
                        CandidateStage.Narrowing => candidate == _target3
                            ? candidate.PhoneInHand
                                ? "FILMING CRASH / ATTENTION NARROWING"
                                : "WATCHING CRASH / TAKING PHONE OUT"
                            : candidate == _target2
                                ? "WALKING / TAKING PHONE OUT"
                            : candidate == _recurringPhoneAlert &&
                              _sceneFlow.SegmentIndex == 2
                                ? "STEPPING TOWARD CRASH"
                                : "TAKING PHONE OUT",
                        CandidateStage.Open => candidate == _target3 &&
                            _sceneFlow.SegmentIndex == 2 &&
                            _sceneFlow.SegmentElapsed <
                                PhoneSnatchScene4Scenario.Segment(2).FirstWindowEnd
                                ? "WATCHING CRASH / PHONE IN HAND"
                                : candidate.PhoneInHand
                                ? "USING PHONE / DISTRACTED"
                                : defaultAction,
                        CandidateStage.Recovering => candidate == _target3
                            ? "CHECKING TRAFFIC / PHONE IN HAND"
                            : candidate == _target2
                                ? "WALKING / PUTTING PHONE AWAY"
                                : candidate == _recurringPhoneAlert &&
                                  _sceneFlow.SegmentIndex == 2
                                    ? "WATCHING CRASH / LOOKING UP"
                                    : "ATTENTION RETURNING",
                        CandidateStage.Departing => "LEAVING",
                        _ => defaultAction
                    });
        }

        private void ApplyScenarioCandidateSpriteAction(
            CandidateSlot candidate)
        {
            if (candidate.SpriteActor == null || candidate.Secured)
            {
                return;
            }

            if (IsPhoneAlertShockActive(candidate))
            {
                candidate.SpriteActor.PlayAction(
                    PhoneAlertShockAction,
                    "Action",
                    Vector2.down,
                    true);
                return;
            }

            if (IsDistractedShockActive(candidate))
            {
                candidate.SpriteActor.PlayAction(
                    DistractedShockAction,
                    "Loop",
                    Vector2.down,
                    true);
                return;
            }

            if (candidate == _target1 && candidate.PhoneInHand)
            {
                candidate.SpriteActor.PlayAction(
                    Target1PhoneAction,
                    "Loop",
                    Vector2.down,
                    true);
                return;
            }

            if (candidate == _target3)
            {
                if (IsTarget3CrashShockActive())
                {
                    candidate.SpriteActor.PlayAction(
                        Target3ShockAction,
                        "Reaction",
                        Vector2.down,
                        true);
                }
                else if (IsTarget3PhonePresentationActive())
                {
                    candidate.SpriteActor.ShowActionFrame(
                        Target3PhoneAction,
                        "Action",
                        Vector2.down,
                        Target3PhonePresentationFrame());
                }
                return;
            }

            if (candidate != _target2)
            {
                return;
            }

            var targetTwoTime = Target2PresentationTime();
            if (candidate.Stage == CandidateStage.Narrowing &&
                PhoneSnatchScene4Scenario.Target2PhoneRaiseIsActive(
                    targetTwoTime))
            {
                candidate.SpriteActor.PlayAction(
                    Target2PhoneAction,
                    "Start",
                    Vector2.left,
                    false);
                return;
            }

            if (PhoneSnatchScene4Scenario.Target2PhoneStowIsActive(
                    targetTwoTime))
            {
                candidate.SpriteActor.ShowActionFrame(
                    Target2PhoneAction,
                    "Start",
                    Vector2.left,
                    PhoneSnatchScene4Scenario.Target2PhoneStowFrame(
                        targetTwoTime));
                return;
            }

            if (candidate.PhoneInHand &&
                (candidate.Stage == CandidateStage.Narrowing ||
                 candidate.Stage == CandidateStage.Open ||
                 candidate.Stage == CandidateStage.Recovering))
            {
                if (PhoneSnatchScene4Scenario.Target2IsWalking(
                        targetTwoTime))
                {
                    candidate.SpriteActor.PlayAction(
                        Target2PhoneAction,
                        "Loop",
                        Vector2.left,
                        true);
                }
                else
                {
                    candidate.SpriteActor.ShowActionFrame(
                        Target2PhoneAction,
                        "Start",
                        Vector2.left,
                        PhoneSnatchScene4Scenario.Target2PhoneReadyFrame);
                }
            }
        }

        private bool UsesScenarioSpriteAction(CandidateSlot candidate)
        {
            var targetOnePhonePose = candidate == _target1 &&
                !candidate.Secured &&
                candidate.PhoneInHand;
            var targetTwoPhoneAction = candidate == _target2 &&
                !candidate.Secured &&
                (candidate.Stage == CandidateStage.Narrowing &&
                 PhoneSnatchScene4Scenario.Target2PhoneRaiseIsActive(
                     Target2PresentationTime()) ||
                 PhoneSnatchScene4Scenario.Target2PhoneStowIsActive(
                     Target2PresentationTime()) ||
                 candidate.PhoneInHand &&
                 (candidate.Stage == CandidateStage.Narrowing ||
                  candidate.Stage == CandidateStage.Open ||
                  candidate.Stage == CandidateStage.Recovering));
            var targetThreePhoneAction = candidate == _target3 &&
                !candidate.Secured &&
                (IsTarget3CrashShockActive() ||
                 IsTarget3PhonePresentationActive());
            return targetOnePhonePose ||
                   targetTwoPhoneAction ||
                   targetThreePhoneAction ||
                   IsPhoneAlertShockActive(candidate) ||
                   IsDistractedShockActive(candidate);
        }

        private float Target2PresentationTime() =>
            _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
            _sceneFlow.SegmentIndex == 0
                ? _sceneFlow.TransitionElapsed -
                  PhoneSnatchScene4FlowOrchestrator.TransitionDuration
                : _sceneFlow.SegmentElapsed;

        private bool IsTarget3PhonePresentationActive() =>
            _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment &&
            _sceneFlow.SegmentIndex == 2 &&
            _sceneFlow.SegmentElapsed >=
                PhoneSnatchScene4Scenario.Segment3TargetPhoneRaiseStart &&
            _sceneFlow.SegmentElapsed <
                PhoneSnatchScene4Scenario.Segment(2).RecoveryEnd;

        private bool IsTarget3CrashShockActive() =>
            _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment &&
            _sceneFlow.SegmentIndex == 2 &&
            _sceneFlow.SegmentElapsed >=
                PhoneSnatchScene4Scenario.Segment3IncidentWitnessStopTime &&
            _sceneFlow.SegmentElapsed <
                PhoneSnatchScene4Scenario.Segment3TargetPhoneRaiseStart;

        private int Target3PhonePresentationFrame()
        {
            return PhoneSnatchScene4Scenario.Target3PhonePresentationFrame(
                _sceneFlow.SegmentElapsed);
        }

        private bool IsTarget2PhoneTransitionPresentationActive()
        {
            var time = Target2PresentationTime();
            return PhoneSnatchScene4Scenario.Target2PhoneRaiseIsActive(time) ||
                   PhoneSnatchScene4Scenario.Target2PhoneStowIsActive(time);
        }

        private bool IsIncidentCrowdStopped(CandidateSlot candidate) =>
            _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment &&
            _sceneFlow.SegmentIndex == 2 &&
            _sceneFlow.SegmentElapsed >=
                PhoneSnatchScene4Scenario.Segment3IncidentWitnessStopTime &&
            _sceneFlow.SegmentElapsed <
                PhoneSnatchScene4Scenario.Segment3IncidentCrowdEnd &&
            (candidate == _target3 ||
             candidate == _recurringPhoneAlert ||
             candidate == _recurringDistractedNoPhone);

        private bool IsPhoneAlertShockActive(CandidateSlot candidate) =>
            candidate == _recurringPhoneAlert &&
            IsIncidentCrowdStopped(candidate);

        private bool IsDistractedShockActive(CandidateSlot candidate) =>
            candidate == _recurringDistractedNoPhone &&
            IsIncidentCrowdStopped(candidate);

        internal static Vector2 ScenarioDefaultFacing(
            ScenarioCandidateId? scenarioId,
            string defaultAction)
        {
            if (scenarioId == ScenarioCandidateId.Target2)
            {
                return Vector2.left;
            }
            if (scenarioId != ScenarioCandidateId.RecurringPhoneAlert)
            {
                return Vector2.down;
            }

            return defaultAction.StartsWith("LEAVING CRASH")
                ? Vector2.left
                : defaultAction.Contains("CRASH")
                    ? Vector2.down
                    : Vector2.right;
        }

        private void SetInactive(CandidateSlot candidate)
        {
            candidate.Active = false;
            candidate.Stage = CandidateStage.Hidden;
            candidate.PhoneInHand = false;
            candidate.AttentionInitialized = false;
            candidate.Person.gameObject.SetActive(false);
        }

        private void KeepReactionVisible(CandidateSlot candidate)
        {
            if (candidate.Reaction == ReactionState.Complete)
            {
                SuppressCandidatePhone(candidate);
                SetInactive(candidate);
                return;
            }

            candidate.Active = true;
            candidate.Person.gameObject.SetActive(true);
            SuppressCandidatePhone(candidate);
        }

        private void ApplyCandidateVisuals(CandidateSlot candidate)
        {
            if (!candidate.Active)
            {
                return;
            }
            if (candidate.Secured)
            {
                SuppressCandidatePhone(candidate);
                return;
            }

            var usesSpritePhone =
                candidate.SpriteActor != null &&
                candidate.SpriteActor.SupportsPhone;
            var transitionPhonePresentation =
                candidate == _target2 &&
                IsTarget2PhoneTransitionPresentationActive() ||
                candidate == _target3 &&
                IsTarget3PhonePresentationActive() &&
                Target3PhonePresentationFrame() >=
                    PhoneSnatchScene4Scenario.Segment3TargetPhoneRevealFrame;
            candidate.Person.SetPhoneExposed(
                (candidate.PhoneInHand || transitionPhonePresentation) &&
                usesSpritePhone);
            candidate.Person.SetCarryingPhone(
                candidate.PhoneInHand && !usesSpritePhone);
            candidate.Person.SetAngry(candidate.Missed);
            var attentionDirection = candidate.IsAmbient
                ? candidate.AmbientFocusDirection
                : candidate == _target2
                    ? Vector2.left
                    : Vector2.down;
            var immediate = !candidate.AttentionInitialized;

            switch (candidate.Stage)
            {
                case CandidateStage.Narrowing:
                    candidate.Person.SetAttention(
                        true,
                        attentionDirection,
                        immediate);
                    break;
                case CandidateStage.Open:
                    candidate.Person.SetAttention(
                        true,
                        attentionDirection,
                        immediate);
                    break;
                case CandidateStage.Recovering:
                    candidate.Person.SetAttention(
                        false,
                        attentionDirection,
                        immediate);
                    break;
                default:
                    candidate.Person.SetAttention(
                        false,
                        attentionDirection,
                        immediate);
                    break;
            }
            candidate.AttentionInitialized = true;

            var inspected =
                candidate == _selectedCandidate ||
                candidate == _activeTarget && _flow == FlowState.Intercepting;
            candidate.Person.SetAwarenessVisible(inspected);
        }

        private static void SuppressCandidatePhone(CandidateSlot candidate)
        {
            candidate.PhoneInHand = false;
            candidate.Person.SetCarryingPhone(false);
            candidate.Person.SetPhoneExposed(false);
            candidate.Person.SetPhoneAttachmentVisible(false);
        }

        private void UpdateAgents()
        {
            var activeBusy = IsAgentBusy();
            if (!activeBusy || _activeAgent != AgentKind.Rider)
            {
                UpdateRiderPatrol();
            }
            if (!activeBusy || _activeAgent != AgentKind.Runner)
            {
                UpdateRunnerPatrol();
            }
            UpdateCrewStaging();

            switch (_flow)
            {
                case FlowState.Intercepting:
                    UpdateIntercept();
                    break;
                case FlowState.Snatching:
                    UpdateSnatching();
                    break;
                case FlowState.Returning:
                    UpdateReturning();
                    break;
                case FlowState.Escaping:
                    UpdateEscaping();
                    break;
                case FlowState.Respawning:
                    UpdateRespawning();
                    break;
            }
        }

        private void UpdateCrewStaging()
        {
            _tripBlocker.gameObject.SetActive(false);

            if (!_roadBlockerRetired &&
                !_roadBlockerLeaving &&
                _activeBlocker != _roadBlocker &&
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 0)
            {
                MovePersonCardinalAvoidingNpc(
                    _roadBlocker,
                    RoadBlockerStandby,
                    BlockerSpeed * Time.deltaTime,
                    _roadBlockerSpriteActor);
                _roadBlocker.SetActionLabel("ENTERING FROM LEFT");
                return;
            }

            if (!_roadBlockerRetired &&
                !_roadBlockerLeaving &&
                _activeBlocker != _roadBlocker &&
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment &&
                _sceneFlow.SegmentIndex == 1)
            {
                var lookoutPosition = RoadBlockerLookoutPosition(
                    _sceneFlow.SegmentElapsed);
                MovePersonCardinal(
                    _roadBlocker,
                    lookoutPosition,
                    BlockerSpeed * Time.deltaTime,
                    _roadBlockerSpriteActor);
                var movingToLookout = RoadBlockerLookoutIsMoving(
                    _sceneFlow.SegmentElapsed);
                _roadBlocker.SetActionLabel(
                    movingToLookout
                        ? "WALKING TO LOOKOUT"
                        : "WAITING AT LOOKOUT");
                if (!movingToLookout)
                {
                    HoldRoadBlockerLookoutSouthAnchor();
                }
                return;
            }

            if (!_roadBlockerRetired &&
                !_roadBlockerLeaving &&
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1)
            {
                BeginRoadBlockerDeparture(
                    _roadBlocker.transform.position.x >= 0f);
            }

            if (!_roadBlockerLeaving)
            {
                return;
            }
            var departureWaypoint = RoadBlockerDepartureWaypoint(
                _roadBlocker.transform.position,
                _roadBlockerLeavingRight);
            MovePersonCardinalAvoidingNpc(
                _roadBlocker,
                departureWaypoint,
                BlockerSpeed * Time.deltaTime,
                _roadBlockerSpriteActor,
                // Once the accomplice has caused the fall it is already
                // moving away from target 2. Let that separating movement
                // resolve the contact instead of repeatedly blocking it.
                _target2);
            _roadBlocker.SetActionLabel("LEAVING AFTER BLOCK");
            if (_roadBlockerLeavingRight
                    ? _roadBlocker.transform.position.x < 10.6f
                    : _roadBlocker.transform.position.x > -10.6f)
            {
                return;
            }

            _roadBlocker.gameObject.SetActive(false);
            _roadBlockerLeaving = false;
            _roadBlockerRetired = true;
            _roadBlockerLeavingRight = false;
            if (_activeBlocker == _roadBlocker)
            {
                _activeBlocker = null;
            }
        }

        internal static Vector3 RoadBlockerDepartureWaypoint(
            Vector3 current,
            bool leaveRight)
        {
            // Leave horizontally from the actual trip-contact lane. The old
            // 0.12-unit South clearance leg lasted only one or two animation
            // frames, then immediately switched to West/East and reset the
            // walk clip. Depending on contact timing that looked intermittent.
            return new Vector3(
                leaveRight ? 11.2f : -11.2f,
                current.y,
                0f);
        }

        internal static Vector3 RoadBlockerLookoutPosition(
            float segmentElapsed)
        {
            var walkingElapsed = Mathf.Max(
                0f,
                segmentElapsed - RoadBlockerLookoutPauseDuration);
            return PrototypeMovementModule.StepRouteSegment(
                RoadBlockerStaging,
                RoadBlockerLookout,
                walkingElapsed * BlockerSpeed);
        }

        internal static bool RoadBlockerLookoutIsMoving(
            float segmentElapsed)
        {
            if (segmentElapsed <= RoadBlockerLookoutPauseDuration)
            {
                return false;
            }

            return RoadBlockerLookoutPosition(segmentElapsed) !=
                   RoadBlockerLookout;
        }

        private void HoldRoadBlockerLookoutSouthAnchor()
        {
            _roadBlocker.SetFacing(Vector2.down, true);
            _roadBlockerSpriteActor?.SetMotion(
                Vector2.down,
                false,
                true);
            _roadBlocker.SetActionLabel("WAITING AT LEFT EDGE");
        }

        private void UpdateTripBlockerStaging()
        {
            var transitionIntoSegmentThree =
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1;
            var inSegmentThree =
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment &&
                _sceneFlow.SegmentIndex == 2;
            if ((!transitionIntoSegmentThree && !inSegmentThree) ||
                _activeBlocker == _tripBlocker)
            {
                return;
            }

            if (!_tripBlockerStaging)
            {
                _tripBlockerStaging = true;
                _tripBlockerReady = false;
                _tripBlocker.gameObject.SetActive(true);
                _tripBlocker.transform.position = TripBlockerEntry;
                _tripBlocker.transform.rotation = Quaternion.identity;
                _tripBlocker.SetFacing(Vector2.right, true);
                _tripBlockerSpriteActor?.SetMotion(
                    Vector2.right,
                    true,
                    true);
            }

            if (_tripBlockerReady)
            {
                return;
            }

            MovePersonCardinalAvoidingNpc(
                _tripBlocker,
                TripBlockerStandby,
                BlockerSpeed * Time.deltaTime,
                _tripBlockerSpriteActor);
            _tripBlocker.SetActionLabel("WALKING INTO RUNNER ROUTE");
            if (Vector3.Distance(
                    _tripBlocker.transform.position,
                    TripBlockerStandby) > 0.02f)
            {
                return;
            }

            _tripBlocker.transform.position = TripBlockerStandby;
            _tripBlocker.SetFacing(Vector2.down, true);
            _tripBlockerSpriteActor?.SetMotion(
                Vector2.down,
                false,
                true);
            _tripBlocker.SetActionLabel("WAITING BY RUNNER ROUTE");
            _tripBlockerReady = true;
        }

        private void UpdateRiderPatrol()
        {
            if (!_riderOperative.Visible)
            {
                return;
            }

            var previous = _riderOperative.Position;
            var previousMovingRight = _riderMovingRight;
            var position = CurrentRiderPatrolPosition(out var movingRight);
            _riderOperative.Position = position;
            _riderMovingRight = movingRight;
            _riderPatrolUpper = position.y > 0f;
            _riderCompletedOutwardLeg = !movingRight;

            var facing = movingRight ? Vector2.right : Vector2.left;
            if (previousMovingRight != movingRight)
            {
                // Face only at a real horizontal turn. Calling Face every
                // frame stops the rider clip before SetMotion starts it again.
                _riderOperative.Face(facing, true);
            }
            _riderSpriteActor.SetMotion(
                facing,
                (position - previous).sqrMagnitude > 0.000001f);

            if (TryTarget2SecondWindowRiderGuard(
                    _sceneElapsed,
                    out _,
                    out _))
            {
                _riderOperative.SetAction(
                    "PATROLLING NEAR TARGET 2 WINDOW");
            }
            else if (IsTrafficAvoidanceRiderPatrolTime(
                         CurrentTrafficAvoidanceTimelineTime()))
            {
                _riderOperative.SetAction(
                    position.y < 0f
                        ? "PATROLLING CLEAR OF INCIDENT"
                        : "CHANGING TO CLEAR LANE");
            }
            else
            {
                _riderOperative.SetAction(
                    _riderPatrolUpper
                        ? "PATROLLING UPPER ROAD"
                        : "PATROLLING LOWER ROAD");
            }
        }

        private void UpdateRunnerPatrol()
        {
            if (!_runnerOperative.Visible)
            {
                return;
            }

            if (_runnerEntering)
            {
                var previousEntry = _runnerOperative.Position;
                var proposedEntry = PrototypeMovementModule.StepHorizontalFirst(
                    previousEntry,
                    RunnerHome,
                    RunnerPatrolSpeed * Time.deltaTime);
                _runnerOperative.Position = proposedEntry;
                var entryMovement =
                    _runnerOperative.Position - previousEntry;
                _runnerOperative.Face(Vector2.right, true);
                _runnerSpriteActor.SetMotion(
                    Vector2.right,
                    entryMovement.sqrMagnitude > 0.000001f);
                _runnerOperative.SetAction("ENTERING FROM LEFT");
                if (Vector3.Distance(
                        _runnerOperative.Position,
                        RunnerHome) <= 0.02f)
                {
                    _runnerOperative.Position = RunnerHome;
                    _runnerEntering = false;
                    _runnerMovingRight = true;
                    _runnerPauseUntil =
                        _sceneElapsed + RunnerEndpointPauseDuration;
                    _runnerOperative.Face(Vector2.down, true);
                    _runnerSpriteActor.SetMotion(Vector2.down, false, true);
                    _runnerOperative.SetAction("WATCHING PAVEMENT");
                }
                return;
            }

            if (_sceneElapsed < _runnerPauseUntil)
            {
                _runnerOperative.Face(Vector2.down, true);
                _runnerSpriteActor.SetMotion(Vector2.down, false);
                _runnerOperative.SetAction("WATCHING PAVEMENT");
                return;
            }

            var previous = _runnerOperative.Position;
            var destination = _runnerMovingRight
                ? RunnerPatrolEnd
                : RunnerHome;
            var proposed = PrototypeMovementModule.StepHorizontalFirst(
                previous,
                destination,
                RunnerPatrolSpeed * Time.deltaTime);
            _runnerOperative.Position = proposed;

            var movement = _runnerOperative.Position - previous;
            _runnerSpriteActor.SetMotion(
                _runnerMovingRight ? Vector2.right : Vector2.left,
                movement.sqrMagnitude > 0.000001f);
            if (movement.sqrMagnitude <= 0.000001f)
            {
                _runnerOperative.SetAction("YIELDING ON PAVEMENT");
                return;
            }

            _runnerOperative.SetAction("PACING PAVEMENT");
            if (Vector3.Distance(_runnerOperative.Position, destination) > 0.02f)
            {
                return;
            }

            _runnerOperative.Position = destination;
            _runnerMovingRight = !_runnerMovingRight;
            _runnerPauseUntil = _sceneElapsed + RunnerEndpointPauseDuration;
            _runnerOperative.Face(Vector2.down, true);
            _runnerSpriteActor.SetMotion(Vector2.down, false);
            _runnerOperative.SetAction("WATCHING PAVEMENT");
        }

        private void UpdateAmbientLife()
        {
            foreach (var walker in _ambientWalkers)
            {
                var deltaTime = Mathf.Max(
                    0f,
                    _sceneElapsed - walker.LastSceneElapsed);
                walker.LastSceneElapsed = _sceneElapsed;
                var authoredTime = Mathf.Max(
                    0f,
                    _sceneElapsed - walker.YieldDelay);
                var frame = PhoneSnatchScene4Scenario.EvaluateAmbient(
                    walker.DefinitionIndex,
                    authoredTime);
                if (!frame.Active)
                {
                    walker.BlockedDuration = 0f;
                    SetInactive(walker.Candidate);
                    continue;
                }

                var definition = PhoneSnatchScene4Scenario.Ambient(
                    walker.DefinitionIndex);
                var authoredTravelDirection =
                    UsesStableAmbientTravelPresentation(definition.SpriteId) &&
                    PhoneSnatchScene4Scenario.TryAmbientTravelDirection(
                        walker.DefinitionIndex,
                        authoredTime,
                        out var authoredDirection)
                        ? authoredDirection
                        : (Vector2?)null;

                if (walker.Candidate.Active &&
                    ShouldAmbientWalkerYield(
                        walker.Candidate,
                        frame.Position))
                {
                    walker.YieldDelay += deltaTime;
                    walker.BlockedDuration += deltaTime;
                    if (!walker.Candidate.Active)
                    {
                        SetInactive(walker.Candidate);
                        continue;
                    }

                    SetCandidate(
                        walker.Candidate,
                        walker.Candidate.Person.transform.position,
                        frame.Stage,
                        frame.PhoneInHand,
                        walker.BlockedDuration >= 1.5f
                            ? "GIVING WAY ON NARROW PAVEMENT"
                            : "WAITING FOR CLEAR FOOTPATH",
                        authoredTravelDirection);
                    ApplyCandidateVisuals(walker.Candidate);
                    continue;
                }

                walker.BlockedDuration = 0f;
                SetCandidate(
                    walker.Candidate,
                    frame.Position,
                    frame.Stage,
                    frame.PhoneInHand,
                    frame.DefaultAction,
                    authoredTravelDirection);
                ApplyCandidateVisuals(walker.Candidate);
            }
        }

        internal static bool ShouldUseSouthAnchorForAmbientPlacement(
            bool wasActive) =>
            !wasActive;

        internal static PhoneSnatchScene4NpcMotionSignal
            ResolveAmbientMotionSignal(
                string spriteId,
                bool movedThisFrame,
                bool authoredRouteMoving) =>
            // Reported Scene 4 identities keep their authored
            // side-facing walk through zero-delta rebuild/yield frames. Other
            // ambient identities retain the existing stop-and-focus policy.
            movedThisFrame ||
            authoredRouteMoving &&
            UsesStableAmbientTravelPresentation(spriteId)
                ? PhoneSnatchScene4NpcMotionSignal.Walking
                : PhoneSnatchScene4NpcMotionSignal.SoftStop;

        internal static bool UsesStableAmbientTravelPresentation(
            string spriteId) =>
            spriteId == "npc-10" ||
            spriteId == "npc-12" ||
            spriteId == "npc-23-jacket" ||
            spriteId == "npc-25-jacket";

        internal static float AmbientRouteTime(
            float sceneElapsed,
            float offset,
            float yieldDelay,
            float cycleDuration) =>
            Mathf.Repeat(
                Mathf.Max(0f, sceneElapsed + offset - yieldDelay),
                Mathf.Max(0.01f, cycleDuration));

        private bool ShouldAmbientWalkerYield(
            CandidateSlot walker,
            Vector3 proposedPosition)
        {
            foreach (var candidate in _candidates)
            {
                if (candidate == walker ||
                    !candidate.Active ||
                    !candidate.Person.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (!ShouldAmbientYieldToCandidate(candidate.IsAmbient))
                {
                    continue;
                }

                if (NpcFootAreasOverlap(
                        proposedPosition,
                        candidate.Person.transform.position))
                {
                    return true;
                }
            }

            return FootAreaOverlapsActiveAgent(proposedPosition, _runner) ||
                   FootAreaOverlapsActiveAgent(proposedPosition, _roadBlocker) ||
                   FootAreaOverlapsActiveAgent(proposedPosition, _tripBlocker);
        }

        internal static bool ShouldAmbientYieldToCandidate(
            bool candidateIsAmbient) =>
            !candidateIsAmbient;

        private bool CanNpcOccupy(
            TutorialGeometryPerson mover,
            Vector3 proposedPosition,
            CandidateSlot ignoredCandidate)
        {
            foreach (var candidate in _candidates)
            {
                if (candidate == ignoredCandidate ||
                    !candidate.Active ||
                    candidate.Person == mover ||
                    !candidate.Person.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (NpcFootAreasOverlap(
                        proposedPosition,
                        candidate.Person.transform.position))
                {
                    return false;
                }
            }

            if (mover != _roadBlocker &&
                FootAreaOverlapsActiveAgent(proposedPosition, _roadBlocker))
            {
                return false;
            }
            return mover == _tripBlocker ||
                   !FootAreaOverlapsActiveAgent(proposedPosition, _tripBlocker);
        }

        private static bool FootAreaOverlapsActiveAgent(
            Vector3 proposedPosition,
            TutorialGeometryPerson person) =>
            person != null &&
            person.gameObject.activeInHierarchy &&
            NpcFootAreasOverlap(proposedPosition, person.transform.position);

        internal static bool NpcFootAreasOverlap(
            Vector3 first,
            Vector3 second) =>
            PrototypeMovementModule.FootAreasOverlap(
                first,
                second,
                new Vector2(NpcFootAreaWidth, NpcFootAreaDepth));

        private void ApplyWorldDepthSorting()
        {
            foreach (var candidate in _candidates)
            {
                ApplyWorldDepthSorting(candidate.Person);
            }
            ApplyWorldDepthSorting(_runner);
            ApplyWorldDepthSorting(_roadBlocker);
            ApplyWorldDepthSorting(_tripBlocker);
            if (_riderOperative != null && _riderOperative.Visible)
            {
                _riderSpriteActor?.SetWorldSortingOrder(
                    WorldSortingOrderForBottomY(
                        _riderOperative.Position.y));
            }
        }

        internal static int WorldSortingOrderForBottomY(float bottomY) =>
            Scene3DepthSorting.FromBottomY(bottomY);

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

        private static void ResetBlocker(
            TutorialGeometryPerson blocker,
            Scene3SpriteActor spriteActor,
            Vector3 position,
            string action)
        {
            blocker.gameObject.SetActive(true);
            blocker.transform.position = position;
            blocker.transform.rotation = Quaternion.identity;
            blocker.SetFacing(Vector2.left, true);
            blocker.SetActionLabel(action);
            spriteActor?.SetMotion(Vector2.left, false, true);
        }

        private void UpdateIntercept()
        {
            if (_activeTarget == null || !_activeTarget.Active)
            {
                ResolveFailure(
                    FinalResolution.Missed,
                    TheftAttemptFeedback.TooLateToSteal);
                return;
            }

            var contact = ContactPoint(_activeTarget);
            var interceptSpeed = _activeAgent == AgentKind.Rider
                ? RiderInterceptSpeed
                : RunnerInterceptSpeed;
            var movement = interceptSpeed * Time.deltaTime;

            if (movement > 0f)
            {
                MoveActiveOperativeTowards(contact, movement);
            }
            var remaining = Vector3.Distance(_activeOperative.Position, contact);
            var interceptProgress = InterceptProgressForDistance(
                _interceptStartDistance,
                remaining);
            _hud.SetInterceptProgress(interceptProgress);
            var targetDirection = contact - _activeOperative.Position;
            if (_activeAgent == AgentKind.Rider)
            {
                _riderSpriteActor.SetSnatchProgress(
                    targetDirection,
                    interceptProgress);
            }
            else if (ShouldUseLegacyRunnerStealPreview(
                         _activeTarget != null &&
                         _activeTarget == _target3 &&
                         UsesTarget3SnatchRunSequence(
                             _sceneFlow.SegmentIndex,
                             _activeAgent)))
            {
                _runnerSpriteActor.SetThiefStealProgress(
                    targetDirection,
                    interceptProgress);
            }
            var atContact = remaining <= ContactResolutionDistance;
            switch (EvaluateInterceptOutcome(
                        _activeTarget.PhoneInHand,
                        _activeTarget.Person.CurrentAttentionPhase,
                        atContact))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    break;
                case TheftWindowResult.NoPhone:
                    ResolveEmptyHanded();
                    break;
                case TheftWindowResult.Caught:
                    ResolveFailure(
                        FinalResolution.Caught,
                        atContact
                            ? "CAUGHT — the target was alert at contact."
                            : "CAUGHT — the target noticed the snatcher reaching.");
                    break;
            }
        }

        private void UpdateSnatching()
        {
            _snatchElapsed = Mathf.Min(
                Scene3SpriteActor.ThiefScene4SnatchDuration,
                _snatchElapsed + Time.deltaTime);
            var frameIndex =
                Scene3SpriteActor.ThiefScene4SnatchFrameForElapsed(
                    _snatchElapsed);
            _runnerSpriteActor.SetThiefScene4SnatchEastProgress(
                _snatchElapsed /
                Scene3SpriteActor.ThiefScene4SnatchDuration);
            if (ShouldCommitTarget3Snatch(
                    frameIndex,
                    _snatchContactCommitted) &&
                CommitSuccessResolution())
            {
                _snatchContactCommitted = true;
            }
            if (_snatchElapsed <
                Scene3SpriteActor.ThiefScene4SnatchDuration)
            {
                return;
            }

            _runnerSpriteActor.PlayThiefScene4RunningWest();
            _audio?.StartRunnerEscape();
            _activeOperative.SetAction("PHONE TAKEN / RUNNING LEFT");
            SetFlow(FlowState.Escaping);
        }

        internal static float InterceptProgressForDistance(
            float startDistance,
            float remainingDistance)
        {
            return Mathf.InverseLerp(
                Mathf.Max(ContactResolutionDistance, startDistance),
                ContactResolutionDistance,
                remainingDistance);
        }

        internal static bool ShouldPreserveSelectionAtSegmentStart(
            int candidateSegmentIndex,
            int startingSegmentIndex,
            bool active,
            bool secured,
            bool missed) =>
            ShouldPreserveSelectionAtSegmentStart(
                false,
                candidateSegmentIndex,
                startingSegmentIndex,
                active,
                secured,
                missed);

        internal static bool ShouldPreserveSelectionAtSegmentStart(
            bool isAmbient,
            int candidateSegmentIndex,
            int startingSegmentIndex,
            bool active,
            bool secured,
            bool missed) =>
            (isAmbient || candidateSegmentIndex == startingSegmentIndex) &&
            active &&
            !secured &&
            !missed;

        internal static bool IsTheftAttentionPermissive(
            CandidateStage stage,
            bool fullyNarrowed,
            bool fullyAlert)
        {
            var phase = stage switch
            {
                CandidateStage.Narrowing or CandidateStage.Open =>
                    AttentionTransitionPolicy.ResolvePhase(
                        true,
                        fullyNarrowed,
                        fullyAlert),
                CandidateStage.Recovering =>
                    AttentionTransitionPolicy.ResolvePhase(
                        false,
                        fullyNarrowed,
                        fullyAlert),
                _ => AttentionPhase.Alert
            };
            return AttentionTransitionPolicy.IsTheftPermissive(phase);
        }

        internal static TheftWindowResult EvaluateInterceptOutcome(
            bool phoneInHand,
            AttentionPhase attentionPhase,
            bool atContact) =>
            TheftWindowEvaluator.Evaluate(
                phoneInHand,
                attentionPhase,
                atContact,
                atContact);

        internal static bool CanSelectNextCandidate(
            bool agentBusy,
            bool previousAttemptSecured) =>
            !agentBusy || previousAttemptSecured;

        internal static bool CanOperativeRespawn(
            float sceneElapsed,
            float respawnAt) =>
            sceneElapsed >= respawnAt;

        internal static bool CanBeginTheft(bool hasSelectedCandidate) =>
            CanBeginTheft(hasSelectedCandidate, false);

        internal static bool CanBeginTheft(
            bool hasSelectedCandidate,
            bool agentBusy) =>
            CanBeginTheft(hasSelectedCandidate, agentBusy, true);

        internal static bool CanBeginTheft(
            bool hasSelectedCandidate,
            bool agentBusy,
            bool scenarioAcceptsAction) =>
            hasSelectedCandidate && !agentBusy && scenarioAcceptsAction;

        internal static AgentKind OperativeForAction(
            PhoneSnatchScene4FlowPhase phase,
            int segmentIndex)
        {
            var actionSegment = phase ==
                    PhoneSnatchScene4FlowPhase.Transition
                ? Mathf.Min(
                    segmentIndex + 1,
                    PhoneSnatchScene4Scenario.SegmentCount - 1)
                : segmentIndex;
            return PhoneSnatchScene4Scenario.Segment(actionSegment).Operative;
        }

        internal static string SnatchButtonLabel(
            bool operativeReturning,
            AgentKind operative) =>
            operativeReturning
                ? operative == AgentKind.Rider
                    ? "RIDER RETURNING…"
                    : "RUNNER RETURNING…"
                : "SNATCH PHONE";

        internal static bool Target2TripContactReady(
            float reactionElapsed,
            Vector3 targetPosition,
            Vector3 blockerPosition) =>
            reactionElapsed >= Target2SurpriseLeadInDuration &&
            NpcFootAreasOverlap(targetPosition, blockerPosition);

        private void UpdateReturning()
        {
            var returnSpeed = _activeAgent == AgentKind.Rider
                ? RiderPatrolSpeed
                : ReturnSpeed;
            MoveActiveOperativeTowards(
                _returnDestination,
                returnSpeed * Time.deltaTime);
            if (Vector3.Distance(_activeOperative.Position, _returnDestination) > 0.04f)
            {
                return;
            }

            _activeOperative.Position = _returnDestination;
            _audio?.StopOperativeMovement();
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction(
                _activeAgent == AgentKind.Rider
                    ? "PATROLLING ROAD"
                    : "PACING PAVEMENT");
            if (_activeAgent == AgentKind.Rider)
            {
                RebaseRiderPatrol(
                    _riderOperative.Position,
                    _riderMovingRight);
            }
            _activeTarget = null;
            SetFlow(_selectedCandidate != null
                ? FlowState.Focus
                : FlowState.Observe);
            ShowFeedback("RETURNING TO ROUTE", WaitingColor, 1.5f);
        }

        private void UpdateEscaping()
        {
            var useTarget3RunningWest =
                _activeTarget == _target3 &&
                UsesTarget3SnatchRunSequence(
                    _sceneFlow.SegmentIndex,
                    _activeAgent);
            MoveActiveOperativeTowards(
                _escapeDestination,
                (_activeAgent == AgentKind.Rider
                    ? RiderEscapeSpeed
                    : RunnerEscapeSpeed) * Time.deltaTime,
                useTarget3RunningWest);
            if (Vector3.Distance(_activeOperative.Position, _escapeDestination) > 0.04f)
            {
                return;
            }

            _activeOperative.SetCarryingPhone(false);
            _audio?.StopOperativeMovement();
            if (_sceneFlow.SegmentIndex ==
                PhoneSnatchScene4Scenario.SegmentCount - 1)
            {
                _activeOperative.Visible = false;
                _activeTarget = null;
                SetFlow(_selectedCandidate != null
                    ? FlowState.Focus
                    : FlowState.Observe);
                return;
            }
            _respawnAt = _sceneElapsed + RespawnDelay;
            SetFlow(FlowState.Respawning);
        }

        private void UpdateRespawning()
        {
            if (!CanOperativeRespawn(_sceneElapsed, _respawnAt))
            {
                return;
            }

            if (_activeAgent == AgentKind.Rider)
            {
                _riderOperative.Visible = true;
                var escapedRight = _escapeDestination.x > 0f;
                if (escapedRight)
                {
                    _riderMovingRight = false;
                    _riderCompletedOutwardLeg = true;
                }
                else
                {
                    _riderPatrolUpper = !_riderPatrolUpper;
                    _riderMovingRight = true;
                    _riderCompletedOutwardLeg = false;
                }
                var laneY = _riderPatrolUpper
                    ? RiderRoadY
                    : RiderLowerRoadY;
                _riderOperative.Position = new Vector3(
                    escapedRight
                        ? PhoneSnatchScene4RiderGeometry.ExitX
                        : -PhoneSnatchScene4RiderGeometry.ExitX,
                    laneY,
                    0f);
                RebaseRiderPatrol(
                    _riderOperative.Position,
                    _riderMovingRight);
                _riderOperative.Face(
                    _riderMovingRight ? Vector2.right : Vector2.left,
                    true);
                _riderSpriteActor.SetMotion(
                    _riderMovingRight ? Vector2.right : Vector2.left,
                    true,
                    true);
                _riderOperative.SetAction("PATROLLING ROAD");
            }
            else
            {
                _runnerOperative.Visible = true;
                _runnerOperative.Position = RunnerRespawn;
                _runnerMovingRight = true;
                _runnerEntering = true;
                _runnerPauseUntil = 0f;
                _runnerOperative.Face(Vector2.right, true);
                _runnerSpriteActor.SetMotion(Vector2.right, true, true);
                _runnerOperative.SetAction("ENTERING FROM LEFT");
            }

            _activeTarget = null;
            SetFlow(_selectedCandidate != null
                ? FlowState.Focus
                : FlowState.Observe);
            ShowFeedback("RETURNING TO ROUTE", WaitingColor, 1.5f);
        }

        private void UpdateReactions()
        {
            foreach (var target in _targets)
            {
                if (!target.Secured)
                {
                    continue;
                }

                target.Person.SetAwarenessVisible(false);
                SuppressCandidatePhone(target);
                var stateElapsed = _sceneElapsed - target.ReactionAt;

                if (target.Reaction == ReactionState.Complete)
                {
                    target.Active = false;
                    target.Person.gameObject.SetActive(false);
                    continue;
                }

                if (target.Reaction == ReactionState.Crying)
                {
                    target.Person.transform.position = target.ReactionPosition;
                    if (stateElapsed <
                        PhoneSnatchScene4AftermathTiming.CryLeadInDuration)
                    {
                        target.Person.SetActionLabel("PHONE GONE / SHOCKED");
                        target.Tears.SetActive(false);
                        continue;
                    }

                    target.Person.SetActionLabel("PHONE GONE / CRYING");
                    var usingSpriteCry = target.SpriteActor?.PlayAction(
                        "CryingSouth",
                        "Loop",
                        Vector2.down,
                        true) == true;
                    target.Tears.SetActive(!usingSpriteCry);
                    if (stateElapsed >=
                        PhoneSnatchScene4AftermathTiming.CryLeadInDuration +
                        PhoneSnatchScene4AftermathTiming.CryHoldDuration)
                    {
                        BeginVictimDeparture(target, -1f);
                    }
                    continue;
                }

                if (target.Reaction == ReactionState.ShockCrying)
                {
                    target.Person.transform.position = target.ReactionPosition;
                    if (stateElapsed < Target3ShockDuration)
                    {
                        target.SpriteActor?.PlayAction(
                            Target3ShockAction,
                            "Reaction",
                            Vector2.down,
                            false);
                        target.Person.SetActionLabel("PHONE GONE / SHOCKED");
                        continue;
                    }

                    if (stateElapsed <
                        Target3ShockDuration + Target3CryDuration)
                    {
                        target.SpriteActor?.PlayAction(
                            Target3CryAction,
                            "Reaction",
                            Vector2.down,
                            false);
                        target.Person.SetActionLabel("PHONE GONE / CRYING");
                        continue;
                    }

                    BeginVictimDeparture(target, -1f);
                    continue;
                }

                if (target.Reaction == ReactionState.Falling)
                {
                    var progress = Mathf.InverseLerp(
                        0f,
                        Target2FallAnimationDuration,
                        stateElapsed);
                    target.Person.transform.position = Vector3.Lerp(
                        target.ReactionPosition,
                        target.ReactionDestination,
                        progress);
                    target.SpriteActor?.ShowActionFrame(
                        Target2ReactionAction,
                        "Action",
                        ReactionFacing(target),
                        Target2FallFrame(stateElapsed));
                    target.Person.SetActionLabel("TRIPPED / FALLING");
                    if (stateElapsed >= Target2FallAnimationDuration)
                    {
                        target.Person.transform.position =
                            target.ReactionDestination;
                        target.Reaction = ReactionState.Tripped;
                        target.ReactionAt = _sceneElapsed;
                        target.ReactionPosition = target.ReactionDestination;
                        target.Person.SetActionLabel(
                            "TRIPPED / GETTING UP IN 5s");
                    }
                    continue;
                }

                if (target.Reaction == ReactionState.Tripped)
                {
                    var usingNpc06Fall = target == _target2 &&
                        target.SpriteActor?.ShowActionFrame(
                            Target2ReactionAction,
                            "Action",
                            ReactionFacing(target),
                            Target2ReactionLastFrame) == true;
                    target.Person.transform.rotation = usingNpc06Fall
                        ? Quaternion.identity
                        : Quaternion.Euler(0f, 0f, 90f);
                    SetPersonLabelRotation(
                        target.Person,
                        usingNpc06Fall
                            ? Quaternion.identity
                            : Quaternion.Euler(0f, 0f, -90f));
                    target.Person.SetActionLabel("TRIPPED / GETTING UP IN 5s");
                    if (stateElapsed >=
                        PhoneSnatchScene4AftermathTiming.TrippedHoldDuration)
                    {
                        var exitDirection = Mathf.Sign(_escapeDestination.x);
                        BeginVictimDeparture(
                            target,
                            Mathf.Abs(exitDirection) > 0.01f
                                ? exitDirection
                                : -1f);
                    }
                    continue;
                }

                if (target.Reaction == ReactionState.Blocked)
                {
                    target.Person.SetActionLabel("RUNNER LOST / CHASE STOPPED");
                    continue;
                }

                if (target.Reaction == ReactionState.Departing)
                {
                    if (target == _target2 &&
                        stateElapsed < Target2UpsetStartDuration)
                    {
                        target.SpriteActor?.PlayAction(
                            Target2DepartureAction,
                            "Start",
                            ReactionFacing(target),
                            false);
                        target.Person.SetActionLabel("UPSET / GETTING UP");
                        continue;
                    }

                    var usesNpc06UpsetWalk = target == _target2 &&
                        target.SpriteActor?.PlayAction(
                            Target2DepartureAction,
                            "Loop",
                            ReactionFacing(target),
                            true) == true;
                    var usesNpc32CryingWalk = target == _target1 &&
                        PhoneSnatchScene4AftermathTiming.
                            UsesTargetOneDistressedWalk(
                                target.Secured,
                                target.Reaction == ReactionState.Departing) &&
                        target.SpriteActor?.PlayAction(
                            "WalkingCryingWest",
                            "Loop",
                            ReactionFacing(target),
                            true) == true;
                    var usesTarget3CryingRun = target == _target3 &&
                        target.SpriteActor?.PlayAction(
                            Target3DepartureAction,
                            "Loop",
                            ReactionFacing(target),
                            true) == true;
                    MovePersonCardinal(
                        target.Person,
                        target.ReactionDestination,
                        (usesTarget3CryingRun
                            ? VictimChaseSpeed
                            : PhoneSnatchScene4AftermathTiming.DepartureSpeed) *
                        Time.deltaTime,
                        usesNpc06UpsetWalk ||
                        usesNpc32CryingWalk ||
                        usesTarget3CryingRun
                            ? null
                            : target.SpriteActor);
                    target.Person.SetActionLabel(
                        usesTarget3CryingRun
                            ? "PHONE GONE / RUNNING AWAY CRYING"
                            : "PHONE GONE / WALKING AWAY");
                    if (Vector3.Distance(
                            target.Person.transform.position,
                            target.ReactionDestination) <= 0.04f)
                    {
                        target.Reaction = ReactionState.Complete;
                        target.Active = false;
                        target.Person.gameObject.SetActive(false);
                        if (_reactionTarget == target)
                        {
                            _reactionTarget = null;
                        }
                    }
                    continue;
                }

                if (target.Reaction != ReactionState.Chasing ||
                    target != _reactionTarget)
                {
                    continue;
                }

                target.Person.SetAngry(true);
                target.Person.SetActionLabel("CHASING SNATCHER");
                var usesNpc06Reaction = target == _target2 &&
                    target.SpriteActor != null;
                var chaseDestination = usesNpc06Reaction
                    ? Target2PursuitDestination(
                        target.Person.transform.position,
                        _activeOperative.Position,
                        _escapeDestination,
                        _activeOperative.Visible)
                    : _activeOperative.Visible
                        ? _activeOperative.Position
                        : _escapeDestination;
                if (usesNpc06Reaction)
                {
                    target.SpriteActor.ShowActionFrame(
                        Target2ReactionAction,
                        "Action",
                        ReactionFacing(target),
                        Target2ChaseFrame(stateElapsed));
                }
                if (!usesNpc06Reaction ||
                    Target2ChaseMovementActive(stateElapsed))
                {
                    MovePersonCardinal(
                        target.Person,
                        chaseDestination,
                        VictimChaseSpeed * Time.deltaTime,
                        usesNpc06Reaction ? null : target.SpriteActor);
                }

                if (_activeBlocker == null)
                {
                    if (target == _target3 &&
                        stateElapsed >=
                            PhoneSnatchScene4AftermathTiming.
                                BlockedChaseDuration)
                    {
                        target.Reaction = ReactionState.Blocked;
                        target.ReactionAt = _sceneElapsed;
                        target.ReactionPosition =
                            target.Person.transform.position;
                        target.Person.SetFacing(Vector2.down, true);
                        target.SpriteActor?.SetMotion(
                            Vector2.down,
                            false,
                            true);
                        target.Person.SetActionLabel(
                            "RUNNER LOST / CHASE STOPPED");
                    }
                    continue;
                }

                var blockerDestination = target == _target2
                    ? Target2BlockerDestination(
                        _activeBlocker.transform.position,
                        target.Person.transform.position,
                        _blockerStandPoint.y)
                    : _blockPoint;
                MovePersonCardinalAvoidingNpc(
                    _activeBlocker,
                    blockerDestination,
                    BlockerSpeed * Time.deltaTime,
                    _activeBlocker == _roadBlocker
                        ? _roadBlockerSpriteActor
                        : _tripBlockerSpriteActor,
                    target == _target2 ? target : null);
                if (_activeBlocker == _roadBlocker)
                {
                    _activeBlocker.SetActionLabel(
                        Mathf.Abs(
                            _activeBlocker.transform.position.y -
                            _blockerStandPoint.y) > 0.02f
                            ? "MOVING INTO TRIP LANE"
                            : "APPROACHING PURSUER");
                }

                if (target == _target2)
                {
                    if (Target2TripContactReady(
                            stateElapsed,
                            target.Person.transform.position,
                            _activeBlocker.transform.position))
                    {
                        BeginTarget2Fall(target);
                    }
                    continue;
                }

                var reachedBlockPoint =
                    Vector3.Distance(target.Person.transform.position, _blockPoint) <= 0.32f;
                var blockerReachedPoint = Vector3.Distance(
                    _activeBlocker.transform.position,
                    target == _target2
                        ? _blockerStandPoint
                        : _blockPoint) <= 0.05f;
                var readableChaseDuration = target == _target3
                        ? PhoneSnatchScene4AftermathTiming.BlockedChaseDuration
                        : ReadableChaseDuration;
                if (stateElapsed >= readableChaseDuration &&
                    reachedBlockPoint &&
                    blockerReachedPoint)
                {
                    target.Person.transform.position = _blockPoint;
                    target.ReactionAt = _sceneElapsed;
                    target.ReactionPosition = target.Person.transform.position;

                    target.Reaction = ReactionState.Blocked;
                    target.Person.SetActionLabel("BLOCKED / CHASE STOPPED");
                    _activeBlocker.SetActionLabel("BLOCKING PURSUIT");
                }
            }
        }

        private void BeginTarget2Fall(CandidateSlot target)
        {
            var direction = Mathf.Sign(
                _escapeDestination.x - target.Person.transform.position.x);
            if (Mathf.Abs(direction) <= 0.001f)
            {
                direction = -1f;
            }

            target.Reaction = ReactionState.Falling;
            target.ReactionAt = _sceneElapsed;
            target.ReactionPosition = target.Person.transform.position;
            target.ReactionDestination = target.ReactionPosition +
                new Vector3(direction * Target2FallInertiaDistance, 0f, 0f);
            target.SpriteActor?.ShowActionFrame(
                Target2ReactionAction,
                "Action",
                new Vector2(direction, 0f),
                Target2FallStartFrame);
            target.Person.SetActionLabel("TRIPPED / FALLING");
            _activeBlocker?.SetActionLabel("TRIPPED PURSUER");
            _audio?.PlayBodyFall();
            BeginRoadBlockerDeparture();
        }

        private void BeginVictimDeparture(CandidateSlot target, float xDirection)
        {
            var direction = xDirection < 0f ? -1f : 1f;
            target.Reaction = ReactionState.Departing;
            target.ReactionAt = _sceneElapsed;
            target.ReactionDestination = new Vector3(
                direction * VictimExitX,
                target.Person.transform.position.y,
                0f);
            target.Tears.SetActive(false);
            target.Person.SetAngry(false);
            target.Person.transform.rotation = Quaternion.identity;
            SetPersonLabelRotation(target.Person, Quaternion.identity);
            target.Person.SetFacing(new Vector2(direction, 0f), true);
            target.Person.SetActionLabel("PHONE GONE / WALKING AWAY");
            if (target == _target2)
            {
                target.SpriteActor?.PlayAction(
                    Target2DepartureAction,
                    "Start",
                    new Vector2(direction, 0f),
                    false,
                    true);
            }
        }

        internal static int Target2ChaseFrame(float stateElapsed)
        {
            var elapsed = Mathf.Max(0f, stateElapsed);
            if (elapsed < Target2SurpriseLeadInDuration)
            {
                return Mathf.Clamp(
                    Mathf.FloorToInt(elapsed * 12f + 0.0001f),
                    0,
                    Target2FallStartFrame - 1);
            }

            const int runStartFrame = 15;
            var runFrameCount = Target2FallStartFrame - runStartFrame;
            return runStartFrame +
                   Mathf.FloorToInt(
                       (elapsed - Target2SurpriseLeadInDuration) * 12f +
                       0.0001f) % runFrameCount;
        }

        internal static bool Target2ChaseMovementActive(float stateElapsed) =>
            stateElapsed >= Target2SurpriseLeadInDuration;

        internal static int Target2FallFrame(float fallElapsed) =>
            Mathf.Clamp(
                Target2FallStartFrame +
                    Mathf.FloorToInt(
                        Mathf.Max(0f, fallElapsed) * 12f + 0.0001f),
                Target2FallStartFrame,
                Target2ReactionLastFrame);

        internal static Vector3 Target2PursuitDestination(
            Vector3 targetPosition,
            Vector3 operativePosition,
            Vector3 escapeDestination,
            bool operativeVisible)
        {
            var reference = operativeVisible
                ? operativePosition
                : escapeDestination;
            return new Vector3(reference.x, targetPosition.y, 0f);
        }

        internal static Vector3 Target2BlockerDestination(
            Vector3 blockerPosition,
            Vector3 targetPosition,
            float tripLaneY)
        {
            if (Mathf.Abs(blockerPosition.y - tripLaneY) > 0.02f)
            {
                return new Vector3(
                    blockerPosition.x,
                    tripLaneY,
                    0f);
            }

            return new Vector3(targetPosition.x, tripLaneY, 0f);
        }

        private Vector2 ReactionFacing(CandidateSlot target)
        {
            var destination = target.Reaction == ReactionState.Departing
                ? target.ReactionDestination
                : _escapeDestination;
            return destination.x <
                   target.Person.transform.position.x
                ? Vector2.left
                : Vector2.right;
        }

        private void BeginRoadBlockerDeparture(bool leaveRight = false)
        {
            if (_roadBlockerRetired || _roadBlockerLeaving)
            {
                return;
            }

            _roadBlockerLeaving = true;
            _roadBlockerLeavingRight = leaveRight;
            _roadBlocker.gameObject.SetActive(true);
            _roadBlocker.SetFacing(
                leaveRight ? Vector2.right : Vector2.left,
                true);
            _roadBlocker.SetActionLabel("LEAVING AFTER BLOCK");
        }

        private void BeginVictimReaction(CandidateSlot target)
        {
            target.ReactionAt = _sceneElapsed;
            target.ReactionPosition = target.Person.transform.position;
            target.Person.SetSelected(false);
            target.Person.SetAwarenessVisible(false);
            SuppressCandidatePhone(target);

            if (target.ReactionKind == ReactionKind.Cry)
            {
                target.Reaction = ReactionState.Crying;
                target.SpriteActor?.SetMotion(
                    Vector2.down,
                    false,
                    true);
                target.Tears.SetActive(false);
                target.Person.SetActionLabel("PHONE GONE / SHOCKED");
                return;
            }

            if (target.ReactionKind == ReactionKind.ShockCryRun)
            {
                target.Reaction = ReactionState.ShockCrying;
                target.SpriteActor?.SetMotion(
                    Vector2.down,
                    false,
                    true);
                target.Tears.SetActive(false);
                target.Person.SetActionLabel("PHONE GONE / SHOCKED");
                return;
            }

            target.Reaction = ReactionState.Chasing;
            _reactionTarget = target;
            _activeBlocker = target == _target2
                ? _roadBlocker
                : null;
            var escapeDirection = Mathf.Sign(
                _escapeDestination.x - target.ReactionPosition.x);
            if (Mathf.Abs(escapeDirection) <= 0.001f)
            {
                escapeDirection = 1f;
            }
            _blockPoint = target.ReactionPosition +
                new Vector3(escapeDirection * 4.25f, 0f, 0f);
            if (target == _target2)
            {
                // NPC06 keeps pursuing the rider. The accomplice steps onto
                // the adjacent trip lane, then approaches NPC06's live x.
                // Their first foot-area contact becomes the fall position.
                _blockerStandPoint = new Vector3(
                    _activeBlocker.transform.position.x,
                    target.ReactionPosition.y - 0.38f,
                    0f);
                _activeBlocker.gameObject.SetActive(true);
                _roadBlockerLeaving = false;
                _roadBlockerRetired = false;
                _roadBlockerLeavingRight = false;
            }
            if (_activeBlocker == null)
            {
                return;
            }

            _activeBlocker.transform.rotation = Quaternion.identity;
            _activeBlocker.SetActionLabel(
                target.ReactionKind == ReactionKind.ChaseTripped
                    ? "READY TO TRIP"
                    : "MOVING TO BLOCK");
            _activeBlocker.SetFacing(
                target.Person.transform.position -
                _activeBlocker.transform.position,
                true);
        }

        private void UpdateSelectionInput()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame ||
                EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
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
            var crewMarker = hit != null
                ? hit.GetComponentInParent<PrototypeCrewMarker>()
                : null;
            if (crewMarker != null)
            {
                _hud.SetContextFeedback(
                    crewMarker.Role == PrototypeCrewRole.Accomplice
                        ? "Crew accomplice — select a civilian to inspect."
                        : "Your thief — select a civilian to inspect.",
                    screen);
                return;
            }
            var person = hit != null
                ? hit.GetComponentInParent<TutorialGeometryPerson>()
                : null;
            var candidate = FindCandidate(person);

            if (candidate == null ||
                !candidate.Active ||
                candidate.Secured ||
                candidate.Missed)
            {
                CancelSelection();
                return;
            }

            SelectCandidate(candidate);
        }

        private void SelectCandidate(CandidateSlot candidate)
        {
            var agentBusy = IsAgentBusy();
            if (!CanSelectNextCandidate(
                    agentBusy,
                    _activeTarget?.Secured == true))
            {
                return;
            }

            ClearSelection();
            _selectedCandidate = candidate;
            candidate.Person.SetSelected(true);
            candidate.Person.SetAwarenessVisible(true);
            _hud.SetActionTarget(candidate.Person);
            _audio?.PlaySelection();
            if (agentBusy)
            {
                RefreshActionHud();
            }
            else
            {
                SetFlow(FlowState.Focus);
            }
        }

        private void CancelSelection()
        {
            var agentBusy = IsAgentBusy();
            if (!CanSelectNextCandidate(
                    agentBusy,
                    _activeTarget?.Secured == true))
            {
                return;
            }

            var hadSelection = _selectedCandidate != null;
            ClearSelection();
            if (hadSelection)
            {
                _audio?.PlayCancel();
            }
            if (agentBusy)
            {
                RefreshActionHud();
            }
            else
            {
                SetFlow(FlowState.Observe);
            }
        }

        private void Send()
        {
            if (_flow != FlowState.Focus ||
                !CanBeginTheft(
                    _selectedCandidate != null,
                    IsAgentBusy(),
                    _sceneFlow.CanBeginAction))
            {
                return;
            }

            _activeTarget = _selectedCandidate;
            _activeAgent = OperativeForAction(
                _sceneFlow.Phase,
                _sceneFlow.SegmentIndex);
            _activeOperative = _activeAgent == AgentKind.Rider
                ? _riderOperative
                : _runnerOperative;
            var contact = ContactPoint(_activeTarget);
            _interceptStartDistance =
                Vector3.Distance(_activeOperative.Position, contact);
            _snatchElapsed = 0f;
            _snatchContactCommitted = false;
            _hud.SetInterceptProgress(0f);
            _activeOperative.SetAction(
                _activeAgent == AgentKind.Runner
                    ? "WALKING TO TARGET"
                    : "INTERCEPTING");
            _activeOperative.PulseMarker();
            _audio?.StartIntercept(_activeAgent == AgentKind.Rider);
            SetFlow(FlowState.Intercepting);
            ShowFeedback(
                "Snatch in progress — keep watching the target.",
                WaitingColor,
                2f);
        }

        private void Abort()
        {
            if (_flow != FlowState.Intercepting)
            {
                return;
            }

            var correctAbort =
                _activeTarget == _targets[_sceneFlow.SegmentIndex] &&
                _activeTarget.PhoneInHand &&
                !_activeTarget.Person.IsFullyNarrowed &&
                _sceneFlow.TryRecordCorrectAbort();
            ClearSelection();
            _returnDestination = TheftAttemptPositioning.ShortAbortDestination(
                _activeOperative.Position,
                _activeTarget != null
                    ? _activeTarget.Person.transform.position
                    : _activeOperative.Position + Vector3.up);
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction("ABORTING / STEPPING BACK");
            _audio?.PlayAbort();
            SetFlow(FlowState.Returning);
            ShowFeedback(
                correctAbort
                    ? "GOOD ABORT — attention returned before contact."
                    : "ABORTED — the snatcher pulled back.",
                correctAbort ? OpenColor : WaitingColor,
                2.5f);
        }

        private void ResolveSuccess()
        {
            if (_activeTarget == null || _activeTarget.Secured)
            {
                return;
            }

            if (_activeTarget == _target3 &&
                UsesTarget3SnatchRunSequence(
                    _sceneFlow.SegmentIndex,
                    _activeAgent))
            {
                BeginTarget3Snatch();
                return;
            }

            if (!CommitSuccessResolution())
            {
                return;
            }

            _activeOperative.SetAction("PHONE TAKEN / ESCAPING");
            SetFlow(FlowState.Escaping);
        }

        private void BeginTarget3Snatch()
        {
            _snatchElapsed = 0f;
            _snatchContactCommitted = false;
            _hud.SetInterceptProgress(1f);
            ClearSelection();
            _audio?.StopOperativeMovement();
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction("SNATCHING PHONE");
            _runnerSpriteActor.SetThiefScene4SnatchEastProgress(0f);
            SetFlow(FlowState.Snatching);
        }

        private bool CommitSuccessResolution()
        {
            if (_activeTarget == null ||
                _activeTarget.Secured ||
                !_sceneFlow.TryCompleteActionResolution(
                    FinalResolution.Success,
                    out var recordedFinalResolution))
            {
                return false;
            }

            _activeTarget.Secured = true;
            SuppressCandidatePhone(_activeTarget);
            if (recordedFinalResolution &&
                _activeTarget == _targets[_sceneFlow.SegmentIndex])
            {
                InterventionSession.Current.RecordSecured(
                    Scene4Opportunities[_sceneFlow.SegmentIndex]);
                _stars = InterventionSession.Current.SecuredCount(
                    InterventionSceneId.Scene4PhoneSnatching);
                _hud.SetStars(_stars);
            }
            _activeOperative.SetCarryingPhone(false);
            PrepareEscapeDestination();
            if (_activeTarget.IsTrueTarget)
            {
                BeginVictimReaction(_activeTarget);
            }
            ClearSelection();
            _audio?.PlaySuccess();
            ShowFeedback(
                "PHONE SNATCHED  ★",
                StarColor,
                3f);
            return true;
        }

        private void ResolveFailure(FinalResolution resolution, string message)
        {
            if (resolution == FinalResolution.Caught)
            {
                FailLevelCaught();
                return;
            }

            if (!_sceneFlow.TryCompleteActionResolution(
                    resolution,
                    out var recordedFinalResolution))
            {
                return;
            }

            var mainTarget = _targets[_sceneFlow.SegmentIndex];
            if (recordedFinalResolution)
            {
                mainTarget.Missed = true;
            }
            if (_activeTarget != null)
            {
                _activeTarget.Person.SetAngry(true);
            }

            ClearSelection();
            _returnDestination = _activeAgent == AgentKind.Rider
                ? new Vector3(
                    Mathf.Clamp(
                        _activeOperative.Position.x,
                        RiderPatrolLeft.x,
                        RiderPatrolRight.x),
                    RiderRoadY,
                    0f)
                : RunnerHome;
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction("RETURNING");
            _audio?.PlayMissed();
            SetFlow(FlowState.Returning);
            ShowFeedback(message, MissedColor, 3f);
        }

        private void FailLevelCaught()
        {
            if (_activeTarget == null)
            {
                return;
            }

            var phoneExposed = _activeTarget.PhoneInHand;
            _activeTarget.Person.SetAngry(true);
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction("CAUGHT");
            _audio?.StopOperativeMovement();
            _audio?.PlayCaught();
            ClearSelection();
            _hud.SetInterceptProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene4PhoneSnatching);
            _stars = 0;
            _hud.SetStars(0);
            SetFlow(FlowState.Ended);
            _hud.ShowCaught(phoneExposed);
            Time.timeScale = 0f;
        }

        private void ResolveEmptyHanded()
        {
            if (!_sceneFlow.TryCompleteActionResolution(
                    FinalResolution.NoPhone,
                    out var recordedFinalResolution))
            {
                return;
            }

            if (recordedFinalResolution)
            {
                _targets[_sceneFlow.SegmentIndex].Missed = true;
            }
            ClearSelection();
            _returnDestination = _activeAgent == AgentKind.Rider
                ? new Vector3(
                    Mathf.Clamp(
                        _activeOperative.Position.x,
                        RiderPatrolLeft.x,
                        RiderPatrolRight.x),
                    RiderRoadY,
                    0f)
                : RunnerHome;
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction("NO PHONE / RETURNING");
            _audio?.PlayNoPhone();
            SetFlow(FlowState.Returning);
            ShowFeedback(
                "NO PHONE — no exposed phone at contact.",
                WaitingColor,
                3f);
        }

        private void PrepareEscapeDestination()
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _escapeDestination = _activeTarget == _target2
                    ? RiderLeft
                    : _activeOperative.Position.x >= 0f
                        ? RiderRight
                        : RiderLeft;
            }
            else
            {
                _escapeDestination = new Vector3(-8.9f, RunnerHome.y, 0f);
            }
        }

        internal static bool UsesTarget3SnatchRunSequence(
            int opportunityIndex,
            AgentKind operative) =>
            opportunityIndex == 2 && operative == AgentKind.Runner;

        internal static bool ShouldUseLegacyRunnerStealPreview(
            bool usesTarget3SnatchRunSequence) =>
            !usesTarget3SnatchRunSequence;

        internal static bool ShouldCommitTarget3Snatch(
            int frameIndex,
            bool alreadyCommitted) =>
            !alreadyCommitted &&
            frameIndex >=
            Scene3SpriteActor.ThiefScene4SnatchContactFrameIndex;

        private void ClearSelection()
        {
            if (_selectedCandidate != null)
            {
                _selectedCandidate.Person.SetSelected(false);
                _selectedCandidate.Person.SetAwarenessVisible(false);
            }
            _selectedCandidate = null;
            _hud?.SetActionTarget(null);
        }

        private void PlaceAgentsForTime(float time)
        {
            _riderPatrolRebased = false;
            foreach (var walker in _ambientWalkers)
            {
                walker.YieldDelay = 0f;
                walker.BlockedDuration = 0f;
                walker.LastSceneElapsed = time;
            }

            var riderPosition = RiderPatrolPositionForPlayback(
                time,
                out _riderMovingRight);
            _riderPatrolUpper = riderPosition.y > 0f;
            _riderCompletedOutwardLeg = !_riderMovingRight;
            var riderFacing = _riderMovingRight
                ? Vector2.right
                : Vector2.left;

            _riderOperative.Position = riderPosition;
            _riderOperative.Visible = true;
            _riderOperative.SetCarryingPhone(false);
            _riderOperative.Face(riderFacing, true);
            _riderSpriteActor.SetMotion(riderFacing, true, true);

            _runnerOperative.Position = RunnerPatrolPositionForScenario(
                time,
                out _runnerMovingRight);
            _runnerEntering = time < RunnerEntryDuration;
            var runnerPaused = RunnerPatrolIsPaused(time);
            _runnerPauseUntil = time + RunnerPatrolPauseRemaining(time);
            _runnerOperative.Visible = true;
            _runnerOperative.SetCarryingPhone(false);
            _runnerOperative.Face(
                runnerPaused
                    ? Vector2.down
                    : _runnerMovingRight
                        ? Vector2.right
                        : Vector2.left,
                true);
            _runnerSpriteActor.SetMotion(
                runnerPaused
                    ? Vector2.down
                    : _runnerMovingRight
                        ? Vector2.right
                        : Vector2.left,
                !runnerPaused,
                true);

            var roadBlockerIsEntering =
                _sceneFlow.SegmentIndex == 0;
            var roadBlockerHasLeft =
                _sceneFlow.SegmentIndex == 2 ||
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1;
            if (roadBlockerHasLeft)
            {
                _roadBlocker.gameObject.SetActive(false);
                _roadBlockerLeaving = false;
                _roadBlockerRetired = true;
                _roadBlockerLeavingRight = false;
            }
            else if (roadBlockerIsEntering)
            {
                var entryElapsed =
                    _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition
                        ? _sceneFlow.TransitionElapsed
                        : 0f;
                ResetBlocker(
                    _roadBlocker,
                    _roadBlockerSpriteActor,
                    RoadBlockerEntryPosition(entryElapsed),
                    entryElapsed > 0f
                        ? "ENTERING FROM LEFT"
                        : "WAITING OFFSCREEN");
                _roadBlockerLeaving = false;
                _roadBlockerRetired = false;
                _roadBlockerLeavingRight = false;
            }
            else
            {
                var lookoutPosition = RoadBlockerLookoutPosition(
                    _sceneFlow.SegmentElapsed);
                ResetBlocker(
                    _roadBlocker,
                    _roadBlockerSpriteActor,
                    lookoutPosition,
                    RoadBlockerLookoutIsMoving(
                        _sceneFlow.SegmentElapsed)
                        ? "WALKING TO LOOKOUT"
                        : "WAITING AT LOOKOUT");
                _roadBlockerLeaving = false;
                _roadBlockerRetired = false;
                _roadBlockerLeavingRight = false;
                if (RoadBlockerLookoutIsMoving(
                        _sceneFlow.SegmentElapsed))
                {
                    _roadBlocker.SetFacing(Vector2.right, true);
                    _roadBlockerSpriteActor?.SetMotion(
                        Vector2.right,
                        true,
                        true);
                }
                else
                {
                    HoldRoadBlockerLookoutSouthAnchor();
                }
            }
            ResetBlocker(
                _tripBlocker,
                _tripBlockerSpriteActor,
                TripBlockerEntry,
                "REMOVED FROM UPPER PAVEMENT");
            _tripBlocker.gameObject.SetActive(false);
            _tripBlockerStaging = false;
            _tripBlockerReady = false;
            _activeBlocker = null;
            _blockerStandPoint = Vector3.zero;
        }

        internal static Vector3 TripBlockerStagingPosition(float elapsed) =>
            PrototypeMovementModule.StepRouteSegment(
                TripBlockerEntry,
                TripBlockerStandby,
                Mathf.Max(0f, elapsed) * BlockerSpeed);

        internal static Vector3 RoadBlockerEntryPosition(float elapsed) =>
            PrototypeMovementModule.StepRouteSegment(
                RoadBlockerEntry,
                RoadBlockerStandby,
                Mathf.Max(0f, elapsed) * BlockerSpeed);

        internal static Vector3 RiderPatrolPositionForPlayback(
            float sceneElapsed,
            out bool movingRight) =>
            RiderPatrolPosition(
                RiderInitialX,
                sceneElapsed,
                out movingRight);

        private Vector3 CurrentRiderPatrolPosition(out bool movingRight)
        {
            var trafficTimelineTime =
                CurrentTrafficAvoidanceTimelineTime();
            if (!_riderPatrolRebased)
            {
                return RiderPatrolPositionAtTrafficTime(
                    RiderInitialX,
                    _sceneElapsed,
                    trafficTimelineTime,
                    out movingRight);
            }

            return RebasedRiderPatrolPosition(
                _riderPatrolRebasePosition,
                _riderPatrolRebaseMovingRight,
                _riderPatrolRebaseUpper,
                Mathf.Max(0f, _sceneElapsed - _riderPatrolRebasedAt),
                trafficTimelineTime,
                out movingRight);
        }

        private float CurrentTrafficAvoidanceTimelineTime() =>
            TrafficAvoidanceTimelineTime(
                _sceneFlow.Phase,
                _sceneFlow.SegmentIndex,
                _sceneFlow.SegmentElapsed,
                _sceneFlow.TransitionElapsed);

        private void RebaseRiderPatrol(
            Vector3 position,
            bool movingRight)
        {
            _riderPatrolRebased = true;
            _riderPatrolRebasedAt = _sceneElapsed;
            _riderPatrolRebasePosition = position;
            _riderPatrolRebaseMovingRight = movingRight;
            _riderPatrolRebaseUpper = position.y > 0f;
        }

        internal static Vector3 RebasedRiderPatrolPosition(
            Vector3 start,
            bool startMovingRight,
            bool startUpper,
            float routeElapsed,
            float sceneElapsed,
            out bool movingRight)
        {
            var edge = PhoneSnatchScene4RiderGeometry.ExitX;
            var distance = Mathf.Max(0f, routeElapsed) * RiderPatrolSpeed;
            var x = Mathf.Clamp(start.x, -edge, edge);
            var upper = startUpper;
            movingRight = startMovingRight;

            // At most thirteen road legs fit in Scene 4's full duration. A
            // bounded loop keeps the arbitrary post-attempt anchor exact and
            // much easier to audit than phase arithmetic with four cases.
            for (var leg = 0; leg < 16 && distance > 0f; leg++)
            {
                var destinationX = movingRight ? edge : -edge;
                var legDistance = Mathf.Abs(destinationX - x);
                if (distance < legDistance)
                {
                    x = Mathf.MoveTowards(x, destinationX, distance);
                    distance = 0f;
                    break;
                }

                x = destinationX;
                distance -= legDistance;
                if (!movingRight)
                {
                    // The authored route changes road lane offscreen at the
                    // left edge, exactly like the uninterrupted patrol.
                    upper = !upper;
                }
                movingRight = !movingRight;
            }

            var position = new Vector3(
                x,
                upper ? RiderRoadY : RiderLowerRoadY,
                0f);
            return ApplyTrafficAvoidanceLane(position, sceneElapsed);
        }

        internal static Vector3 RiderPatrolPosition(
            float startX,
            float elapsed,
            out bool movingRight) =>
            RiderPatrolPositionAtTrafficTime(
                startX,
                elapsed,
                elapsed,
                out movingRight);

        internal static Vector3 RiderPatrolPositionAtTrafficTime(
            float startX,
            float elapsed,
            float trafficTimelineTime,
            out bool movingRight)
        {
            var guardRelease = Target2RiderGuardReleaseSceneTime();
            if (elapsed >= guardRelease)
            {
                var position = RiderPatrolAfterTarget2Guard(
                    elapsed - guardRelease,
                    out movingRight);
                return ApplyTrafficAvoidanceLane(
                    position,
                    trafficTimelineTime);
            }

            if (TryTarget2SecondWindowRiderGuard(
                    elapsed,
                    out var guardPosition,
                    out movingRight))
            {
                return ApplyTrafficAvoidanceLane(
                    guardPosition,
                    trafficTimelineTime);
            }

            return ApplyTrafficAvoidanceLane(
                AlternatingRiderPatrolPosition(
                    startX,
                    elapsed,
                    out movingRight),
                trafficTimelineTime);
        }

        internal static float TrafficAvoidanceTimelineTime(
            PhoneSnatchScene4FlowPhase phase,
            int segmentIndex,
            float segmentElapsed,
            float transitionElapsed)
        {
            var incidentSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                PhoneSnatchScene4Scenario.Segment(1).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            if (phase == PhoneSnatchScene4FlowPhase.Transition &&
                segmentIndex == 1)
            {
                return incidentSceneStart -
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                    Mathf.Clamp(
                        transitionElapsed,
                        0f,
                        PhoneSnatchScene4FlowOrchestrator.TransitionDuration);
            }
            if (phase == PhoneSnatchScene4FlowPhase.Segment &&
                segmentIndex == 2)
            {
                return incidentSceneStart + Mathf.Max(0f, segmentElapsed);
            }

            // Gameplay aftermath can push the global clock past the authored
            // incident time while the previous segment is still active. Keep
            // traffic avoidance dormant until the actual transition begins.
            return incidentSceneStart -
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
        }

        private static bool IsTrafficAvoidanceRiderPatrolTime(
            float sceneElapsed)
        {
            var incidentSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                PhoneSnatchScene4Scenario.Segment(1).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            return sceneElapsed >= incidentSceneStart - 1f &&
                   sceneElapsed <= incidentSceneStart +
                       PhoneSnatchScene4Scenario.Segment3IncidentImpactTime +
                       1f;
        }

        private static Vector3 ApplyTrafficAvoidanceLane(
            Vector3 position,
            float sceneElapsed)
        {
            var incidentSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                PhoneSnatchScene4Scenario.Segment(1).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            var laneChangeStart = incidentSceneStart - 1f;
            var laneChangeEnd = incidentSceneStart;
            var lowerHoldEnd = incidentSceneStart +
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime;
            var laneReturnEnd = lowerHoldEnd + 1f;
            if (sceneElapsed < laneChangeStart ||
                sceneElapsed > laneReturnEnd)
            {
                return position;
            }

            var lowerBlend = sceneElapsed < laneChangeEnd
                ? Mathf.SmoothStep(
                    0f,
                    1f,
                    Mathf.InverseLerp(
                        laneChangeStart,
                        laneChangeEnd,
                        sceneElapsed))
                : sceneElapsed <= lowerHoldEnd
                    ? 1f
                    : Mathf.SmoothStep(
                        1f,
                        0f,
                        Mathf.InverseLerp(
                            lowerHoldEnd,
                            laneReturnEnd,
                            sceneElapsed));
            position.y = Mathf.Lerp(
                position.y,
                RiderLowerRoadY,
                lowerBlend);
            return position;
        }

        internal static Vector3 AlternatingRiderPatrolPosition(
            float startX,
            float elapsed,
            out bool movingRight)
        {
            var distance = Mathf.Max(0f, elapsed) * RiderPatrolSpeed;
            var firstUpperOutwardDistance =
                PhoneSnatchScene4RiderGeometry.ExitX - startX;
            if (distance <= firstUpperOutwardDistance)
            {
                movingRight = true;
                return new Vector3(
                    startX + distance,
                    RiderRoadY,
                    0f);
            }

            distance -= firstUpperOutwardDistance;
            var fullLegDistance =
                PhoneSnatchScene4RiderGeometry.ExitX * 2f;
            var legIndex = Mathf.FloorToInt(distance / fullLegDistance);
            var legDistance = Mathf.Repeat(distance, fullLegDistance);
            var legPhase = legIndex % 4;
            var upperSide = legPhase == 0 || legPhase == 3;
            movingRight = legPhase == 1 || legPhase == 3;
            var x = movingRight
                ? -PhoneSnatchScene4RiderGeometry.ExitX + legDistance
                : PhoneSnatchScene4RiderGeometry.ExitX - legDistance;
            return new Vector3(
                x,
                upperSide ? RiderRoadY : RiderLowerRoadY,
                0f);
        }

        internal static bool TryTarget2SecondWindowRiderGuard(
            float sceneElapsed,
            out Vector3 position,
            out bool movingRight)
        {
            var segmentTwoSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            var guardStartLocal =
                PhoneSnatchScene4Scenario.Target2SecondNarrowingStart;
            var guardEndLocal =
                PhoneSnatchScene4Scenario.Segment(1).FinalWindowEnd;
            var localTime = sceneElapsed - segmentTwoSceneStart;
            if (localTime < guardStartLocal)
            {
                position = Vector3.zero;
                movingRight = false;
                return false;
            }

            var guardStartSceneTime = segmentTwoSceneStart + guardStartLocal;
            var start = AlternatingRiderPatrolPosition(
                RiderInitialX,
                guardStartSceneTime,
                out _);
            var distance = (localTime - guardStartLocal) * RiderPatrolSpeed;
            Target2RiderGuardFoldPosition(
                start.x,
                distance,
                out var x,
                out movingRight);

            var guardDuration = guardEndLocal - guardStartLocal;
            Target2RiderGuardFoldPosition(
                start.x,
                guardDuration * RiderPatrolSpeed,
                out var guardEndX,
                out var guardEndMovingRight);
            var exitX = guardEndMovingRight
                ? PhoneSnatchScene4RiderGeometry.ExitX
                : -PhoneSnatchScene4RiderGeometry.ExitX;
            var guardExitDuration =
                Mathf.Abs(exitX - guardEndX) / RiderPatrolSpeed;
            if (localTime > guardEndLocal + guardExitDuration)
            {
                position = Vector3.zero;
                movingRight = false;
                return false;
            }

            if (localTime > guardEndLocal)
            {
                movingRight = guardEndMovingRight;
                x = Mathf.MoveTowards(
                    guardEndX,
                    exitX,
                    (localTime - guardEndLocal) * RiderPatrolSpeed);
            }

            position = new Vector3(x, start.y, 0f);
            return true;
        }

        private static void Target2RiderGuardFoldPosition(
            float startX,
            float distance,
            out float x,
            out bool movingRight)
        {
            var distanceToRight = Target2RiderGuardRightX - startX;
            if (distance <= distanceToRight)
            {
                movingRight = true;
                x = startX + distance;
                return;
            }

            distance -= distanceToRight;
            var width = Target2RiderGuardRightX - Target2RiderGuardLeftX;
            var phase = Mathf.Repeat(distance, width * 2f);
            if (phase <= width)
            {
                movingRight = false;
                x = Target2RiderGuardRightX - phase;
                return;
            }

            movingRight = true;
            x = Target2RiderGuardLeftX + phase - width;
        }

        internal static float Target2RiderGuardReleaseSceneTime()
        {
            var segmentTwoSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            var guardStartLocal =
                PhoneSnatchScene4Scenario.Target2SecondNarrowingStart;
            var guardEndLocal =
                PhoneSnatchScene4Scenario.Segment(1).FinalWindowEnd;
            var guardStart = AlternatingRiderPatrolPosition(
                RiderInitialX,
                segmentTwoSceneStart + guardStartLocal,
                out _);
            Target2RiderGuardFoldPosition(
                guardStart.x,
                (guardEndLocal - guardStartLocal) * RiderPatrolSpeed,
                out var guardEndX,
                out var guardEndMovingRight);
            var exitX = guardEndMovingRight
                ? PhoneSnatchScene4RiderGeometry.ExitX
                : -PhoneSnatchScene4RiderGeometry.ExitX;
            return segmentTwoSceneStart + guardEndLocal +
                   Mathf.Abs(exitX - guardEndX) / RiderPatrolSpeed;
        }

        private static Vector3 RiderPatrolAfterTarget2Guard(
            float elapsed,
            out bool movingRight)
        {
            var distance = Mathf.Max(0f, elapsed) * RiderPatrolSpeed;
            var fullLegDistance =
                PhoneSnatchScene4RiderGeometry.ExitX * 2f;
            var legIndex = Mathf.FloorToInt(distance / fullLegDistance);
            var legDistance = Mathf.Repeat(distance, fullLegDistance);
            // The fold-back leaves from the lower-right. Continue on its
            // lower return, then resume the alternating upper/lower loop.
            var legPhase = (legIndex + 2) % 4;
            var upperSide = legPhase == 0 || legPhase == 3;
            movingRight = legPhase == 1 || legPhase == 3;
            var x = movingRight
                ? -PhoneSnatchScene4RiderGeometry.ExitX + legDistance
                : PhoneSnatchScene4RiderGeometry.ExitX - legDistance;
            return new Vector3(
                x,
                upperSide ? RiderRoadY : RiderLowerRoadY,
                0f);
        }

        internal static Vector3 RunnerPatrolPosition(
            float elapsed,
            out bool movingRight)
        {
            var nonNegativeElapsed = Mathf.Max(0f, elapsed);
            if (nonNegativeElapsed < RunnerEntryDuration)
            {
                movingRight = true;
                return PrototypeMovementModule.StepRouteSegment(
                    RunnerRespawn,
                    RunnerHome,
                    nonNegativeElapsed * RunnerPatrolSpeed);
            }

            var travelDuration =
                Vector3.Distance(RunnerHome, RunnerPatrolEnd) /
                RunnerPatrolSpeed;
            var phase = Mathf.Repeat(
                nonNegativeElapsed - RunnerEntryDuration +
                RunnerPatrolPhaseOffset,
                RunnerEndpointPauseDuration * 2f +
                travelDuration * 2f);
            if (phase < RunnerEndpointPauseDuration)
            {
                movingRight = true;
                return RunnerHome;
            }

            phase -= RunnerEndpointPauseDuration;
            if (phase < travelDuration)
            {
                movingRight = true;
                return Vector3.Lerp(
                    RunnerHome,
                    RunnerPatrolEnd,
                    phase / travelDuration);
            }

            phase -= travelDuration;
            if (phase < RunnerEndpointPauseDuration)
            {
                movingRight = false;
                return RunnerPatrolEnd;
            }

            phase -= RunnerEndpointPauseDuration;
            movingRight = false;
            return Vector3.Lerp(
                RunnerPatrolEnd,
                RunnerHome,
                phase / travelDuration);
        }

        internal static bool RunnerPatrolIsPaused(float elapsed) =>
            RunnerPatrolPauseRemaining(elapsed) > 0f;

        internal static float RunnerPatrolPauseRemaining(float elapsed)
        {
            if (elapsed < RunnerEntryDuration)
            {
                return 0f;
            }

            var travelDuration =
                Vector3.Distance(RunnerHome, RunnerPatrolEnd) /
                RunnerPatrolSpeed;
            var phase = Mathf.Repeat(
                Mathf.Max(0f, elapsed - RunnerEntryDuration) +
                RunnerPatrolPhaseOffset,
                RunnerEndpointPauseDuration * 2f +
                travelDuration * 2f);
            if (phase < RunnerEndpointPauseDuration)
            {
                return RunnerEndpointPauseDuration - phase;
            }

            phase -= RunnerEndpointPauseDuration + travelDuration;
            return phase >= 0f &&
                   phase < RunnerEndpointPauseDuration
                ? RunnerEndpointPauseDuration - phase
                : 0f;
        }

        internal static Vector3 RunnerPatrolPositionForScenario(
            float elapsed,
            out bool movingRight) =>
            RunnerPatrolPosition(elapsed, out movingRight);

        private void MoveActiveOperativeTowards(
            Vector3 destination,
            float maxDistance,
            bool useTarget3RunningWest = false)
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _activeOperative.MoveTowards(destination, maxDistance);
                return;
            }

            var previous = _activeOperative.Position;
            var next = PrototypeMovementModule.StepHorizontalFirst(
                previous,
                destination,
                maxDistance);
            _activeOperative.Position = next;
            var movement = next - previous;
            var facing = CardinalDirection(movement, Vector2.left);
            _activeOperative.Face(facing);
            if (movement.sqrMagnitude > 0.000001f)
            {
                if (useTarget3RunningWest)
                {
                    _runnerSpriteActor.PlayThiefScene4RunningWest();
                }
                else
                {
                    _runnerSpriteActor.SetMotion(facing, true);
                }
            }
            else if (!useTarget3RunningWest)
            {
                _runnerSpriteActor.SetIdleAnchor(facing);
            }
        }

        private static void MovePersonCardinal(
            TutorialGeometryPerson person,
            Vector3 destination,
            float maxDistance,
            Scene3SpriteActor spriteActor = null)
        {
            var previous = person.transform.position;
            var next = PrototypeMovementModule.StepHorizontalFirst(
                previous,
                destination,
                maxDistance);
            person.transform.position = next;
            var movement = next - previous;
            var hasWalkingIntent = HasNpcWalkingIntent(previous, next);
            var facing = ResolveNpcMotionFacing(
                movement,
                movement,
                person.Facing);
            person.SetFacing(facing);
            ApplyNpcMotionSignal(
                spriteActor,
                facing,
                ResolveNpcMotionSignal(hasWalkingIntent));
        }

        private void MovePersonCardinalAvoidingNpc(
            TutorialGeometryPerson person,
            Vector3 destination,
            float maxDistance,
            Scene3SpriteActor spriteActor = null,
            CandidateSlot ignoredCandidate = null)
        {
            var previous = person.transform.position;
            var proposed = PrototypeMovementModule.StepHorizontalFirst(
                previous,
                destination,
                maxDistance);
            var next = CanNpcOccupy(person, proposed, ignoredCandidate)
                ? proposed
                : previous;
            person.transform.position = next;
            var movement = next - previous;
            var intendedMovement = proposed - previous;
            var hasWalkingIntent = HasNpcWalkingIntent(
                previous,
                proposed);
            var facing = ResolveNpcMotionFacing(
                movement,
                intendedMovement,
                person.Facing);
            person.SetFacing(facing);
            ApplyNpcMotionSignal(
                spriteActor,
                facing,
                ResolveNpcMotionSignal(hasWalkingIntent));
        }

        internal static bool HasNpcWalkingIntent(
            Vector3 previous,
            Vector3 proposed) =>
            (proposed - previous).sqrMagnitude > 0.000001f;

        internal static PhoneSnatchScene4NpcMotionSignal
            ResolveNpcMotionSignal(bool hasWalkingIntent) =>
            hasWalkingIntent
                ? PhoneSnatchScene4NpcMotionSignal.Walking
                : PhoneSnatchScene4NpcMotionSignal.SoftStop;

        internal static Vector2 ResolveNpcMotionFacing(
            Vector3 movement,
            Vector3 intendedMovement,
            Vector2 currentFacing)
        {
            var fallback = currentFacing.sqrMagnitude > 0.001f
                ? currentFacing
                : Vector2.left;
            return CardinalDirection(
                movement.sqrMagnitude > 0.000001f
                    ? movement
                    : intendedMovement,
                fallback);
        }

        private static void ApplyNpcMotionSignal(
            Scene3SpriteActor spriteActor,
            Vector2 facing,
            PhoneSnatchScene4NpcMotionSignal signal)
        {
            if (spriteActor == null)
            {
                return;
            }

            // Per-frame movement samples may be zero because the authored
            // destination advanced by less than the movement epsilon. A soft
            // stop lets Scene3SpriteActor's transient-stop grace preserve the
            // active walk clip. SetIdleAnchor(force: true) remains reserved
            // for explicit semantic endpoints such as ResetBlocker and
            // HoldRoadBlockerLookoutSouthAnchor.
            spriteActor.SetMotion(
                facing,
                signal == PhoneSnatchScene4NpcMotionSignal.Walking);
        }

        private static Vector2 CardinalDirection(
            Vector3 delta,
            Vector2 fallback)
        {
            const float epsilon = 0.001f;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y) &&
                Mathf.Abs(delta.x) > epsilon)
            {
                return delta.x > 0f ? Vector2.right : Vector2.left;
            }
            if (Mathf.Abs(delta.y) > epsilon)
            {
                return delta.y > 0f ? Vector2.up : Vector2.down;
            }
            return fallback;
        }

        private Vector3 ContactPoint(CandidateSlot candidate)
        {
            return _activeAgent == AgentKind.Rider
                ? candidate.Person.transform.position +
                  new Vector3(
                      0f,
                      candidate.Person.transform.position.y > 0f ? -0.48f : 0.48f,
                      0f)
                : candidate.Person.transform.position + new Vector3(-0.38f, 0f, 0f);
        }

        private static void SetPersonLabelRotation(
            TutorialGeometryPerson person,
            Quaternion localRotation)
        {
            var role = person.transform.Find("Role Label");
            if (role != null)
            {
                role.localRotation = localRotation;
            }
            var action = person.transform.Find("Action Label");
            if (action != null)
            {
                action.localRotation = localRotation;
            }
            var spriteName = person.transform.Find("NPC Sprite Name");
            if (spriteName != null)
            {
                spriteName.localRotation = localRotation;
            }
        }

        private bool IsAgentBusy()
        {
            return _flow == FlowState.Intercepting ||
                   _flow == FlowState.Snatching ||
                   _flow == FlowState.Returning ||
                   _flow == FlowState.Escaping ||
                   _flow == FlowState.Respawning;
        }

        private void SetFlow(FlowState flow)
        {
            _flow = flow;
            RefreshActionHud();
        }

        private void RefreshActionHud()
        {
            if (_hud == null)
            {
                return;
            }

            var agentBusy = IsAgentBusy();
            var operativeReturning = agentBusy &&
                _activeTarget?.Secured == true;
            var showQueuedSelection = _selectedCandidate != null &&
                CanSelectNextCandidate(agentBusy, operativeReturning);
            var phase = showQueuedSelection
                ? AttemptPhase.Focus
                : _flow switch
            {
                FlowState.Focus => AttemptPhase.Focus,
                FlowState.Intercepting => AttemptPhase.Approaching,
                FlowState.Snatching => AttemptPhase.Stealing,
                FlowState.Returning => AttemptPhase.Resolved,
                FlowState.Escaping => AttemptPhase.Resolved,
                FlowState.Respawning => AttemptPhase.Resolved,
                _ => AttemptPhase.Observe
            };
            _hud.SetSnatchAction(
                SnatchButtonLabel(
                    operativeReturning,
                    _activeAgent),
                CanBeginTheft(
                    _selectedCandidate != null,
                    agentBusy,
                    _sceneFlow.CanBeginAction));
            _hud.SetPhase(phase);
        }

        private void EndScene()
        {
            if (_flow == FlowState.Ended)
            {
                return;
            }

            _flow = FlowState.Ended;
            ClearSelection();
            foreach (var candidate in _candidates)
            {
                candidate.Person.SetAwarenessVisible(false);
            }
            _hud.SetFeedback(string.Empty, Color.white);
            InterventionSession.Current.CloseScene(
                InterventionSceneId.Scene4PhoneSnatching);
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene4PhoneSnatching);
            _hud.SetClock(Mathf.Max(0f, DisplayDuration - _sceneElapsed));
            _hud.ShowJobReport(InterventionSession.Current);
            _audio?.EnterSummary(_stars);
            Time.timeScale = 0f;
        }

        private static bool ShouldCompleteAfterAftermath(
            int stars,
            int segmentIndex,
            bool worldReady,
            FlowState flow)
        {
            return stars >= 3 &&
                   segmentIndex == PhoneSnatchScene4Scenario.SegmentCount - 1 &&
                   worldReady &&
                   (flow == FlowState.Observe || flow == FlowState.Focus);
        }

#if UNITY_EDITOR
        public GameObject PrepareJobReportSnapshot(int opportunityIndex)
        {
            if (opportunityIndex < 0 ||
                opportunityIndex >= _targets.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(opportunityIndex));
            }

            var moment = opportunityIndex switch
            {
                0 => 8f,
                1 => 24.4f,
                _ => 81f
            };
            SeekToTime(moment);
            _introActive = false;
            _hud.SetIntroVisible(false);

            var target = _targets[opportunityIndex];
            _selectedCandidate = null;
            _activeTarget = target;
            _activeAgent = opportunityIndex < 2
                ? AgentKind.Rider
                : AgentKind.Runner;
            _activeOperative = _activeAgent == AgentKind.Rider
                ? _riderOperative
                : _runnerOperative;
            _riderOperative.Visible = _activeAgent == AgentKind.Rider;
            _runnerOperative.Visible = _activeAgent == AgentKind.Runner;
            target.Person.SetSelected(false);
            target.Person.SetAwarenessVisible(false);
            ApplyCandidateVisuals(target);

            var contact = ContactPoint(target);
            if (_activeAgent == AgentKind.Rider)
            {
                var behind = opportunityIndex == 0
                    ? Vector3.left
                    : Vector3.right;
                _riderOperative.Position =
                    contact + behind * 0.82f + Vector3.down * 0.06f;
                _riderOperative.Face(contact - _riderOperative.Position, true);
                _riderOperative.SetAction("REACHING FROM ROAD");
                _riderSpriteActor.SetSnatchProgress(
                    contact - _riderOperative.Position,
                    0.96f);
            }
            else
            {
                _runnerOperative.Position = contact + Vector3.left * 0.2f;
                _runnerOperative.Face(contact - _runnerOperative.Position, true);
                _runnerOperative.SetAction("REACHING FROM BEHIND");
                _runnerSpriteActor.SetThiefScene4SnatchEastProgress(0.48f);
            }
            ApplyWorldDepthSorting();

            var phone = FindDescendant(
                target.Person.transform,
                "Accessible Phone Sprite");
            var phonePosition = phone != null
                ? phone.position
                : target.Person.transform.position + Vector3.up * 0.58f;
            var focusPosition = opportunityIndex < 2
                ? phonePosition + Vector3.up * 0.08f
                : PhoneSnatchScene4TrafficGeometry.ImpactPoint;
            var focusLabel = opportunityIndex < 2
                ? "ATTENTION: PHONE SCREEN"
                : "ATTENTION: CAR CRASH";

            Time.timeScale = 0f;
            return CreateSnapshotAnnotations(
                opportunityIndex,
                phonePosition,
                target.Person.transform.position,
                focusPosition,
                focusLabel);
        }

        public void PreviewJobReport()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene4PhoneSnatching);
            InterventionSession.Current.RecordSecured(Scene4Opportunities[0]);
            InterventionSession.Current.RecordSecured(Scene4Opportunities[2]);
            _stars = 2;
            _hud.SetStars(_stars);
            _sceneElapsed = DisplayDuration;
            _flow = FlowState.Observe;
            EndScene();
        }

        public void PreviewEnding()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            Finish();
        }

        public void PreviewTarget3MissedDeparture()
        {
            const float target3DeparturePreviewTime = 95.2f;
            SeekToTime(target3DeparturePreviewTime);
            _introActive = false;
            _hud.SetIntroVisible(false);
            _timelineDebug.SetVisible(false);
            Time.timeScale = 0.35f;
        }

        private GameObject CreateSnapshotAnnotations(
            int opportunityIndex,
            Vector3 phonePosition,
            Vector3 targetPosition,
            Vector3 focusPosition,
            string focusLabel)
        {
            var root = new GameObject("Scene 4 Job Report Snapshot Annotations");
            root.transform.SetParent(transform, false);
            var phoneColor = MineNowUITheme.Orange;
            var attentionColor = MineNowUITheme.Orange;
            CreateAnnotationCircle(root.transform, phonePosition, 0.31f, phoneColor);
            if (opportunityIndex >= 2)
            {
                // In the first two reports the phone is also the attention
                // source. One original phone ring identifies that shared
                // object; concentric orange rings suggest two different ones.
                CreateAnnotationCircle(
                    root.transform, focusPosition, 0.78f, attentionColor);
                PrototypeJobReportAnnotationStyle.Line(
                    "Attention Sightline",
                    root.transform,
                    new[]
                    {
                        targetPosition + Vector3.up * 0.62f,
                        focusPosition
                    },
                    attentionColor,
                    0.035f,
                    246,
                    false);
            }

            var phoneLabelOffset = opportunityIndex switch
            {
                0 => new Vector3(1.48f, -0.22f, 0f),
                1 => new Vector3(1.48f, -0.22f, 0f),
                _ => new Vector3(1.48f, -0.42f, 0f)
            };
            var focusLabelOffset = opportunityIndex switch
            {
                0 => new Vector3(-0.25f, 1.02f, 0f),
                1 => new Vector3(-0.72f, 1.02f, 0f),
                _ => new Vector3(0f, -1.02f, 0f)
            };
            CreateAnnotationLabel(
                root.transform,
                phonePosition + phoneLabelOffset,
                "EXPOSED PHONE",
                phoneColor,
                2.35f);
            CreateAnnotationLabel(
                root.transform,
                focusPosition + focusLabelOffset,
                focusLabel,
                attentionColor,
                opportunityIndex < 2 ? 4.15f : 3.75f);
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

        private static string Clock(float seconds)
        {
            var total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
