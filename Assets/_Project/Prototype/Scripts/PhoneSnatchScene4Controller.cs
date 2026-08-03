using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using AgentKind = MineNow.Prototype.PhoneSnatchScene4OperativeKind;
using CandidateStage = MineNow.Prototype.PhoneSnatchScene4CandidateStage;
using FinalResolution = MineNow.Prototype.PhoneSnatchScene4FinalResolution;
using ReactionKind = MineNow.Prototype.PhoneSnatchScene4ReactionKind;
using ScenarioCandidateId = MineNow.Prototype.PhoneSnatchScene4CandidateId;

namespace MineNow.Prototype
{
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
        private const float RiderRoadY = 0.62f;
        internal const float RiderPatrolSpeed = 2.25f;
        internal const float RiderTransitionSpeed = RiderPatrolSpeed;
        internal const float RiderInterceptSpeed = RiderPatrolSpeed * 1.5f;
        internal const float RunnerPatrolSpeed =
            PhoneSnatchScene4MovementTiming.PedestrianSpeed;
        private const float RunnerInterceptSpeed = 1.35f;
        internal const float RiderEscapeSpeed = RiderInterceptSpeed;
        private const float RunnerEscapeSpeed = 3.8f;
        private const float ReturnSpeed = 3.1f;
        private const float VictimChaseSpeed = 1.2f;
        internal const float BlockerSpeed =
            PhoneSnatchScene4MovementTiming.PedestrianSpeed;
        private const float RespawnDelay = 2.2f;
        private const float ReadableChaseDuration = 3.4f;
        private const float ForcedBlockTime = 5f;
        private const float VictimExitX = 11.35f;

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
        private static Vector3 IncidentRiderPatrolLeft =>
            PhoneSnatchScene4TrafficGeometry.RiderPatrolLeft;
        private static Vector3 IncidentRiderPatrolRight =>
            PhoneSnatchScene4TrafficGeometry.RiderPatrolRight;
        private static readonly Vector3 RunnerHome = new(-0.2f, 2.55f, 0f);
        private static readonly Vector3 RunnerRespawn = new(-10.6f, 2.55f, 0f);
        private static readonly Vector3 RunnerPatrolEnd = new(1f, 2.55f, 0f);
        private static readonly Vector3 RoadBlockerStandby = new(-0.5f, -2.75f, 0f);
        private static readonly Vector3 TripBlockerStandby = new(-2.6f, 2.92f, 0f);

        private enum ReactionState
        {
            None,
            Crying,
            Chasing,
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
            Returning,
            Escaping,
            Respawning,
            Ended
        }

        private sealed class CandidateSlot
        {
            public ScenarioCandidateId? ScenarioId;
            public TutorialGeometryPerson Person;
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
            public float ReactionAt;
            public Vector3 ReactionPosition;
            public Vector3 ReactionDestination;
        }

        private sealed class AmbientWalker
        {
            public CandidateSlot Candidate;
            public Vector3 Start;
            public Vector3 End;
            public float Speed;
            public float Offset;
        }

        private readonly List<CandidateSlot> _candidates = new();
        private readonly List<AmbientWalker> _ambientWalkers = new();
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
        private IPrototypeTheftOperative _activeOperative;
        private TutorialGeometryPerson _roadBlocker;
        private TutorialGeometryPerson _tripBlocker;
        private TutorialGeometryPerson _activeBlocker;
        private GameObject _trafficIncident;
        private GameObject _incidentCarA;
        private GameObject _incidentCarB;
        private GameObject _incidentImpact;
        private PhoneSnatchScene4HUD _hud;
        private PrototypeTimelineDebugModule _timelineDebug;

        private CandidateSlot _selectedCandidate;
        private CandidateSlot _activeTarget;
        private CandidateSlot _reactionTarget;
        private AgentKind _activeAgent;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _feedbackUntil;
        private float _interceptStartDistance;
        private float _respawnAt;
        private int _stars;
        private bool _riderMovingRight = true;
        private bool _runnerMovingRight = true;
        private bool _roadBlockerLeaving;
        private bool _roadBlockerRetired;
        private bool _introActive;
        private Vector3 _returnDestination;
        private Vector3 _escapeDestination;
        private Vector3 _blockPoint;

        public void Initialize(Transform root)
        {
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
            _hud.Initialize(canvas, Send, CancelSelection, Abort, Finish, StartScene);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(canvas, DisplayDuration, SeekToTime);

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
            var candidate = CreateCandidate(
                root,
                definition.Name,
                definition.InitialPosition,
                definition.Color,
                definition.IsTrueTarget,
                definition.Reaction);
            candidate.ScenarioId = scenarioId;
            return candidate;
        }

