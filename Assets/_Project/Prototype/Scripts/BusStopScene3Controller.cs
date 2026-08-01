using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public sealed class BusStopScene3Controller : MonoBehaviour
    {
        private const float SceneDuration = 120f;
        private const float PersonScale = 0.58f;
        private const float ApproachSpeed = 1.4f;
        private const float RetreatSpeed = 2.15f;
        private const float ArrivalPause = 0.3f;
        private const float StealDuration = ThiefController.StealDurationSeconds;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color WarningColor = new(1f, 0.62f, 0.2f, 1f);

        private static readonly Vector3 ThiefStart = new(-4.8f, -1.85f, 0f);
        private static readonly Vector3 AccompliceStandby = new(3.8f, -0.55f, 0f);
        private static readonly Vector3 WarmPartner = new(3.65f, 0.35f, 0f);
        private static readonly Vector3 WarmDecoyAnchor = new(4.95f, 0.35f, 0f);
        private static readonly Vector3 Event1Partner = new(1.85f, -0.42f, 0f);
        private static readonly Vector3 Event2Partner = new(0.3f, -0.15f, 0f);
        private static readonly Vector3 BoardingPartner = new(5.05f, 1.92f, 0f);
        private static readonly Vector3 Event1TargetAnchor = new(1.05f, 0.22f, 0f);
        private static readonly Vector3 Event1DecoyAnchor = new(2.48f, 0.48f, 0f);
        private static readonly Vector3 Event2TargetAnchor = new(-2f, -0.65f, 0f);
        private static readonly Vector3 Event2HandAnchor = new(-0.55f, -0.7f, 0f);
        private static readonly Vector3 Event2HiddenAnchor = new(1.15f, -0.6f, 0f);
        private static readonly Vector3 QueueTargetAnchor = new(4.45f, -0.98f, 0f);
        private static readonly Vector3 QueueRearAnchor = new(4.45f, -0.18f, 0f);
        private static readonly Vector3 QueueMiddleAnchor = new(4.45f, 0.62f, 0f);
        private static readonly Vector3 QueueFrontAnchor = new(4.45f, 1.38f, 0f);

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
            public bool Active;
            public bool Secured;
            public bool Missed;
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
        private CandidateSlot[] _trueTargets;
        private CandidateSlot _warmDecoy;
        private CandidateSlot _event1Target;
        private CandidateSlot _event1Decoy;
        private CandidateSlot _event2Target;
        private CandidateSlot _event2SecuredPhoneDecoy;
        private CandidateSlot _event2HiddenDecoy;
        private CandidateSlot _event3Target;
        private CandidateSlot _queueRearDecoy;
        private CandidateSlot _queueMiddleDecoy;
        private CandidateSlot _queueFrontDecoy;
        private TutorialGeometryPerson _thief;
        private TutorialGeometryPerson _accomplice;
        private Scene3SpriteActor _accompliceSpriteActor;
        private GameObject _bus;
        private BusStopScene3HUD _hud;
        private PrototypeTimelineDebugModule _timelineDebug;
        private CandidateSlot _selectedCandidate;
        private CandidateSlot _activeTarget;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _arrivalElapsed;
        private float _stealElapsed;
        private float _feedbackUntil;
        private int _stars;
        private bool _introActive;
        private bool _endAfterRetreat;
        private Vector3 _returnAnchor = ThiefStart;

        public void Initialize(Transform root)
        {
            BuildPeople(root);
            BuildBus(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<BusStopScene3HUD>();
            _hud.Initialize(canvas, Send, CancelSelection, Abort, Restart, StartScene);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(canvas, SceneDuration, SeekToTime);

            Restart();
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
                "Event 1 Candidate — No Phone",
                Event1DecoyAnchor,
                new Color(0.78f, 0.5f, 0.38f, 1f),
                false,
                0,
                new Vector3(-0.65f, -1.35f, 0f));
            ConfigureCandidateSprite(_event1Decoy, "npc-09", true, false);

            _event2Target = CreateCandidate(
                root,
                "Event 2 Candidate — Exposed Phone",
                Event2TargetAnchor,
                new Color(0.62f, 0.48f, 0.82f, 1f),
                true,
                1,
                new Vector3(-2.65f, -1.35f, 0f));
            ConfigureCandidateSprite(_event2Target, "npc-13", true, false);
            _event2SecuredPhoneDecoy = CreateCandidate(
                root,
                "Event 2 Candidate — Phone Secured Before Conversation",
                Event2HandAnchor,
                new Color(0.3f, 0.7f, 0.52f, 1f),
                false,
                1,
                new Vector3(-2.65f, -1.35f, 0f));
            ConfigureCandidateSprite(
                _event2SecuredPhoneDecoy,
                "target-totebag-05",
                false,
                true);
            _event2HiddenDecoy = CreateCandidate(
                root,
                "Event 2 Candidate — Phone Hidden",
                Event2HiddenAnchor,
                new Color(0.84f, 0.58f, 0.3f, 1f),
                false,
                1,
                new Vector3(-2.65f, -1.35f, 0f));
            ConfigureCandidateSprite(_event2HiddenDecoy, "npc-14", true, false);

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
            ConfigureCandidateSprite(_queueRearDecoy, "npc-10", true, false);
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
            ConfigureCandidateSprite(_queueFrontDecoy, "npc-14", true, false);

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
            _thief.SetCrewRole(PrototypeCrewRole.Operative);
            _thief.EnsureClickCollider();

            AddAmbientWalker(
                root,
                "Ambient Walker A",
                new Vector3(-7.2f, -1.05f, 0f),
                new Vector3(7.2f, -1.05f, 0f),
                0.38f,
                1.5f,
                new Color(0.38f, 0.55f, 0.86f, 1f),
                "npc-07");
            AddAmbientWalker(
                root,
                "Ambient Walker B",
                new Vector3(7.2f, -1.62f, 0f),
                new Vector3(-7.2f, -1.62f, 0f),
                0.32f,
                8f,
                new Color(0.82f, 0.46f, 0.55f, 1f),
                "npc-11");
            AddAmbientWalker(
                root,
                "Ambient Walker C",
                new Vector3(-4.5f, -0.45f, 0f),
                new Vector3(4.5f, -0.45f, 0f),
                0.29f,
                4.5f,
                new Color(0.36f, 0.72f, 0.58f, 1f),
                "npc-12");
            AddAmbientWalker(
                root,
                "Ambient Walker D",
                new Vector3(6.5f, -1.45f, 0f),
                new Vector3(0.5f, -1.45f, 0f),
                0.35f,
                11f,
                new Color(0.84f, 0.62f, 0.3f, 1f),
                "npc-10");
            AddAmbientWalker(
                root,
                "Ambient Walker E",
                new Vector3(-6.5f, -0.45f, 0f),
                new Vector3(-1f, -0.45f, 0f),
                0.25f,
                9.2f,
                new Color(0.58f, 0.48f, 0.82f, 1f),
                "npc-09");
            AddAmbientWalker(
                root,
                "Ambient Walker F",
                new Vector3(6.8f, -1.78f, 0f),
                new Vector3(-6.8f, -1.78f, 0f),
                0.3f,
                2.8f,
                new Color(0.42f, 0.68f, 0.8f, 1f),
                "npc-14");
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
            candidate.SpriteActor = ConfigureSpriteActor(
                candidate.Person,
                spriteId,
                reuseScene1Walking,
                totePhone,
                false);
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
            Vector3 start,
            Vector3 end,
            float speed,
            float offset,
            Color color,
            string spriteId)
        {
            var candidate = CreateCandidate(
                root,
                name,
                start,
                color,
                false,
                -2,
                ThiefStart);
            ConfigureCandidateSprite(candidate, spriteId, true, false);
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

        private void BuildBus(Transform root)
        {
            _bus = new GameObject("Low-fi Bus");
            _bus.transform.SetParent(root, false);
            _bus.transform.position = new Vector3(10.5f, 3.65f, 0f);

            TutorialGeometryFactory.Quad(
                "Bus Body",
                _bus.transform,
                Vector3.zero,
                new Vector2(4.3f, 1.08f),
                new Color(0.9f, 0.42f, 0.12f, 1f),
                4);
            TutorialGeometryFactory.Quad(
                "Bus Window",
                _bus.transform,
                new Vector3(-0.55f, 0.12f, 0f),
                new Vector2(2.65f, 0.5f),
                new Color(0.17f, 0.28f, 0.34f, 1f),
                5);
            TutorialGeometryFactory.Quad(
                "Bus Door",
                _bus.transform,
                new Vector3(1.55f, -0.05f, 0f),
                new Vector2(0.65f, 0.82f),
                new Color(0.1f, 0.16f, 0.2f, 1f),
                5);
            TutorialGeometryFactory.Label(
                "Bus Label",
                _bus.transform,
                new Vector3(-1.55f, 0.08f, 0f),
                "BUS",
                Color.white,
                0.055f,
                7);
            _bus.SetActive(false);
        }

        private void Restart()
        {
            ResetState(true);
        }

        private void ResetState(bool showIntro)
        {
            Time.timeScale = 1f;
            _sceneElapsed = 0f;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _feedbackUntil = 0f;
            _stars = 0;
            _endAfterRetreat = false;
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
                candidate.Person.gameObject.SetActive(false);
                candidate.Person.SetSelected(false);
                candidate.Person.SetPhoneExposed(false);
                candidate.Person.SetCarryingPhone(false);
                candidate.Person.SetReaching(false);
                candidate.Person.SetAngry(false);
                candidate.Person.SetAwarenessVisible(false);
                candidate.Person.ClearActionLabel();
            }

            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.right, true);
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
            foreach (var walker in _ambientWalkers)
            {
                walker.Candidate.Person.gameObject.SetActive(true);
            }

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _timelineDebug.SetTime(0f);
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateTracker();

            _introActive = showIntro;
            _hud.SetIntroVisible(showIntro);
            Time.timeScale = showIntro ? 0f : 1f;
        }

        private void StartScene()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            Time.timeScale = 1f;
            _accomplice.PulseCrewMarker();
            SetFlow(FlowState.Observe);
        }

        private void SeekToTime(float seconds)
        {
            ResetState(false);
            _sceneElapsed = Mathf.Clamp(seconds, 0f, SceneDuration);
            UpdateTimeline();
            UpdateBackgroundLife();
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
            UpdateAttempt();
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
                Restart();
                return;
            }

            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(15f);
            }
            else if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(42f);
            }
            else if (Keyboard.current.f7Key.wasPressedThisFrame)
            {
                SeekToTime(75f);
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

        private void UpdateTimeline()
        {
            UpdateWarmDecoy();
            UpdateEvent1();
            UpdateEvent2();
            UpdateEvent3();
            UpdateAccomplice();

            foreach (var candidate in _candidates)
            {
                ApplyCandidateVisuals(candidate);
            }

            if (_selectedCandidate != null &&
                (!_selectedCandidate.Active || _selectedCandidate.Secured ||
                 _selectedCandidate.Missed) &&
                !IsAttemptInProgress())
            {
                CancelSelection();
            }
        }

        private void UpdateWarmDecoy()
        {
            if (_sceneElapsed >= 14f)
            {
                SetInactive(_warmDecoy, false);
                return;
            }

            CandidateStage stage;
            Vector3 position;
            string action;
            if (_sceneElapsed < 4.5f)
            {
                stage = CandidateStage.Alert;
                position = WarmDecoyAnchor;
                action = "WAITING / ALERT / NO PHONE";
            }
            else if (_sceneElapsed < 5.5f)
            {
                stage = CandidateStage.Narrowing;
                position = WarmDecoyAnchor;
                action = "CONVERSATION STARTS / GETTING DISTRACTED";
            }
            else if (_sceneElapsed < 8f)
            {
                stage = CandidateStage.Open;
                position = WarmDecoyAnchor;
                action = "DISTRACTED / NO PHONE";
            }
            else if (_sceneElapsed < 9.5f)
            {
                stage = CandidateStage.Recovering;
                position = WarmDecoyAnchor;
                action = "CONVERSATION ENDED";
            }
            else
            {
                stage = CandidateStage.Departing;
                position = Vector3.Lerp(
                    WarmDecoyAnchor,
                    new Vector3(10.6f, 0.48f, 0f),
                    Mathf.InverseLerp(9.5f, 14f, _sceneElapsed));
                action = "LEAVING";
            }

            SetCandidate(
                _warmDecoy,
                position,
                stage,
                PhoneStage.Hidden,
                stage == CandidateStage.Departing
                    ? Vector2.right
                    : DirectionTo(position, WarmPartner),
                action);
        }

        private void UpdateEvent1()
        {
            const float start = 8f;
            const float end = 42f;
            if (_sceneElapsed < start || _sceneElapsed >= end)
            {
                SetInactive(_event1Target, _sceneElapsed >= end);
                SetInactive(_event1Decoy, false);
                return;
            }

            var stage = StageFor(_sceneElapsed, 12f, 15f, 32f, 35f);
            var targetPosition = EventPosition(
                _sceneElapsed,
                8f,
                12f,
                35f,
                42f,
                new Vector3(10.6f, 0.05f, 0f),
                Event1TargetAnchor,
                new Vector3(-10.6f, 0.1f, 0f));
            var decoyPosition = EventPosition(
                _sceneElapsed,
                8f,
                12f,
                35f,
                42f,
                new Vector3(10.6f, 0.65f, 0f),
                Event1DecoyAnchor,
                new Vector3(-10.6f, 0.62f, 0f));

            SetCandidate(
                _event1Target,
                targetPosition,
                stage,
                _event1Target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed,
                DirectionTo(targetPosition, Event1Partner),
                EventAction(stage));
            SetCandidate(
                _event1Decoy,
                decoyPosition,
                stage,
                PhoneStage.Hidden,
                DirectionTo(decoyPosition, Event1Partner),
                stage == CandidateStage.Open
                    ? "DISTRACTED / NO PHONE"
                    : EventAction(stage));
        }

        private void UpdateEvent2()
        {
            const float start = 30f;
            const float end = 68f;
            if (_sceneElapsed < start || _sceneElapsed >= end)
            {
                SetInactive(_event2Target, _sceneElapsed >= end);
                SetInactive(_event2SecuredPhoneDecoy, false);
                SetInactive(_event2HiddenDecoy, false);
                return;
            }

            var stage = StageFor(_sceneElapsed, 39f, 42f, 59f, 62f);
            var targetPosition = EventPosition(
                _sceneElapsed, 30f, 39f, 62f, 68f,
                new Vector3(-10.6f, 0f, 0f), Event2TargetAnchor,
                new Vector3(10.6f, -0.02f, 0f));
            var securedPhonePosition = EventPosition(
                _sceneElapsed, 30f, 39f, 62f, 68f,
                new Vector3(-10.6f, -0.5f, 0f), Event2HandAnchor,
                new Vector3(10.6f, -0.42f, 0f));
            var hiddenPosition = EventPosition(
                _sceneElapsed, 30f, 39f, 62f, 68f,
                new Vector3(-10.6f, 0.62f, 0f), Event2HiddenAnchor,
                new Vector3(10.6f, 0.55f, 0f));

            SetCandidate(
                _event2Target,
                targetPosition,
                stage,
                _event2Target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed,
                DirectionTo(targetPosition, Event2Partner),
                EventAction(stage));
            SetCandidate(
                _event2SecuredPhoneDecoy,
                securedPhonePosition,
                stage,
                _sceneElapsed < 39f ? PhoneStage.Exposed : PhoneStage.Hidden,
                DirectionTo(securedPhonePosition, Event2Partner),
                _sceneElapsed < 37f
                    ? "PHONE EXPOSED / ALERT"
                    : _sceneElapsed < 39f
                        ? "SECURING PHONE"
                        : stage == CandidateStage.Open
                            ? "DISTRACTED / PHONE SECURED"
                            : EventAction(stage));
            SetCandidate(
                _event2HiddenDecoy,
                hiddenPosition,
                stage,
                PhoneStage.Hidden,
                DirectionTo(hiddenPosition, Event2Partner),
                stage == CandidateStage.Open
                    ? "DISTRACTED / NO PHONE"
                    : EventAction(stage));
        }

        private void UpdateEvent3()
        {
            var queueStage = StageFor(_sceneElapsed, 72f, 75f, 91f, 94f);
            UpdateQueueCandidate(
                _queueFrontDecoy,
                QueueFrontAnchor,
                55f,
                94f,
                97f,
                CandidateStage.Alert,
                PhoneStage.Exposed);
            UpdateQueueCandidate(
                _queueMiddleDecoy,
                QueueMiddleAnchor,
                55f,
                95f,
                98.5f,
                queueStage,
                PhoneStage.Hidden);
            UpdateQueueCandidate(
                _queueRearDecoy,
                QueueRearAnchor,
                55f,
                96f,
                100f,
                CandidateStage.Alert,
                PhoneStage.Exposed);
            UpdateQueueCandidate(
                _event3Target,
                QueueTargetAnchor,
                62f,
                97f,
                102f,
                queueStage,
                _event3Target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed);
        }

        private void UpdateQueueCandidate(
            CandidateSlot candidate,
            Vector3 anchor,
            float appearTime,
            float boardStart,
            float boardEnd,
            CandidateStage stage,
            PhoneStage phone)
        {
            if (_sceneElapsed < appearTime || _sceneElapsed >= 102f)
            {
                SetInactive(candidate, candidate.IsTrueTarget && _sceneElapsed >= 102f);
                return;
            }

            Vector3 position;
            if (_sceneElapsed < appearTime + 7f)
            {
                position = Vector3.Lerp(
                    new Vector3(10.6f, anchor.y - 0.18f, 0f),
                    anchor,
                    Mathf.InverseLerp(appearTime, appearTime + 7f, _sceneElapsed));
            }
            else if (_sceneElapsed < boardStart)
            {
                position = anchor;
            }
            else
            {
                position = Vector3.Lerp(
                    anchor,
                    new Vector3(anchor.x, 8f, 0f),
                    Mathf.InverseLerp(boardStart, boardEnd, _sceneElapsed));
            }

            var effectiveStage = _sceneElapsed < 72f
                ? CandidateStage.Alert
                : stage;
            SetCandidate(
                candidate,
                position,
                effectiveStage,
                phone,
                Vector2.up,
                effectiveStage == CandidateStage.Open
                    ? phone == PhoneStage.Exposed
                        ? "DISTRACTED"
                        : "DISTRACTED / NO PHONE"
                    : effectiveStage == CandidateStage.Departing
                        ? "BOARDING BUS"
                        : phone == PhoneStage.Exposed
                            ? "PHONE EXPOSED / ALERT"
                            : "WAITING");
        }

        private void SetCandidate(
            CandidateSlot candidate,
            Vector3 position,
            CandidateStage stage,
            PhoneStage phone,
            Vector2 attention,
            string action)
        {
            candidate.Active = true;
            candidate.Stage = candidate.Missed ? CandidateStage.Departing : stage;
            candidate.Phone = candidate.Secured ? PhoneStage.Stolen : phone;
            candidate.AttentionDirection = attention.sqrMagnitude > 0.001f
                ? attention.normalized
                : Vector2.up;
            candidate.MotionDirection =
                position - candidate.Person.transform.position;
            candidate.Action = action ?? string.Empty;
            candidate.Person.gameObject.SetActive(true);
            candidate.Person.transform.position = position;
            candidate.Person.SetFacing(candidate.AttentionDirection);
            candidate.Person.SetActionLabel(
                candidate.Secured ? "PHONE SECURED  ★" :
                candidate.Missed ? "MISSED / ALERT" : action);
        }

        private void SetInactive(CandidateSlot candidate, bool markMissed)
        {
            candidate.Active = false;
            candidate.Stage = CandidateStage.Hidden;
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
            candidate.Person.SetPhoneExposed(candidate.Phone == PhoneStage.Exposed);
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
                    candidate.Person.SetAttention(false, candidate.AttentionDirection, true);
                    break;
            }

            var inspected = candidate == _selectedCandidate ||
                            candidate == _activeTarget && IsAttemptInProgress() ||
                            candidate == _warmDecoy &&
                            _sceneElapsed >= 4.5f && _sceneElapsed < 8f;
            candidate.Person.SetAwarenessVisible(inspected);

            if (candidate.Secured)
            {
                candidate.Person.SetPhoneExposed(false);
                candidate.Person.SetCarryingPhone(false);
            }

            ApplyCandidateSprite(candidate);
            candidate.Person.SetWorldSortingOrder(
                40 - Mathf.RoundToInt(candidate.Person.transform.position.y * 3f));
        }

        private static void ApplyCandidateSprite(CandidateSlot candidate)
        {
            if (candidate?.SpriteActor == null)
            {
                return;
            }

            var walking = candidate.Stage == CandidateStage.Departing ||
                          candidate.MotionDirection.sqrMagnitude > 0.000001f;
            var facing = candidate.MotionDirection.sqrMagnitude > 0.000001f
                ? (Vector2)candidate.MotionDirection
                : candidate.AttentionDirection;

            if (!walking && candidate.SpriteId == "npc-22")
            {
                if (candidate.Secured || candidate.Person.IsAngry)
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
                            Vector2.right,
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
                            Vector2.right,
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
                        "ReadingBusInfoWest",
                        "Loop",
                        Vector2.left,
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
            Vector3 position;
            Vector3 focus;
            string action;
            var talking = false;
            var reaching = false;

            if (_sceneElapsed < 3f)
            {
                position = AccompliceStandby;
                focus = Vector3.left;
                action = "STANDBY";
            }
            else if (_sceneElapsed < 4.5f)
            {
                position = Vector3.Lerp(
                    AccompliceStandby,
                    WarmPartner,
                    Mathf.InverseLerp(3f, 4.5f, _sceneElapsed));
                focus = WarmDecoyAnchor;
                action = "MOVING";
            }
            else if (_sceneElapsed < 8f)
            {
                position = WarmPartner;
                focus = _warmDecoy.Person.transform.position;
                action = "CHATTING";
                talking = true;
            }
            else if (_sceneElapsed < 12f)
            {
                position = Vector3.Lerp(
                    WarmPartner,
                    Event1Partner,
                    Mathf.InverseLerp(8f, 12f, _sceneElapsed));
                focus = Event1TargetAnchor;
                action = "MOVING";
            }
            else if (_sceneElapsed < 32f)
            {
                position = Event1Partner;
                focus = (Event1TargetAnchor + Event1DecoyAnchor) * 0.5f;
                action = "ASKING DIRECTIONS";
                talking = true;
            }
            else if (_sceneElapsed < 39f)
            {
                position = Vector3.Lerp(
                    Event1Partner,
                    Event2Partner,
                    Mathf.InverseLerp(32f, 39f, _sceneElapsed));
                focus = Event2TargetAnchor;
                action = "MOVING";
            }
            else if (_sceneElapsed < 59f)
            {
                position = Event2Partner;
                focus = (Event2TargetAnchor + Event2HiddenAnchor) * 0.5f;
                action = "CHATTING";
                talking = true;
            }
            else if (_sceneElapsed < 72f)
            {
                position = Vector3.Lerp(
                    Event2Partner,
                    BoardingPartner,
                    Mathf.InverseLerp(59f, 72f, _sceneElapsed));
                focus = QueueFrontAnchor;
                action = "MOVING TO BUS";
            }
            else if (_sceneElapsed < 94f)
            {
                position = BoardingPartner;
                focus = new Vector3(4.45f, 2.7f, 0f);
                action = "FINDING TICKET";
                reaching = true;
            }
            else if (_sceneElapsed < 102f)
            {
                position = Vector3.Lerp(
                    BoardingPartner,
                    AccompliceStandby,
                    Mathf.InverseLerp(94f, 102f, _sceneElapsed));
                focus = AccompliceStandby;
                action = "LEAVING";
            }
            else
            {
                position = AccompliceStandby;
                focus = Vector3.left;
                action = "STANDBY";
            }

            var moveDelta = position - _accomplice.transform.position;
            _accomplice.transform.position = position;
            _accomplice.SetTalking(talking, focus - position);
            _accomplice.SetReaching(reaching);
            _accomplice.SetFacing(
                moveDelta.sqrMagnitude > 0.0001f ? moveDelta : focus - position,
                true);
            _accomplice.SetActionLabel(action);
            ApplyAccompliceSprite(
                moveDelta,
                focus - position,
                talking,
                reaching);
            _accomplice.SetWorldSortingOrder(
                40 - Mathf.RoundToInt(_accomplice.transform.position.y * 3f));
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
                    _sceneElapsed >= 4.5f && _sceneElapsed < 5.8f ||
                    _sceneElapsed >= 12f && _sceneElapsed < 13.5f ||
                    _sceneElapsed >= 39f && _sceneElapsed < 40.5f;
                _accompliceSpriteActor.PlayAction(
                    greetingBeat ? "GreetingWest" : "TalkingWest",
                    "Loop",
                    Vector2.left,
                    true);
                return;
            }

            if (moveDelta.sqrMagnitude > 0.000001f)
            {
                _accompliceSpriteActor.SetMotion((Vector2)moveDelta, true);
                return;
            }

            var idleFacing = reaching && focusDirection.sqrMagnitude > 0.0001f
                ? (Vector2)focusDirection
                : Vector2.left;
            _accompliceSpriteActor.SetMotion(idleFacing, false);
        }

        private void UpdateBackgroundLife()
        {
            foreach (var walker in _ambientWalkers)
            {
                var distance = Vector3.Distance(walker.Start, walker.End);
                var rawDistance = walker.Offset + _sceneElapsed * walker.Speed;
                var travelled = Mathf.PingPong(rawDistance, distance);
                var t = distance > 0.001f ? travelled / distance : 0f;
                var position = Vector3.Lerp(walker.Start, walker.End, t);
                var movingForward = distance <= 0.001f ||
                                    Mathf.Repeat(rawDistance, distance * 2f) < distance;
                var cuePhase = Mathf.Repeat(
                    _sceneElapsed + walker.CueIndex * 3.7f,
                    18f);
                var phoneOnly = cuePhase >= 3f && cuePhase < 8f;
                var distractedOnly = cuePhase >= 10f && cuePhase < 15f;
                SetCandidate(
                    walker.Candidate,
                    position,
                    distractedOnly ? CandidateStage.Open : CandidateStage.Alert,
                    phoneOnly ? PhoneStage.Exposed : PhoneStage.Hidden,
                    (walker.End - walker.Start) * (movingForward ? 1f : -1f),
                    phoneOnly
                        ? "PHONE EXPOSED / ALERT"
                        : distractedOnly
                            ? "DISTRACTED / PHONE HIDDEN"
                            : "PASSING THROUGH");
                ApplyCandidateVisuals(walker.Candidate);
            }

            if (_sceneElapsed < 68f || _sceneElapsed >= 105f)
            {
                _bus.SetActive(false);
            }
            else
            {
                _bus.SetActive(true);
                Vector3 position;
                if (_sceneElapsed < 72f)
                {
                    position = Vector3.Lerp(
                        new Vector3(10.5f, 3.65f, 0f),
                        new Vector3(2.9f, 3.65f, 0f),
                        Mathf.InverseLerp(68f, 72f, _sceneElapsed));
                }
                else if (_sceneElapsed < 100f)
                {
                    position = new Vector3(2.9f, 3.65f, 0f);
                }
                else
                {
                    position = Vector3.Lerp(
                        new Vector3(2.9f, 3.65f, 0f),
                        new Vector3(-10.5f, 3.65f, 0f),
                        Mathf.InverseLerp(100f, 105f, _sceneElapsed));
                }
                _bus.transform.position = position;
            }
        }

        private void UpdateTracker()
        {
            UpdateEventRow(0, _event1Target, "DIRECTIONS", 12f, 15f, 32f, 42f);
            UpdateEventRow(1, _event2Target, "CONVERSATION", 39f, 42f, 59f, 68f);
            UpdateEventRow(2, _event3Target, "BOARDING", 72f, 75f, 91f, 102f);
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

            if (_sceneElapsed >= 3f && _sceneElapsed < 8f)
            {
                _hud.SetInstruction(
                    "DECOY: the person is distracted, but check whether any phone is exposed.");
            }
            else if (_sceneElapsed >= 12f && _sceneElapsed < 35f)
            {
                _hud.SetInstruction(
                    "Directions affect two people. Inspect both and watch phone exposure and attention.");
            }
            else if (_sceneElapsed >= 39f && _sceneElapsed < 62f)
            {
                _hud.SetInstruction(
                    "All three are distracted. One secured their phone first — compare exposure.");
            }
            else if (_sceneElapsed >= 72f && _sceneElapsed < 94f)
            {
                _hud.SetInstruction(
                    "Some passengers expose phones but stay alert; others are distracted without one.");
            }
            else
            {
                _hud.SetInstruction(
                    "Watch your accomplice, then inspect every person affected by the event.");
            }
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
                        : "Crew operative — select a civilian to inspect.",
                    screen);
                return;
            }
            var candidate = FindCandidate(person);

            if (candidate == null || !candidate.Active || candidate.Secured || candidate.Missed)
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
            _hud.SetActionTarget(candidate.Person.transform);
            SetFlow(FlowState.Focus);
        }

        private void CancelSelection()
        {
            if (_flow != FlowState.Focus && _flow != FlowState.Observe)
            {
                return;
            }

            if (_selectedCandidate != null)
            {
                _selectedCandidate.Person.SetSelected(false);
                _selectedCandidate.Person.SetAwarenessVisible(false);
            }
            _selectedCandidate = null;
            _hud.SetActionTarget(null);
            SetFlow(FlowState.Observe);
        }

        private void Send()
        {
            if (_flow != FlowState.Focus || _selectedCandidate == null)
            {
                return;
            }

            _activeTarget = _selectedCandidate;
            _returnAnchor = _activeTarget.SafeAnchor;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("APPROACHING FROM BEHIND");
            _thief.PulseCrewMarker();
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
            _returnAnchor = TheftAttemptPositioning.ShortAbortDestination(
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
                BeginRetreat(
                    "TARGET LEFT — the thief returned empty-handed.",
                    WaitingColor);
                return;
            }

            var contact = ContactPoint(_activeTarget);
            switch (_flow)
            {
                case FlowState.Approaching:
                    MoveThiefToward(contact, ApproachSpeed);
                    if (Vector3.Distance(_thief.transform.position, contact) <= 0.08f)
                    {
                        _arrivalElapsed = 0f;
                        _thief.SetActionLabel("BEHIND TARGET / HOLD");
                        SetFlow(FlowState.ArrivalPause);
                    }
                    break;

                case FlowState.ArrivalPause:
                    MoveThiefToward(contact, ApproachSpeed);
                    _arrivalElapsed += Time.deltaTime;
                    if (_arrivalElapsed >= ArrivalPause)
                    {
                        _stealElapsed = 0f;
                        _thief.SetReaching(true);
                        _thief.SetActionLabel("REACHING");
                        SetFlow(FlowState.Stealing);
                    }
                    break;

                case FlowState.Stealing:
                    MoveThiefToward(contact, ApproachSpeed);
                    _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                    _hud.SetStealProgress(_stealElapsed / StealDuration);
                    if (_stealElapsed >= StealDuration)
                    {
                        ResolveAttemptCompletion();
                    }
                    break;
            }
        }

        private void ResolveAttemptCompletion()
        {
            if (_activeTarget == null)
            {
                return;
            }

            switch (TheftWindowEvaluator.EvaluateAtTheft(
                        _activeTarget.Phone == PhoneStage.Exposed,
                        _activeTarget.Person.IsFullyNarrowed))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    break;
                case TheftWindowResult.NoPhone:
                    _thief.SetReaching(false);
                    _thief.SetCarryingPhone(false);
                    BeginRetreat(
                        "NO PHONE — the thief reached the target but found nothing to take.",
                        WaitingColor);
                    break;
                case TheftWindowResult.Caught:
                    ResolveCaught();
                    break;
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
            _stars++;
            _hud.SetStars(_stars);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            _endAfterRetreat = _stars >= 3;
            BeginRetreat($"EVENT {_activeTarget.EventIndex + 1} SECURED  ★", StarColor);
        }

        private void ResolveCaught()
        {
            if (_activeTarget == null)
            {
                return;
            }

            if (_activeTarget.IsTrueTarget)
            {
                _activeTarget.Missed = true;
            }
            _activeTarget.Person.SetAngry(true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            BeginRetreat(
                $"CAUGHT — EVENT {_activeTarget.EventIndex + 1} was not distracted.",
                MissedColor);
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
            SetFlow(FlowState.Retreating);
            ShowFeedback(feedback, color, 3f);
        }

        private void UpdateRetreat()
        {
            MoveThiefToward(_returnAnchor, RetreatSpeed);
            if (Vector3.Distance(_thief.transform.position, _returnAnchor) > 0.03f)
            {
                return;
            }

            _thief.transform.position = _returnAnchor;
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("SAFE POSITION");
            if (_activeTarget != null)
            {
                _activeTarget.Person.SetAwarenessVisible(false);
            }
            _activeTarget = null;

            if (_endAfterRetreat || _sceneElapsed >= SceneDuration)
            {
                EndScene();
            }
            else
            {
                SetFlow(FlowState.Observe);
            }
        }

        private void MoveThiefToward(Vector3 destination, float speed)
        {
            var delta = destination - _thief.transform.position;
            if (delta.sqrMagnitude > 0.0001f)
            {
                _thief.SetFacing(delta);
            }
            _thief.transform.position = Vector3.MoveTowards(
                _thief.transform.position,
                destination,
                speed * Time.deltaTime);
        }

        private static Vector3 ContactPoint(CandidateSlot candidate)
        {
            var facing = candidate.AttentionDirection.sqrMagnitude > 0.001f
                ? candidate.AttentionDirection.normalized
                : Vector2.up;
            return candidate.Person.transform.position - (Vector3)(facing * 0.55f);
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
                return Vector3.Lerp(
                    entry,
                    anchor,
                    Mathf.InverseLerp(entryStart, entryEnd, time));
            }
            if (time < exitStart)
            {
                return anchor;
            }
            return Vector3.Lerp(
                anchor,
                exit,
                Mathf.InverseLerp(exitStart, exitEnd, time));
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
    }
}
