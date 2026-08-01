using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    /// <summary>
    /// THROWAWAY PROTOTYPE QUESTION:
    /// Can one two-cue rule (phone in hand + 45-degree distraction) stay readable
    /// across a broad two-sided street when the nearby snatcher may be a rider or runner?
    /// </summary>
    public sealed class PhoneSnatchScene4Controller : MonoBehaviour
    {
        private const float SceneDuration = 120f;
        private const float PersonScale = 0.56f;
        private const float RiderRoadY = 0.62f;
        private const float RiderPatrolSpeed = 1.8f;
        private const float RunnerPatrolSpeed = 0.7f;
        private const float RiderInterceptSpeed = 3.2f;
        private const float RunnerInterceptSpeed = 1.35f;
        private const float RiderEscapeSpeed = 4.3f;
        private const float RunnerEscapeSpeed = 3.45f;
        private const float ReturnSpeed = 3.1f;
        private const float VictimChaseSpeed = 1.2f;
        private const float BlockerSpeed = 2.7f;
        private const float RespawnDelay = 2.2f;
        private const float ReadableChaseDuration = 3.4f;
        private const float ForcedBlockTime = 5f;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color WarningColor = new(1f, 0.54f, 0.2f, 1f);

        private static readonly Vector3 RiderLeft = new(-10.6f, RiderRoadY, 0f);
        private static readonly Vector3 RiderRight = new(10.6f, RiderRoadY, 0f);
        private static readonly Vector3 RunnerHome = new(-0.2f, 2.55f, 0f);
        private static readonly Vector3 RunnerRespawn = new(-10.6f, 2.55f, 0f);
        private static readonly Vector3 RunnerPatrolEnd = new(1f, 2.55f, 0f);
        private static readonly Vector3 RoadBlockerStandby = new(-0.5f, -2.75f, 0f);
        private static readonly Vector3 TripBlockerStandby = new(-2.6f, 2.92f, 0f);

        private enum CandidateStage
        {
            Hidden,
            Alert,
            Narrowing,
            Open,
            Recovering,
            Departing
        }

        private enum AgentKind
        {
            Rider,
            Runner
        }

        private enum ReactionKind
        {
            Cry,
            ChaseBlocked,
            ChaseTripped
        }

        private enum ReactionState
        {
            None,
            Crying,
            Chasing,
            Blocked,
            Tripped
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
            public int EventIndex;
            public TutorialGeometryPerson Person;
            public GameObject Tears;
            public CandidateStage Stage;
            public AgentKind Agent;
            public ReactionKind ReactionKind;
            public ReactionState Reaction;
            public bool IsTrueTarget;
            public bool PhoneInHand;
            public bool Active;
            public bool Secured;
            public bool Missed;
            public float ReactionAt;
            public Vector3 ReactionPosition;
        }

        private sealed class AmbientWalker
        {
            public CandidateSlot Candidate;
            public Vector3 Start;
            public Vector3 End;
            public float Speed;
            public float Offset;
            public int CueIndex;
        }

        private readonly List<CandidateSlot> _candidates = new();
        private readonly List<AmbientWalker> _ambientWalkers = new();
        private readonly CandidateSlot[] _targets = new CandidateSlot[3];

        private CandidateSlot _target1;
        private CandidateSlot _target2;
        private CandidateSlot _target3;
        private CandidateSlot _topAlertWalker;
        private CandidateSlot _topDistractedNoPhone;
        private CandidateSlot _lowerAlertWalker;
        private CandidateSlot _lowerDistractedNoPhone;
        private CandidateSlot _innerAlertWalker;
        private CandidateSlot _innerDistractedNoPhone;

        private GameObject _rider;
        private Transform _riderPointer;
        private GameObject _riderPhone;
        private TextMesh _riderAction;
        private TutorialGeometryPerson _runner;
        private TutorialGeometryPerson _roadBlocker;
        private TutorialGeometryPerson _tripBlocker;
        private TutorialGeometryPerson _activeBlocker;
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
        private bool _introActive;
        private bool _endAfterAgent;
        private Vector3 _returnDestination;
        private Vector3 _escapeDestination;
        private Vector3 _blockPoint;

        public void Initialize(Transform root)
        {
            BuildCandidates(root);
            BuildRider(root);
            BuildRunnerAndBlocker(root);
            BuildAmbientWalkers(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<PhoneSnatchScene4HUD>();
            _hud.Initialize(canvas, Send, CancelSelection, Abort, Restart, StartScene);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(canvas, SceneDuration, SeekToTime);

            Restart();
        }

        private void BuildCandidates(Transform root)
        {
            _target1 = CreateCandidate(
                root,
                "Target 1 — Upper Kerb / Crying Outcome",
                new Vector3(-4.15f, 1.92f, 0f),
                new Color(0.28f, 0.68f, 0.84f, 1f),
                true,
                0,
                AgentKind.Rider,
                ReactionKind.Cry);
            _target2 = CreateCandidate(
                root,
                "Target 2 — Lower Kerb / Chase Blocked",
                new Vector3(5.5f, -1.94f, 0f),
                new Color(0.64f, 0.48f, 0.84f, 1f),
                true,
                1,
                AgentKind.Rider,
                ReactionKind.ChaseBlocked);
            _target3 = CreateCandidate(
                root,
                "Target 3 — Inland Pavement / Runner / Chase Tripped",
                new Vector3(2.35f, 2.62f, 0f),
                new Color(0.26f, 0.72f, 0.58f, 1f),
                true,
                2,
                AgentKind.Runner,
                ReactionKind.ChaseTripped);

            _topAlertWalker = CreateCandidate(
                root,
                "Decoy — Upper Pavement / Alert Walker",
                new Vector3(0.1f, 2.72f, 0f),
                new Color(0.82f, 0.5f, 0.3f, 1f),
                false,
                -1,
                AgentKind.Runner,
                ReactionKind.Cry);
            _topDistractedNoPhone = CreateCandidate(
                root,
                "Decoy — Upper Pavement / Distracted / No Phone",
                new Vector3(4.9f, 2.42f, 0f),
                new Color(0.76f, 0.42f, 0.68f, 1f),
                false,
                -1,
                AgentKind.Runner,
                ReactionKind.Cry);
            _lowerAlertWalker = CreateCandidate(
                root,
                "Decoy — Lower Pavement / Alert Walker",
                new Vector3(-0.4f, -2.85f, 0f),
                new Color(0.78f, 0.66f, 0.34f, 1f),
                false,
                -1,
                AgentKind.Runner,
                ReactionKind.Cry);
            _lowerDistractedNoPhone = CreateCandidate(
                root,
                "Decoy — Lower Kerb / Distracted / No Phone",
                new Vector3(-4.5f, -2.05f, 0f),
                new Color(0.38f, 0.58f, 0.88f, 1f),
                false,
                -1,
                AgentKind.Rider,
                ReactionKind.Cry);
            _innerAlertWalker = CreateCandidate(
                root,
                "Decoy — Lower Inner Pavement / Alert Walker",
                new Vector3(3.9f, -3.05f, 0f),
                new Color(0.84f, 0.48f, 0.54f, 1f),
                false,
                -1,
                AgentKind.Runner,
                ReactionKind.Cry);
            _innerDistractedNoPhone = CreateCandidate(
                root,
                "Decoy — Upper Inner Pavement / Distracted / No Phone",
                new Vector3(5.7f, 2.7f, 0f),
                new Color(0.45f, 0.72f, 0.5f, 1f),
                false,
                -1,
                AgentKind.Runner,
                ReactionKind.Cry);

            _targets[0] = _target1;
            _targets[1] = _target2;
            _targets[2] = _target3;
        }

        private CandidateSlot CreateCandidate(
            Transform root,
            string name,
            Vector3 position,
            Color color,
            bool trueTarget,
            int eventIndex,
            AgentKind agent,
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
                EventIndex = eventIndex,
                Person = person,
                Tears = tears,
                IsTrueTarget = trueTarget,
                Agent = agent,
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
            _riderPointer = TutorialGeometryFactory.Quad(
                "Rider Direction", _rider.transform, new Vector3(0.2f, 0.78f, 0f),
                new Vector2(0.45f, 0.08f), dark, 48).transform;
            _riderPhone = TutorialGeometryFactory.Quad(
                "Rider Snatched Phone", _rider.transform, new Vector3(-0.26f, 0.44f, 0f),
                new Vector2(0.16f, 0.3f),
                new Color(1f, 0.08f, 0.52f, 1f), 50);
            _riderPhone.SetActive(false);
            var riderRole = TutorialGeometryFactory.Label(
                "Rider Role", _rider.transform, new Vector3(0f, -0.58f, 0f),
                "RIDER", Color.white, 0.055f, 60);
            riderRole.gameObject.SetActive(false);
            _riderAction = TutorialGeometryFactory.Label(
                "Rider Action", _rider.transform, new Vector3(0f, -0.84f, 0f),
                "PATROLLING ROAD",
                new Color(1f, 0.84f, 0.22f, 1f), 0.045f, 62);
            _riderAction.gameObject.SetActive(false);
            var riderMarker = _rider.AddComponent<PrototypeCrewMarker>();
            riderMarker.Initialize(PrototypeCrewRole.Operative, 1.32f);
            var riderCollider = _rider.AddComponent<BoxCollider2D>();
            riderCollider.size = new Vector2(1.5f, 1.55f);
            riderCollider.offset = new Vector2(0f, 0.24f);
            SetRiderFacing(true);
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

        private void BuildAmbientWalkers(Transform root)
        {
            AddAmbientWalker(
                root,
                "Upper Ambient A",
                new Vector3(-8.2f, 2.15f, 0f),
                new Vector3(-2f, 2.15f, 0f),
                0.34f,
                1.2f,
                new Color(0.42f, 0.58f, 0.82f, 1f));
            AddAmbientWalker(
                root,
                "Upper Ambient B",
                new Vector3(8.1f, 2.48f, 0f),
                new Vector3(2f, 2.48f, 0f),
                0.28f,
                8.4f,
                new Color(0.78f, 0.46f, 0.64f, 1f));
            AddAmbientWalker(
                root,
                "Upper Ambient C",
                new Vector3(-7.5f, 2.78f, 0f),
                new Vector3(-3f, 2.78f, 0f),
                0.25f,
                13.5f,
                new Color(0.36f, 0.7f, 0.54f, 1f));
            AddAmbientWalker(
                root,
                "Lower Ambient A",
                new Vector3(8.2f, -2.22f, 0f),
                new Vector3(-8.2f, -2.22f, 0f),
                0.31f,
                4.7f,
                new Color(0.82f, 0.58f, 0.3f, 1f));
            AddAmbientWalker(
                root,
                "Lower Ambient B",
                new Vector3(8f, -2.5f, 0f),
                new Vector3(5f, -2.5f, 0f),
                0.27f,
                10.8f,
                new Color(0.56f, 0.5f, 0.82f, 1f));
            AddAmbientWalker(
                root,
                "Lower Ambient C",
                new Vector3(-8f, -2.88f, 0f),
                new Vector3(-3f, -2.88f, 0f),
                0.24f,
                15.2f,
                new Color(0.36f, 0.68f, 0.78f, 1f));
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
                -2,
                AgentKind.Runner,
                ReactionKind.Cry);
            candidate.Person.ClearActionLabel();
            _ambientWalkers.Add(new AmbientWalker
            {
                Candidate = candidate,
                Start = start,
                End = end,
                Speed = speed,
                Offset = offset,
                CueIndex = _ambientWalkers.Count
            });
        }

        private void Restart()
        {
            ResetState(true);
        }

        private void ResetState(bool showIntro)
        {
            Time.timeScale = 1f;
            _sceneElapsed = 0f;
            _feedbackUntil = 0f;
            _interceptStartDistance = 0f;
            _respawnAt = 0f;
            _stars = 0;
            _selectedCandidate = null;
            _activeTarget = null;
            _reactionTarget = null;
            _hud.SetActionTarget(null);
            _hud.SetActionOperative(string.Empty);
            _endAfterAgent = false;

            foreach (var candidate in _candidates)
            {
                candidate.Stage = CandidateStage.Hidden;
                candidate.Reaction = ReactionState.None;
                candidate.PhoneInHand = false;
                candidate.Active = false;
                candidate.Secured = false;
                candidate.Missed = false;
                candidate.ReactionAt = 0f;
                candidate.Person.gameObject.SetActive(false);
                candidate.Person.transform.rotation = Quaternion.identity;
                SetPersonLabelRotation(candidate.Person, Quaternion.identity);
                candidate.Person.SetSelected(false);
                candidate.Person.SetPhoneExposed(false);
                candidate.Person.SetCarryingPhone(false);
                candidate.Person.SetAngry(false);
                candidate.Person.SetAwarenessVisible(false);
                candidate.Person.ClearActionLabel();
                candidate.Tears.SetActive(false);
            }

            _rider.SetActive(true);
            _rider.transform.position = new Vector3(-6.4f, RiderRoadY, 0f);
            _riderMovingRight = true;
            _riderPhone.SetActive(false);
            _riderAction.text = "PATROLLING ROAD";
            SetRiderFacing(true);

            _runner.gameObject.SetActive(true);
            _runner.transform.position = RunnerHome;
            _runner.transform.rotation = Quaternion.identity;
            _runnerMovingRight = true;
            _runner.SetCarryingPhone(false);
            _runner.SetActionLabel("PACING PAVEMENT");
            _runner.SetFacing(Vector2.right, true);

            ResetBlocker(_roadBlocker, RoadBlockerStandby, "WAITING");
            ResetBlocker(_tripBlocker, TripBlockerStandby, "WAITING BY RUNNER ROUTE");
            _activeBlocker = null;

            foreach (var walker in _ambientWalkers)
            {
                walker.Candidate.Person.gameObject.SetActive(true);
            }

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetInterceptProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _timelineDebug.SetTime(0f);
            UpdateTimeline();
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
            _rider.GetComponent<PrototypeCrewMarker>()?.Pulse();
            _runner.PulseCrewMarker();
            SetFlow(FlowState.Observe);
        }

        private void SeekToTime(float seconds)
        {
            ResetState(false);
            _sceneElapsed = Mathf.Clamp(seconds, 0f, SceneDuration);
            PlaceAgentsForTime(_sceneElapsed);
            UpdateTimeline();
            UpdateAmbientLife();
            UpdateReactions();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);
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

            _sceneElapsed = Mathf.Min(SceneDuration, _sceneElapsed + Time.deltaTime);
            UpdateTimeline();
            UpdateAmbientLife();
            UpdateAgents();
            UpdateReactions();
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

            if (_sceneElapsed < SceneDuration)
            {
                return;
            }

            if (IsAgentBusy())
            {
                _endAfterAgent = true;
            }
            else
            {
                EndScene();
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
                Restart();
                return;
            }

            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(12f);
            }
            else if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(39f);
            }
            else if (Keyboard.current.f7Key.wasPressedThisFrame)
            {
                SeekToTime(83f);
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
            UpdateTarget1();
            UpdateTarget2();
            UpdateTarget3();
            UpdateDecoys();

            foreach (var candidate in _candidates)
            {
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

        private void UpdateTarget1()
        {
            if (_target1.Secured)
            {
                KeepReactionVisible(_target1);
                return;
            }

            if (_sceneElapsed < 5f || _sceneElapsed >= 40f)
            {
                SetInactive(_target1, _sceneElapsed >= 40f);
                return;
            }

            var stage = StageFor(_sceneElapsed, 9f, 12f, 30f, 33f);
            var position = EventPosition(
                _sceneElapsed,
                5f,
                9f,
                33f,
                40f,
                new Vector3(-10.6f, 1.92f, 0f),
                new Vector3(-4.15f, 1.92f, 0f),
                new Vector3(10.6f, 2.2f, 0f));
            SetCandidate(
                _target1,
                position,
                stage,
                stage == CandidateStage.Narrowing || stage == CandidateStage.Open,
                "WAITING NEAR KERB");
        }

        private void UpdateTarget2()
        {
            if (_target2.Secured)
            {
                KeepReactionVisible(_target2);
                return;
            }

            if (_sceneElapsed < 30f || _sceneElapsed >= 67f)
            {
                SetInactive(_target2, _sceneElapsed >= 67f);
                return;
            }

            var stage = StageFor(_sceneElapsed, 36f, 39f, 57f, 60f);
            var position = Vector3.Lerp(
                new Vector3(10.6f, -1.94f, 0f),
                new Vector3(-10.6f, -1.94f, 0f),
                Mathf.InverseLerp(30f, 67f, _sceneElapsed));
            SetCandidate(
                _target2,
                position,
                stage,
                stage == CandidateStage.Narrowing || stage == CandidateStage.Open,
                "WALKING BESIDE KERB");
        }

        private void UpdateTarget3()
        {
            if (_target3.Secured)
            {
                KeepReactionVisible(_target3);
                return;
            }

            if (_sceneElapsed < 65f || _sceneElapsed >= 110f)
            {
                SetInactive(_target3, _sceneElapsed >= 110f);
                return;
            }

            var stage = StageFor(_sceneElapsed, 80f, 83f, 100f, 103f);
            var position = EventPosition(
                _sceneElapsed,
                65f,
                73f,
                103f,
                110f,
                new Vector3(10.6f, 2.62f, 0f),
                new Vector3(2.35f, 2.62f, 0f),
                new Vector3(-10.6f, 2.78f, 0f));
            SetCandidate(
                _target3,
                position,
                stage,
                stage == CandidateStage.Narrowing || stage == CandidateStage.Open,
                "WALKING INLAND");
        }

        private void UpdateDecoys()
        {
            var topPhoneOnly = PhoneOnlyCue(0f);
            var lowerPhoneOnly = PhoneOnlyCue(6f);
            var innerPhoneOnly = PhoneOnlyCue(12f);
            UpdateDecoy(
                _topAlertWalker,
                4f,
                46f,
                Vector3.Lerp(
                    new Vector3(10.6f, 2.55f, 0f),
                    new Vector3(-10.6f, 2.55f, 0f),
                    Mathf.InverseLerp(4f, 46f, _sceneElapsed)),
                CandidateStage.Alert,
                topPhoneOnly,
                topPhoneOnly
                    ? "PHONE AT SIDE / ALERT / NOT USING"
                    : "ALERT PEDESTRIAN");
            UpdateStationaryDecoy(
                _topDistractedNoPhone,
                7f,
                43f,
                new Vector3(4.9f, 2.42f, 0f),
                CandidateStage.Open,
                false,
                "DISTRACTED / NO PHONE");
            UpdateDecoy(
                _lowerAlertWalker,
                27f,
                74f,
                Vector3.Lerp(
                    new Vector3(-10.6f, -2.55f, 0f),
                    new Vector3(10.6f, -2.55f, 0f),
                    Mathf.InverseLerp(27f, 74f, _sceneElapsed)),
                CandidateStage.Alert,
                lowerPhoneOnly,
                lowerPhoneOnly
                    ? "PHONE AT SIDE / ALERT / NOT USING"
                    : "ALERT PEDESTRIAN");
            UpdateStationaryDecoy(
                _lowerDistractedNoPhone,
                30f,
                72f,
                new Vector3(-4.5f, -2.08f, 0f),
                CandidateStage.Open,
                false,
                "DISTRACTED / NO PHONE");
            UpdateDecoy(
                _innerAlertWalker,
                63f,
                113f,
                Vector3.Lerp(
                    new Vector3(10.6f, -2.82f, 0f),
                    new Vector3(-10.6f, -2.82f, 0f),
                    Mathf.InverseLerp(63f, 113f, _sceneElapsed)),
                CandidateStage.Alert,
                innerPhoneOnly,
                innerPhoneOnly
                    ? "PHONE AT SIDE / ALERT / NOT USING"
                    : "ALERT PEDESTRIAN");
            UpdateStationaryDecoy(
                _innerDistractedNoPhone,
                67f,
                112f,
                new Vector3(5.65f, 2.7f, 0f),
                CandidateStage.Open,
                false,
                "DISTRACTED / NO PHONE");
        }

        private void UpdateStationaryDecoy(
            CandidateSlot candidate,
            float start,
            float end,
            Vector3 anchor,
            CandidateStage stage,
            bool phoneInHand,
            string action)
        {
            const float transitionDuration = 5f;
            var entry = new Vector3(10.6f, anchor.y, 0f);
            var exit = new Vector3(-10.6f, anchor.y, 0f);
            var position = EventPosition(
                _sceneElapsed,
                start,
                start + transitionDuration,
                end - transitionDuration,
                end,
                entry,
                anchor,
                exit);
            var effectiveStage = _sceneElapsed < start + transitionDuration
                ? CandidateStage.Alert
                : _sceneElapsed >= end - transitionDuration
                    ? CandidateStage.Recovering
                    : stage;
            UpdateDecoy(
                candidate,
                start,
                end,
                position,
                effectiveStage,
                effectiveStage == stage && phoneInHand,
                effectiveStage == stage ? action : "PASSING THROUGH");
        }

        private bool PhoneOnlyCue(float offset)
        {
            var phase = Mathf.Repeat(_sceneElapsed + offset, 18f);
            return phase >= 3f && phase < 9f;
        }

        private void UpdateDecoy(
            CandidateSlot candidate,
            float start,
            float end,
            Vector3 position,
            CandidateStage stage,
            bool phoneInHand,
            string action)
        {
            if (_sceneElapsed < start || _sceneElapsed >= end)
            {
                SetInactive(candidate, false);
                return;
            }

            SetCandidate(candidate, position, stage, phoneInHand, action);
        }

        private void SetCandidate(
            CandidateSlot candidate,
            Vector3 position,
            CandidateStage stage,
            bool phoneInHand,
            string defaultAction)
        {
            candidate.Active = true;
            candidate.Stage = candidate.Missed ? CandidateStage.Departing : stage;
            candidate.PhoneInHand = !candidate.Secured && phoneInHand;
            candidate.Person.gameObject.SetActive(true);
            candidate.Person.transform.position = position;
            candidate.Person.transform.rotation = Quaternion.identity;
            SetPersonLabelRotation(candidate.Person, Quaternion.identity);

            var facing = candidate == _target2 ||
                         candidate == _topAlertWalker ||
                         candidate == _lowerAlertWalker ||
                         candidate == _innerAlertWalker
                ? Vector2.left
                : Vector2.down;
            candidate.Person.SetFacing(facing);
            candidate.Person.SetActionLabel(
                candidate.Missed
                    ? "ALERT / MISSED"
                    : candidate.Stage switch
                    {
                        CandidateStage.Narrowing => "TAKING PHONE OUT",
                        CandidateStage.Open =>
                            candidate.PhoneInHand
                                ? "USING PHONE / DISTRACTED"
                                : defaultAction,
                        CandidateStage.Recovering => "PHONE GOING AWAY",
                        CandidateStage.Departing => "LEAVING",
                        _ => defaultAction
                    });
        }

        private void SetInactive(CandidateSlot candidate, bool markMissed)
        {
            if (candidate.Secured)
            {
                KeepReactionVisible(candidate);
                return;
            }

            candidate.Active = false;
            candidate.Stage = CandidateStage.Hidden;
            candidate.PhoneInHand = false;
            candidate.Person.gameObject.SetActive(false);
            if (markMissed && candidate.IsTrueTarget)
            {
                candidate.Missed = true;
            }
        }

        private void KeepReactionVisible(CandidateSlot candidate)
        {
            candidate.Active = true;
            candidate.Person.gameObject.SetActive(true);
            candidate.PhoneInHand = false;
        }

        private void ApplyCandidateVisuals(CandidateSlot candidate)
        {
            if (!candidate.Active || candidate.Secured)
            {
                return;
            }

            candidate.Person.SetPhoneExposed(false);
            candidate.Person.SetCarryingPhone(candidate.PhoneInHand);
            candidate.Person.SetAngry(candidate.Missed);

            switch (candidate.Stage)
            {
                case CandidateStage.Narrowing:
                    candidate.Person.SetAttention(
                        true,
                        candidate == _target2 ? Vector2.left : Vector2.down,
                        false);
                    break;
                case CandidateStage.Open:
                    candidate.Person.SetAttention(
                        true,
                        candidate == _target2 ? Vector2.left : Vector2.down,
                        true);
                    break;
                case CandidateStage.Recovering:
                    candidate.Person.SetAttention(
                        false,
                        candidate == _target2 ? Vector2.left : Vector2.down,
                        false);
                    break;
                default:
                    candidate.Person.SetAttention(
                        false,
                        candidate == _target2 ? Vector2.left : Vector2.down,
                        true);
                    break;
            }

            var inspected =
                candidate == _selectedCandidate ||
                candidate == _activeTarget && _flow == FlowState.Intercepting;
            candidate.Person.SetAwarenessVisible(inspected);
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

        private void UpdateRiderPatrol()
        {
            if (!_rider.activeSelf)
            {
                return;
            }

            var destination = _riderMovingRight ? RiderRight : RiderLeft;
            _rider.transform.position = Vector3.MoveTowards(
                _rider.transform.position,
                destination,
                RiderPatrolSpeed * Time.deltaTime);
            SetRiderFacing(_riderMovingRight);
            _riderAction.text = "PATROLLING ROAD";
            if (Vector3.Distance(_rider.transform.position, destination) <= 0.02f)
            {
                _riderMovingRight = !_riderMovingRight;
            }
        }

        private void UpdateRunnerPatrol()
        {
            if (!_runner.gameObject.activeSelf)
            {
                return;
            }

            var destination = _runnerMovingRight ? RunnerPatrolEnd : RunnerHome;
            var delta = destination - _runner.transform.position;
            _runner.transform.position = Vector3.MoveTowards(
                _runner.transform.position,
                destination,
                RunnerPatrolSpeed * Time.deltaTime);
            _runner.SetFacing(delta);
            _runner.SetActionLabel("PACING PAVEMENT");
            if (Vector3.Distance(_runner.transform.position, destination) <= 0.02f)
            {
                _runnerMovingRight = !_runnerMovingRight;
            }
        }

        private void UpdateAmbientLife()
        {
            foreach (var walker in _ambientWalkers)
            {
                var distance = Vector3.Distance(walker.Start, walker.End);
                var rawDistance = walker.Offset + _sceneElapsed * walker.Speed;
                var travelled = Mathf.PingPong(rawDistance, distance);
                var t = distance > 0.001f ? travelled / distance : 0f;
                var movingForward = distance <= 0.001f ||
                                    Mathf.Repeat(rawDistance, distance * 2f) < distance;
                var cuePhase = Mathf.Repeat(
                    _sceneElapsed + walker.CueIndex * 3.7f,
                    18f);
                var phoneOnly = cuePhase >= 3f && cuePhase < 8f;
                var distractedOnly = cuePhase >= 10f && cuePhase < 15f;
                SetCandidate(
                    walker.Candidate,
                    Vector3.Lerp(walker.Start, walker.End, t),
                    distractedOnly ? CandidateStage.Open : CandidateStage.Alert,
                    phoneOnly,
                    phoneOnly
                        ? "PHONE AT SIDE / ALERT / NOT USING"
                        : distractedOnly
                            ? "DISTRACTED / NO PHONE"
                            : "PASSING THROUGH");
                walker.Candidate.Person.SetFacing(
                    (walker.End - walker.Start) * (movingForward ? 1f : -1f),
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
                ResolveMiss("TARGET LEFT — snatcher returns.");
                return;
            }

            var contact = ContactPoint(_activeTarget);
            MoveActiveAgentToward(
                contact,
                _activeAgent == AgentKind.Rider
                    ? RiderInterceptSpeed
                    : RunnerInterceptSpeed);
            var remaining = Vector3.Distance(ActiveAgentPosition(), contact);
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
                        ResolveMiss(
                            "CAUGHT — the target was not distracted when the snatcher reached for the phone.");
                        break;
                }
            }
        }

        private void UpdateReturning()
        {
            MoveActiveAgentToward(_returnDestination, ReturnSpeed);
            if (Vector3.Distance(ActiveAgentPosition(), _returnDestination) > 0.04f)
            {
                return;
            }

            SetActiveAgentPosition(_returnDestination);
            SetActiveAgentPhone(false);
            SetActiveAgentAction(
                _activeAgent == AgentKind.Rider
                    ? "PATROLLING ROAD"
                    : "PACING PAVEMENT");
            _activeTarget = null;
            if (_endAfterAgent)
            {
                EndScene();
            }
            else
            {
                SetFlow(FlowState.Observe);
            }
        }

        private void UpdateEscaping()
        {
            MoveActiveAgentToward(
                _escapeDestination,
                _activeAgent == AgentKind.Rider
                    ? RiderEscapeSpeed
                    : RunnerEscapeSpeed);
            if (Vector3.Distance(ActiveAgentPosition(), _escapeDestination) > 0.04f)
            {
                return;
            }

            SetActiveAgentVisible(false);
            SetActiveAgentPhone(false);
            _respawnAt = _sceneElapsed + RespawnDelay;
            SetFlow(FlowState.Respawning);
        }

        private void UpdateRespawning()
        {
            if (_sceneElapsed < _respawnAt)
            {
                return;
            }

            if (_endAfterAgent)
            {
                EndScene();
                return;
            }

            if (_activeAgent == AgentKind.Rider)
            {
                _rider.SetActive(true);
                _riderMovingRight = _escapeDestination.x > 0f;
                _rider.transform.position =
                    _riderMovingRight ? RiderLeft : RiderRight;
                SetRiderFacing(_riderMovingRight);
                _riderAction.text = "PATROLLING ROAD";
            }
            else
            {
                _runner.gameObject.SetActive(true);
                _runner.transform.position = RunnerRespawn;
                _runnerMovingRight = true;
                _runner.SetFacing(Vector2.right, true);
                _runner.SetActionLabel("PACING PAVEMENT");
            }

            _activeTarget = null;
            SetFlow(FlowState.Observe);
        }

        private void UpdateReactions()
        {
            foreach (var target in _targets)
            {
                if (!target.Secured)
                {
                    continue;
                }

                var elapsed = _sceneElapsed - target.ReactionAt;
                target.Person.SetAwarenessVisible(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetPhoneExposed(false);

                if (target.Reaction == ReactionState.Crying)
                {
                    target.Person.transform.position = target.ReactionPosition;
                    target.Person.SetActionLabel("PHONE GONE / CRYING");
                    target.Tears.SetActive(true);
                    continue;
                }

                if (target != _reactionTarget)
                {
                    continue;
                }

                if (target.Reaction == ReactionState.Chasing)
                {
                    target.Person.SetAngry(true);
                    target.Person.SetActionLabel("CHASING SNATCHER");
                    var chaseDestination = ActiveAgentVisible()
                        ? ActiveAgentPosition()
                        : _escapeDestination;
                    var chaseDelta = chaseDestination - target.Person.transform.position;
                    target.Person.SetFacing(chaseDelta);
                    target.Person.transform.position = Vector3.MoveTowards(
                        target.Person.transform.position,
                        chaseDestination,
                        VictimChaseSpeed * Time.deltaTime);

                    if (_activeBlocker == null)
                    {
                        continue;
                    }

                    var blockDelta = _blockPoint - _activeBlocker.transform.position;
                    _activeBlocker.SetFacing(blockDelta);
                    _activeBlocker.transform.position = Vector3.MoveTowards(
                        _activeBlocker.transform.position,
                        _blockPoint,
                        BlockerSpeed * Time.deltaTime);

                    var reachedBlockPoint =
                        Vector3.Distance(target.Person.transform.position, _blockPoint) <= 0.32f;
                    if (elapsed >= ReadableChaseDuration && reachedBlockPoint ||
                        elapsed >= ForcedBlockTime)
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
                        }
                        else
                        {
                            target.Reaction = ReactionState.Blocked;
                            target.Person.SetActionLabel("BLOCKED / CHASE STOPPED");
                            _activeBlocker.SetActionLabel("BLOCKING PURSUIT");
                        }
                    }
                }

                // Keep the outcome on screen. It remains readable and avoids an
                // in-camera disappearance after the chase has resolved.
            }
        }

        private void BeginVictimReaction(CandidateSlot target)
        {
            target.ReactionAt = _sceneElapsed;
            target.ReactionPosition = target.Person.transform.position;
            target.Person.SetSelected(false);
            target.Person.SetCarryingPhone(false);
            target.Person.SetAwarenessVisible(false);

            if (target.ReactionKind == ReactionKind.Cry)
            {
                target.Reaction = ReactionState.Crying;
                target.Tears.SetActive(true);
                target.Person.SetActionLabel("PHONE GONE / CRYING");
                return;
            }

            target.Reaction = ReactionState.Chasing;
            _reactionTarget = target;
            _activeBlocker = target.ReactionKind == ReactionKind.ChaseTripped
                ? _tripBlocker
                : _roadBlocker;
            var escapeDirection = (_escapeDestination - target.ReactionPosition).normalized;
            if (escapeDirection.sqrMagnitude <= 0.001f)
            {
                escapeDirection = Vector3.right;
            }
            _blockPoint = target.ReactionPosition + escapeDirection * 4.25f;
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

            ClearSelection();
            _selectedCandidate = candidate;
            candidate.Person.SetSelected(true);
            candidate.Person.SetAwarenessVisible(true);
            _hud.SetActionTarget(candidate.Person.transform);
            _hud.SetActionOperative(
                candidate.Agent == AgentKind.Rider ? "RIDER" : "RUNNER");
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
            if (_flow != FlowState.Focus || _selectedCandidate == null)
            {
                return;
            }

            _activeTarget = _selectedCandidate;
            _activeAgent = _activeTarget.Agent;
            var contact = ContactPoint(_activeTarget);
            _interceptStartDistance =
                Vector3.Distance(ActiveAgentPosition(), contact);
            _hud.SetInterceptProgress(0f);
            _hud.SetApproachAgent(
                _activeAgent == AgentKind.Rider ? "RIDER" : "RUNNER");
            SetActiveAgentAction(
                _activeAgent == AgentKind.Runner
                    ? "WALKING TO TARGET"
                    : "INTERCEPTING");
            if (_activeAgent == AgentKind.Runner)
            {
                _runner.PulseCrewMarker();
            }
            else
            {
                _rider.GetComponent<PrototypeCrewMarker>()?.Pulse();
            }
            SetFlow(FlowState.Intercepting);
            ShowFeedback(
                "Attempt in progress — keep watching the target.",
                WaitingColor,
                2f);
        }

        private void Abort()
        {
            if (_flow != FlowState.Intercepting)
            {
                return;
            }

            ClearSelection();
            _returnDestination = TheftAttemptPositioning.ShortAbortDestination(
                ActiveAgentPosition(),
                _activeTarget != null
                    ? _activeTarget.Person.transform.position
                    : ActiveAgentPosition() + Vector3.up);
            SetActiveAgentPhone(false);
            SetActiveAgentAction("ABORTING / STEPPING BACK");
            SetFlow(FlowState.Returning);
            ShowFeedback("ABORTED — snatcher steps back, then resumes patrol.", WaitingColor, 2.5f);
        }

        private void ResolveSuccess()
        {
            if (_activeTarget == null || _activeTarget.Secured)
            {
                return;
            }

            _activeTarget.Secured = true;
            _activeTarget.PhoneInHand = false;
            _activeTarget.Person.SetCarryingPhone(false);
            _stars++;
            _hud.SetStars(_stars);
            _endAfterAgent = _stars >= 3;
            SetActiveAgentPhone(true);
            PrepareEscapeDestination();
            BeginVictimReaction(_activeTarget);
            ClearSelection();
            SetActiveAgentAction("PHONE TAKEN / ESCAPING");
            SetFlow(FlowState.Escaping);
            ShowFeedback(
                $"EVENT {_activeTarget.EventIndex + 1} SNATCHED  ★",
                StarColor,
                3f);
        }

        private void ResolveMiss(string message)
        {
            if (_activeTarget != null)
            {
                if (_activeTarget.IsTrueTarget)
                {
                    _activeTarget.Missed = true;
                }
                _activeTarget.Person.SetAngry(true);
            }

            ClearSelection();
            _returnDestination = _activeAgent == AgentKind.Rider
                ? new Vector3(
                    Mathf.Clamp(ActiveAgentPosition().x, RiderLeft.x, RiderRight.x),
                    RiderRoadY,
                    0f)
                : RunnerHome;
            SetActiveAgentPhone(false);
            SetActiveAgentAction("RETURNING");
            SetFlow(FlowState.Returning);
            ShowFeedback(message, MissedColor, 3f);
        }

        private void ResolveEmptyHanded()
        {
            ClearSelection();
            _returnDestination = _activeAgent == AgentKind.Rider
                ? new Vector3(
                    Mathf.Clamp(ActiveAgentPosition().x, RiderLeft.x, RiderRight.x),
                    RiderRoadY,
                    0f)
                : RunnerHome;
            SetActiveAgentPhone(false);
            SetActiveAgentAction("NO PHONE / RETURNING");
            SetFlow(FlowState.Returning);
            ShowFeedback(
                "NO PHONE — the snatcher reached the person but returned empty-handed.",
                WaitingColor,
                3f);
        }

        private void PrepareEscapeDestination()
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _escapeDestination =
                    ActiveAgentPosition().x >= 0f ? RiderRight : RiderLeft;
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
            _hud?.SetActionOperative(string.Empty);
        }

        private void UpdateContextInstruction()
        {
            if (_flow != FlowState.Observe)
            {
                return;
            }

            if (_sceneElapsed >= 63f)
            {
                _hud.SetInstruction(
                    "Scan both pavements. Anyone using a phone is distracted; many others are irrelevant.");
            }
            else
            {
                _hud.SetInstruction(
                    "Look across both sides. Distracted people without phones mix with alert pedestrians.");
            }
        }

        private void PlaceAgentsForTime(float time)
        {
            var riderDistance = Vector3.Distance(RiderLeft, RiderRight);
            var riderRaw = Mathf.Repeat(
                2.35f + time * RiderPatrolSpeed,
                riderDistance * 2f);
            _riderMovingRight = riderRaw <= riderDistance;
            var riderTravelled = _riderMovingRight
                ? riderRaw
                : riderDistance * 2f - riderRaw;
            _rider.transform.position = Vector3.Lerp(
                RiderLeft,
                RiderRight,
                riderTravelled / riderDistance);
            _rider.SetActive(true);
            _riderPhone.SetActive(false);
            SetRiderFacing(_riderMovingRight);

            var runnerDistance = Vector3.Distance(RunnerHome, RunnerPatrolEnd);
            var runnerRaw = Mathf.Repeat(
                time * RunnerPatrolSpeed,
                runnerDistance * 2f);
            _runnerMovingRight = runnerRaw <= runnerDistance;
            var runnerTravelled = _runnerMovingRight
                ? runnerRaw
                : runnerDistance * 2f - runnerRaw;
            _runner.transform.position = Vector3.Lerp(
                RunnerHome,
                RunnerPatrolEnd,
                runnerTravelled / runnerDistance);
            _runner.gameObject.SetActive(true);
            _runner.SetCarryingPhone(false);
            _runner.SetFacing(
                _runnerMovingRight ? Vector2.right : Vector2.left,
                true);

            ResetBlocker(_roadBlocker, RoadBlockerStandby, "WAITING");
            ResetBlocker(
                _tripBlocker,
                TripBlockerStandby,
                "WAITING BY RUNNER ROUTE");
            _activeBlocker = null;
        }

        private Vector3 ContactPoint(CandidateSlot candidate)
        {
            return candidate.Agent == AgentKind.Rider
                ? candidate.Person.transform.position +
                  new Vector3(
                      0f,
                      candidate.Person.transform.position.y > 0f ? -0.48f : 0.48f,
                      0f)
                : candidate.Person.transform.position + new Vector3(-0.38f, 0f, 0f);
        }

        private Vector3 ActiveAgentPosition()
        {
            return _activeAgent == AgentKind.Rider
                ? _rider.transform.position
                : _runner.transform.position;
        }

        private void SetActiveAgentPosition(Vector3 position)
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _rider.transform.position = position;
            }
            else
            {
                _runner.transform.position = position;
            }
        }

        private void MoveActiveAgentToward(Vector3 destination, float speed)
        {
            var delta = destination - ActiveAgentPosition();
            if (_activeAgent == AgentKind.Rider)
            {
                SetRiderFacing(delta.x >= 0f);
            }
            else
            {
                _runner.SetFacing(delta);
            }

            SetActiveAgentPosition(Vector3.MoveTowards(
                ActiveAgentPosition(),
                destination,
                speed * Time.deltaTime));
        }

        private void SetActiveAgentPhone(bool visible)
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _riderPhone.SetActive(visible);
            }
            else
            {
                _runner.SetCarryingPhone(visible);
            }
        }

        private void SetActiveAgentAction(string action)
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _riderAction.text = action;
            }
            else
            {
                _runner.SetActionLabel(action);
            }
        }

        private void SetActiveAgentVisible(bool visible)
        {
            if (_activeAgent == AgentKind.Rider)
            {
                _rider.SetActive(visible);
            }
            else
            {
                _runner.gameObject.SetActive(visible);
            }
        }

        private bool ActiveAgentVisible()
        {
            return _activeAgent == AgentKind.Rider
                ? _rider.activeSelf
                : _runner.gameObject.activeSelf;
        }

        private void SetRiderFacing(bool right)
        {
            _riderPointer.localPosition =
                new Vector3(right ? 0.2f : -0.2f, 0.78f, 0f);
            _riderPointer.localRotation =
                Quaternion.Euler(0f, 0f, right ? 0f : 180f);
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

        private static Vector3 EventPosition(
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

        private static string Clock(float seconds)
        {
            var total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