        private CandidateSlot CreateCandidate(
            Transform root,
            string name,
            Vector3 position,
            Color color,
            bool trueTarget,
            ReactionKind reaction)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(root, false);
            personObject.transform.position = position;
            personObject.transform.localScale = Vector3.one * PersonScale;
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(string.Empty, color, true, true);
            person.SetWorldLabelsVisible(false);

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
            _rider.transform.position = new Vector3(-6.4f, RiderRoadY, 0f);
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
            riderMarker.Initialize(PrototypeCrewRole.Operative, 1.32f);
            var riderCollider = _rider.AddComponent<BoxCollider2D>();
            riderCollider.size = new Vector2(1.5f, 1.55f);
            riderCollider.offset = new Vector2(0f, 0.24f);
            _riderOperative = new PrototypeRiderTheftOperative(
                _rider,
                riderPointer,
                riderPhone,
                riderAction,
                riderMarker);
            _riderOperative.Face(Vector2.right, true);
        }

        private void BuildRunnerAndBlocker(Transform root)
        {
            _runner = CreateAgentPerson(
                root,
                "Player Pavement Runner",
                string.Empty,
                RunnerHome,
                new Color(1f, 0.42f, 0.18f, 1f));
            _runner.SetCrewRole(PrototypeCrewRole.Operative);
            _runner.EnsureClickCollider();
            _runner.SetActionLabel("PACING PAVEMENT");
            _runnerOperative = new PrototypeGeometryTheftOperative(_runner);

            _roadBlocker = CreateAgentPerson(
                root,
                "Road Getaway Accomplice",
                string.Empty,
                RoadBlockerStandby,
                new Color(1f, 0.72f, 0.18f, 1f));
            _roadBlocker.SetCrewRole(PrototypeCrewRole.Accomplice);
            _roadBlocker.EnsureClickCollider();
            _roadBlocker.SetActionLabel("WAITING");
            _roadBlocker.SetFacing(Vector2.left, true);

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
        }

        private void BuildTrafficIncident(Transform root)
        {
            // Geometry-only pacing event for Gate 1. These are props, not new
            // civilian identities, and can be replaced after the gameplay gate.
            _trafficIncident = new GameObject("Segment 3 Traffic Incident");
            _trafficIncident.transform.SetParent(root, false);
            _incidentCarA = CreateIncidentCar(
                _trafficIncident.transform,
                "Incident Car A",
                new Color(0.18f, 0.62f, 0.88f, 1f));
            _incidentCarB = CreateIncidentCar(
                _trafficIncident.transform,
                "Incident Car B",
                new Color(0.94f, 0.34f, 0.22f, 1f));

            _incidentImpact = new GameObject("Impact Burst");
            _incidentImpact.transform.SetParent(_trafficIncident.transform, false);
            _incidentImpact.transform.localPosition =
                PhoneSnatchScene4TrafficGeometry.ImpactPoint;
            for (var index = 0; index < 4; index++)
            {
                var ray = TutorialGeometryFactory.Quad(
                    $"Impact Ray {index + 1}",
                    _incidentImpact.transform,
                    Vector3.zero,
                    new Vector2(0.12f, 0.82f),
                    index % 2 == 0
                        ? new Color(1f, 0.86f, 0.18f, 1f)
                        : new Color(1f, 0.3f, 0.16f, 1f),
                    55);
                ray.transform.localRotation =
                    Quaternion.Euler(0f, 0f, 45f + index * 45f);
            }
            _trafficIncident.SetActive(false);
        }

        private static GameObject CreateIncidentCar(
            Transform parent,
            string name,
            Color bodyColor)
        {
            var car = new GameObject(name);
            car.transform.SetParent(parent, false);
            TutorialGeometryFactory.Quad(
                "Body",
                car.transform,
                Vector3.zero,
                new Vector2(1.75f, 0.68f),
                bodyColor,
                32);
            TutorialGeometryFactory.Quad(
                "Cabin",
                car.transform,
                new Vector3(0.08f, 0f, 0f),
                new Vector2(0.74f, 0.48f),
                new Color(0.08f, 0.14f, 0.18f, 1f),
                33);
            return car;
        }

        private void BuildAmbientWalkers(Transform root)
        {
            AddAmbientWalker(
                root,
                "Upper Ambient A",
                new Vector3(-12.2f, 2.15f, 0f),
                new Vector3(12.2f, 2.15f, 0f),
                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                1.2f,
                new Color(0.42f, 0.58f, 0.82f, 1f));
            AddAmbientWalker(
                root,
                "Upper Ambient B",
                new Vector3(12.2f, 2.48f, 0f),
                new Vector3(-12.2f, 2.48f, 0f),
                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                8.4f,
                new Color(0.78f, 0.46f, 0.64f, 1f));
            AddAmbientWalker(
                root,
                "Lower Ambient A",
                new Vector3(12.2f, -2.22f, 0f),
                new Vector3(-12.2f, -2.22f, 0f),
                PhoneSnatchScene4MovementTiming.PedestrianSpeed,
                4.7f,
                new Color(0.82f, 0.58f, 0.3f, 1f));

            Debug.Assert(
                _ambientWalkers.Count ==
                PhoneSnatchScene4Scenario.AmbientIdentityCount,
                "Scene 4 must reuse exactly three ambient identities.");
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
            return person;
        }

        private void AddAmbientWalker(
            Transform root,
            string name,
            Vector3 start,
            Vector3 end,
            float speed,
            float offset,
            Color color)
        {
            var candidate = CreateCandidate(
                root,
                name,
                start,
                color,
                false,
                ReactionKind.Cry);
            candidate.Person.ClearActionLabel();
            _ambientWalkers.Add(new AmbientWalker
            {
                Candidate = candidate,
                Start = start,
                End = end,
                Speed = speed,
                Offset = offset
            });
        }

        private void Restart()
        {
            ResetState(true);
        }

        private void Finish()
        {
            // The research flow continues outside Unity. FINISH deliberately
            // holds this completion page; R remains the prototype debug restart.
            Debug.Log("[PhoneSnatchScene4] FINISH held for researcher handoff.");
        }

        private void ResetState(bool showIntro)
        {
            Time.timeScale = 1f;
            _sceneFlow.Reset();
            _sceneElapsed = 0f;
            _feedbackUntil = 0f;
            _interceptStartDistance = 0f;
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
            _riderOperative.Position = new Vector3(-6.4f, RiderRoadY, 0f);
            _riderMovingRight = true;
            _riderOperative.SetCarryingPhone(false);
            _riderOperative.SetAction("PATROLLING ROAD");
            _riderOperative.Face(Vector2.right, true);

            _runnerOperative.Visible = true;
            _runnerOperative.Position = RunnerHome;
            _runner.transform.rotation = Quaternion.identity;
            _runnerMovingRight = true;
            _runnerOperative.SetCarryingPhone(false);
            _runnerOperative.SetAction("PACING PAVEMENT");
            _runnerOperative.Face(Vector2.right, true);

            ResetBlocker(_roadBlocker, RoadBlockerStandby, "WAITING");
            ResetBlocker(_tripBlocker, TripBlockerStandby, "WAITING BY RUNNER ROUTE");
            _activeBlocker = null;
            _roadBlockerLeaving = false;
            _roadBlockerRetired = false;

            foreach (var walker in _ambientWalkers)
            {
                walker.Candidate.Person.gameObject.SetActive(true);
            }

            SetFlow(FlowState.Observe);
            _hud.SetClock(DisplayDuration);
            _hud.SetStars(0);
            _hud.SetInterceptProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _timelineDebug.SetTime(0f);
            UpdateTimeline();
            UpdateTrafficIncident();
            UpdateAmbientLife();

            _introActive = showIntro;
            _hud.SetIntroVisible(showIntro);
            Time.timeScale = showIntro ? 0f : 1f;
        }

        private void StartScene()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            Time.timeScale = 1f;
            _riderOperative.PulseMarker();
            _runnerOperative.PulseMarker();
            SetFlow(FlowState.Observe);
        }

        private void HandlePassiveMiss()
        {
            if (_flow == FlowState.Focus || _flow == FlowState.Observe)
            {
                ClearSelection();
                SetFlow(FlowState.Observe);
            }
        }

        private void PrepareSegmentWorld()
        {
            ClearSelection();
            _reactionTarget = null;
            _activeBlocker = null;
            if (_sceneFlow.SegmentIndex == 1)
            {
                if (!_roadBlockerRetired)
                {
                    ResetBlocker(_roadBlocker, RoadBlockerStandby, "WAITING");
                }
                ResetBlocker(
                    _tripBlocker,
                    TripBlockerStandby,
                    "WAITING BY RUNNER ROUTE");
                _riderOperative.Visible = true;
                _riderOperative.SetAction("PATROLLING ROAD");
            }
            else if (_sceneFlow.SegmentIndex == 2)
            {
                ResetBlocker(
                    _tripBlocker,
                    TripBlockerStandby,
                    "WAITING BY RUNNER ROUTE");
                _riderOperative.Visible = true;
                _riderOperative.SetAction("PATROLLING LOWER ROAD");
            }
            if (!IsAgentBusy())
            {
                SetFlow(FlowState.Observe);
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
                !IsAgentBusy(),
                _flow == FlowState.Intercepting);
            _sceneElapsed = _sceneFlow.SceneElapsed;
            if (flowUpdate.PassiveMissed)
            {
                HandlePassiveMiss();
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
            _hud.SetClock(Mathf.Max(0f, DisplayDuration - _sceneElapsed));
            _timelineDebug.SetTime(_sceneElapsed);

            if (_feedbackUntil > 0f && _sceneElapsed >= _feedbackUntil)
            {
                _feedbackUntil = 0f;
                _hud.SetFeedback(string.Empty, Color.white);
            }

            if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                _sceneFlow.CanAcceptAction &&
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

        private void UpdateKeyboardShortcuts()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                Restart();
                return;
            }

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
                 _selectedCandidate.Missed) &&
                !IsAgentBusy())
            {
                CancelSelection();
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
            var swerveProgress =
                PhoneSnatchScene4TrafficGeometry.SwerveProgress(localTime);
            _incidentCarA.transform.localPosition =
                PhoneSnatchScene4TrafficGeometry.CarAPosition(localTime);
            _incidentCarB.transform.localPosition =
                PhoneSnatchScene4TrafficGeometry.CarBPosition(localTime);
            _incidentCarA.transform.localRotation = Quaternion.Euler(
                0f,
                0f,
                Mathf.Lerp(0f, -12f, swerveProgress));
            _incidentCarB.transform.localRotation = localTime < impactTime
                ? Quaternion.Euler(0f, 0f, 180f)
                : Quaternion.Euler(0f, 0f, 168f);

            var impactActive =
                localTime >= impactTime && localTime < impactTime + 2.5f;
            _incidentImpact.SetActive(impactActive);
            if (impactActive)
            {
                var pulse = 0.9f + 0.16f *
                    Mathf.Sin((localTime - impactTime) * 12f);
                _incidentImpact.transform.localScale = Vector3.one * pulse;
            }
        }

        private void UpdateScenarioCandidate(CandidateSlot candidate)
        {
            var definition = PhoneSnatchScene4Scenario.Definition(
                candidate.ScenarioId.Value);
            if (candidate.Secured &&
                definition.SegmentIndex == _sceneFlow.SegmentIndex &&
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Segment)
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
            string defaultAction)
        {
            var wasActive = candidate.Active &&
                candidate.Person.gameObject.activeSelf;
            var previousPosition = candidate.Person.transform.position;
            if (wasActive)
            {
                position = PhoneSnatchScene4CardinalMovement.Step(
                    previousPosition,
                    position,
                    Vector3.Distance(previousPosition, position));
            }
            candidate.Active = true;
            candidate.Stage = candidate.Missed ? CandidateStage.Departing : stage;
            candidate.PhoneInHand = !candidate.Secured && phoneInHand;
            candidate.Person.gameObject.SetActive(true);
            candidate.Person.transform.position = position;
            candidate.Person.transform.rotation = Quaternion.identity;
            SetPersonLabelRotation(candidate.Person, Quaternion.identity);
            candidate.Person.SetPhoneAttachmentVisible(true);

            var facing = Vector2.down;
            if (candidate == _target2)
            {
                facing = Vector2.left;
            }
            else if (candidate == _recurringPhoneAlert)
            {
                facing = defaultAction.StartsWith("WATCHING CRASH")
                    ? Vector2.down
                    : defaultAction.StartsWith("LEAVING CRASH")
                        ? Vector2.left
                        : Vector2.right;
            }
            if (wasActive)
            {
                facing = CardinalDirection(
                    position - previousPosition,
                    facing);
            }
            candidate.Person.SetFacing(facing);
            candidate.Person.SetActionLabel(
                candidate.Missed
                    ? "ALERT / MISSED"
                    : candidate.Stage switch
                    {
                        CandidateStage.Narrowing => candidate == _target3
                            ? "WATCHING CRASH / PHONE POCKETED"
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
                                ? "LOOKING UP / PHONE IN HAND"
                                : candidate == _recurringPhoneAlert &&
                                  _sceneFlow.SegmentIndex == 2
                                    ? "FILMING CRASH / LOOKING UP"
                                    : "ATTENTION RETURNING",
                        CandidateStage.Departing => "LEAVING",
                        _ => defaultAction
                    });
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

            candidate.Person.SetPhoneExposed(false);
            candidate.Person.SetCarryingPhone(candidate.PhoneInHand);
            candidate.Person.SetAngry(candidate.Missed);
            var attentionDirection = candidate == _target2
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
            if (!_roadBlockerRetired &&
                !_roadBlockerLeaving &&
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1)
            {
                BeginRoadBlockerDeparture();
            }

            if (!_roadBlockerLeaving)
            {
                return;
            }
            MovePersonCardinal(
                _roadBlocker,
                new Vector3(-9.2f, _roadBlocker.transform.position.y, 0f),
                BlockerSpeed * Time.deltaTime);
            _roadBlocker.SetActionLabel("LEAVING AFTER BLOCK");
            if (_roadBlocker.transform.position.x > -8.6f)
            {
                return;
            }

            _roadBlocker.gameObject.SetActive(false);
            _roadBlockerLeaving = false;
            _roadBlockerRetired = true;
            if (_activeBlocker == _roadBlocker)
            {
                _activeBlocker = null;
            }
        }

        private void UpdateRiderPatrol()
        {
            if (!_riderOperative.Visible)
            {
                return;
            }

            var usesIncidentPatrol =
                _sceneFlow.SegmentIndex == 2 ||
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1;
            if (usesIncidentPatrol)
            {
                UpdateIncidentRiderPatrol();
                return;
            }

            var destination = _riderMovingRight
                ? RiderPatrolRight
                : RiderPatrolLeft;
            _riderOperative.MoveTowards(
                destination,
                RiderPatrolSpeed * Time.deltaTime);
            _riderOperative.SetAction("PATROLLING ROAD");
            if (Vector3.Distance(_riderOperative.Position, destination) <= 0.02f)
            {
                _riderMovingRight = !_riderMovingRight;
            }
        }

        private void UpdateIncidentRiderPatrol()
        {
            var position = _riderOperative.Position;
            var aligned =
                Mathf.Abs(position.y - IncidentRiderPatrolLeft.y) <= 0.02f &&
                position.x >= IncidentRiderPatrolLeft.x - 0.02f &&
                position.x <= IncidentRiderPatrolRight.x + 0.02f;
            var destination = aligned
                ? _riderMovingRight
                    ? IncidentRiderPatrolRight
                    : IncidentRiderPatrolLeft
                : IncidentRiderPatrolLeft;
            var delta = destination - position;
            _riderOperative.MoveTowards(
                destination,
                RiderPatrolSpeed * Time.deltaTime);
            _riderOperative.Face(
                CardinalDirection(delta, _riderMovingRight ? Vector2.right : Vector2.left));
            _riderOperative.SetAction("PATROLLING LOWER LEFT");
            if (Vector3.Distance(_riderOperative.Position, destination) > 0.02f)
            {
                return;
            }

            if (!aligned)
            {
                _riderMovingRight = true;
                return;
            }
            _riderMovingRight = !_riderMovingRight;
        }

        private void UpdateRunnerPatrol()
        {
            if (!_runnerOperative.Visible)
            {
                return;
            }

            var destination = _runnerMovingRight ? RunnerPatrolEnd : RunnerHome;
            _runnerOperative.MoveTowards(
                destination,
                RunnerPatrolSpeed * Time.deltaTime);
            _runnerOperative.SetAction("PACING PAVEMENT");
            if (Vector3.Distance(_runnerOperative.Position, destination) <= 0.02f)
            {
                _runnerMovingRight = !_runnerMovingRight;
            }
        }

        private void UpdateAmbientLife()
        {
            foreach (var walker in _ambientWalkers)
            {
                var distance = Vector3.Distance(walker.Start, walker.End);
                var travelDuration = distance / Mathf.Max(0.01f, walker.Speed);
                var routeTime = Mathf.Repeat(
                    _sceneElapsed + walker.Offset,
                    travelDuration + 4f);
                if (routeTime >= travelDuration)
                {
                    SetInactive(walker.Candidate);
                    continue;
                }

                SetCandidate(
                    walker.Candidate,
                    Vector3.Lerp(
                        walker.Start,
                        walker.End,
                        Mathf.InverseLerp(0f, travelDuration, routeTime)),
                    CandidateStage.Alert,
                    false,
                    "PASSING THROUGH");
                walker.Candidate.Person.SetFacing(
                    walker.End - walker.Start,
                    true);
                ApplyCandidateVisuals(walker.Candidate);
            }
        }

        private static void ResetBlocker(
            TutorialGeometryPerson blocker,
            Vector3 position,
            string action)
        {
            blocker.gameObject.SetActive(true);
            blocker.transform.position = position;
            blocker.transform.rotation = Quaternion.identity;
            blocker.SetFacing(Vector2.left, true);
            blocker.SetActionLabel(action);
        }

        private void UpdateIntercept()
        {
            if (_activeTarget == null || !_activeTarget.Active)
            {
                ResolveFailure(
                    FinalResolution.Missed,
                    "MISSED — the target left before contact.");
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
            _hud.SetInterceptProgress(
                1f - remaining / Mathf.Max(0.01f, _interceptStartDistance));
            if (remaining <= 0.08f)
            {
                switch (TheftWindowEvaluator.EvaluateAtTheft(
                            _activeTarget.PhoneInHand,
                            _activeTarget.Person.IsFullyNarrowed))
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
                            "CAUGHT — the target was alert at contact.");
                        break;
                }
            }
        }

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
            _activeOperative.SetCarryingPhone(false);
            _activeOperative.SetAction(
                _activeAgent == AgentKind.Rider
                    ? "PATROLLING ROAD"
                    : "PACING PAVEMENT");
            _activeTarget = null;
            SetFlow(FlowState.Observe);
            ShowFeedback("RETURNING TO ROUTE", WaitingColor, 1.5f);
        }

        private void UpdateEscaping()
        {
            MoveActiveOperativeTowards(
                _escapeDestination,
                (_activeAgent == AgentKind.Rider
                    ? RiderEscapeSpeed
                    : RunnerEscapeSpeed) * Time.deltaTime);
            if (Vector3.Distance(_activeOperative.Position, _escapeDestination) > 0.04f)
            {
                return;
            }

            _activeOperative.SetCarryingPhone(false);
            if (_sceneFlow.SegmentIndex ==
                PhoneSnatchScene4Scenario.SegmentCount - 1)
            {
                _activeOperative.Visible = false;
                SetFlow(FlowState.Observe);
                return;
            }
            _respawnAt = _sceneElapsed + RespawnDelay;
            SetFlow(FlowState.Respawning);
        }

        private void UpdateRespawning()
        {
            if (_sceneElapsed < _respawnAt)
            {
                return;
            }
            if (_activeAgent == AgentKind.Rider &&
                !PhoneSnatchScene4AftermathTiming.CanRiderReturn(
                    _activeTarget?.Secured == true,
                    _activeTarget == null ||
                    _activeTarget.Reaction == ReactionState.Complete))
            {
                return;
            }

            if (_activeAgent == AgentKind.Rider)
            {
                _riderOperative.Visible = true;
                _riderMovingRight = _escapeDestination.x > 0f;
                _riderOperative.Position =
                    _riderMovingRight ? RiderLeft : RiderRight;
                _riderOperative.Face(
                    _riderMovingRight ? Vector2.right : Vector2.left,
                    true);
                _riderOperative.SetAction("PATROLLING ROAD");
            }
            else
            {
                _runnerOperative.Visible = true;
                _runnerOperative.Position = RunnerRespawn;
                _runnerMovingRight = true;
                _runnerOperative.Face(Vector2.right, true);
                _runnerOperative.SetAction("PACING PAVEMENT");
            }

            _activeTarget = null;
            SetFlow(FlowState.Observe);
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
                    target.Person.SetActionLabel("PHONE GONE / CRYING");
                    target.Tears.SetActive(true);
                    if (stateElapsed >=
                        PhoneSnatchScene4AftermathTiming.CryHoldDuration)
                    {
                        BeginVictimDeparture(target, -1f);
                    }
                    continue;
                }

                if (target.Reaction == ReactionState.Tripped)
                {
                    target.Person.transform.rotation =
                        Quaternion.Euler(0f, 0f, 90f);
                    SetPersonLabelRotation(
                        target.Person,
                        Quaternion.Euler(0f, 0f, -90f));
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
                    target.Person.SetActionLabel("BLOCKED / CHASE STOPPED");
                    continue;
                }

                if (target.Reaction == ReactionState.Departing)
                {
                    MovePersonCardinal(
                        target.Person,
                        target.ReactionDestination,
                        PhoneSnatchScene4AftermathTiming.DepartureSpeed *
                        Time.deltaTime);
                    target.Person.SetActionLabel("PHONE GONE / WALKING AWAY");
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
                var chaseDestination = _activeOperative.Visible
                    ? _activeOperative.Position
                    : _escapeDestination;
                MovePersonCardinal(
                    target.Person,
                    chaseDestination,
                    VictimChaseSpeed * Time.deltaTime);

                if (_activeBlocker == null)
                {
                    continue;
                }

                MovePersonCardinal(
                    _activeBlocker,
                    _blockPoint,
                    BlockerSpeed * Time.deltaTime);

                var reachedBlockPoint =
                    Vector3.Distance(target.Person.transform.position, _blockPoint) <= 0.32f;
                var readableChaseDuration = target == _target3
                    ? 1.5f
                    : ReadableChaseDuration;
                var forcedBlockTime = target == _target3
                    ? PhoneSnatchScene4AftermathTiming.BlockedChaseDuration
                    : ForcedBlockTime;
                if ((stateElapsed >= readableChaseDuration && reachedBlockPoint) ||
                    stateElapsed >= forcedBlockTime)
                {
                    target.Person.transform.position = _blockPoint;
                    var blockerSide =
                        (_activeBlocker.transform.position - _blockPoint).normalized;
                    if (blockerSide.sqrMagnitude <= 0.001f)
                    {
                        blockerSide = Vector3.up;
                    }
                    _activeBlocker.transform.position =
                        _blockPoint + blockerSide * 0.38f;
                    target.ReactionAt = _sceneElapsed;
                    target.ReactionPosition = target.Person.transform.position;

                    if (target.ReactionKind == ReactionKind.ChaseTripped)
                    {
                        target.Reaction = ReactionState.Tripped;
                        target.Person.transform.rotation =
                            Quaternion.Euler(0f, 0f, 90f);
                        SetPersonLabelRotation(
                            target.Person,
                            Quaternion.Euler(0f, 0f, -90f));
                        target.Person.SetActionLabel("TRIPPED / CHASE STOPPED");
                        _activeBlocker.SetActionLabel("TRIPPED PURSUER");
                        BeginRoadBlockerDeparture();
                    }
                    else
                    {
                        target.Reaction = ReactionState.Blocked;
                        target.Person.SetActionLabel("BLOCKED / CHASE STOPPED");
                        _activeBlocker.SetActionLabel("BLOCKING PURSUIT");
                    }
                }
            }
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
        }

        private void BeginRoadBlockerDeparture()
        {
            if (_roadBlockerRetired || _roadBlockerLeaving)
            {
                return;
            }

            _roadBlockerLeaving = true;
            _roadBlocker.gameObject.SetActive(true);
            _roadBlocker.SetFacing(Vector2.left, true);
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
                target.Tears.SetActive(true);
                target.Person.SetActionLabel("PHONE GONE / CRYING");
                return;
            }

            target.Reaction = ReactionState.Chasing;
            _reactionTarget = target;
            _activeBlocker = target == _target2
                ? _roadBlocker
                : _tripBlocker;
            var escapeDirection = Mathf.Sign(
                _escapeDestination.x - target.ReactionPosition.x);
            if (Mathf.Abs(escapeDirection) <= 0.001f)
            {
                escapeDirection = 1f;
            }
            _blockPoint = target.ReactionPosition +
                new Vector3(escapeDirection * 4.25f, 0f, 0f);
            _activeBlocker.transform.rotation = Quaternion.identity;
            _activeBlocker.SetActionLabel(
                target.ReactionKind == ReactionKind.ChaseTripped
                    ? "READY TO TRIP"
                    : "MOVING TO BLOCK");
            _activeBlocker.SetFacing(
                _blockPoint - _activeBlocker.transform.position,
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
                        : "Crew operative — select a civilian to inspect.",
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
            if (_flow != FlowState.Observe && _flow != FlowState.Focus)
            {
                return;
            }
            if (!_sceneFlow.CanAcceptAction)
            {
                return;
            }

            ClearSelection();
            _selectedCandidate = candidate;
            candidate.Person.SetSelected(true);
            candidate.Person.SetAwarenessVisible(true);
            _hud.SetActionTarget(candidate.Person);
            SetFlow(FlowState.Focus);
        }

        private void CancelSelection()
        {
            if (_flow != FlowState.Focus && _flow != FlowState.Observe)
            {
                return;
            }

            ClearSelection();
            SetFlow(FlowState.Observe);
        }

        private void Send()
        {
            if (_flow != FlowState.Focus ||
                _selectedCandidate == null ||
                !_sceneFlow.CanAcceptAction)
            {
                return;
            }

            _activeTarget = _selectedCandidate;
            _activeAgent = _sceneFlow.CurrentSegment.Operative;
            _activeOperative = _activeAgent == AgentKind.Rider
                ? _riderOperative
                : _runnerOperative;
            var contact = ContactPoint(_activeTarget);
            _interceptStartDistance =
                Vector3.Distance(_activeOperative.Position, contact);
            _hud.SetInterceptProgress(0f);
            _activeOperative.SetAction(
                _activeAgent == AgentKind.Runner
                    ? "WALKING TO TARGET"
                    : "INTERCEPTING");
            _activeOperative.PulseMarker();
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
            if (_activeTarget == null ||
                _activeTarget.Secured ||
                !_sceneFlow.TryRecordResolution(FinalResolution.Success))
            {
                return;
            }

            _activeTarget.Secured = true;
            SuppressCandidatePhone(_activeTarget);
            if (_activeTarget == _targets[_sceneFlow.SegmentIndex])
            {
                _stars++;
                _hud.SetStars(_stars);
            }
            _activeOperative.SetCarryingPhone(true);
            PrepareEscapeDestination();
            if (_activeTarget.IsTrueTarget)
            {
                BeginVictimReaction(_activeTarget);
            }
            ClearSelection();
            _activeOperative.SetAction("PHONE TAKEN / ESCAPING");
            SetFlow(FlowState.Escaping);
            ShowFeedback(
                "PHONE SNATCHED  ★",
                StarColor,
                3f);
        }

        private void ResolveFailure(FinalResolution resolution, string message)
        {
            if (!_sceneFlow.TryRecordResolution(resolution))
            {
                return;
            }

            var mainTarget = _targets[_sceneFlow.SegmentIndex];
            mainTarget.Missed = true;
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
            SetFlow(FlowState.Returning);
            ShowFeedback(message, MissedColor, 3f);
        }

        private void ResolveEmptyHanded()
        {
            if (!_sceneFlow.TryRecordResolution(FinalResolution.NoPhone))
            {
                return;
            }

            _targets[_sceneFlow.SegmentIndex].Missed = true;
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
                _escapeDestination =
                    _activeOperative.Position.x >= 0f ? RiderRight : RiderLeft;
            }
            else
            {
                _escapeDestination = new Vector3(-8.9f, 2.55f, 0f);
            }
        }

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
            Vector3 riderPosition;
            Vector2 riderFacing;
            var incidentTransitionStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                PhoneSnatchScene4Scenario.Segment(1).TotalDuration;
            if (_sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1)
            {
                var transitionStart = RiderPatrolPosition(
                    -6.4f,
                    incidentTransitionStart,
                    out _);
                riderPosition = IncidentRiderPosition(
                    transitionStart,
                    _sceneFlow.TransitionElapsed,
                    out _riderMovingRight);
                riderFacing = CardinalDirection(
                    riderPosition - transitionStart,
                    _riderMovingRight ? Vector2.right : Vector2.left);
            }
            else if (_sceneFlow.SegmentIndex == 2)
            {
                var transitionStart = RiderPatrolPosition(
                    -6.4f,
                    incidentTransitionStart,
                    out _);
                riderPosition = IncidentRiderPosition(
                    transitionStart,
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                    _sceneFlow.SegmentElapsed,
                    out _riderMovingRight);
                riderFacing = _riderMovingRight ? Vector2.right : Vector2.left;
            }
            else
            {
                riderPosition = RiderPatrolPosition(
                    -6.4f,
                    time,
                    out _riderMovingRight);
                riderFacing = _riderMovingRight ? Vector2.right : Vector2.left;
            }

            _riderOperative.Position = riderPosition;
            _riderOperative.Visible = true;
            _riderOperative.SetCarryingPhone(false);
            _riderOperative.Face(riderFacing, true);

            _runnerOperative.Position = RunnerPatrolPosition(
                time,
                out _runnerMovingRight);
            _runnerOperative.Visible = true;
            _runnerOperative.SetCarryingPhone(false);
            _runnerOperative.Face(
                _runnerMovingRight ? Vector2.right : Vector2.left,
                true);

            var roadBlockerHasLeft =
                _sceneFlow.SegmentIndex == 2 ||
                _sceneFlow.Phase == PhoneSnatchScene4FlowPhase.Transition &&
                _sceneFlow.SegmentIndex == 1;
            if (roadBlockerHasLeft)
            {
                _roadBlocker.gameObject.SetActive(false);
                _roadBlockerLeaving = false;
                _roadBlockerRetired = true;
            }
            else
            {
                ResetBlocker(_roadBlocker, RoadBlockerStandby, "WAITING");
                _roadBlockerLeaving = false;
                _roadBlockerRetired = false;
            }
            ResetBlocker(
                _tripBlocker,
                TripBlockerStandby,
                "WAITING BY RUNNER ROUTE");
            _activeBlocker = null;
        }

        internal static Vector3 RiderPatrolPosition(
            float startX,
            float elapsed,
            out bool movingRight)
        {
            var distance = RiderPatrolRight.x - RiderPatrolLeft.x;
            var raw = Mathf.Repeat(
                startX - RiderPatrolLeft.x + elapsed * RiderPatrolSpeed,
                distance * 2f);
            movingRight = raw <= distance;
            var travelled = movingRight ? raw : distance * 2f - raw;
            return new Vector3(
                RiderPatrolLeft.x + travelled,
                RiderRoadY,
                0f);
        }

        internal static Vector3 RunnerPatrolPosition(
            float elapsed,
            out bool movingRight)
        {
            var distance = Vector3.Distance(RunnerHome, RunnerPatrolEnd);
            var raw = Mathf.Repeat(
                Mathf.Max(0f, elapsed) * RunnerPatrolSpeed,
                distance * 2f);
            movingRight = raw <= distance;
            var travelled = movingRight
                ? raw
                : distance * 2f - raw;
            return Vector3.Lerp(
                RunnerHome,
                RunnerPatrolEnd,
                travelled / distance);
        }

        private static Vector3 IncidentRiderPosition(
            Vector3 routeStart,
            float elapsed,
            out bool movingRight)
        {
            var distanceRemaining =
                Mathf.Max(0f, elapsed) * RiderPatrolSpeed;
            var distanceToPatrol = Vector3.Distance(
                routeStart,
                IncidentRiderPatrolLeft);
            if (distanceRemaining < distanceToPatrol)
            {
                movingRight = false;
                return Vector3.MoveTowards(
                    routeStart,
                    IncidentRiderPatrolLeft,
                    distanceRemaining);
            }

            distanceRemaining -= distanceToPatrol;
            var patrolWidth =
                IncidentRiderPatrolRight.x - IncidentRiderPatrolLeft.x;
            var raw = Mathf.Repeat(distanceRemaining, patrolWidth * 2f);
            movingRight = raw <= patrolWidth;
            var travelled = movingRight
                ? raw
                : patrolWidth * 2f - raw;
            return new Vector3(
                IncidentRiderPatrolLeft.x + travelled,
                IncidentRiderPatrolLeft.y,
                0f);
        }

        private void MoveActiveOperativeTowards(
            Vector3 destination,
            float maxDistance)
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _activeOperative.MoveTowards(destination, maxDistance);
                return;
            }

            var previous = _activeOperative.Position;
            var next = PhoneSnatchScene4CardinalMovement.Step(
                previous,
                destination,
                maxDistance);
            _activeOperative.Position = next;
            _activeOperative.Face(
                CardinalDirection(next - previous, Vector2.left));
        }

        private static void MovePersonCardinal(
            TutorialGeometryPerson person,
            Vector3 destination,
            float maxDistance)
        {
            var previous = person.transform.position;
            var next = PhoneSnatchScene4CardinalMovement.Step(
                previous,
                destination,
                maxDistance);
            person.transform.position = next;
            person.SetFacing(
                CardinalDirection(next - previous, Vector2.left));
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
        }

        private bool IsAgentBusy()
        {
            return _flow == FlowState.Intercepting ||
                   _flow == FlowState.Returning ||
                   _flow == FlowState.Escaping ||
                   _flow == FlowState.Respawning;
        }

        private void SetFlow(FlowState flow)
        {
            _flow = flow;
            var phase = flow switch
            {
                FlowState.Focus => AttemptPhase.Focus,
                FlowState.Intercepting => AttemptPhase.Approaching,
                FlowState.Returning => AttemptPhase.Resolved,
                FlowState.Escaping => AttemptPhase.Resolved,
                FlowState.Respawning => AttemptPhase.Resolved,
                _ => AttemptPhase.Observe
            };
            _hud?.SetPhase(phase);
        }

        private void EndScene()
        {
            _flow = FlowState.Ended;
            ClearSelection();
            foreach (var candidate in _candidates)
            {
                candidate.Person.SetAwarenessVisible(false);
            }
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.ShowSummary(_stars);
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

        private static string Clock(float seconds)
        {
            var total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
