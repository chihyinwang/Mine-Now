using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public sealed class HighStreetScene2Controller : MonoBehaviour
    {
        private const float SceneDuration = 120f;
        private const float PersonScale = 0.52f;
        private const float ApproachSpeed = 1.4f;
        private const float RetreatSpeed = 2.15f;
        private const float ArrivalPause = 0.3f;
        private const float StealDuration = ThiefController.StealDurationSeconds;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color PhoneWarningColor = new(1f, 0.54f, 0.2f, 1f);

        private static readonly Vector3 ThiefStart = new(0f, -2.15f, 0f);
        private static readonly Vector3 PerformerPosition = new(-0.35f, 0.05f, 0f);
        private static readonly Vector3 FoodQueueBack = new(4.85f, -0.65f, 0f);
        private static readonly Vector3 FoodCounter = new(5.05f, 0.2f, 0f);
        private static readonly Vector3 FoodEntrance = new(10.6f, -0.65f, 0f);
        private static readonly Vector3 FoodExit = new(10.6f, -0.95f, 0f);
        private static readonly Vector3 CafeEntry = new(-10.6f, 1.15f, 0f);
        private static readonly Vector3 CafeDoor = new(0.35f, 2.65f, 0f);
        private static readonly Vector3 CafeExit = new(10.6f, 1.55f, 0f);

        private enum TargetStage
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
            InHand,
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

        private sealed class TargetSlot
        {
            public int Index;
            public TutorialGeometryPerson Person;
            public TargetStage Stage;
            public PhoneStage Phone;
            public Vector2 AttentionDirection;
            public Vector2 TravelDirection;
            public bool Secured;
            public bool Missed;
            public bool IsActive;
        }

        private sealed class LaneWalker
        {
            public TutorialGeometryPerson Person;
            public float StartX;
            public float EndX;
            public float Y;
            public float Speed;
            public float InitialX;
        }

        private sealed class FoodCustomer
        {
            public TutorialGeometryPerson Person;
            public float PhaseOffset;
            public Vector3 LastPosition;
        }

        private sealed class CafeCustomer
        {
            public TutorialGeometryPerson Person;
            public float PhaseOffset;
            public Vector3 LastPosition;
        }

        private TutorialGeometryPerson _thief;
        private TutorialGeometryPerson _performer;
        private TutorialGeometryPerson _audienceA;
        private TutorialGeometryPerson _audienceB;
        private readonly List<LaneWalker> _laneWalkers = new();
        private readonly List<FoodCustomer> _foodCustomers = new();
        private readonly List<CafeCustomer> _cafeCustomers = new();
        private readonly List<TutorialGeometryPerson> _civilianDecoys = new();
        private TargetSlot[] _targets;
        private HighStreetScene2HUD _hud;
        private TargetSlot _selectedTarget;
        private TutorialGeometryPerson _selectedCivilian;
        private TargetSlot _activeTarget;
        private TutorialGeometryPerson _activePerson;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _arrivalElapsed;
        private float _stealElapsed;
        private float _feedbackUntil;
        private int _stars;
        private bool _debugVisible;
        private bool _endAfterRetreat;
        private Vector3 _returnAnchor = ThiefStart;

        public void Initialize(Transform root)
        {
            BuildPeople(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<HighStreetScene2HUD>();
            _hud.Initialize(canvas, Send, CancelSelection, Abort, Restart, SeekToTime);

            Restart();
        }

        private void BuildPeople(Transform root)
        {
            var target1 = CreatePerson(
                root,
                "Target 1 — Shop Window",
                "TARGET 1",
                new Vector3(-10.6f, 1.75f, 0f),
                new Color(0.2f, 0.72f, 0.9f, 1f),
                true,
                true);
            var target2 = CreatePerson(
                root,
                "Target 2 — Street Performer",
                "TARGET 2",
                new Vector3(10.6f, 1.2f, 0f),
                new Color(0.72f, 0.42f, 0.94f, 1f),
                true,
                true);
            var target3 = CreatePerson(
                root,
                "Target 3 — Food Queue",
                "TARGET 3",
                new Vector3(10.6f, 0.45f, 0f),
                new Color(0.96f, 0.55f, 0.2f, 1f),
                true,
                true);

            _targets = new[]
            {
                new TargetSlot
                {
                    Index = 0,
                    Person = target1,
                    TravelDirection = Vector2.right,
                    AttentionDirection = Vector2.up
                },
                new TargetSlot
                {
                    Index = 1,
                    Person = target2,
                    TravelDirection = Vector2.left,
                    AttentionDirection = Vector2.down
                },
                new TargetSlot
                {
                    Index = 2,
                    Person = target3,
                    TravelDirection = Vector2.right,
                    AttentionDirection = Vector2.down
                }
            };

            _thief = CreatePerson(
                root,
                "Player Thief",
                "PLAYER",
                ThiefStart,
                new Color(0.94f, 0.25f, 0.27f, 1f),
                false,
                false);

            _performer = CreatePerson(
                root,
                "Street Performer",
                string.Empty,
                PerformerPosition,
                new Color(0.18f, 0.62f, 0.48f, 1f),
                false,
                true);
            _civilianDecoys.Add(_performer);
            _performer.SetFacing(Vector2.down, true);
            _performer.SetGreeting(true);
            _performer.SetActionLabel("PLAYING MUSIC  ♪");
            CreateGuitar(_performer.transform);

            _audienceA = CreatePerson(
                root,
                "Performer Audience A",
                string.Empty,
                new Vector3(-1.18f, 0.05f, 0f),
                new Color(0.34f, 0.56f, 0.86f, 1f),
                false,
                true);
            _audienceB = CreatePerson(
                root,
                "Performer Audience B",
                string.Empty,
                new Vector3(0.54f, 0.08f, 0f),
                new Color(0.82f, 0.46f, 0.56f, 1f),
                false,
                true);
            _civilianDecoys.Add(_audienceA);
            _civilianDecoys.Add(_audienceB);
            _audienceA.SetFacing(PerformerPosition - _audienceA.transform.position, true);
            _audienceB.SetFacing(PerformerPosition - _audienceB.transform.position, true);
            _audienceA.ClearActionLabel();
            _audienceB.ClearActionLabel();

            AddLaneWalker(
                root,
                "Upper Flow Walker A",
                6.8f,
                -6.8f,
                0.8f,
                0.42f,
                5.8f,
                new Color(0.36f, 0.58f, 0.88f, 1f));
            AddLaneWalker(
                root,
                "Upper Flow Walker B",
                6.8f,
                -6.8f,
                -0.6f,
                0.36f,
                -4.2f,
                new Color(0.86f, 0.4f, 0.5f, 1f));
            AddLaneWalker(
                root,
                "Lower Flow Walker A",
                -6.8f,
                6.8f,
                -1.45f,
                0.4f,
                -6.4f,
                new Color(0.34f, 0.7f, 0.54f, 1f));
            AddLaneWalker(
                root,
                "Lower Flow Walker B",
                -6.8f,
                6.8f,
                -1.9f,
                0.35f,
                2.8f,
                new Color(0.88f, 0.64f, 0.3f, 1f));

            AddFoodCustomer(
                root,
                "Food Queue Customer A",
                4f,
                new Color(0.42f, 0.48f, 0.86f, 1f));
            AddFoodCustomer(
                root,
                "Food Queue Customer B",
                12f,
                new Color(0.3f, 0.7f, 0.68f, 1f));
            AddCafeCustomer(
                root,
                "Shop Customer A — Entering / Leaving",
                2f,
                new Color(0.72f, 0.5f, 0.82f, 1f));
            AddCafeCustomer(
                root,
                "Shop Customer B — Entering / Leaving",
                16f,
                new Color(0.32f, 0.68f, 0.76f, 1f));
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
            return person;
        }

        private static void CreateGuitar(Transform performer)
        {
            TutorialGeometryFactory.Disc(
                "Guitar Body",
                performer,
                new Vector3(0.3f, 0.55f, 0f),
                0.24f,
                new Color(0.62f, 0.3f, 0.1f, 1f),
                38);
            var neck = TutorialGeometryFactory.Quad(
                "Guitar Neck",
                performer,
                new Vector3(-0.02f, 0.83f, 0f),
                new Vector2(0.62f, 0.1f),
                new Color(0.42f, 0.2f, 0.08f, 1f),
                37);
            neck.transform.localRotation = Quaternion.Euler(0f, 0f, -38f);
        }

        private void AddLaneWalker(
            Transform root,
            string name,
            float startX,
            float endX,
            float y,
            float speed,
            float initialX,
            Color color)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                new Vector3(initialX, y, 0f),
                color,
                false,
                true);
            person.ClearActionLabel();
            person.SetFacing(new Vector2(Mathf.Sign(endX - startX), 0f), true);
            _laneWalkers.Add(new LaneWalker
            {
                Person = person,
                StartX = startX,
                EndX = endX,
                Y = y,
                Speed = speed,
                InitialX = initialX
            });
            _civilianDecoys.Add(person);
        }

        private void AddFoodCustomer(
            Transform root,
            string name,
            float phaseOffset,
            Color color)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                FoodQueueBack,
                color,
                false,
                true);
            person.ClearActionLabel();
            _foodCustomers.Add(new FoodCustomer
            {
                Person = person,
                PhaseOffset = phaseOffset,
                LastPosition = FoodQueueBack
            });
            _civilianDecoys.Add(person);
        }

        private void AddCafeCustomer(
            Transform root,
            string name,
            float phaseOffset,
            Color color)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                CafeEntry,
                color,
                false,
                true);
            person.ClearActionLabel();
            _cafeCustomers.Add(new CafeCustomer
            {
                Person = person,
                PhaseOffset = phaseOffset,
                LastPosition = CafeEntry
            });
            _civilianDecoys.Add(person);
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            _sceneElapsed = 0f;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _feedbackUntil = 0f;
            _stars = 0;
            _endAfterRetreat = false;
            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _hud.SetActionTarget(null);
            _returnAnchor = ThiefStart;

            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.up, true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetAngry(false);
            _thief.SetActionLabel("SAFE POSITION");

            foreach (var target in _targets)
            {
                target.Stage = TargetStage.Hidden;
                target.Phone = PhoneStage.Hidden;
                target.Secured = false;
                target.Missed = false;
                target.IsActive = false;
                target.Person.gameObject.SetActive(false);
                target.Person.SetSelected(false);
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAttention(false, target.AttentionDirection, true);
                target.Person.SetAwarenessVisible(false);
            }

            foreach (var walker in _laneWalkers)
            {
                walker.Person.gameObject.SetActive(true);
                walker.Person.transform.position = new Vector3(walker.InitialX, walker.Y, 0f);
                walker.Person.SetFacing(
                    new Vector2(Mathf.Sign(walker.EndX - walker.StartX), 0f),
                    true);
            }
            foreach (var civilian in _civilianDecoys)
            {
                civilian.SetSelected(false);
                civilian.SetPhoneExposed(false);
                civilian.SetCarryingPhone(false);
                civilian.SetAttention(false, Vector2.up, true);
                civilian.SetAwarenessVisible(false);
            }

            _performer.gameObject.SetActive(true);
            _performer.transform.position = PerformerPosition;
            _performer.SetGreeting(true);
            _performer.SetActionLabel("PLAYING MUSIC  ♪");
            _audienceA.gameObject.SetActive(true);
            _audienceB.gameObject.SetActive(true);
            _audienceA.transform.position = new Vector3(-1.18f, 0.05f, 0f);
            _audienceB.transform.position = new Vector3(0.54f, 0.08f, 0f);

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.SetDebugTimelineTime(0f);
            _hud.HideSummary();
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateTracker();
        }

        private void SeekToTime(float seconds)
        {
            Time.timeScale = 1f;
            _sceneElapsed = Mathf.Clamp(seconds, 0f, SceneDuration);
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _feedbackUntil = 0f;
            _stars = 0;
            _endAfterRetreat = false;

            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }

            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _hud.SetActionTarget(null);
            _returnAnchor = ThiefStart;
            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.up, true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetAngry(false);
            _thief.SetActionLabel("DEBUG HOLD POSITION");

            foreach (var target in _targets)
            {
                target.Stage = TargetStage.Hidden;
                target.Phone = PhoneStage.Hidden;
                target.Secured = false;
                target.Missed = false;
                target.IsActive = false;
                target.Person.gameObject.SetActive(false);
                target.Person.SetSelected(false);
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAwarenessVisible(false);
            }

            SetFlow(FlowState.Observe);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.HideSummary();
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _hud.SetDebugTimelineTime(_sceneElapsed);
            ShowFeedback(
                $"DEBUG SEEK  {Mathf.FloorToInt(_sceneElapsed) / 60:00}:" +
                $"{Mathf.FloorToInt(_sceneElapsed) % 60:00}",
                new Color(0.45f, 0.9f, 0.84f, 1f),
                2f);
        }

        private void Update()
        {
            UpdateKeyboardShortcuts();
            if (_flow == FlowState.Ended)
            {
                return;
            }

            _sceneElapsed = Mathf.Min(SceneDuration, _sceneElapsed + Time.deltaTime);
            UpdateTimeline();
            UpdateBackgroundLife();
            if (_selectedCivilian != null && !_selectedCivilian.gameObject.activeInHierarchy &&
                (_flow == FlowState.Observe || _flow == FlowState.Focus))
            {
                CancelSelection();
            }
            UpdateAttempt();
            UpdateTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _hud.SetDebugTimelineTime(_sceneElapsed);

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
                if (_flow == FlowState.Approaching ||
                    _flow == FlowState.ArrivalPause ||
                    _flow == FlowState.Stealing)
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

            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                _debugVisible = !_debugVisible;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                Restart();
            }

            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                _hud.ToggleDebugTimeline();
            }

            var shiftHeld = Keyboard.current.leftShiftKey.isPressed ||
                            Keyboard.current.rightShiftKey.isPressed;
            if (shiftHeld && Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SeekToTime(30f);
                return;
            }
            if (shiftHeld && Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SeekToTime(60f);
                return;
            }
            if (shiftHeld && Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                SeekToTime(90f);
                return;
            }
            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(30f);
                return;
            }
            if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(60f);
                return;
            }
            if (Keyboard.current.f7Key.wasPressedThisFrame)
            {
                SeekToTime(90f);
                return;
            }

            if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SelectTargetByIndex(0);
            }
            else if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                     Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SelectTargetByIndex(1);
            }
            else if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                     Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                SelectTargetByIndex(2);
            }

            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Send();
            }

            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                Abort();
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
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

        private void SelectTargetByIndex(int index)
        {
            if (index < 0 || index >= _targets.Length)
            {
                return;
            }

            var target = _targets[index];
            if (target.IsActive && !target.Secured && !target.Missed)
            {
                SelectTarget(target);
            }
        }

        private void UpdateTimeline()
        {
            UpdateTarget1();
            UpdateTarget2();
            UpdateTarget3();

            foreach (var target in _targets)
            {
                ApplyTargetVisuals(target);
            }

            if (_selectedTarget != null &&
                (!_selectedTarget.IsActive || _selectedTarget.Secured || _selectedTarget.Missed) &&
                !IsAttemptInProgress())
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
                _selectedTarget = null;
                SetFlow(FlowState.Observe);
            }
        }

        private void UpdateTarget1()
        {
            var target = _targets[0];
            target.IsActive = _sceneElapsed >= 8f && _sceneElapsed < 42f;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= 42f && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            target.Person.transform.position = new Vector3(
                Mathf.Lerp(-10.6f, 10.6f, Mathf.InverseLerp(8f, 42f, _sceneElapsed)),
                1.75f,
                0f);
            target.Phone = target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed;

            if (_sceneElapsed < 12f)
            {
                target.Stage = TargetStage.Alert;
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("PHONE EXPOSED / WALKING");
            }
            else if (_sceneElapsed < 15f)
            {
                target.Stage = TargetStage.Narrowing;
                target.AttentionDirection = Vector2.up;
                target.Person.SetFacing(Vector2.up);
                target.Person.SetActionLabel("LOOKING AT SHOP WINDOW");
            }
            else if (_sceneElapsed < 35f)
            {
                target.Stage = TargetStage.Open;
                target.AttentionDirection = Vector2.up;
                target.Person.SetFacing(Vector2.up);
                target.Person.SetActionLabel("DISTRACTED BY SHOP WINDOW");
            }
            else if (_sceneElapsed < 38f)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("LOOKING FORWARD AGAIN");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }
        }

        private void UpdateTarget2()
        {
            var target = _targets[1];
            target.IsActive = _sceneElapsed >= 30f && _sceneElapsed < 76f;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= 76f && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            target.Person.transform.position = EvaluateTarget2Position(_sceneElapsed);

            var performerDirection = (Vector2)(PerformerPosition - target.Person.transform.position);
            if (performerDirection.sqrMagnitude <= 0.001f)
            {
                performerDirection = Vector2.down;
            }
            target.AttentionDirection = performerDirection.normalized;

            if (target.Secured)
            {
                target.Phone = PhoneStage.Stolen;
            }
            else if (_sceneElapsed < 40f)
            {
                target.Phone = PhoneStage.Hidden;
            }
            else if (_sceneElapsed < 47f)
            {
                target.Phone = PhoneStage.InHand;
            }
            else
            {
                target.Phone = PhoneStage.Exposed;
            }

            if (_sceneElapsed < 38f)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetFacing(Vector2.left);
                target.Person.SetActionLabel("PHONE HIDDEN / WALKING");
            }
            else if (_sceneElapsed < 40f)
            {
                target.Stage = TargetStage.Narrowing;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetActionLabel("NOTICES PERFORMER / STOPS");
            }
            else if (_sceneElapsed < 47f)
            {
                target.Stage = TargetStage.Open;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetReaching(true);
                target.Person.SetActionLabel("STOPPED / FILMING / PHONE IN HAND");
            }
            else if (_sceneElapsed < 49f)
            {
                target.Stage = TargetStage.Open;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetActionLabel("PHONE LEFT IN OUTER POCKET");
            }
            else if (_sceneElapsed < 52f)
            {
                target.Stage = TargetStage.Narrowing;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetActionLabel("WALKS WHILE WATCHING PERFORMER");
            }
            else if (_sceneElapsed < 66f)
            {
                target.Stage = TargetStage.Open;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetActionLabel("DISTRACTED / PHONE EXPOSED / WALKING");
            }
            else if (_sceneElapsed < 69f)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.left;
                target.Person.SetFacing(Vector2.left);
                target.Person.SetActionLabel("LOOKING FORWARD AGAIN");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.left;
                target.Person.SetFacing(Vector2.left);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }
        }

        private static Vector3 EvaluateTarget2Position(float time)
        {
            var filmingAnchor = new Vector3(2.65f, 0.95f, 0f);
            if (time < 38f)
            {
                return Vector3.Lerp(
                    new Vector3(10.6f, 1.18f, 0f),
                    filmingAnchor,
                    Mathf.InverseLerp(30f, 38f, time));
            }

            if (time < 49f)
            {
                return filmingAnchor;
            }

            if (time < 69f)
            {
                var t = Mathf.InverseLerp(49f, 69f, time);
                return new Vector3(
                    Mathf.Lerp(filmingAnchor.x, -4.6f, t),
                    0.95f - Mathf.Sin(t * Mathf.PI) * 0.3f,
                    0f);
            }

            return Vector3.Lerp(
                new Vector3(-4.6f, 0.95f, 0f),
                new Vector3(-10.6f, 1.18f, 0f),
                Mathf.InverseLerp(69f, 76f, time));
        }

        private void UpdateTarget3()
        {
            var target = _targets[2];
            target.IsActive = _sceneElapsed >= 60f && _sceneElapsed < 112f;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= 112f && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            target.Person.transform.position = EvaluateTarget3Position(_sceneElapsed);
            target.AttentionDirection = Vector2.down;
            target.Phone = target.Secured
                ? PhoneStage.Stolen
                : (_sceneElapsed >= 82f ? PhoneStage.Exposed : PhoneStage.Hidden);

            if (_sceneElapsed < 68f)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetFacing(FoodQueueBack - target.Person.transform.position);
                target.Person.SetActionLabel("WALKING TO FOOD STALL");
            }
            else if (_sceneElapsed < 82f)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetFacing(Vector2.up);
                target.Person.SetActionLabel("IN QUEUE / APPROACH BLOCKED");
            }
            else if (_sceneElapsed < 84f)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetFacing(Vector2.down);
                target.Person.SetActionLabel("PURCHASED / PHONE EXPOSED");
            }
            else if (_sceneElapsed < 87f)
            {
                target.Stage = TargetStage.Narrowing;
                target.Person.SetFacing(Vector2.down);
                target.Person.SetActionLabel("READING RECEIPT / LEAVING QUEUE");
            }
            else if (_sceneElapsed < 103f)
            {
                target.Stage = TargetStage.Open;
                target.Person.SetFacing(Vector2.down);
                target.Person.SetActionLabel("DISTRACTED IN LOWER FLOW");
            }
            else if (_sceneElapsed < 106f)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("PUTTING RECEIPT AWAY");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }
        }

        private static Vector3 EvaluateTarget3Position(float time)
        {
            if (time < 68f)
            {
                return Vector3.Lerp(
                    new Vector3(10.6f, -0.9f, 0f),
                    FoodQueueBack,
                    Mathf.InverseLerp(60f, 68f, time));
            }

            if (time < 74f)
            {
                return Vector3.Lerp(
                    FoodQueueBack,
                    new Vector3(5.0f, -0.25f, 0f),
                    Mathf.InverseLerp(68f, 74f, time));
            }

            if (time < 79f)
            {
                return Vector3.Lerp(
                    new Vector3(5.0f, -0.25f, 0f),
                    new Vector3(5.02f, 0.02f, 0f),
                    Mathf.InverseLerp(74f, 79f, time));
            }

            if (time < 82f)
            {
                return Vector3.Lerp(
                    new Vector3(5.02f, 0.02f, 0f),
                    FoodCounter,
                    Mathf.InverseLerp(79f, 82f, time));
            }

            if (time < 84f)
            {
                return Vector3.Lerp(
                    FoodCounter,
                    new Vector3(5.58f, -0.08f, 0f),
                    Mathf.InverseLerp(82f, 84f, time));
            }

            if (time < 87f)
            {
                return Vector3.Lerp(
                    new Vector3(5.58f, -0.08f, 0f),
                    new Vector3(5.2f, -1.22f, 0f),
                    Mathf.InverseLerp(84f, 87f, time));
            }

            if (time < 103f)
            {
                var t = Mathf.InverseLerp(87f, 103f, time);
                return new Vector3(
                    Mathf.Lerp(5.2f, 7.75f, t),
                    -1.22f + Mathf.Sin(t * Mathf.PI) * 0.12f,
                    0f);
            }

            return Vector3.Lerp(
                new Vector3(7.75f, -1.22f, 0f),
                new Vector3(10.6f, -1.22f, 0f),
                Mathf.InverseLerp(103f, 112f, time));
        }

        private void ApplyTargetVisuals(TargetSlot target)
        {
            if (!target.IsActive)
            {
                return;
            }

            if (target.Index != 1 || target.Phone != PhoneStage.InHand)
            {
                target.Person.SetReaching(false);
            }

            target.Person.SetPhoneExposed(target.Phone == PhoneStage.Exposed);
            target.Person.SetCarryingPhone(target.Phone == PhoneStage.InHand);

            switch (target.Stage)
            {
                case TargetStage.Narrowing:
                    target.Person.SetAttention(true, target.AttentionDirection, false);
                    break;
                case TargetStage.Open:
                    target.Person.SetAttention(true, target.AttentionDirection, true);
                    break;
                case TargetStage.Recovering:
                    target.Person.SetAttention(false, target.AttentionDirection, false);
                    break;
                default:
                    target.Person.SetAttention(false, target.AttentionDirection, true);
                    break;
            }

            var showAwareness = target == _selectedTarget ||
                                (target == _activeTarget && IsAttemptInProgress());
            target.Person.SetAwarenessVisible(showAwareness);

            if (target.Secured)
            {
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetActionLabel("PHONE SECURED  ★");
            }
        }

        private void UpdateBackgroundLife()
        {
            UpdateLaneWalkers();
            UpdateAudience();
            UpdateFoodQueue();
            UpdateCafeCustomers();
            _performer.SetGreeting(true);
            _performer.SetActionLabel("PLAYING MUSIC  ♪");
            ApplyDecoyCue(_performer, false, false, Vector2.down);
        }

        private void UpdateLaneWalkers()
        {
            for (var index = 0; index < _laneWalkers.Count; index++)
            {
                var walker = _laneWalkers[index];
                var distance = Mathf.Abs(walker.EndX - walker.StartX);
                var initialDistance = Mathf.Abs(walker.InitialX - walker.StartX);
                var rawDistance = initialDistance + _sceneElapsed * walker.Speed;
                var travelled = Mathf.PingPong(rawDistance, distance);
                var normalized = distance > 0.001f ? travelled / distance : 0f;
                walker.Person.transform.position = new Vector3(
                    Mathf.Lerp(walker.StartX, walker.EndX, normalized),
                    walker.Y,
                    0f);
                var movingForward = distance <= 0.001f ||
                                    Mathf.Repeat(rawDistance, distance * 2f) < distance;
                walker.Person.SetFacing(
                    Vector2.right *
                    Mathf.Sign(walker.EndX - walker.StartX) *
                    (movingForward ? 1f : -1f));

                var cuePhase = Mathf.Repeat(_sceneElapsed + index * 4.6f, 20f);
                ApplyDecoyCue(
                    walker.Person,
                    cuePhase >= 3f && cuePhase < 9f,
                    cuePhase >= 11f && cuePhase < 17f,
                    index % 2 == 0 ? Vector2.up : Vector2.down);
            }
        }

        private void UpdateAudience()
        {
            UpdateAudienceSlot(
                _audienceA,
                new Vector3(-1.18f, 0.05f, 0f),
                new Vector3(-10.6f, 0.2f, 0f),
                24f,
                31f,
                40f,
                48f,
                78f,
                85f,
                94f,
                102f);
            UpdateAudienceSlot(
                _audienceB,
                new Vector3(0.54f, 0.08f, 0f),
                new Vector3(10.6f, 0.22f, 0f),
                52f,
                59f,
                68f,
                76f,
                104f,
                111f,
                111f,
                120f);
            ApplyDecoyCue(
                _audienceA,
                false,
                _audienceA.gameObject.activeInHierarchy,
                PerformerPosition - _audienceA.transform.position);
            ApplyDecoyCue(
                _audienceB,
                false,
                _audienceB.gameObject.activeInHierarchy,
                PerformerPosition - _audienceB.transform.position);
        }

        private void UpdateAudienceSlot(
            TutorialGeometryPerson person,
            Vector3 anchor,
            Vector3 entry,
            float firstExitStart,
            float firstExitEnd,
            float firstEntryStart,
            float firstEntryEnd,
            float secondExitStart,
            float secondExitEnd,
            float secondEntryStart,
            float secondEntryEnd)
        {
            Vector3 position;
            var active = true;
            if (_sceneElapsed < firstExitStart)
            {
                position = anchor;
            }
            else if (_sceneElapsed < firstExitEnd)
            {
                position = Vector3.Lerp(
                    anchor,
                    entry,
                    Mathf.InverseLerp(firstExitStart, firstExitEnd, _sceneElapsed));
            }
            else if (_sceneElapsed < firstEntryStart)
            {
                active = false;
                position = entry;
            }
            else if (_sceneElapsed < firstEntryEnd)
            {
                position = Vector3.Lerp(
                    entry,
                    anchor,
                    Mathf.InverseLerp(firstEntryStart, firstEntryEnd, _sceneElapsed));
            }
            else if (_sceneElapsed < secondExitStart)
            {
                position = anchor;
            }
            else if (_sceneElapsed < secondExitEnd)
            {
                position = Vector3.Lerp(
                    anchor,
                    entry,
                    Mathf.InverseLerp(secondExitStart, secondExitEnd, _sceneElapsed));
            }
            else if (_sceneElapsed < secondEntryStart)
            {
                active = false;
                position = entry;
            }
            else if (_sceneElapsed < secondEntryEnd)
            {
                position = Vector3.Lerp(
                    entry,
                    anchor,
                    Mathf.InverseLerp(secondEntryStart, secondEntryEnd, _sceneElapsed));
            }
            else
            {
                position = anchor;
            }

            person.gameObject.SetActive(active);
            if (!active)
            {
                return;
            }

            var delta = position - person.transform.position;
            if (delta.sqrMagnitude > 0.0001f)
            {
                person.SetFacing(delta);
            }
            else
            {
                person.SetFacing(PerformerPosition - position);
            }
            person.transform.position = position;
        }

        private void UpdateFoodQueue()
        {
            for (var index = 0; index < _foodCustomers.Count; index++)
            {
                var customer = _foodCustomers[index];
                var phase = Mathf.Repeat(_sceneElapsed + customer.PhaseOffset, 24f);
                var active = true;
                Vector3 position;
                if (phase < 5f)
                {
                    position = FoodQueueBack;
                }
                else if (phase < 8f)
                {
                    position = Vector3.Lerp(
                        FoodQueueBack,
                        FoodCounter,
                        Mathf.InverseLerp(5f, 8f, phase));
                }
                else if (phase < 12f)
                {
                    position = FoodCounter;
                }
                else if (phase < 16f)
                {
                    position = Vector3.Lerp(
                        FoodCounter,
                        FoodExit,
                        Mathf.InverseLerp(12f, 16f, phase));
                }
                else if (phase < 20f)
                {
                    active = false;
                    position = FoodEntrance;
                }
                else
                {
                    position = Vector3.Lerp(
                        FoodEntrance,
                        FoodQueueBack,
                        Mathf.InverseLerp(20f, 24f, phase));
                }

                customer.Person.gameObject.SetActive(active);
                if (active)
                {
                    var delta = position - customer.LastPosition;
                    customer.Person.SetFacing(
                        delta.sqrMagnitude > 0.0001f ? delta : Vector2.up);
                    customer.Person.transform.position = position;
                    var cuePhase = Mathf.Repeat(_sceneElapsed + index * 7f, 19f);
                    ApplyDecoyCue(
                        customer.Person,
                        cuePhase >= 2f && cuePhase < 8f,
                        cuePhase >= 11f && cuePhase < 16f,
                        Vector2.up);
                }
                customer.LastPosition = position;
            }
        }

        private void UpdateCafeCustomers()
        {
            foreach (var customer in _cafeCustomers)
            {
                var phase = Mathf.Repeat(_sceneElapsed + customer.PhaseOffset, 28f);
                Vector3 position;
                string action;
                var active = true;
                if (phase < 9f)
                {
                    position = Vector3.Lerp(
                        CafeEntry,
                        CafeDoor,
                        Mathf.InverseLerp(0f, 9f, phase));
                    action = "WALKING INTO SHOP";
                }
                else if (phase < 15f)
                {
                    position = CafeDoor;
                    active = false;
                    action = "INSIDE SHOP";
                }
                else
                {
                    position = Vector3.Lerp(
                        CafeDoor,
                        CafeExit,
                        Mathf.InverseLerp(15f, 28f, phase));
                    action = "LEFT SHOP / WALKING AWAY";
                }

                customer.Person.gameObject.SetActive(active);
                if (!active)
                {
                    customer.Person.transform.position = CafeDoor;
                    customer.LastPosition = CafeDoor;
                    continue;
                }

                var delta = position - customer.LastPosition;
                customer.Person.transform.position = position;
                customer.Person.SetFacing(
                    delta.sqrMagnitude > 0.0001f ? delta : Vector2.up);
                customer.Person.SetPhoneExposed(false);
                customer.Person.SetCarryingPhone(false);
                customer.Person.SetAttention(false, Vector2.up, true);
                customer.Person.SetAwarenessVisible(customer.Person == _selectedCivilian);
                customer.Person.SetActionLabel(action);
                customer.LastPosition = position;
            }
        }

        private void ApplyDecoyCue(
            TutorialGeometryPerson person,
            bool phoneExposed,
            bool distracted,
            Vector2 attention)
        {
            if (person == null || !person.gameObject.activeInHierarchy)
            {
                return;
            }

            person.SetPhoneExposed(phoneExposed);
            person.SetCarryingPhone(false);
            person.SetAttention(distracted, attention, true);
            person.SetAwarenessVisible(person == _selectedCivilian);
        }

        private void UpdateSelectionInput()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame ||
                (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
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
            if (hit == null)
            {
                CancelSelection();
                return;
            }

            var person = hit.GetComponent<TutorialGeometryPerson>();
            var target = FindTarget(person);
            if (target != null && target.IsActive && !target.Secured && !target.Missed)
            {
                SelectTarget(target);
                return;
            }

            if (person != null && _civilianDecoys.Contains(person) &&
                person.gameObject.activeInHierarchy)
            {
                SelectCivilian(person);
                return;
            }

            CancelSelection();
        }

        private void SelectTarget(TargetSlot target)
        {
            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
                _selectedCivilian = null;
            }

            _selectedTarget = target;
            target.Person.SetSelected(true);
            target.Person.SetAwarenessVisible(true);
            _hud.SetActionTarget(target.Person.transform);
            SetFlow(FlowState.Focus);

            if (target.Phone == PhoneStage.InHand)
            {
                ShowFeedback(
                    "This is phone snatch, not a pickpocket opportunity.",
                    PhoneWarningColor,
                    3f);
            }
            else if (target.Phone == PhoneStage.Hidden)
            {
                ShowFeedback("No exposed phone — observe only.", WaitingColor, 2.5f);
            }
            else if (target.Stage == TargetStage.Narrowing)
            {
                ShowFeedback(
                    "Phone exposed, but attention has not reached 45° yet.",
                    WaitingColor,
                    2.5f);
            }
            else if (target.Stage == TargetStage.Recovering ||
                     target.Stage == TargetStage.Departing)
            {
                ShowFeedback(
                    "Attention is returning — no new SEND accepted.",
                    MissedColor,
                    2.5f);
            }
            else if (target.Stage == TargetStage.Open)
            {
                ShowFeedback("Window open — approach from behind.", OpenColor, 2f);
            }
        }

        private void SelectCivilian(TutorialGeometryPerson person)
        {
            if (_flow != FlowState.Observe && _flow != FlowState.Focus)
            {
                return;
            }

            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
                _selectedTarget = null;
            }
            if (_selectedCivilian != null && _selectedCivilian != person)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }

            _selectedCivilian = person;
            person.SetSelected(true);
            person.SetAwarenessVisible(true);
            _hud.SetActionTarget(person.transform);
            SetFlow(FlowState.Focus);

            if (person.HasPhoneInHand)
            {
                ShowFeedback(
                    "Phone is in hand for payment — it is put away before walking.",
                    PhoneWarningColor,
                    2.8f);
            }
            else if (person.HasExposedPhone)
            {
                ShowFeedback(
                    "Phone exposed, but this pedestrian is alert — one cue only.",
                    WaitingColor,
                    2.5f);
            }
            else if (person.IsAttentionNarrowed)
            {
                ShowFeedback(
                    "Distracted, but no phone is exposed — one cue only.",
                    WaitingColor,
                    2.5f);
            }
            else
            {
                ShowFeedback("No complete cue set on this pedestrian.", WaitingColor, 2.2f);
            }
        }

        private void CancelSelection()
        {
            if (_flow != FlowState.Focus && _flow != FlowState.Observe)
            {
                return;
            }

            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }
            _selectedTarget = null;
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            SetFlow(FlowState.Observe);
        }

        private void Send()
        {
            if (_flow != FlowState.Focus)
            {
                return;
            }

            _activeTarget = _selectedTarget;
            _activePerson = _selectedTarget != null
                ? _selectedTarget.Person
                : _selectedCivilian;
            if (_activePerson == null)
            {
                ShowFeedback("Select a pedestrian before sending the thief.", WaitingColor, 2.2f);
                return;
            }

            _returnAnchor = _thief.transform.position;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("APPROACHING FROM BEHIND");
            SetFlow(FlowState.Approaching);
            if (_activePerson.IsFullyAlert)
            {
                ShowFeedback(
                    "RISK — this pedestrian is alert. They must become distracted before the theft finishes.",
                    PhoneWarningColor,
                    2.6f);
            }
            else if (_activeTarget != null &&
                     _activeTarget.Stage == TargetStage.Recovering)
            {
                ShowFeedback(
                    "RISK — attention is returning. ABORT unless it narrows again before the theft.",
                    PhoneWarningColor,
                    2.6f);
            }
            else if (!HasPickpocketablePhone())
            {
                ShowFeedback(
                    "RISK — no phone is exposed. It must appear before the theft finishes.",
                    PhoneWarningColor,
                    2.6f);
            }
            else
            {
                ShowFeedback(
                    "Thief moving — the result will be checked at the theft moment.",
                    OpenColor,
                    2f);
            }
        }

        private void Abort()
        {
            if (_flow != FlowState.Approaching &&
                _flow != FlowState.ArrivalPause &&
                _flow != FlowState.Stealing)
            {
                return;
            }

            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _returnAnchor = TheftAttemptPositioning.ShortAbortDestination(
                _thief.transform.position,
                _activePerson != null
                    ? _activePerson.transform.position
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

            if (!IsAttemptInProgress() || _activePerson == null)
            {
                return;
            }

            if (!_activePerson.gameObject.activeInHierarchy)
            {
                ResolveNoPhone("TARGET LEFT — the thief returned empty-handed.");
                return;
            }

            var contact = ContactPoint(_activeTarget, _activePerson);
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

        private bool IsAttemptInProgress()
        {
            return _flow == FlowState.Approaching ||
                   _flow == FlowState.ArrivalPause ||
                   _flow == FlowState.Stealing;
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

        private static Vector3 ContactPoint(
            TargetSlot target,
            TutorialGeometryPerson person)
        {
            if (target == null)
            {
                return person.transform.position + new Vector3(-0.53f, 0f, 0f);
            }

            if (target.Index == 1)
            {
                return target.Person.transform.position + new Vector3(0.36f, 0.5f, 0f);
            }

            var travel = target.TravelDirection.sqrMagnitude > 0.001f
                ? target.TravelDirection.normalized
                : Vector2.right;
            return target.Person.transform.position - (Vector3)(travel * 0.53f);
        }

        private bool HasPickpocketablePhone()
        {
            if (_activeTarget != null)
            {
                return _activeTarget.Phone == PhoneStage.Exposed;
            }

            return _activePerson != null && _activePerson.HasExposedPhone;
        }

        private void ResolveAttemptCompletion()
        {
            if (_activePerson == null)
            {
                return;
            }

            switch (TheftWindowEvaluator.EvaluateAtTheft(
                        HasPickpocketablePhone(),
                        _activePerson.IsFullyNarrowed))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    break;
                case TheftWindowResult.NoPhone:
                    ResolveNoPhone(
                        "NO PHONE — the thief reached the pedestrian but found nothing to take.");
                    break;
                case TheftWindowResult.Caught:
                    ResolveCaught();
                    break;
            }
        }

        private void ResolveNoPhone(string message)
        {
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            BeginRetreat(message, WaitingColor);
        }

        private void ResolveSuccess()
        {
            if (_activePerson == null)
            {
                return;
            }

            if (_activeTarget != null)
            {
                _activeTarget.Secured = true;
                _activeTarget.Phone = PhoneStage.Stolen;
            }

            _activePerson.SetPhoneExposed(false);
            _activePerson.SetCarryingPhone(false);
            _activePerson.SetSelected(false);
            _stars++;
            _hud.SetStars(_stars);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            BeginRetreat(
                _activeTarget != null
                    ? $"TARGET {_activeTarget.Index + 1} SECURED  ★"
                    : "PHONE SECURED  ★",
                StarColor);
        }

        private void ResolveCaught()
        {
            if (_activePerson == null)
            {
                return;
            }

            if (_activeTarget != null)
            {
                _activeTarget.Missed = true;
            }
            _activePerson.SetAngry(true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            BeginRetreat(
                _activeTarget != null
                    ? $"CAUGHT — TARGET {_activeTarget.Index + 1} was not distracted."
                    : "CAUGHT — the pedestrian was not distracted.",
                MissedColor);
        }

        private void BeginRetreat(string feedback, Color color)
        {
            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }
            _selectedTarget = null;
            _selectedCivilian = null;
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
            if (_activePerson != null)
            {
                _activePerson.SetAwarenessVisible(false);
            }
            _activeTarget = null;
            _activePerson = null;

            if (_endAfterRetreat || _sceneElapsed >= SceneDuration)
            {
                EndScene();
            }
            else
            {
                SetFlow(FlowState.Observe);
            }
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
            _selectedTarget = null;
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _hud.SetActionTarget(null);
            _thief.SetReaching(false);
            foreach (var target in _targets)
            {
                target.Person.SetSelected(false);
                target.Person.SetAwarenessVisible(false);
            }
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.ShowSummary(_stars);
        }

        private TargetSlot FindTarget(TutorialGeometryPerson person)
        {
            foreach (var target in _targets)
            {
                if (target.Person == person)
                {
                    return target;
                }
            }
            return null;
        }

        private void UpdateTracker()
        {
            UpdateTrackerRow(
                _targets[0],
                8f,
                15f,
                35f,
                38f,
                42f,
                "SHOP WINDOW");
            UpdateTrackerRow(
                _targets[1],
                30f,
                52f,
                66f,
                69f,
                76f,
                "PERFORMER");
            UpdateTrackerRow(
                _targets[2],
                60f,
                87f,
                103f,
                106f,
                112f,
                "FOOD QUEUE");
        }

        private void UpdateTrackerRow(
            TargetSlot target,
            float spawnTime,
            float openTime,
            float closeTime,
            float alertTime,
            float exitTime,
            string label)
        {
            if (target.Secured)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  ★ SECURED",
                    StarColor);
                return;
            }

            if (target.Missed || _sceneElapsed >= exitTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  MISSED",
                    MissedColor);
                return;
            }

            if (_sceneElapsed < spawnTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  ARRIVES IN {Seconds(spawnTime - _sceneElapsed)}s",
                    WaitingColor);
                return;
            }

            if (target.Index == 1 && target.Phone == PhoneStage.InHand)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    "T2 • PERFORMER  •  PHONE IN HAND / SNATCH",
                    PhoneWarningColor);
                return;
            }

            if (target.Index == 2 && _sceneElapsed < 82f)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    "T3 • FOOD QUEUE  •  BLOCKED / PHONE HIDDEN",
                    WaitingColor);
                return;
            }

            if (_sceneElapsed < openTime)
            {
                var state = target.Stage == TargetStage.Narrowing
                    ? $"NARROWING TO 45°  {Seconds(openTime - _sceneElapsed)}s"
                    : target.Phone == PhoneStage.Exposed
                        ? "PHONE EXPOSED / STILL ALERT"
                        : "OBSERVE / PHONE NOT EXPOSED";
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  {state}",
                    WaitingColor);
                return;
            }

            if (_sceneElapsed < closeTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  OPEN {Seconds(closeTime - _sceneElapsed)}s",
                    OpenColor);
                return;
            }

            if (_sceneElapsed < alertTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  CLOSING / NO NEW SEND",
                    MissedColor);
                return;
            }

            _hud.SetTargetStatus(
                target.Index,
                $"T{target.Index + 1} • {label}  •  ALERT / LEAVING",
                WaitingColor);
        }

        private static int Seconds(float value)
        {
            return Mathf.Max(0, Mathf.CeilToInt(value));
        }

        private void ShowFeedback(string message, Color color, float duration)
        {
            _hud.SetFeedback(message, color);
            _feedbackUntil = _sceneElapsed + duration;
        }

        private void OnGUI()
        {
            if (!_debugVisible)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(18f, 118f, 430f, 310f), GUI.skin.box);
            GUILayout.Label("SCENE 2 STATE INSPECTOR  [F1]");
            GUILayout.Label($"Clock: {_sceneElapsed:0.00} / {SceneDuration:0}s");
            GUILayout.Label($"Flow: {_flow}   Stars: {_stars}");
            GUILayout.Label("Background NPCs: 9 (4 flow + performer + 2 audience + 2 queue)");
            foreach (var target in _targets)
            {
                GUILayout.Label(
                    $"T{target.Index + 1}: {target.Stage} | {target.Phone} | " +
                    $"active={target.IsActive} secured={target.Secured} missed={target.Missed} | " +
                    $"alert={target.Person.AlertProgress:0.00}");
            }
            GUILayout.Label("R = restart");
            GUILayout.EndArea();
        }
    }
}
