using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public sealed class SupermarketScene1Controller : MonoBehaviour
    {
        private const float SceneDuration = 120f;
        private const float ApproachSpeed = 1.4f;
        private const float RetreatSpeed = 2.15f;
        private const float ArrivalPause = 0.3f;
        private const float StealDuration = ThiefController.StealDurationSeconds;
        private const float MainAisleY = -1.55f;
        private const float PersonScale = 0.58f;
        private const float BackgroundNpcCanvasHeight = 2.05f;
        private const float BackgroundNpcFramesPerSecond = 10f;
        private const float BackgroundNpcAnchorYFromTop = 138f;
        private const float BackgroundNpcNameLabelY = 2.12f;
        private const string BackgroundNpcResourceRoot =
            "Prototype/Art/Scene1Ambient";
        private const float SettleDuration = 2.4f;
        private const float Target1OpportunityDuration = 14f;
        private const float Target1MoveDuration = 6f;
        private const float Target1CycleDuration =
            SettleDuration + Target1OpportunityDuration + Target1MoveDuration;
        private const float Target2FirstArrival = 8f;
        private const float Target2OpportunityDuration = 12f;
        private const float Target2MoveDuration = 7f;
        private const float Target2CycleDuration =
            SettleDuration + Target2OpportunityDuration + Target2MoveDuration;
        private const float Target1CheckoutStart = 48f;
        private const float Target1CheckoutAdvance = 57f;
        private const float Target1CheckoutReaction = 63f;
        private const float Target1CheckoutExit = 69f;
        private const float Target3MoveToFruit = 12f;
        private const float Target3FruitArrival = 26f;
        private const float Target3JoinQueue = 49f;
        private const float Target3QueueAdvance = 66f;
        private const float Target3CheckoutStart = 75f;
        private const float Target3PaymentStart = 77.6f;
        private const float Target3OpportunityStart = 80f;
        private const float Target3OpportunityEnd = 98f;
        private const float Target3Exit = 102f;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Vector3 ThiefStart = new(5.55f, -2.65f, 0f);
        private static readonly Vector3 EntranceSpawn = new(6.25f, -2.65f, 0f);
        private static readonly Vector3 QueueShopperStart = new(2.25f, 0.55f, 0f);
        private static readonly Vector3 Target3DrinkStop = new(5.55f, 0.65f, 0f);
        private static readonly Vector3 Target3FruitStop = new(-5.35f, -0.35f, 0f);
        private static readonly Vector3 Target3QueueEntry = new(0.85f, -2.25f, 0f);
        private static readonly Vector3 Target1StopA = new(5.55f, -0.55f, 0f);
        private static readonly Vector3 Target1StopB = new(5.55f, 0.65f, 0f);
        private static readonly Vector3 Target2Start = new(2.8f, -0.8f, 0f);
        private static readonly Vector3 Target2StopA = new(1.25f, 0.1f, 0f);
        private static readonly Vector3 Target2StopB = new(1.25f, 1.35f, 0f);
        private static readonly Vector3 CheckoutRegister = new(-3.4f, -2.55f, 0f);
        private static readonly Vector3 QueueFront = new(-1.25f, -2.25f, 0f);
        private static readonly Vector3 QueueBack = new(-0.25f, -2.25f, 0f);
        private static readonly Vector3 StoreExit = new(6.45f, -7f, 0f);
        private static readonly Vector3 Target3Waiting = QueueBack;
        private static readonly Vector3 Target3QueueFront = QueueFront;
        private static readonly Vector3 Target3Position = CheckoutRegister;

        private enum TargetState
        {
            Hidden,
            Alert,
            Settling,
            Opportunity,
            Stolen,
            Missed,
            Checkout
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
            public Vector2 AttentionDirection;
            public Vector3 SafeAnchor;
            public string SafeAnchorName;
            public TargetState State;
            public bool Initialized;
        }

        private sealed class GeometryMover
        {
            public TutorialGeometryPerson Person;
            public readonly List<Vector3> Points = new();
            public int PointIndex;
            public float Speed;

            public bool IsMoving => Person != null && PointIndex < Points.Count;

            public void Stop()
            {
                Points.Clear();
                PointIndex = 0;
            }
        }

        private sealed class AmbientPatrol
        {
            public TutorialGeometryPerson Person;
            public Vector3 Start;
            public Vector3 End;
            public float Speed;
            public float InitialDelay;
            public float WaitUntil;
            public bool MovingToEnd = true;
        }

        private sealed class DirectionalNpcSpriteSet
        {
            public Sprite[] NorthLoop;
            public Sprite[] NorthIdle;
            public Sprite[] SouthLoop;
            public Sprite[] SouthIdle;
            public Sprite[] WestLoop;
            public Sprite[] WestIdle;
            public Sprite[] EastLoop;
            public Sprite[] EastIdle;
        }

        private sealed class BackgroundNpcVisual
        {
            public TutorialGeometryPerson Person;
            public DirectionalNpcSpriteSet Sprites;
            public TextMesh NameLabel;
            public CardinalDirection Direction;
            public bool Walking;
        }

        private enum CardinalDirection
        {
            North,
            South,
            West,
            East
        }

        private TutorialGeometryPerson _thief;
        private TutorialGeometryPerson _checkoutPayingShopper;
        private TutorialGeometryPerson _queueFrontShopper;
        private TutorialGeometryPerson _queueBackShopper;
        private TutorialGeometryPerson _queueShopper;
        private TargetSlot[] _targets;
        private SupermarketScene1HUD _hud;
        private PrototypeTimelineDebugModule _timelineDebug;
        private readonly List<TutorialGeometryPerson> _ambientShoppers = new();
        private readonly List<TutorialGeometryPerson> _civilianDecoys = new();
        private readonly List<AmbientPatrol> _ambientPatrols = new();
        private readonly Dictionary<TutorialGeometryPerson, BackgroundNpcVisual>
            _backgroundNpcVisuals = new();
        private static readonly Dictionary<string, DirectionalNpcSpriteSet>
            BackgroundNpcSpriteCache = new();
        private readonly GeometryMover _thiefMover = new();
        private readonly GeometryMover _checkoutPayingMover = new();
        private readonly GeometryMover _queueFrontMover = new();
        private readonly GeometryMover _queueBackMover = new();
        private readonly GeometryMover _queueMover = new();
        private readonly GeometryMover _target1Mover = new();
        private readonly GeometryMover _target2Mover = new();
        private readonly GeometryMover _target3Mover = new();
        private TargetSlot _selectedTarget;
        private TutorialGeometryPerson _selectedCivilian;
        private TargetSlot _activeTarget;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _arrivalElapsed;
        private float _stealElapsed;
        private float _feedbackUntil;
        private float _plannedRouteLength;
        private int _stars;
        private bool _initialCheckoutLeaving;
        private bool _queueFrontLeaving;
        private bool _queueBackLeaving;
        private bool _newQueueSpawned;
        private bool _newQueueLeaving;
        private bool _target3FruitTripStarted;
        private bool _target3Spawned;
        private bool _target3Advanced;
        private bool _target3CheckoutStarted;
        private bool _target3ExitStarted;
        private bool _target1CheckoutStarted;
        private bool _target1CheckoutAdvanced;
        private bool _target1ReactionShown;
        private bool _target1ExitStarted;
        private int _target1MoveCycle = -1;
        private int _target2MoveCycle = -1;
        private bool _debugVisible;
        private bool _backgroundNpcNamesVisible;
        private bool _endAfterRetreat;
        private Vector3 _currentAnchor = ThiefStart;
        private Vector3 _returnAnchor;
        private string _returnAnchorName = "ENTRANCE";
        private string _currentAnchorName = "ENTRANCE";

        public void Initialize(Transform root)
        {
            BuildPeople(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<SupermarketScene1HUD>();
            _hud.Initialize(canvas, Send, CancelSelection, Abort, Restart);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(canvas, SceneDuration, SeekToTime);

            Restart();
        }

        private void BuildPeople(Transform root)
        {
            var target1 = CreatePerson(
                root,
                "Target 1 — Fridge Labels",
                "TARGET 1",
                Target1StopA,
                new Color(0.2f, 0.72f, 0.9f, 1f),
                true,
                true,
                PersonScale);
            var target2 = CreatePerson(
                root,
                "Target 2 — Product Comparison",
                "TARGET 2",
                Target2Start,
                new Color(0.72f, 0.42f, 0.94f, 1f),
                true,
                true,
                PersonScale);
            var target3 = CreatePerson(
                root,
                "Target 3 — Checkout Queue",
                "TARGET 3",
                EntranceSpawn,
                new Color(0.96f, 0.55f, 0.2f, 1f),
                true,
                true,
                PersonScale);

            _targets = new[]
            {
                new TargetSlot
                {
                    Index = 0,
                    Person = target1,
                    AttentionDirection = Vector2.right,
                    SafeAnchor = new Vector3(5.15f, -0.72f, 0f),
                    SafeAnchorName = "RIGHT FRIDGE AISLE"
                },
                new TargetSlot
                {
                    Index = 1,
                    Person = target2,
                    AttentionDirection = Vector2.left,
                    SafeAnchor = new Vector3(1.35f, -0.9f, 0f),
                    SafeAnchorName = "CENTRE AISLE"
                },
                new TargetSlot
                {
                    Index = 2,
                    Person = target3,
                    AttentionDirection = Vector2.left,
                    SafeAnchor = new Vector3(-0.15f, -1.8f, 0f),
                    SafeAnchorName = "CHECKOUT PERIMETER"
                }
            };
            _target1Mover.Person = target1;
            _target2Mover.Person = target2;
            _target3Mover.Person = target3;

            _thief = CreatePerson(
                root,
                "Player Thief",
                "PLAYER",
                ThiefStart,
                new Color(0.94f, 0.25f, 0.27f, 1f),
                false,
                false,
                PersonScale);
            _thiefMover.Person = _thief;

            _checkoutPayingShopper = CreatePerson(
                root,
                "Checkout Customer — Paying",
                string.Empty,
                CheckoutRegister,
                new Color(0.88f, 0.62f, 0.28f, 1f),
                false,
                true,
                PersonScale);
            ConfigureBackgroundNpc(
                _checkoutPayingShopper,
                "npc-07",
                Vector2.up);
            _civilianDecoys.Add(_checkoutPayingShopper);
            _checkoutPayingMover.Person = _checkoutPayingShopper;

            _queueFrontShopper = CreatePerson(
                root,
                "Checkout Customer — Queue Front",
                string.Empty,
                QueueFront,
                new Color(0.24f, 0.68f, 0.5f, 1f),
                false,
                true,
                PersonScale);
            ConfigureBackgroundNpc(
                _queueFrontShopper,
                "npc-09",
                Vector2.up);
            _civilianDecoys.Add(_queueFrontShopper);
            _queueFrontMover.Person = _queueFrontShopper;

            _queueBackShopper = CreatePerson(
                root,
                "Checkout Customer — Queue Back",
                string.Empty,
                QueueBack,
                new Color(0.62f, 0.48f, 0.86f, 1f),
                false,
                true,
                PersonScale);
            ConfigureBackgroundNpc(
                _queueBackShopper,
                "npc-10",
                Vector2.up);
            _civilianDecoys.Add(_queueBackShopper);
            _queueBackMover.Person = _queueBackShopper;

            _queueShopper = CreatePerson(
                root,
                "Shopping Customer — Joins Checkout",
                string.Empty,
                QueueShopperStart,
                new Color(0.32f, 0.72f, 0.68f, 1f),
                false,
                true,
                PersonScale);
            ConfigureBackgroundNpc(
                _queueShopper,
                "npc-11",
                Vector2.down);
            _civilianDecoys.Add(_queueShopper);
            _queueMover.Person = _queueShopper;

            AddPatrol(
                root,
                "Ambient Produce Shopper",
                "npc-12",
                new Vector3(-5.35f, 0.15f, 0f),
                new Vector3(-5.35f, 2.25f, 0f),
                new Color(0.38f, 0.55f, 0.88f, 1f),
                0.42f,
                0.2f);
            AddPatrol(
                root,
                "Ambient Bakery Shopper",
                "npc-13",
                new Vector3(4.95f, 0.05f, 0f),
                new Vector3(4.95f, 2.25f, 0f),
                new Color(0.82f, 0.48f, 0.55f, 1f),
                0.38f,
                1f);
            AddPatrol(
                root,
                "Ambient Wall Fridge Shopper",
                "npc-14",
                new Vector3(1.55f, -0.45f, 0f),
                new Vector3(1.55f, 2.25f, 0f),
                new Color(0.32f, 0.72f, 0.68f, 1f),
                0.35f,
                0.6f);
            AddPatrol(
                root,
                "Ambient Centre-Left Aisle Shopper",
                "npc-15",
                new Vector3(-1.55f, -0.45f, 0f),
                new Vector3(-1.55f, 2.25f, 0f),
                new Color(0.88f, 0.62f, 0.28f, 1f),
                0.4f,
                1.8f);
            AddPatrol(
                root,
                "Ambient Lower Aisle Walker",
                "npc-07",
                new Vector3(0.75f, -2.0f, 0f),
                new Vector3(3.45f, -2.0f, 0f),
                new Color(0.48f, 0.42f, 0.86f, 1f),
                0.5f,
                0.4f);
            AddPatrol(
                root,
                "Ambient Left Aisle Walker",
                "npc-09",
                new Vector3(-2.65f, -0.45f, 0f),
                new Vector3(-2.65f, 2.25f, 0f),
                new Color(0.86f, 0.38f, 0.48f, 1f),
                0.44f,
                1.4f);
        }

        private void AddPatrol(
            Transform root,
            string name,
            string npcId,
            Vector3 start,
            Vector3 end,
            Color color,
            float speed,
            float initialDelay)
        {
            var person = CreatePerson(
                root,
                name,
                string.Empty,
                start,
                color,
                false,
                true,
                PersonScale);
            ConfigureBackgroundNpc(
                person,
                npcId,
                end - start);
            person.ClearActionLabel();
            _ambientShoppers.Add(person);
            _civilianDecoys.Add(person);
            _ambientPatrols.Add(new AmbientPatrol
            {
                Person = person,
                Start = start,
                End = end,
                Speed = speed,
                InitialDelay = initialDelay,
                WaitUntil = initialDelay
            });
        }

        private void ConfigureBackgroundNpc(
            TutorialGeometryPerson person,
            string npcId,
            Vector2 initialDirection)
        {
            var direction = ResolveCardinalDirection(initialDirection);
            var spriteSet = LoadBackgroundNpcSpriteSet(npcId);
            var visual = new BackgroundNpcVisual
            {
                Person = person,
                Sprites = spriteSet,
                NameLabel = CreateBackgroundNpcNameLabel(person, npcId),
                Direction = direction
            };
            _backgroundNpcVisuals[person] = visual;

            var idleFrames = BackgroundNpcFramesFor(
                spriteSet,
                direction,
                false);
            if (idleFrames.Length == 0)
            {
                return;
            }

            person.ConfigureSpriteVisual(
                idleFrames,
                BackgroundNpcFramesPerSecond,
                BackgroundNpcCanvasHeight,
                Vector3.zero);
            SetBackgroundNpcMotion(
                person,
                initialDirection,
                false,
                true);
        }

        private TextMesh CreateBackgroundNpcNameLabel(
            TutorialGeometryPerson person,
            string npcId)
        {
            var label = TutorialGeometryFactory.Label(
                "NPC Sprite Name",
                person.transform,
                new Vector3(0f, BackgroundNpcNameLabelY, 0f),
                npcId,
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
            label.gameObject.SetActive(_backgroundNpcNamesVisible);
            return label;
        }

        private void SetBackgroundNpcNamesVisible(bool visible)
        {
            _backgroundNpcNamesVisible = visible;
            foreach (var visual in _backgroundNpcVisuals.Values)
            {
                if (visual?.NameLabel != null)
                {
                    visual.NameLabel.gameObject.SetActive(visible);
                }
            }
        }

        private void SetBackgroundNpcMotion(
            TutorialGeometryPerson person,
            Vector2 direction,
            bool walking,
            bool force = false)
        {
            if (person == null ||
                !_backgroundNpcVisuals.TryGetValue(person, out var visual))
            {
                return;
            }

            var resolvedDirection = direction.sqrMagnitude > 0.0001f
                ? ResolveCardinalDirection(direction)
                : visual.Direction;
            if (!force &&
                resolvedDirection == visual.Direction &&
                walking == visual.Walking)
            {
                return;
            }

            var frames = BackgroundNpcFramesFor(
                visual.Sprites,
                resolvedDirection,
                walking);
            if (frames.Length == 0)
            {
                return;
            }

            visual.Direction = resolvedDirection;
            visual.Walking = walking;
            person.SetSpriteClip(
                frames,
                BackgroundNpcFramesPerSecond,
                walking);
        }

        private static CardinalDirection ResolveCardinalDirection(
            Vector2 direction)
        {
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            {
                return direction.x < 0f
                    ? CardinalDirection.West
                    : CardinalDirection.East;
            }

            return direction.y < 0f
                ? CardinalDirection.South
                : CardinalDirection.North;
        }

        private static Sprite[] BackgroundNpcFramesFor(
            DirectionalNpcSpriteSet spriteSet,
            CardinalDirection direction,
            bool walking)
        {
            if (spriteSet == null)
            {
                return Array.Empty<Sprite>();
            }

            return (direction, walking) switch
            {
                (CardinalDirection.North, true) => spriteSet.NorthLoop,
                (CardinalDirection.North, false) => spriteSet.NorthIdle,
                (CardinalDirection.South, true) => spriteSet.SouthLoop,
                (CardinalDirection.South, false) => spriteSet.SouthIdle,
                (CardinalDirection.West, true) => spriteSet.WestLoop,
                (CardinalDirection.West, false) => spriteSet.WestIdle,
                (CardinalDirection.East, true) => spriteSet.EastLoop,
                _ => spriteSet.EastIdle
            };
        }

        private static DirectionalNpcSpriteSet LoadBackgroundNpcSpriteSet(
            string npcId)
        {
            if (BackgroundNpcSpriteCache.TryGetValue(
                    npcId,
                    out var cached))
            {
                return cached;
            }

            var npcRoot = $"{BackgroundNpcResourceRoot}/{npcId}";
            var loaded = new DirectionalNpcSpriteSet
            {
                NorthLoop = LoadBackgroundNpcFrames(
                    $"{npcRoot}/north/Loop",
                    npcId,
                    "north-loop"),
                NorthIdle = LoadBackgroundNpcFrames(
                    $"{npcRoot}/north/Idle",
                    npcId,
                    "north-idle"),
                SouthLoop = LoadBackgroundNpcFrames(
                    $"{npcRoot}/south/Loop",
                    npcId,
                    "south-loop"),
                SouthIdle = LoadBackgroundNpcFrames(
                    $"{npcRoot}/south/Idle",
                    npcId,
                    "south-idle"),
                WestLoop = LoadBackgroundNpcFrames(
                    $"{npcRoot}/west/Loop",
                    npcId,
                    "west-loop"),
                WestIdle = LoadBackgroundNpcFrames(
                    $"{npcRoot}/west/Idle",
                    npcId,
                    "west-idle"),
                EastLoop = LoadBackgroundNpcFrames(
                    $"{npcRoot}/east/Loop",
                    npcId,
                    "east-loop"),
                EastIdle = LoadBackgroundNpcFrames(
                    $"{npcRoot}/east/Idle",
                    npcId,
                    "east-idle")
            };
            BackgroundNpcSpriteCache[npcId] = loaded;
            return loaded;
        }

        private static Sprite[] LoadBackgroundNpcFrames(
            string resourcePath,
            string npcId,
            string clipName)
        {
            var textures = Resources.LoadAll<Texture2D>(resourcePath);
            Array.Sort(
                textures,
                (left, right) =>
                    string.CompareOrdinal(left.name, right.name));
            if (textures.Length == 0)
            {
                Debug.LogError(
                    $"[Scene1] Missing {npcId} frames at Resources/{resourcePath}");
                return Array.Empty<Sprite>();
            }

            var sprites = new Sprite[textures.Length];
            for (var index = 0; index < textures.Length; index++)
            {
                var texture = textures[index];
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                var sprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(
                        0.5f,
                        Mathf.Clamp01(
                            (texture.height - BackgroundNpcAnchorYFromTop) /
                            texture.height)),
                    100f);
                sprite.name = $"{npcId}-{clipName}-{texture.name}";
                sprites[index] = sprite;
            }

            return sprites;
        }

        private static TutorialGeometryPerson CreatePerson(
            Transform root,
            string name,
            string role,
            Vector3 position,
            Color color,
            bool showAwareness,
            bool selectable,
            float scale)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(root, false);
            personObject.transform.position = position;
            personObject.transform.localScale = Vector3.one * scale;
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(role, color, showAwareness, selectable);
            return person;
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            _sceneElapsed = 0f;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _feedbackUntil = 0f;
            _plannedRouteLength = 0f;
            _stars = 0;
            _initialCheckoutLeaving = false;
            _queueFrontLeaving = false;
            _queueBackLeaving = false;
            _newQueueSpawned = false;
            _newQueueLeaving = false;
            _target3FruitTripStarted = false;
            _target3Spawned = false;
            _target3Advanced = false;
            _target3CheckoutStarted = false;
            _target3ExitStarted = false;
            _target1CheckoutStarted = false;
            _target1CheckoutAdvanced = false;
            _target1ReactionShown = false;
            _target1ExitStarted = false;
            _target1MoveCycle = -1;
            _target2MoveCycle = -1;
            _endAfterRetreat = false;
            _currentAnchorName = "ENTRANCE";
            _returnAnchorName = "ENTRANCE";
            _currentAnchor = ThiefStart;

            _thiefMover.Stop();
            _checkoutPayingMover.Stop();
            _queueFrontMover.Stop();
            _queueBackMover.Stop();
            _queueMover.Stop();
            _target1Mover.Stop();
            _target2Mover.Stop();
            _target3Mover.Stop();

            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.left, true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetAngry(false);
            _thief.SetActionLabel("SAFE POSITION");

            foreach (var shopper in _ambientShoppers)
            {
                shopper.gameObject.SetActive(true);
                shopper.SetSelected(false);
                shopper.SetAngry(false);
                shopper.SetPhoneExposed(false);
                shopper.SetCarryingPhone(false);
                shopper.SetAwarenessVisible(false);
                shopper.ClearActionLabel();
            }
            foreach (var patrol in _ambientPatrols)
            {
                patrol.Person.transform.position = patrol.Start;
                patrol.Person.SetFacing(patrol.End - patrol.Start, true);
                SetBackgroundNpcMotion(
                    patrol.Person,
                    patrol.End - patrol.Start,
                    false,
                    true);
                patrol.MovingToEnd = true;
                patrol.WaitUntil = patrol.InitialDelay;
            }

            ResetCheckoutShopper(
                _checkoutPayingShopper,
                CheckoutRegister,
                "PAYING");
            SetBackgroundNpcMotion(
                _checkoutPayingShopper,
                Vector2.up,
                false,
                true);
            ResetCheckoutShopper(
                _queueFrontShopper,
                QueueFront,
                "QUEUE 1");
            SetBackgroundNpcMotion(
                _queueFrontShopper,
                Vector2.up,
                false,
                true);
            ResetCheckoutShopper(
                _queueBackShopper,
                QueueBack,
                "QUEUE 2");
            SetBackgroundNpcMotion(
                _queueBackShopper,
                Vector2.up,
                false,
                true);

            _queueShopper.gameObject.SetActive(true);
            _queueShopper.transform.position = QueueShopperStart;
            _queueShopper.SetSelected(false);
            _queueShopper.SetPhoneExposed(false);
            _queueShopper.SetCarryingPhone(false);
            _queueShopper.SetAwarenessVisible(false);
            _queueShopper.SetAngry(false);
            _queueShopper.SetActionLabel("SHOPPING");
            SetBackgroundNpcMotion(
                _queueShopper,
                Vector2.down,
                false,
                true);

            foreach (var target in _targets)
            {
                target.Initialized = false;
                target.State = TargetState.Hidden;
                target.Person.SetSelected(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAwarenessVisible(false);
            }

            _targets[0].Person.gameObject.SetActive(true);
            _targets[0].Person.transform.position = Target1StopA;
            SetTargetWindow(_targets[0], false);
            SetTargetSettling(_targets[0]);

            _targets[1].Person.gameObject.SetActive(true);
            _targets[1].Person.transform.position = Target2Start;
            SetTargetWindow(_targets[1], false);
            _targets[1].Person.SetActionLabel("MOVING TO FIRST STOP");
            StartMover(
                _target2Mover,
                new[]
                {
                    new Vector3(Target2StopA.x, Target2Start.y, 0f),
                    Target2StopA
                },
                0.42f);

            _targets[2].Person.gameObject.SetActive(true);
            _targets[2].Person.transform.position = EntranceSpawn;
            _targets[2].State = TargetState.Alert;
            _targets[2].Initialized = true;
            _targets[2].Person.SetPhoneExposed(false);
            _targets[2].Person.SetAttention(false, Vector2.down, true);
            _targets[2].Person.SetAwarenessVisible(false);
            _targets[2].Person.SetActionLabel("ENTERING STORE / TO DRINKS");
            StartMover(
                _target3Mover,
                BuildStoreEntryRoute(Target3DrinkStop),
                0.85f);

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _timelineDebug?.SetTime(0f);
            UpdateDecoyCues();
            UpdateCheckoutPhoneStates();
            UpdateTargetTracker();
        }

        private void SeekToTime(float seconds)
        {
            Restart();
            var destination = Mathf.Clamp(seconds, 0f, SceneDuration);
            const float simulationStep = 0.05f;
            while (_sceneElapsed + 0.001f < destination)
            {
                var delta = Mathf.Min(simulationStep, destination - _sceneElapsed);
                _sceneElapsed += delta;
                UpdateTimeline();
                UpdateCheckoutMovers(delta);
                if (TickMover(_target1Mover, delta) && _target1ExitStarted)
                {
                    _targets[0].Person.gameObject.SetActive(false);
                }
                TickMover(_target2Mover, delta);
                if (TickMover(_target3Mover, delta) && _target3ExitStarted)
                {
                    _targets[2].Person.gameObject.SetActive(false);
                }
                UpdateAmbientPatrols(delta);
            }

            UpdateDecoyCues();
            UpdateCheckoutPhoneStates();
            UpdateTargetTracker();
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
            UpdateCheckoutMovers();
            if (TickMover(_target1Mover) && _target1ExitStarted)
            {
                _targets[0].Person.gameObject.SetActive(false);
            }
            TickMover(_target2Mover);
            if (TickMover(_target3Mover) && _target3ExitStarted)
            {
                _targets[2].Person.gameObject.SetActive(false);
            }
            UpdateAmbientPatrols();
            UpdateDecoyCues();
            UpdateCheckoutPhoneStates();
            UpdateAttempt();
            UpdateTargetTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);

            if (_selectedCivilian != null && !_selectedCivilian.gameObject.activeInHierarchy &&
                (_flow == FlowState.Observe || _flow == FlowState.Focus))
            {
                CancelSelection();
            }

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
                EndScene();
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

            if (Keyboard.current.oKey.wasPressedThisFrame)
            {
                SetBackgroundNpcNamesVisible(!_backgroundNpcNamesVisible);
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                Restart();
            }
        }

        private void UpdateTimeline()
        {
            UpdateTarget1Loop();
            UpdateTarget2Loop();
            UpdateQueueStory();
            UpdateTarget3Story();
            UpdateTarget1CheckoutStory();
        }

        private void UpdateTarget1Loop()
        {
            var target = _targets[0];
            if (_target1CheckoutStarted)
            {
                return;
            }

            if (target.State == TargetState.Stolen)
            {
                _target1Mover.Stop();
                return;
            }

            var cycle = Mathf.FloorToInt(_sceneElapsed / Target1CycleDuration);
            var phase = Mathf.Repeat(_sceneElapsed, Target1CycleDuration);
            if (phase < SettleDuration)
            {
                SetTargetSettling(target);
                return;
            }

            if (phase < SettleDuration + Target1OpportunityDuration)
            {
                SetTargetWindow(target, true);
                return;
            }

            SetTargetWindow(target, false);
            if (_target1MoveCycle != cycle)
            {
                _target1MoveCycle = cycle;
                var nextStop = cycle % 2 == 0 ? Target1StopB : Target1StopA;
                StartMover(_target1Mover, new[] { nextStop }, 0.5f);
            }
        }

        private void UpdateTarget2Loop()
        {
            var target = _targets[1];
            if (target.State == TargetState.Stolen)
            {
                _target2Mover.Stop();
                return;
            }

            if (_sceneElapsed < Target2FirstArrival)
            {
                SetTargetWindow(target, false);
                return;
            }

            var localTime = _sceneElapsed - Target2FirstArrival;
            var cycle = Mathf.FloorToInt(localTime / Target2CycleDuration);
            var phase = Mathf.Repeat(localTime, Target2CycleDuration);
            if (phase < SettleDuration)
            {
                SetTargetSettling(target);
                return;
            }

            if (phase < SettleDuration + Target2OpportunityDuration)
            {
                SetTargetWindow(target, true);
                return;
            }

            SetTargetWindow(target, false);
            if (_target2MoveCycle != cycle)
            {
                _target2MoveCycle = cycle;
                var nextStop = cycle % 2 == 0 ? Target2StopB : Target2StopA;
                StartMover(_target2Mover, new[] { nextStop }, 0.48f);
            }
        }

        private void UpdateAmbientPatrols(float deltaTime = -1f)
        {
            var step = deltaTime >= 0f ? deltaTime : Time.deltaTime;
            foreach (var patrol in _ambientPatrols)
            {
                if (_sceneElapsed < patrol.WaitUntil)
                {
                    var waitingDirection = patrol.MovingToEnd
                        ? patrol.End - patrol.Start
                        : patrol.Start - patrol.End;
                    SetBackgroundNpcMotion(
                        patrol.Person,
                        waitingDirection,
                        false);
                    continue;
                }

                var destination = patrol.MovingToEnd ? patrol.End : patrol.Start;
                var delta = destination - patrol.Person.transform.position;
                if (delta.sqrMagnitude > 0.0001f)
                {
                    patrol.Person.SetFacing(delta, true);
                    SetBackgroundNpcMotion(
                        patrol.Person,
                        delta,
                        true);
                }

                patrol.Person.transform.position = Vector3.MoveTowards(
                    patrol.Person.transform.position,
                    destination,
                    patrol.Speed * step);
                if (Vector3.Distance(patrol.Person.transform.position, destination) > 0.02f)
                {
                    continue;
                }

                patrol.Person.transform.position = destination;
                SetBackgroundNpcMotion(
                    patrol.Person,
                    delta,
                    false);
                patrol.MovingToEnd = !patrol.MovingToEnd;
                patrol.WaitUntil = _sceneElapsed + 1.2f;
            }
        }

        private void UpdateDecoyCues()
        {
            for (var index = 0; index < _civilianDecoys.Count; index++)
            {
                var person = _civilianDecoys[index];
                if (person == null || !person.gameObject.activeInHierarchy)
                {
                    continue;
                }

                // Offset cycles distribute three readable non-target states:
                // neither cue, exposed-phone-only, and distracted-only.
                var phase = Mathf.Repeat(_sceneElapsed + index * 3.7f, 18f);
                var phoneOnly = phase >= 3f && phase < 8f;
                var distractedOnly = phase >= 10f && phase < 15f;
                var attention = (index % 4) switch
                {
                    0 => Vector2.up,
                    1 => Vector2.left,
                    2 => Vector2.right,
                    _ => Vector2.down
                };

                person.SetPhoneExposed(phoneOnly);
                person.SetCarryingPhone(false);
                person.SetAttention(distractedOnly, attention, true);
                person.SetAwarenessVisible(person == _selectedCivilian);
            }
        }

        private void UpdateQueueStory()
        {
            if (!_initialCheckoutLeaving && _sceneElapsed >= 6f)
            {
                _initialCheckoutLeaving = true;
                _checkoutPayingShopper.SetActionLabel("LEAVING");
                StartMover(
                    _checkoutPayingMover,
                    BuildStoreExitRoute(_checkoutPayingShopper.transform.position),
                    1.35f);

                _queueFrontShopper.SetActionLabel("TO CHECKOUT");
                StartMover(_queueFrontMover, new[] { CheckoutRegister }, 1.05f);

                _queueBackShopper.SetActionLabel("QUEUE FORWARD");
                StartMover(_queueBackMover, new[] { QueueFront }, 1.05f);
            }

            if (!_queueFrontLeaving && _sceneElapsed >= 18f)
            {
                _queueFrontLeaving = true;
                _queueFrontShopper.SetActionLabel("LEAVING");
                StartMover(
                    _queueFrontMover,
                    BuildStoreExitRoute(_queueFrontShopper.transform.position),
                    1.35f);

                _queueBackShopper.SetActionLabel("TO CHECKOUT");
                StartMover(_queueBackMover, new[] { CheckoutRegister }, 1.05f);
            }

            if (!_newQueueSpawned && _sceneElapsed >= 20f)
            {
                _newQueueSpawned = true;
                _queueShopper.SetFacing(Vector2.down, true);
                _queueShopper.SetActionLabel("FINISHED SHOPPING / TO CHECKOUT");
                StartMover(
                    _queueMover,
                    BuildAisleRoute(QueueShopperStart, QueueFront),
                    1.15f);
            }

            if (!_queueBackLeaving && _sceneElapsed >= 34f)
            {
                _queueBackLeaving = true;
                _queueBackShopper.SetActionLabel("LEAVING");
                StartMover(
                    _queueBackMover,
                    BuildStoreExitRoute(_queueBackShopper.transform.position),
                    1.35f);

                _queueShopper.SetActionLabel("TO CHECKOUT");
                StartMover(_queueMover, new[] { CheckoutRegister }, 1.05f);
            }

            if (!_newQueueLeaving && _sceneElapsed >= 54f)
            {
                _newQueueLeaving = true;
                _queueShopper.SetActionLabel("LEAVING");
                StartMover(
                    _queueMover,
                    BuildStoreExitRoute(_queueShopper.transform.position),
                    1.35f);
            }
        }

        private void UpdateTarget3Story()
        {
            var target = _targets[2];
            if (!_target3FruitTripStarted && _sceneElapsed >= Target3MoveToFruit)
            {
                _target3FruitTripStarted = true;
                target.Person.SetActionLabel("WALKING TO FRUIT SECTION");
                StartMover(
                    _target3Mover,
                    BuildAisleRoute(target.Person.transform.position, Target3FruitStop),
                    1.05f);
            }

            if (!_target3Spawned && _sceneElapsed >= Target3JoinQueue)
            {
                _target3Spawned = true;
                SetTargetWindow(target, false);
                target.Person.SetActionLabel("FINISHED SHOPPING / QUEUE BEHIND TARGET 1");
                StartMover(
                    _target3Mover,
                    BuildTarget3QueueRoute(target.Person.transform.position),
                    1.1f);
            }

            if (!_target3Advanced && _sceneElapsed >= Target3QueueAdvance)
            {
                _target3Advanced = true;
                target.Person.SetActionLabel("QUEUE MOVES FORWARD");
                StartMover(_target3Mover, new[] { Target3QueueFront }, 1.15f);
            }

            if (!_target3CheckoutStarted && _sceneElapsed >= Target3CheckoutStart)
            {
                _target3CheckoutStarted = true;
                target.Person.SetActionLabel("MOVING TO CHECKOUT");
                StartMover(_target3Mover, new[] { Target3Position }, 1.15f);
            }

            if (!_target3Spawned)
            {
                target.State = TargetState.Alert;
                target.Initialized = true;
                target.Person.SetPhoneExposed(false);
                target.Person.SetAttention(false, Vector2.down, true);
                UpdateAwarenessVisibility(target);
                if (_sceneElapsed < Target3MoveToFruit)
                {
                    target.Person.SetActionLabel(
                        _target3Mover.IsMoving
                            ? "ENTERING STORE / TO DRINKS"
                            : "BROWSING DRINKS / PHONE PUT AWAY");
                }
                else
                {
                    target.Person.SetActionLabel(
                        _sceneElapsed < Target3FruitArrival || _target3Mover.IsMoving
                            ? "WALKING TO FRUIT SECTION"
                            : "BROWSING FRUIT / PHONE PUT AWAY");
                }
                return;
            }

            if (target.State != TargetState.Stolen && target.State != TargetState.Missed)
            {
                target.Person.SetCarryingPhone(false);
                if (_sceneElapsed >= Target3PaymentStart &&
                    _sceneElapsed < Target3OpportunityStart)
                {
                    target.Initialized = true;
                    target.State = TargetState.Settling;
                    target.Person.SetPhoneExposed(false);
                    target.Person.SetCarryingPhone(true);
                    target.Person.SetFacing(Vector2.up, false);
                    target.Person.SetAttention(true, Vector2.up, false);
                    target.Person.SetActionLabel("PAYING BY PHONE");
                    UpdateAwarenessVisibility(target);
                }
                else if (_sceneElapsed >= Target3OpportunityStart &&
                         _sceneElapsed < Target3OpportunityEnd)
                {
                    SetTargetWindow(target, true);
                }
                else
                {
                    SetTargetWindow(target, false);
                }
            }

            if (_sceneElapsed >= Target3Exit && !IsCommittedTo(target))
            {
                if (target.State != TargetState.Stolen)
                {
                    MarkTargetMissed(target);
                }

                if (!_target3ExitStarted)
                {
                    _target3ExitStarted = true;
                    target.Person.SetActionLabel(
                        target.State == TargetState.Stolen
                            ? "CHECKOUT COMPLETE / LEAVING"
                            : "MISSED / LEAVING STORE");
                    StartMover(
                        _target3Mover,
                        BuildStoreExitRoute(target.Person.transform.position),
                        1.35f);
                }
            }
        }

        private void UpdateTarget1CheckoutStory()
        {
            var target = _targets[0];
            if (!_target1CheckoutStarted && _sceneElapsed >= Target1CheckoutStart)
            {
                if (IsCommittedTo(target))
                {
                    return;
                }

                _target1CheckoutStarted = true;
                if (_selectedTarget == target)
                {
                    CancelSelection();
                }

                _target1Mover.Stop();
                target.Person.SetSelected(false);
                target.Person.SetAwarenessVisible(false);
                if (target.State != TargetState.Stolen)
                {
                    target.State = TargetState.Checkout;
                    target.Person.SetPhoneExposed(false);
                }

                target.Person.SetActionLabel("WALKING TO CHECKOUT");
                StartMover(
                    _target1Mover,
                    BuildAisleRoute(target.Person.transform.position, QueueFront),
                    0.9f);
            }

            if (!_target1CheckoutStarted)
            {
                return;
            }

            if (!_target1CheckoutAdvanced && _sceneElapsed >= Target1CheckoutAdvance)
            {
                _target1CheckoutAdvanced = true;
                target.Person.SetActionLabel("MOVING TO CHECKOUT");
                StartMover(_target1Mover, new[] { CheckoutRegister }, 1.05f);
            }

            if (_sceneElapsed >= Target1CheckoutAdvance + 2f &&
                _sceneElapsed < Target1CheckoutReaction &&
                !_target1ReactionShown)
            {
                target.Person.SetFacing(Vector2.up, false);
                target.Person.SetAttention(true, Vector2.up, false);
                target.Person.SetAwarenessVisible(_selectedTarget == target);
                if (target.State == TargetState.Stolen)
                {
                    target.Person.SetReaching(true);
                    target.Person.SetActionLabel("TRYING TO PAY / REACHING FOR PHONE");
                }
                else
                {
                    target.Person.SetCarryingPhone(true);
                    target.Person.SetActionLabel("PAYING BY PHONE");
                }
            }

            if (!_target1ReactionShown && _sceneElapsed >= Target1CheckoutReaction)
            {
                _target1ReactionShown = true;
                target.Person.SetFacing(Vector2.up, false);
                target.Person.SetReaching(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetPhoneExposed(false);
                if (target.State == TargetState.Stolen)
                {
                    target.Person.SetAngry(true);
                }
                else
                {
                    target.Person.SetActionLabel("PAYMENT COMPLETE / PHONE PUT AWAY");
                }
            }

            if (!_target1ExitStarted && _sceneElapsed >= Target1CheckoutExit)
            {
                _target1ExitStarted = true;
                target.Person.SetActionLabel(
                    target.State == TargetState.Stolen
                        ? "LEAVING STORE / UPSET"
                        : "CHECKOUT COMPLETE / LEAVING");
                StartMover(
                    _target1Mover,
                    BuildStoreExitRoute(target.Person.transform.position),
                    1.35f);
            }
        }

        private void UpdateCheckoutMovers(float deltaTime = -1f)
        {
            if (TickMover(_checkoutPayingMover, deltaTime) && _initialCheckoutLeaving)
            {
                _checkoutPayingShopper.gameObject.SetActive(false);
            }

            if (TickMover(_queueFrontMover, deltaTime))
            {
                if (_queueFrontLeaving)
                {
                    _queueFrontShopper.gameObject.SetActive(false);
                }
                else
                {
                    _queueFrontShopper.SetActionLabel("PAYING");
                }
            }

            if (TickMover(_queueBackMover, deltaTime))
            {
                if (_queueBackLeaving)
                {
                    _queueBackShopper.gameObject.SetActive(false);
                }
                else
                {
                    _queueBackShopper.SetActionLabel(
                        Vector3.Distance(_queueBackShopper.transform.position, CheckoutRegister) < 0.1f
                            ? "PAYING"
                            : "QUEUE 1");
                }
            }

            if (TickMover(_queueMover, deltaTime))
            {
                if (_newQueueLeaving)
                {
                    _queueShopper.gameObject.SetActive(false);
                }
                else
                {
                    _queueShopper.SetActionLabel(
                        Vector3.Distance(_queueShopper.transform.position, CheckoutRegister) < 0.1f
                            ? "PAYING"
                            : "QUEUE 1");
                }
            }
        }

        private void UpdateCheckoutPhoneStates()
        {
            ApplyCheckoutPhoneState(
                _checkoutPayingShopper,
                !_initialCheckoutLeaving,
                _initialCheckoutLeaving,
                true);
            ApplyCheckoutPhoneState(
                _queueFrontShopper,
                !_queueFrontLeaving && IsAtCheckout(_queueFrontShopper),
                _queueFrontLeaving,
                false);
            ApplyCheckoutPhoneState(
                _queueBackShopper,
                !_queueBackLeaving && IsAtCheckout(_queueBackShopper),
                _queueBackLeaving,
                true);
            ApplyCheckoutPhoneState(
                _queueShopper,
                !_newQueueLeaving && IsAtCheckout(_queueShopper),
                _newQueueLeaving,
                false);
        }

        private void ApplyCheckoutPhoneState(
            TutorialGeometryPerson person,
            bool paying,
            bool checkoutComplete,
            bool leavePhoneExposed)
        {
            if (person == null || !person.gameObject.activeInHierarchy)
            {
                return;
            }

            if (paying)
            {
                person.SetPhoneExposed(false);
                person.SetCarryingPhone(true);
                person.SetFacing(Vector2.up, false);
                person.SetAttention(true, Vector2.up, true);
                person.SetAwarenessVisible(person == _selectedCivilian);
                person.SetActionLabel("PAYING BY PHONE");
                return;
            }

            if (!checkoutComplete)
            {
                return;
            }

            person.SetCarryingPhone(false);
            person.SetPhoneExposed(leavePhoneExposed);
            person.SetAttention(false, Vector2.down, true);
            person.SetAwarenessVisible(person == _selectedCivilian);
            person.SetActionLabel(
                leavePhoneExposed
                    ? "LEAVING / PHONE STILL EXPOSED"
                    : "LEAVING / PHONE PUT AWAY");
        }

        private static bool IsAtCheckout(TutorialGeometryPerson person)
        {
            return person != null &&
                   Vector3.Distance(person.transform.position, CheckoutRegister) < 0.18f;
        }

        private static void ResetCheckoutShopper(
            TutorialGeometryPerson person,
            Vector3 position,
            string action)
        {
            person.gameObject.SetActive(true);
            person.transform.position = position;
            person.SetFacing(Vector2.up, true);
            person.SetSelected(false);
            person.SetPhoneExposed(false);
            person.SetCarryingPhone(false);
            person.SetAwarenessVisible(false);
            person.SetAngry(false);
            person.SetActionLabel(action);
        }

        private void SetTargetWindow(TargetSlot target, bool open)
        {
            if (target.State == TargetState.Stolen || target.State == TargetState.Missed ||
                target.State == TargetState.Checkout ||
                target.State == TargetState.Hidden && target.Index == 2 && !_target3Spawned)
            {
                return;
            }

            var nextState = open ? TargetState.Opportunity : TargetState.Alert;
            if (target.Initialized && target.State == nextState)
            {
                return;
            }

            var immediate = !target.Initialized;
            target.Initialized = true;
            target.State = nextState;
            target.Person.SetPhoneExposed(true);
            target.Person.SetFacing(target.AttentionDirection, true);
            target.Person.SetAttention(open, target.AttentionDirection, immediate);
            target.Person.SetActionLabel(ActionLabelFor(target.Index, open));
            UpdateAwarenessVisibility(target);
        }

        private void SetTargetSettling(TargetSlot target)
        {
            if (target.State == TargetState.Stolen || target.State == TargetState.Missed ||
                target.State == TargetState.Checkout ||
                target.State == TargetState.Hidden && target.Index == 2 && !_target3Spawned ||
                target.Initialized && target.State == TargetState.Settling)
            {
                return;
            }

            target.Initialized = true;
            target.State = TargetState.Settling;
            target.Person.SetPhoneExposed(true);
            target.Person.SetFacing(target.AttentionDirection, true);
            target.Person.SetAttention(true, target.AttentionDirection, false);
            target.Person.SetActionLabel("STANDING STILL / ATTENTION NARROWING");
            UpdateAwarenessVisibility(target);
        }

        private void UpdateAwarenessVisibility(TargetSlot target)
        {
            var inspected = _selectedTarget == target ||
                            _activeTarget == target &&
                            (_flow == FlowState.Approaching ||
                             _flow == FlowState.ArrivalPause ||
                             _flow == FlowState.Stealing);
            target.Person.SetAwarenessVisible(inspected);
        }

        private static string ActionLabelFor(int index, bool open)
        {
            return index switch
            {
                0 => open ? "READING FRIDGE LABEL" : "ALERT / MOVING TO NEXT STOP",
                1 => open ? "COMPARING PRODUCTS" : "ALERT / MOVING TO NEXT STOP",
                2 => open ? "PAYING / ATTENTION ON CHECKOUT" : "MONITORING RETURNS",
                _ => string.Empty
            };
        }

        private void SelectTarget(TargetSlot target)
        {
            if (target == null || target.State == TargetState.Hidden ||
                target.State == TargetState.Stolen || target.State == TargetState.Missed ||
                target.State == TargetState.Checkout ||
                (_flow != FlowState.Observe && _flow != FlowState.Focus))
            {
                return;
            }

            if (_selectedTarget != null && _selectedTarget != target)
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
            _selectedTarget.Person.SetSelected(true);
            _selectedTarget.Person.SetAwarenessVisible(true);
            SetFlow(FlowState.Focus);
        }

        private void SelectCivilian(TutorialGeometryPerson person)
        {
            if (person == null || !_civilianDecoys.Contains(person) ||
                (_flow != FlowState.Observe && _flow != FlowState.Focus))
            {
                return;
            }

            _selectedTarget?.Person.SetSelected(false);
            _selectedTarget?.Person.SetAwarenessVisible(false);
            _selectedTarget = null;
            if (_selectedCivilian != null && _selectedCivilian != person)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }

            _selectedCivilian = person;
            person.SetSelected(true);
            person.SetAwarenessVisible(true);
            SetFlow(FlowState.Focus);

            if (person.HasExposedPhone)
            {
                ShowFeedback(
                    "Phone exposed, but this shopper is alert — one cue only.",
                    WaitingColor,
                    2.5f);
            }
            else if (person.IsAttentionNarrowed)
            {
                ShowFeedback(
                    "Distracted, but the phone is not exposed — one cue only.",
                    WaitingColor,
                    2.5f);
            }
            else
            {
                ShowFeedback("No complete cue set on this shopper.", WaitingColor, 2.2f);
            }
        }

        private void CancelSelection()
        {
            if (_flow != FlowState.Focus)
            {
                return;
            }

            _selectedTarget?.Person.SetSelected(false);
            _selectedTarget?.Person.SetAwarenessVisible(false);
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _selectedCivilian = null;
            SetFlow(FlowState.Observe);
        }

        private void Send()
        {
            if (_flow != FlowState.Focus)
            {
                return;
            }

            if (_selectedTarget == null)
            {
                ShowFeedback(
                    "SEND blocked — this shopper never has phone exposure and distraction together.",
                    MissedColor,
                    2.8f);
                return;
            }

            if (!_selectedTarget.Person.HasExposedPhone)
            {
                ShowFeedback(
                    "SEND blocked — this shopper's phone is put away.",
                    WaitingColor,
                    2.8f);
                return;
            }

            _activeTarget = _selectedTarget;
            _selectedTarget = null;
            _returnAnchor = _activeTarget.SafeAnchor;
            _returnAnchorName = _activeTarget.SafeAnchorName;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetActionLabel("APPROACHING");

            if (_activeTarget.State != TargetState.Opportunity)
            {
                _returnAnchor = _currentAnchor;
                _returnAnchorName = _currentAnchorName;
                ResolveCaught(
                    _activeTarget.State == TargetState.Settling
                        ? "Too early: wait until attention finishes narrowing to 45°."
                        : "Caught: this target is alert and still moving.");
                return;
            }

            var contact = ContactPoint(_activeTarget);
            var route = BuildAisleRoute(_thief.transform.position, contact);
            _plannedRouteLength = RouteLength(_thief.transform.position, route);
            StartMover(_thiefMover, route, ApproachSpeed);
            SetFlow(FlowState.Approaching);
            if (!_thiefMover.IsMoving)
            {
                SetFlow(FlowState.ArrivalPause);
            }
        }

        private void Abort()
        {
            if (_flow != FlowState.Approaching && _flow != FlowState.ArrivalPause &&
                _flow != FlowState.Stealing)
            {
                return;
            }

            _thief.SetReaching(false);
            _hud.SetStealProgress(0f);
            ShowFeedback("Good abort — no star lost.", OpenColor, 3f);
            BeginRetreat();
        }

        private void UpdateAttempt()
        {
            switch (_flow)
            {
                case FlowState.Approaching:
                    if (ActiveTargetCaughtPlayer())
                    {
                        return;
                    }

                    if (TickMover(_thiefMover))
                    {
                        _arrivalElapsed = 0f;
                        _thief.SetActionLabel("ARRIVED / CHECKING MOMENT");
                        SetFlow(FlowState.ArrivalPause);
                    }
                    break;

                case FlowState.ArrivalPause:
                    if (ActiveTargetCaughtPlayer())
                    {
                        return;
                    }

                    _arrivalElapsed += Time.deltaTime;
                    if (_arrivalElapsed >= ArrivalPause)
                    {
                        _stealElapsed = 0f;
                        _thief.SetReaching(true);
                        _thief.SetActionLabel("STEALING");
                        SetFlow(FlowState.Stealing);
                    }
                    break;

                case FlowState.Stealing:
                    if (ActiveTargetCaughtPlayer())
                    {
                        return;
                    }

                    _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                    _hud.SetStealProgress(_stealElapsed / StealDuration);
                    if (_stealElapsed >= StealDuration)
                    {
                        ResolveSuccess();
                    }
                    break;

                case FlowState.Retreating:
                    if (TickMover(_thiefMover))
                    {
                        CompleteRetreat();
                    }
                    break;
            }
        }

        private bool ActiveTargetCaughtPlayer()
        {
            if (_activeTarget == null || !_activeTarget.Person.IsFullyAlert)
            {
                return false;
            }

            ResolveCaught("Caught: attention reached 360° before the theft finished.");
            return true;
        }

        private void ResolveSuccess()
        {
            if (_activeTarget == null || _activeTarget.State == TargetState.Stolen)
            {
                return;
            }

            _activeTarget.State = TargetState.Stolen;
            _activeTarget.Person.SetPhoneExposed(false);
            _activeTarget.Person.SetAwarenessVisible(false);
            _activeTarget.Person.SetActionLabel("PHONE SECURED");
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            _stars++;
            _hud.SetStars(_stars);

            var message = _stars == 1
                ? "★ Phone secured — scene cleared. Keep going for 3 stars."
                : $"★ Phone secured — {_stars} / 3 stars.";
            ShowFeedback(message, StarColor, 4f);
            _endAfterRetreat = _stars >= 3;
            BeginRetreat();
        }

        private void ResolveCaught(string message)
        {
            _thief.SetReaching(false);
            _hud.SetStealProgress(0f);
            ShowFeedback(message, MissedColor, 3.5f);
            BeginRetreat();
        }

        private void BeginRetreat()
        {
            _thiefMover.Stop();
            _activeTarget?.Person.SetSelected(false);
            _activeTarget?.Person.SetAwarenessVisible(false);
            _thief.SetActionLabel("RETURNING TO SAFE POSITION");
            var route = BuildAisleRoute(_thief.transform.position, _returnAnchor);
            StartMover(_thiefMover, route, RetreatSpeed);
            SetFlow(FlowState.Retreating);
            if (!_thiefMover.IsMoving)
            {
                CompleteRetreat();
            }
        }

        private void CompleteRetreat()
        {
            _currentAnchorName = _returnAnchorName;
            _currentAnchor = _returnAnchor;
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("SAFE POSITION");
            _activeTarget = null;
            _plannedRouteLength = 0f;
            _hud.SetStealProgress(0f);

            if (_endAfterRetreat)
            {
                EndScene();
                return;
            }

            SetFlow(FlowState.Observe);
        }

        private void MarkTargetMissed(TargetSlot target)
        {
            if (target.State == TargetState.Stolen || target.State == TargetState.Missed)
            {
                return;
            }

            if (_selectedTarget == target)
            {
                CancelSelection();
            }

            target.State = TargetState.Missed;
            target.Person.SetSelected(false);
            target.Person.SetAwarenessVisible(false);
            target.Person.SetActionLabel("MISSED / LEAVING");
        }

        private void EndScene()
        {
            if (_flow == FlowState.Ended)
            {
                return;
            }

            _thiefMover.Stop();
            _thief.SetReaching(false);
            _selectedTarget?.Person.SetSelected(false);
            _activeTarget?.Person.SetSelected(false);
            _selectedTarget?.Person.SetAwarenessVisible(false);
            _activeTarget?.Person.SetAwarenessVisible(false);
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _feedbackUntil = 0f;
            _hud.SetFeedback(string.Empty, Color.white);
            SetFlow(FlowState.Ended);
            _hud.SetClock(Mathf.Max(0f, SceneDuration - _sceneElapsed));
            _hud.ShowSummary(_stars);
            Time.timeScale = 0f;
        }

        private void SetFlow(FlowState state)
        {
            _flow = state;
            var hudPhase = state switch
            {
                FlowState.Observe => AttemptPhase.Observe,
                FlowState.Focus => AttemptPhase.Focus,
                FlowState.Approaching => AttemptPhase.Approaching,
                FlowState.ArrivalPause => AttemptPhase.Approaching,
                FlowState.Stealing => AttemptPhase.Stealing,
                FlowState.Retreating => AttemptPhase.Resolved,
                FlowState.Ended => AttemptPhase.Resolved,
                _ => AttemptPhase.Observe
            };
            _hud.SetPhase(hudPhase);
            if (state == FlowState.Ended)
            {
                _hud.SetInstruction("Scene complete.");
            }
        }

        private void UpdateSelectionInput()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            var pointer = Mouse.current.position.ReadValue();
            var world = Camera.main.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y, 0f));
            var hit = Physics2D.OverlapPoint(world);
            var person = hit != null
                ? hit.GetComponentInParent<TutorialGeometryPerson>()
                : null;
            var target = TargetFor(person);

            if (target != null)
            {
                SelectTarget(target);
            }
            else if (_civilianDecoys.Contains(person))
            {
                SelectCivilian(person);
            }
            else if (_flow == FlowState.Focus)
            {
                CancelSelection();
            }
        }

        private TargetSlot TargetFor(TutorialGeometryPerson person)
        {
            if (person == null)
            {
                return null;
            }

            foreach (var target in _targets)
            {
                if (target.Person == person)
                {
                    return target;
                }
            }

            return null;
        }

        private void UpdateTargetTracker()
        {
            if (_target1CheckoutStarted)
            {
                if (_targets[0].State == TargetState.Stolen && _target1ReactionShown)
                {
                    _hud.SetTargetStatus(
                        0,
                        "T1 • CHECKOUT  •  PHONE MISSING / ANGRY",
                        MissedColor);
                }
                else if (_targets[0].State == TargetState.Stolen)
                {
                    _hud.SetTargetStatus(0, "T1 • CHECKOUT  •  ★ SECURED", StarColor);
                }
                else
                {
                    _hud.SetTargetStatus(
                        0,
                        _sceneElapsed < Target1CheckoutAdvance
                            ? "T1 • CHECKOUT  •  WALKING / NO LONGER AVAILABLE"
                            : _sceneElapsed < Target1CheckoutReaction
                                ? "T1 • CHECKOUT  •  TRYING TO PAY"
                                : "T1 • CHECKOUT  •  PAYMENT COMPLETE / PHONE SAFE",
                        WaitingColor);
                }
            }
            else
            {
                UpdateRepeatingTracker(
                    _targets[0],
                    "T1 • FRIDGE",
                    Mathf.Repeat(_sceneElapsed, Target1CycleDuration),
                    Target1OpportunityDuration,
                    Target1CycleDuration);
            }

            if (_sceneElapsed < Target2FirstArrival &&
                _targets[1].State != TargetState.Stolen)
            {
                _hud.SetTargetStatus(
                    1,
                    $"T2 • AISLE  •  MOVING / ARRIVES IN " +
                    $"{Seconds(Target2FirstArrival - _sceneElapsed)}s",
                    WaitingColor);
            }
            else
            {
                UpdateRepeatingTracker(
                    _targets[1],
                    "T2 • AISLE",
                    Mathf.Repeat(_sceneElapsed - Target2FirstArrival, Target2CycleDuration),
                    Target2OpportunityDuration,
                    Target2CycleDuration);
            }

            var target3 = _targets[2];
            if (target3.State == TargetState.Stolen)
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  ★ SECURED", StarColor);
            }
            else if (target3.State == TargetState.Missed)
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  MISSED", MissedColor);
            }
            else if (_sceneElapsed < Target3JoinQueue)
            {
                _hud.SetTargetStatus(
                    2,
                    _sceneElapsed < Target3MoveToFruit
                        ? "T3 • SHOPPING  •  ENTERING / BROWSING DRINKS"
                        : _sceneElapsed < Target3FruitArrival
                            ? "T3 • SHOPPING  •  WALKING TO FRUIT"
                            : $"T3 • SHOPPING  •  AT FRUIT / QUEUES IN " +
                              $"{Seconds(Target3JoinQueue - _sceneElapsed)}s",
                    WaitingColor);
            }
            else if (_sceneElapsed < Target3CheckoutStart)
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  WAITING IN QUEUE", WaitingColor);
            }
            else if (_sceneElapsed < Target3PaymentStart)
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  MOVING TO REGISTER", WaitingColor);
            }
            else if (_sceneElapsed < Target3OpportunityStart)
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  PAYING BY PHONE", WaitingColor);
            }
            else if (_sceneElapsed < Target3OpportunityEnd)
            {
                _hud.SetTargetStatus(
                    2,
                    $"T3 • CHECKOUT  •  OPEN " +
                    $"{Seconds(Target3OpportunityEnd - _sceneElapsed)}s  •  ONE CHANCE",
                    OpenColor);
            }
            else
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  WINDOW CLOSING", MissedColor);
            }
        }

        private void UpdateRepeatingTracker(
            TargetSlot target,
            string label,
            float phase,
            float openDuration,
            float cycleDuration)
        {
            if (target.State == TargetState.Stolen)
            {
                _hud.SetTargetStatus(target.Index, $"{label}  •  ★ SECURED", StarColor);
                return;
            }

            if (phase < SettleDuration)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"{label}  •  SETTLING {Seconds(SettleDuration - phase)}s",
                    WaitingColor);
            }
            else if (phase < SettleDuration + openDuration)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"{label}  •  OPEN " +
                    $"{Seconds(SettleDuration + openDuration - phase)}s  •  REPEATS",
                    OpenColor);
            }
            else
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"{label}  •  MOVING / NEXT OPEN " +
                    $"{Seconds(cycleDuration - phase + SettleDuration)}s",
                    WaitingColor);
            }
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

        private bool IsCommittedTo(TargetSlot target)
        {
            return _activeTarget == target &&
                   (_flow == FlowState.Approaching || _flow == FlowState.ArrivalPause ||
                    _flow == FlowState.Stealing);
        }

        private static Vector3 ContactPoint(TargetSlot target)
        {
            var direction = target.AttentionDirection;
            Vector3 offset;
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            {
                offset = new Vector3(-Mathf.Sign(direction.x) * 0.48f, 0f, 0f);
            }
            else
            {
                offset = new Vector3(0f, -Mathf.Sign(direction.y) * 0.48f, 0f);
            }

            return target.Person.transform.position + offset;
        }

        private static List<Vector3> BuildAisleRoute(Vector3 start, Vector3 destination)
        {
            var route = new List<Vector3>();
            var current = start;

            if (Mathf.Abs(current.y - MainAisleY) > 0.03f)
            {
                current = new Vector3(current.x, MainAisleY, 0f);
                route.Add(current);
            }

            if (Mathf.Abs(current.x - destination.x) > 0.03f)
            {
                current = new Vector3(destination.x, MainAisleY, 0f);
                route.Add(current);
            }

            if (Vector3.Distance(current, destination) > 0.03f)
            {
                route.Add(destination);
            }

            return route;
        }

        private static List<Vector3> BuildStoreEntryRoute(Vector3 destination)
        {
            return new List<Vector3>
            {
                new(EntranceSpawn.x, MainAisleY, 0f),
                new(destination.x, MainAisleY, 0f),
                destination
            };
        }

        private static List<Vector3> BuildTarget3QueueRoute(Vector3 start)
        {
            // The checkout queue is entered from the right. This route keeps
            // Target 3 behind Target 1 instead of cutting across the queue.
            var route = BuildAisleRoute(
                start,
                new Vector3(Target3QueueEntry.x, MainAisleY, 0f));
            route.Add(Target3QueueEntry);
            route.Add(Target3Waiting);
            return route;
        }

        private static List<Vector3> BuildStoreExitRoute(Vector3 start)
        {
            var route = BuildAisleRoute(start, new Vector3(5.85f, MainAisleY, 0f));
            route.Add(new Vector3(5.85f, -3.25f, 0f));
            route.Add(StoreExit);
            return route;
        }

        private static float RouteLength(Vector3 start, IReadOnlyList<Vector3> route)
        {
            var length = 0f;
            var current = start;
            for (var index = 0; index < route.Count; index++)
            {
                length += Vector3.Distance(current, route[index]);
                current = route[index];
            }

            return length;
        }

        private static void StartMover(
            GeometryMover mover,
            IReadOnlyList<Vector3> points,
            float speed)
        {
            mover.Stop();
            mover.Speed = Mathf.Max(0.01f, speed);
            for (var index = 0; index < points.Count; index++)
            {
                if (Vector3.Distance(mover.Person.transform.position, points[index]) > 0.02f)
                {
                    mover.Points.Add(points[index]);
                }
            }
        }

        private bool TickMover(GeometryMover mover, float deltaTime = -1f)
        {
            if (!mover.IsMoving)
            {
                return false;
            }

            var destination = mover.Points[mover.PointIndex];
            var delta = destination - mover.Person.transform.position;
            if (delta.sqrMagnitude > 0.0001f)
            {
                mover.Person.SetFacing(delta, true);
                SetBackgroundNpcMotion(
                    mover.Person,
                    delta,
                    true);
            }

            var step = deltaTime >= 0f ? deltaTime : Time.deltaTime;
            mover.Person.transform.position = Vector3.MoveTowards(
                mover.Person.transform.position,
                destination,
                mover.Speed * step);

            if (Vector3.Distance(mover.Person.transform.position, destination) > 0.015f)
            {
                return false;
            }

            mover.Person.transform.position = destination;
            mover.PointIndex++;
            if (mover.IsMoving)
            {
                return false;
            }

            mover.Stop();
            SetBackgroundNpcMotion(
                mover.Person,
                delta,
                false);
            return true;
        }

        private float RemainingThiefRouteLength()
        {
            if (!_thiefMover.IsMoving)
            {
                return 0f;
            }

            var length = 0f;
            var current = _thief.transform.position;
            for (var index = _thiefMover.PointIndex; index < _thiefMover.Points.Count; index++)
            {
                length += Vector3.Distance(current, _thiefMover.Points[index]);
                current = _thiefMover.Points[index];
            }

            return length;
        }

        private float ActiveWindowRemaining()
        {
            if (_activeTarget == null)
            {
                return 0f;
            }

            if (_activeTarget.Index == 0)
            {
                var phase = Mathf.Repeat(_sceneElapsed, Target1CycleDuration);
                var openEnd = SettleDuration + Target1OpportunityDuration;
                return phase >= SettleDuration && phase < openEnd
                    ? openEnd - phase
                    : 0f;
            }

            if (_activeTarget.Index == 1 && _sceneElapsed >= Target2FirstArrival)
            {
                var phase = Mathf.Repeat(
                    _sceneElapsed - Target2FirstArrival,
                    Target2CycleDuration);
                var openEnd = SettleDuration + Target2OpportunityDuration;
                return phase >= SettleDuration && phase < openEnd
                    ? openEnd - phase
                    : 0f;
            }

            return _activeTarget.Index == 2 && _sceneElapsed >= 60f && _sceneElapsed < 78f
                ? 78f - _sceneElapsed
                : 0f;
        }

        private void OnGUI()
        {
            if (!_debugVisible)
            {
                return;
            }

            var boxStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = 16,
                padding = new RectOffset(14, 14, 12, 12)
            };
            var activeName = _activeTarget != null
                ? $"TARGET {_activeTarget.Index + 1}"
                : "NONE";
            var remainingRoute = RemainingThiefRouteLength();
            var estimatedAttempt = remainingRoute / ApproachSpeed + ArrivalPause + StealDuration;
            var window = ActiveWindowRemaining();
            var feasible = _activeTarget != null && window >= estimatedAttempt;

            GUI.Box(
                new Rect(18f, 125f, 430f, 235f),
                "F1  PROTOTYPE STATE\n" +
                $"scene time: {_sceneElapsed:0.0} / {SceneDuration:0}s\n" +
                $"flow: {_flow}\n" +
                $"stars: {_stars} / 3\n" +
                $"safe anchor: {_currentAnchorName}\n" +
                $"active target: {activeName}\n" +
                $"planned route: {_plannedRouteLength:0.00} units\n" +
                $"route remaining: {remainingRoute:0.00} units\n" +
                $"estimated finish: {estimatedAttempt:0.00}s\n" +
                $"window remaining: {window:0.00}s\n" +
                $"feasible now: {(feasible ? "YES" : "NO / ABORT")}",
                boxStyle);
        }
    }
}
