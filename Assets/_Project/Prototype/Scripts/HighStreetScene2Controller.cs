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
        private const int ThiefWalkingStealFrameCount = 50;
        private const float ThiefWalkingStealFramesPerSecond = 10f;
        private const float StealDuration =
            ThiefWalkingStealFrameCount / ThiefWalkingStealFramesPerSecond;
        private const float Target3SpawnTime = 72f;
        private const float Target3SitTime = 80f;
        private const float Target3OpenTime = 84f;
        private const float Target3CloseTime = 103f;
        private const float Target3AlertTime = 106f;
        private const float Target3StandTime = 108f;
        private const float Target3ExitTime = 116f;
        private const float SeatedPersonScale = 0.46f;
        private const float PocketPhoneHeight = 0.32f;
        private const float TabletopPhoneHeight = 0.52f;
        private const float Target1AppearTime = 8f;
        private const float Target1WindowArrivalTime = 12f;
        private const float Target1DepartureTime = 38f;
        private const float Target1ExitTime = 47f;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color PhoneWarningColor = new(1f, 0.54f, 0.2f, 1f);

        private static readonly Vector3 ThiefStart = new(0f, -2.15f, 0f);
        private static readonly Vector3 Target1Entry = new(-10.6f, 1.75f, 0f);
        private static readonly Vector3 Target1Window = new(-5.2f, 1.75f, 0f);
        private static readonly Vector3 Target1Exit = new(10.6f, 1.75f, 0f);
        private static readonly Vector3 PerformerPosition = new(-0.35f, 0.05f, 0f);
        private static readonly Vector3 FoodQueueBack = new(4.85f, -0.65f, 0f);
        private static readonly Vector3 FoodCounter = new(5.05f, 0.2f, 0f);
        private static readonly Vector3 FoodEntrance = new(10.6f, -0.65f, 0f);
        private static readonly Vector3 FoodExit = new(10.6f, -0.95f, 0f);
        private static readonly Vector3 CafeEntry = new(-10.6f, 1.15f, 0f);
        private static readonly Vector3 CafeDoor = new(0.35f, 2.65f, 0f);
        private static readonly Vector3 CafeExit = new(10.6f, 1.55f, 0f);
        private static readonly Vector3 CafeTableCenter = new(3.35f, 1.62f, 0f);
        private static readonly Vector3 CafeTargetSeat = new(2.75f, 1.45f, 0f);
        private static readonly Vector3 CafeFriendSeat = new(3.95f, 1.45f, 0f);
        private static readonly Vector3 CafeTableContact = new(3.35f, 0.98f, 0f);
        private static readonly Vector3 CafeTablePhoneLocal = new(0.94f, 0.37f, 0f);
        private static readonly Vector3 PocketPhoneLocal = new(0.39f, 0.46f, 0f);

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
            public Scene2SpriteActor SpriteActor;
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
            public Scene2SpriteActor SpriteActor;
            public float StartX;
            public float EndX;
            public float Y;
            public float Speed;
            public float InitialX;
        }

        private sealed class FoodCustomer
        {
            public TutorialGeometryPerson Person;
            public Scene2SpriteActor SpriteActor;
            public float PhaseOffset;
            public Vector3 LastPosition;
        }

        private sealed class CafeCustomer
        {
            public TutorialGeometryPerson Person;
            public Scene2SpriteActor SpriteActor;
            public float PhaseOffset;
            public Vector3 LastPosition;
        }

        private TutorialGeometryPerson _thief;
        private Scene3SpriteActor _thiefSpriteActor;
        private TutorialGeometryPerson _performer;
        private Scene2SpriteActor _performerSpriteActor;
        private TutorialGeometryPerson _audienceA;
        private Scene2SpriteActor _audienceASpriteActor;
        private TutorialGeometryPerson _audienceB;
        private Scene2SpriteActor _audienceBSpriteActor;
        private TutorialGeometryPerson _target3CafeFriend;
        private Scene2SpriteActor _target3CafeFriendSpriteActor;
        private readonly List<LaneWalker> _laneWalkers = new();
        private readonly List<FoodCustomer> _foodCustomers = new();
        private readonly List<CafeCustomer> _cafeCustomers = new();
        private readonly List<TutorialGeometryPerson> _civilianDecoys = new();
        private TargetSlot[] _targets;
        private HighStreetScene2HUD _hud;
        private PrototypeTimelineDebugModule _timelineDebug;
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
            _hud.Initialize(canvas, Send, CancelSelection, Abort, Restart);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(
                canvas,
                SceneDuration,
                SeekToTime,
                SetDebugPlaybackSpeed);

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
            ConfigurePhoneSprite(
                target1,
                PrototypePhoneContext.PocketHalfExposed,
                PocketPhoneHeight,
                PocketPhoneLocal,
                36);
            ConfigurePhoneSprite(
                target2,
                PrototypePhoneContext.ToteHalfExposed,
                PocketPhoneHeight,
                PocketPhoneLocal,
                36);
            var target3 = CreatePerson(
                root,
                "Target 3 — Cafe Table",
                "TARGET 3",
                CafeExit,
                new Color(0.96f, 0.55f, 0.2f, 1f),
                true,
                true);
            ConfigurePhoneSprite(
                target3,
                PrototypePhoneContext.Tabletop,
                TabletopPhoneHeight,
                CafeTablePhoneLocal,
                44);

            var target1SpriteActor = ConfigureScene2Sprite(
                target1,
                "target-backpack-04",
                true);
            var target2SpriteActor = ConfigureScene2Sprite(
                target2,
                "target-totebag-08");
            var target3SpriteActor = ConfigureScene2Sprite(
                target3,
                "npc-24");

            _targets = new[]
            {
                new TargetSlot
                {
                    Index = 0,
                    Person = target1,
                    SpriteActor = target1SpriteActor,
                    TravelDirection = Vector2.right,
                    AttentionDirection = Vector2.up
                },
                new TargetSlot
                {
                    Index = 1,
                    Person = target2,
                    SpriteActor = target2SpriteActor,
                    TravelDirection = Vector2.left,
                    AttentionDirection = Vector2.down
                },
                new TargetSlot
                {
                    Index = 2,
                    Person = target3,
                    SpriteActor = target3SpriteActor,
                    TravelDirection = Vector2.right,
                    AttentionDirection = Vector2.down
                }
            };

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
            _thiefSpriteActor =
                _thief.gameObject.AddComponent<Scene3SpriteActor>();
            _thiefSpriteActor.InitializeThief03(_thief, false);

            _performer = CreatePerson(
                root,
                "Street Performer",
                string.Empty,
                PerformerPosition,
                new Color(0.18f, 0.62f, 0.48f, 1f),
                false,
                true);
            _performerSpriteActor =
                _performer.gameObject.AddComponent<Scene2SpriteActor>();
            _performerSpriteActor.InitializePerformer(_performer, false);
            _civilianDecoys.Add(_performer);
            _performer.SetFacing(Vector2.down, true);
            _performer.SetGreeting(true);
            _performer.SetActionLabel("PLAYING MUSIC  ♪");

            _audienceA = CreatePerson(
                root,
                "Performer Audience A",
                string.Empty,
                new Vector3(-1.18f, 0.05f, 0f),
                new Color(0.34f, 0.56f, 0.86f, 1f),
                false,
                true);
            _audienceASpriteActor = ConfigureScene2Sprite(_audienceA, "npc-08");
            _audienceB = CreatePerson(
                root,
                "Performer Audience B",
                string.Empty,
                new Vector3(0.54f, 0.08f, 0f),
                new Color(0.82f, 0.46f, 0.56f, 1f),
                false,
                true);
            _audienceBSpriteActor = ConfigureScene2Sprite(_audienceB, "npc-16");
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
                new Color(0.36f, 0.58f, 0.88f, 1f),
                "npc-02");
            AddLaneWalker(
                root,
                "Upper Flow Walker B",
                6.8f,
                -6.8f,
                -0.6f,
                0.36f,
                -4.2f,
                new Color(0.86f, 0.4f, 0.5f, 1f),
                "npc-04");
            AddLaneWalker(
                root,
                "Lower Flow Walker A",
                -6.8f,
                6.8f,
                -1.45f,
                0.4f,
                -6.4f,
                new Color(0.34f, 0.7f, 0.54f, 1f),
                "npc-05");
            AddLaneWalker(
                root,
                "Cafe Flow Walker — Phone / Alert Decoy",
                -6.8f,
                6.8f,
                0.72f,
                0.35f,
                2.8f,
                new Color(0.88f, 0.64f, 0.3f, 1f),
                "npc-02");

            AddFoodCustomer(
                root,
                "Food Queue Customer A",
                0f,
                new Color(0.42f, 0.48f, 0.86f, 1f),
                "npc-08");
            AddFoodCustomer(
                root,
                "Food Queue Customer B",
                14f,
                new Color(0.3f, 0.7f, 0.68f, 1f),
                "npc-34");
            AddCafeCustomer(
                root,
                "Shop Customer A — Entering / Leaving",
                2f,
                new Color(0.72f, 0.5f, 0.82f, 1f),
                "npc-16");
            AddCafeCustomer(
                root,
                "Shop Customer B — Entering / Leaving",
                18f,
                new Color(0.32f, 0.68f, 0.76f, 1f),
                "npc-35");

            CreateCafeTable(root);
            CreateAmbientCafeTable(root);
            _target3CafeFriend = CreatePerson(
                root,
                "Target 3 Cafe Conversation Partner",
                string.Empty,
                CafeExit,
                new Color(0.38f, 0.66f, 0.86f, 1f),
                false,
                true);
            _target3CafeFriend.ClearActionLabel();
            _target3CafeFriendSpriteActor = ConfigureScene2Sprite(
                _target3CafeFriend,
                "npc-27");
            _target3CafeFriend.gameObject.SetActive(false);
            _civilianDecoys.Add(_target3CafeFriend);
        }

        private static void CreateCafeTable(Transform root)
        {
            CreateCafeTableSetting(
                root,
                "Target 3 Outdoor Cafe Table",
                CafeTableCenter,
                true);
        }

        private static void CreateAmbientCafeTable(Transform root)
        {
            CreateCafeTableSetting(
                root,
                "Empty Outdoor Cafe Table",
                new Vector3(6.15f, 1.62f, 0f),
                false);
        }

        private static void CreateCafeTableSetting(
            Transform root,
            string name,
            Vector3 center,
            bool addCups)
        {
            var setting = new GameObject(name);
            setting.transform.SetParent(root, false);
            setting.transform.position = center;

            TutorialGeometryFactory.Quad(
                "Target Chair",
                setting.transform,
                new Vector3(-0.6f, -0.18f, 0f),
                new Vector2(0.36f, 0.48f),
                new Color(0.22f, 0.15f, 0.1f, 1f),
                27);
            TutorialGeometryFactory.Quad(
                "Friend Chair",
                setting.transform,
                new Vector3(0.6f, -0.18f, 0f),
                new Vector2(0.36f, 0.48f),
                new Color(0.22f, 0.15f, 0.1f, 1f),
                27);
            TutorialGeometryFactory.Disc(
                "Table Shadow",
                setting.transform,
                new Vector3(0.04f, -0.06f, 0f),
                0.74f,
                new Color(0.03f, 0.04f, 0.045f, 0.36f),
                28);
            TutorialGeometryFactory.Disc(
                "Cafe Table Top",
                setting.transform,
                Vector3.zero,
                0.68f,
                new Color(0.42f, 0.25f, 0.14f, 1f),
                31);
            if (addCups)
            {
                TutorialGeometryFactory.Disc(
                    "Target Cup",
                    setting.transform,
                    new Vector3(-0.22f, 0.14f, 0f),
                    0.1f,
                    new Color(0.92f, 0.9f, 0.78f, 1f),
                    42);
                TutorialGeometryFactory.Disc(
                    "Friend Cup",
                    setting.transform,
                    new Vector3(0.25f, -0.12f, 0f),
                    0.1f,
                    new Color(0.82f, 0.9f, 0.92f, 1f),
                    42);
            }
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

        private static Scene2SpriteActor ConfigureScene2Sprite(
            TutorialGeometryPerson person,
            string spriteId,
            bool mirrorEastFromWest = false)
        {
            person.gameObject.name += $"  [{spriteId}]";
            var actor = person.gameObject.AddComponent<Scene2SpriteActor>();
            actor.Initialize(person, spriteId, mirrorEastFromWest, false);
            return actor;
        }

        private static void ConfigurePhoneSprite(
            TutorialGeometryPerson person,
            PrototypePhoneContext context,
            float height,
            Vector3 localPosition,
            int sortingOrder)
        {
            var assets = PrototypePhoneAssetCatalog.Load(context);
            if (!assets.IsValid)
            {
                return;
            }

            person.ConfigurePhoneSprite(
                assets.Phone,
                assets.Highlight,
                height,
                localPosition,
                sortingOrder);
        }

        private void AddLaneWalker(
            Transform root,
            string name,
            float startX,
            float endX,
            float y,
            float speed,
            float initialX,
            Color color,
            string spriteId)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                new Vector3(initialX, y, 0f),
                color,
                false,
                true);
            var spriteActor = ConfigureScene2Sprite(person, spriteId);
            ConfigurePhoneSprite(
                person,
                PrototypePhoneContext.PocketHalfExposed,
                PocketPhoneHeight,
                PocketPhoneLocal,
                36);
            person.ClearActionLabel();
            person.SetFacing(new Vector2(Mathf.Sign(endX - startX), 0f), true);
            _laneWalkers.Add(new LaneWalker
            {
                Person = person,
                SpriteActor = spriteActor,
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
            Color color,
            string spriteId)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                FoodQueueBack,
                color,
                false,
                true);
            var spriteActor = ConfigureScene2Sprite(person, spriteId);
            person.ClearActionLabel();
            _foodCustomers.Add(new FoodCustomer
            {
                Person = person,
                SpriteActor = spriteActor,
                PhaseOffset = phaseOffset,
                LastPosition = FoodQueueBack
            });
            _civilianDecoys.Add(person);
        }

        private void AddCafeCustomer(
            Transform root,
            string name,
            float phaseOffset,
            Color color,
            string spriteId)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                CafeEntry,
                color,
                false,
                true);
            var spriteActor = ConfigureScene2Sprite(person, spriteId);
            person.ClearActionLabel();
            _cafeCustomers.Add(new CafeCustomer
            {
                Person = person,
                SpriteActor = spriteActor,
                PhaseOffset = phaseOffset,
                LastPosition = CafeEntry
            });
            _civilianDecoys.Add(person);
        }

        private void Restart()
        {
            _timelineDebug?.SetPlaybackSpeed(1f);
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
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
            _thiefSpriteActor?.SetMotion(Vector2.up, false, true);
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
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAttention(false, target.AttentionDirection, true);
                target.Person.SetAwarenessVisible(false);
                target.Person.transform.localScale = Vector3.one * PersonScale;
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
            _target3CafeFriend.gameObject.SetActive(false);
            _target3CafeFriend.transform.position = CafeExit;
            _target3CafeFriend.transform.localScale = Vector3.one * PersonScale;
            _target3CafeFriend.SetTalking(false, Vector2.left);

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _timelineDebug.SetTime(0f);
            _hud.HideSummary();
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateTracker();
        }

        private void SeekToTime(float seconds)
        {
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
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
            _thiefSpriteActor?.SetMotion(Vector2.up, false, true);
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
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAwarenessVisible(false);
                target.Person.transform.localScale = Vector3.one * PersonScale;
            }

            _target3CafeFriend.gameObject.SetActive(false);
            _target3CafeFriend.transform.position = CafeExit;
            _target3CafeFriend.transform.localScale = Vector3.one * PersonScale;
            _target3CafeFriend.SetTalking(false, Vector2.left);

            SetFlow(FlowState.Observe);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.HideSummary();
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);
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

            if (Keyboard.current.oKey.wasPressedThisFrame)
            {
                _timelineDebug.Toggle();
            }

            var shiftHeld = Keyboard.current.leftShiftKey.isPressed ||
                            Keyboard.current.rightShiftKey.isPressed;
            if (shiftHeld && Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SeekToTime(15f);
                return;
            }
            if (shiftHeld && Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SeekToTime(52f);
                return;
            }
            if (shiftHeld && Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                SeekToTime(Target3OpenTime);
                return;
            }
            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(15f);
                return;
            }
            if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(52f);
                return;
            }
            if (Keyboard.current.f7Key.wasPressedThisFrame ||
                Keyboard.current.f8Key.wasPressedThisFrame)
            {
                SeekToTime(Target3OpenTime);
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

        private void SetDebugPlaybackSpeed(float speed)
        {
            Time.timeScale = speed;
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
            target.IsActive = _sceneElapsed >= Target1AppearTime &&
                              _sceneElapsed < Target1ExitTime;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= Target1ExitTime && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            var previousPosition = target.Person.transform.position;
            target.Person.transform.position = EvaluateTarget1Position(_sceneElapsed);
            UpdateTravelDirection(target, previousPosition);
            target.Phone = target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed;

            if (_sceneElapsed < 12f)
            {
                target.Stage = TargetStage.Alert;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("PHONE EXPOSED / WALKING");
            }
            else if (_sceneElapsed < 15f)
            {
                target.Stage = TargetStage.Narrowing;
                target.AttentionDirection = Vector2.up;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("LOOKING AT SHOP WINDOW");
            }
            else if (_sceneElapsed < 35f)
            {
                target.Stage = TargetStage.Open;
                target.AttentionDirection = Vector2.up;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("DISTRACTED BY SHOP WINDOW");
            }
            else if (_sceneElapsed < 38f)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("LOOKING FORWARD AGAIN");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }

            var moving = _sceneElapsed < Target1WindowArrivalTime ||
                         _sceneElapsed >= Target1DepartureTime;
            target.SpriteActor?.SetMotion(target.Person.Facing, moving);
        }

        private static Vector3 EvaluateTarget1Position(float time)
        {
            if (time < Target1WindowArrivalTime)
            {
                return Vector3.Lerp(
                    Target1Entry,
                    Target1Window,
                    Mathf.InverseLerp(
                        Target1AppearTime,
                        Target1WindowArrivalTime,
                        time));
            }

            if (time < Target1DepartureTime)
            {
                return Target1Window;
            }

            return Vector3.Lerp(
                Target1Window,
                Target1Exit,
                Mathf.InverseLerp(
                    Target1DepartureTime,
                    Target1ExitTime,
                    time));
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

            var previousPosition = target.Person.transform.position;
            target.Person.transform.position = EvaluateTarget2Position(_sceneElapsed);
            UpdateTravelDirection(target, previousPosition);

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
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("PHONE HIDDEN / WALKING");
            }
            else if (_sceneElapsed < 40f)
            {
                target.Stage = TargetStage.Narrowing;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("NOTICES PERFORMER / STOPS");
            }
            else if (_sceneElapsed < 47f)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetReaching(true);
                target.Person.SetActionLabel("STOPPED / FILMING / PHONE IN HAND");
            }
            else if (_sceneElapsed < 49f)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("PHONE LEFT IN OUTER POCKET");
            }
            else if (_sceneElapsed < 52f)
            {
                target.Stage = TargetStage.Narrowing;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("WALKS WHILE WATCHING PERFORMER");
            }
            else if (_sceneElapsed < 66f)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("DISTRACTED / PHONE EXPOSED / WALKING");
            }
            else if (_sceneElapsed < 69f)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.left;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("LOOKING FORWARD AGAIN");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.left;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }

            var moving = _sceneElapsed < 38f || _sceneElapsed >= 49f;
            target.SpriteActor?.SetMotion(target.Person.Facing, moving);
        }

        private static void UpdateTravelDirection(
            TargetSlot target,
            Vector3 previousPosition)
        {
            var travel = target.Person.transform.position - previousPosition;
            if (travel.sqrMagnitude > 0.0001f)
            {
                target.TravelDirection = travel.normalized;
            }
        }

        private static void ApplyTargetFacing(
            TargetSlot target,
            DistractionMovementPolicy movementPolicy)
        {
            target.Person.SetFacing(NpcOrientationPolicy.ResolveFacing(
                movementPolicy,
                target.TravelDirection,
                target.AttentionDirection,
                target.Person.Facing));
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
            target.IsActive = _sceneElapsed >= Target3SpawnTime &&
                              _sceneElapsed < Target3ExitTime;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= Target3ExitTime && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            target.Person.transform.position = EvaluateTarget3Position(_sceneElapsed);
            var seated = _sceneElapsed >= Target3SitTime &&
                         _sceneElapsed < Target3StandTime;
            target.Person.transform.localScale = Vector3.one *
                (seated ? SeatedPersonScale : PersonScale);
            target.AttentionDirection = (CafeFriendSeat - CafeTargetSeat).normalized;
            target.Phone = target.Secured
                ? PhoneStage.Stolen
                : (_sceneElapsed >= Target3SitTime &&
                   _sceneElapsed < Target3AlertTime
                    ? PhoneStage.Exposed
                    : PhoneStage.Hidden);
            target.Person.SetAngry(false);

            if (_sceneElapsed < Target3SitTime)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetTalking(false, Vector2.left);
                target.Person.SetFacing(CafeTargetSeat - target.Person.transform.position);
                target.Person.SetActionLabel("WALKING TO CAFE TABLE");
            }
            else if (_sceneElapsed < Target3OpenTime)
            {
                target.Stage = TargetStage.Narrowing;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetTalking(true, target.AttentionDirection);
                target.Person.SetActionLabel("SITTING / CHATTING / PHONE ON TABLE");
            }
            else if (_sceneElapsed < Target3CloseTime)
            {
                target.Stage = TargetStage.Open;
                target.Person.SetFacing(target.AttentionDirection);
                target.Person.SetTalking(true, target.AttentionDirection);
                target.Person.SetActionLabel("DISTRACTED BY CONVERSATION / PHONE ON TABLE");
            }
            else if (_sceneElapsed < Target3AlertTime)
            {
                target.Stage = TargetStage.Recovering;
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetFacing(Vector2.down);
                target.AttentionDirection = Vector2.down;
                target.Person.SetActionLabel("CONVERSATION PAUSES / PHONE STILL ON TABLE");
            }
            else if (_sceneElapsed < Target3StandTime)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetTalking(false, target.AttentionDirection);
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("PICKED UP PHONE / STANDING");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.Person.SetTalking(false, Vector2.right);
                target.AttentionDirection = Vector2.right;
                target.Person.SetFacing(Vector2.right);
                target.Person.SetActionLabel("LEAVING CAFE");
            }

            target.SpriteActor?.SetMotion(target.Person.Facing, !seated);
        }

        private static Vector3 EvaluateTarget3Position(float time)
        {
            if (time < Target3SitTime)
            {
                return Vector3.Lerp(
                    CafeExit,
                    CafeTargetSeat,
                    Mathf.InverseLerp(Target3SpawnTime, Target3SitTime, time));
            }

            if (time < Target3StandTime)
            {
                return CafeTargetSeat;
            }

            return Vector3.Lerp(
                CafeTargetSeat,
                CafeExit,
                Mathf.InverseLerp(Target3StandTime, Target3ExitTime, time));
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
                    target.Person.SetAttention(true, target.AttentionDirection, false);
                    break;
                case TargetStage.Recovering:
                    target.Person.SetAttention(false, target.AttentionDirection, false);
                    break;
                default:
                    target.Person.SetAttention(false, target.AttentionDirection, false);
                    break;
            }

            var showAwareness = target == _selectedTarget ||
                                (target == _activeTarget && IsAttemptInProgress());
            target.Person.SetAwarenessVisible(showAwareness);

            if (target.Secured)
            {
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                if (target.Index == 2)
                {
                    var noticedMissingPhone = _sceneElapsed >= Target3CloseTime;
                    target.Person.SetAngry(noticedMissingPhone);
                    target.Person.SetActionLabel(
                        noticedMissingPhone
                            ? "PHONE MISSING / ALARMED"
                            : "CHATTING / PHONE GONE  ★");
                }
                else
                {
                    target.Person.SetActionLabel("PHONE SECURED  ★");
                }
            }
        }

        private void UpdateBackgroundLife()
        {
            UpdateLaneWalkers();
            UpdateAudience();
            UpdateFoodQueue();
            UpdateCafeCustomers();
            UpdateTarget3CafeFriend();

            var performerActive = _sceneElapsed >= 26f && _sceneElapsed < 74f;
            _performer.gameObject.SetActive(performerActive);
            _performerSpriteActor?.SetPerformerPlaying(performerActive);
            if (performerActive)
            {
                _performer.SetGreeting(true);
                _performer.SetActionLabel("PLAYING MUSIC  ♪ / NO PHONE");
                ApplyDecoyCue(_performer, false, false, Vector2.down);
            }
        }

        private void UpdateLaneWalkers()
        {
            for (var index = 0; index < _laneWalkers.Count; index++)
            {
                var walker = _laneWalkers[index];
                var active = index switch
                {
                    0 => _sceneElapsed < 44f,
                    1 => true,
                    2 => true,
                    3 => _sceneElapsed >= 72f && _sceneElapsed < 112f,
                    _ => false
                };
                walker.Person.gameObject.SetActive(active);
                if (!active)
                {
                    continue;
                }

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
                var travelDirection = Vector2.right *
                                      Mathf.Sign(walker.EndX - walker.StartX) *
                                      (movingForward ? 1f : -1f);
                walker.Person.SetFacing(travelDirection);
                walker.SpriteActor?.SetMotion(travelDirection, true);

                var phoneExposed = index switch
                {
                    0 => _sceneElapsed >= 16f && _sceneElapsed < 25f,
                    1 => _sceneElapsed >= 44f && _sceneElapsed < 58f,
                    3 => _sceneElapsed >= 80f && _sceneElapsed < Target3CloseTime,
                    _ => false
                };
                ApplyDecoyCue(
                    walker.Person,
                    phoneExposed,
                    false,
                    travelDirection);
                walker.Person.SetActionLabel(
                    phoneExposed
                        ? "PHONE EXPOSED / ALERT / WALKING"
                        : "COMMUTER / ALERT");
            }
        }

        private void UpdateAudience()
        {
            UpdateAudienceSlot(
                _audienceA,
                _audienceASpriteActor,
                new Vector3(-1.18f, 0.05f, 0f),
                new Vector3(-10.6f, 0.2f, 0f),
                30f,
                36f,
                70f,
                76f);
            UpdateAudienceSlot(
                _audienceB,
                _audienceBSpriteActor,
                new Vector3(0.54f, 0.08f, 0f),
                new Vector3(10.6f, 0.22f, 0f),
                38f,
                44f,
                66f,
                72f);
        }

        private void UpdateAudienceSlot(
            TutorialGeometryPerson person,
            Scene2SpriteActor spriteActor,
            Vector3 anchor,
            Vector3 entry,
            float spawnTime,
            float settleTime,
            float exitStart,
            float exitEnd)
        {
            var active = _sceneElapsed >= spawnTime && _sceneElapsed < exitEnd;
            person.gameObject.SetActive(active);
            if (!active)
            {
                return;
            }

            Vector3 position;
            if (_sceneElapsed < settleTime)
            {
                position = Vector3.Lerp(
                    entry,
                    anchor,
                    Mathf.InverseLerp(spawnTime, settleTime, _sceneElapsed));
            }
            else if (_sceneElapsed < exitStart)
            {
                position = anchor;
            }
            else
            {
                position = Vector3.Lerp(
                    anchor,
                    entry,
                    Mathf.InverseLerp(exitStart, exitEnd, _sceneElapsed));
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

            var watching = _sceneElapsed >= settleTime && _sceneElapsed < exitStart;
            spriteActor?.SetMotion(person.Facing, !watching);
            ApplyDecoyCue(
                person,
                false,
                watching,
                PerformerPosition - position);
            person.SetActionLabel(
                watching
                    ? "WATCHING PERFORMER / NO PHONE"
                    : "JOINING / LEAVING CROWD / NO PHONE");
        }

        private void UpdateFoodQueue()
        {
            foreach (var customer in _foodCustomers)
            {
                var localTime = _sceneElapsed - customer.PhaseOffset;
                var active = localTime >= 0f && localTime < 24f;
                Vector3 position;
                string action;
                if (localTime < 0f)
                {
                    position = FoodEntrance;
                    action = "OFF SCREEN";
                }
                else if (localTime < 5f)
                {
                    position = Vector3.Lerp(
                        FoodEntrance,
                        FoodQueueBack,
                        Mathf.InverseLerp(0f, 5f, localTime));
                    action = "JOINING FOOD QUEUE";
                }
                else if (localTime < 10f)
                {
                    position = FoodQueueBack;
                    action = "WAITING IN FOOD QUEUE";
                }
                else if (localTime < 13f)
                {
                    position = Vector3.Lerp(
                        FoodQueueBack,
                        FoodCounter,
                        Mathf.InverseLerp(10f, 13f, localTime));
                    action = "MOVING TO COUNTER";
                }
                else if (localTime < 17f)
                {
                    position = FoodCounter;
                    action = "ORDERING FOOD / ALERT";
                }
                else if (localTime < 24f)
                {
                    position = Vector3.Lerp(
                        FoodCounter,
                        FoodExit,
                        Mathf.InverseLerp(17f, 24f, localTime));
                    action = "LEAVING FOOD STALL";
                }
                else
                {
                    position = FoodExit;
                    action = "OFF SCREEN";
                }

                customer.Person.gameObject.SetActive(active);
                if (active)
                {
                    var delta = position - customer.LastPosition;
                    var facing = delta.sqrMagnitude > 0.0001f
                        ? (Vector2)delta
                        : Vector2.up;
                    customer.Person.SetFacing(facing);
                    customer.SpriteActor?.SetMotion(
                        facing,
                        delta.sqrMagnitude > 0.0001f);
                    customer.Person.transform.position = position;
                    ApplyDecoyCue(
                        customer.Person,
                        false,
                        false,
                        facing);
                    customer.Person.SetActionLabel(action + " / NO PHONE");
                }
                customer.LastPosition = position;
            }
        }

        private void UpdateCafeCustomers()
        {
            foreach (var customer in _cafeCustomers)
            {
                var localTime = _sceneElapsed - customer.PhaseOffset;
                Vector3 position;
                string action;
                var active = localTime >= 0f && localTime < 28f;
                if (localTime < 0f)
                {
                    position = CafeEntry;
                    active = false;
                    action = "OFF SCREEN";
                }
                else if (localTime < 9f)
                {
                    position = Vector3.Lerp(
                        CafeEntry,
                        CafeDoor,
                        Mathf.InverseLerp(0f, 9f, localTime));
                    action = "WALKING INTO SHOP";
                }
                else if (localTime < 15f)
                {
                    position = CafeDoor;
                    active = false;
                    action = "INSIDE SHOP";
                }
                else if (localTime < 28f)
                {
                    position = Vector3.Lerp(
                        CafeDoor,
                        CafeExit,
                        Mathf.InverseLerp(15f, 28f, localTime));
                    action = "LEFT SHOP / WALKING AWAY";
                }
                else
                {
                    position = CafeExit;
                    active = false;
                    action = "OFF SCREEN";
                }

                customer.Person.gameObject.SetActive(active);
                if (!active)
                {
                    customer.Person.transform.position = position;
                    customer.LastPosition = position;
                    continue;
                }

                var delta = position - customer.LastPosition;
                customer.Person.transform.position = position;
                var facing = delta.sqrMagnitude > 0.0001f
                    ? (Vector2)delta
                    : Vector2.up;
                customer.Person.SetFacing(facing);
                customer.SpriteActor?.SetMotion(facing, true);
                customer.Person.SetPhoneExposed(false);
                customer.Person.SetCarryingPhone(false);
                customer.Person.SetAttention(false, Vector2.up, false);
                customer.Person.SetAwarenessVisible(customer.Person == _selectedCivilian);
                customer.Person.SetActionLabel(action);
                customer.LastPosition = position;
            }
        }

        private void UpdateTarget3CafeFriend()
        {
            const float friendSpawnTime = 66f;
            const float friendSitTime = 72f;
            const float friendStandTime = 110f;
            const float friendExitTime = 116f;

            var active = _sceneElapsed >= friendSpawnTime &&
                         _sceneElapsed < friendExitTime;
            _target3CafeFriend.gameObject.SetActive(active);
            if (!active)
            {
                return;
            }

            Vector3 position;
            var seated = _sceneElapsed >= friendSitTime &&
                         _sceneElapsed < friendStandTime;
            if (_sceneElapsed < friendSitTime)
            {
                position = Vector3.Lerp(
                    CafeExit,
                    CafeFriendSeat,
                    Mathf.InverseLerp(friendSpawnTime, friendSitTime, _sceneElapsed));
            }
            else if (_sceneElapsed < friendStandTime)
            {
                position = CafeFriendSeat;
            }
            else
            {
                position = Vector3.Lerp(
                    CafeFriendSeat,
                    CafeExit,
                    Mathf.InverseLerp(friendStandTime, friendExitTime, _sceneElapsed));
            }

            var delta = position - _target3CafeFriend.transform.position;
            _target3CafeFriend.transform.position = position;
            _target3CafeFriend.transform.localScale = Vector3.one *
                (seated ? SeatedPersonScale : PersonScale);

            var chatting = _sceneElapsed >= Target3SitTime &&
                           _sceneElapsed < Target3CloseTime;
            if (chatting)
            {
                var partnerDirection = CafeTargetSeat - CafeFriendSeat;
                _target3CafeFriend.SetTalking(true, partnerDirection);
                _target3CafeFriendSpriteActor?.SetMotion(
                    partnerDirection,
                    false);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    true,
                    partnerDirection);
                _target3CafeFriend.SetActionLabel("CHATTING AT CAFE TABLE / NO PHONE");
                return;
            }

            _target3CafeFriend.SetTalking(false, Vector2.left);
            var facing = seated
                ? (Vector2)(CafeTargetSeat - CafeFriendSeat)
                : (delta.sqrMagnitude > 0.0001f
                    ? (Vector2)delta
                    : Vector2.right);
            _target3CafeFriend.SetFacing(facing);
            _target3CafeFriendSpriteActor?.SetMotion(facing, !seated);
            ApplyDecoyCue(_target3CafeFriend, false, false, Vector2.left);
            _target3CafeFriend.SetActionLabel(
                seated ? "WAITING AT CAFE TABLE" : "WALKING TO / FROM CAFE");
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
            person.SetAttention(distracted, attention, false);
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

            var person = hit.GetComponentInParent<TutorialGeometryPerson>();
            if (person == _thief)
            {
                _hud.SetContextFeedback(
                    "Your thief — select a pedestrian to inspect.",
                    screen);
                return;
            }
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
            _hud.SetActionTarget(target.Person);
            SetFlow(FlowState.Focus);
            if (target.Phone == PhoneStage.InHand)
            {
                ShowFeedback(
                    "PHONE IN HAND — this is a snatch cue, not a pickpocket opportunity.",
                    PhoneWarningColor,
                    2.8f);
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
            _hud.SetActionTarget(person);
            SetFlow(FlowState.Focus);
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
                ShowFeedback("Select a pedestrian before choosing STEAL PHONE.", WaitingColor, 2.2f);
                return;
            }

            _returnAnchor = _thief.transform.position;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel(
                _activeTarget != null && _activeTarget.Index == 2
                    ? "APPROACHING CAFE TABLE"
                    : "APPROACHING TARGET");
            _thief.PulseCrewMarker();
            SetFlow(FlowState.Approaching);
            ShowFeedback(
                "Attempt in progress — keep watching the target.",
                WaitingColor,
                2f);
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
                        _thief.SetActionLabel(
                            _activeTarget != null && _activeTarget.Index == 2
                                ? "AT CAFE TABLE / HOLD"
                                : "NEAR TARGET / HOLD");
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
                        _thiefSpriteActor?.SetThiefWalkingStealProgress(
                            _activePerson.transform.position -
                            _thief.transform.position,
                            0f);
                        SetFlow(FlowState.Stealing);
                        ResolveActiveTheft(false);
                    }
                    break;

                case FlowState.Stealing:
                    if (ResolveActiveTheft(false))
                    {
                        break;
                    }

                    MoveThiefToward(contact, ApproachSpeed);
                    _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                    _hud.SetStealProgress(_stealElapsed / StealDuration);
                    _thiefSpriteActor?.SetThiefWalkingStealProgress(
                        _activePerson.transform.position -
                        _thief.transform.position,
                        _stealElapsed / StealDuration);
                    if (_stealElapsed >= StealDuration)
                    {
                        ResolveActiveTheft(true);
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
                _thiefSpriteActor?.SetMotion(delta, true);
            }
            else if (_flow != FlowState.Stealing)
            {
                _thiefSpriteActor?.SetMotion(Vector2.zero, false);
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

            if (target.Index == 2 && target.Phone == PhoneStage.Exposed)
            {
                return CafeTableContact;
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

        private bool ResolveActiveTheft(bool progressComplete)
        {
            if (_activePerson == null)
            {
                return false;
            }

            switch (TheftWindowEvaluator.Evaluate(
                        HasPickpocketablePhone(),
                        _activePerson.CurrentAttentionPhase,
                        true,
                        progressComplete))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    return true;
                case TheftWindowResult.NoPhone:
                    ResolveNoPhone(
                        "NO PHONE — the thief reached the pedestrian but found nothing to take.");
                    return true;
                case TheftWindowResult.Caught:
                    ResolveCaught();
                    return true;
                default:
                    return false;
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

            var phoneExposed = HasPickpocketablePhone();
            _activePerson.SetAngry(true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _selectedTarget?.Person.SetSelected(false);
            _selectedTarget?.Person.SetAwarenessVisible(false);
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            SetFlow(FlowState.Ended);
            _hud.ShowCaught(phoneExposed);
            Time.timeScale = 0f;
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
                Target1AppearTime,
                15f,
                35f,
                38f,
                Target1ExitTime,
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
                Target3SpawnTime,
                Target3OpenTime,
                Target3CloseTime,
                Target3AlertTime,
                Target3ExitTime,
                "CAFE TABLE");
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

            if (target.Index == 2 && _sceneElapsed < Target3SitTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    "T3 • CAFE TABLE  •  ARRIVING / PHONE NOT YET ON TABLE",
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
                    $"T{target.Index + 1} • {label}  •  ATTENTION RETURNING / ABORT",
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

            GUILayout.BeginArea(new Rect(18f, 118f, 520f, 370f), GUI.skin.box);
            GUILayout.Label("SCENE 2 STATE INSPECTOR  [F1]");
            GUILayout.Label(
                "Cast: T1 backpack-04 | T2 totebag-08 | T3 npc-24 | friend npc-27 (preview)");
            GUILayout.Label(
                "Background: npc-02/04/05/08/16/34/35 | npc-15 excluded");
            GUILayout.Label($"Clock: {_sceneElapsed:0.00} / {SceneDuration:0}s");
            GUILayout.Label($"Flow: {_flow}   Stars: {_stars}");
            GUILayout.Label(
                $"Visible civilians: {CountVisibleCivilians()}  " +
                "(authored per encounter, no random cue cycles)");
            foreach (var target in _targets)
            {
                GUILayout.Label(
                    $"T{target.Index + 1}: {target.Stage} | {target.Phone} | " +
                    $"active={target.IsActive} secured={target.Secured} missed={target.Missed} | " +
                    $"alert={target.Person.AlertProgress:0.00}");
            }
            GUILayout.Label("R = restart");
            GUILayout.Label("F5 = T1 open   F6 = T2 open   F8 = T3 open");
            GUILayout.EndArea();
        }

        private int CountVisibleCivilians()
        {
            var count = 0;
            foreach (var target in _targets)
            {
                if (target.Person.gameObject.activeInHierarchy)
                {
                    count++;
                }
            }
            foreach (var civilian in _civilianDecoys)
            {
                if (civilian.gameObject.activeInHierarchy)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
