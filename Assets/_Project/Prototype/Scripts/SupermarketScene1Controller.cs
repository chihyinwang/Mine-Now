using System;
using System.Collections.Generic;
using MineNow.Navigation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public sealed class SupermarketScene1Controller : MonoBehaviour
    {
        private const float SceneDuration = 120f;
        private const float ApproachSpeed = 1.4f;
        private const float RetreatSpeed = 2.15f;
        private const float ArrivalPause = 0.3f;
        private const float CaughtReactionDuration = 1f;
        private const float StealDuration = ThiefController.StealDurationSeconds;
        private const float MainAisleY = -1.55f;
        private const float PersonScale = 0.58f;
        private const float BackgroundNpcCanvasHeight = 2.05f;
        private const float BackgroundNpcFramesPerSecond = 10f;
        private const float BackpackActionFramesPerSecond = 12f;
        private const float BackgroundNpcAnchorYFromTop = 138f;
        private const float RuntimeFrameSize = 160f;
        private const float SceneCharacterVisibleHeight = 1.67f;
        private const float ThiefIdleSouthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 89f;
        private const float ThiefIdleNorthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 89f;
        private const float ThiefIdleWestCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 87f;
        private const float ThiefIdleEastCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 87f;
        private const float ThiefWalkingSouthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 132f;
        private const float ThiefWalkingNorthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 132f;
        private const float ThiefWalkingWestCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 83f;
        private const float ThiefWalkingEastCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 83f;
        private const float ThiefStealingCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 86f;
        private const float ThiefWalkingFramesPerSecond = 10f;
        private const float ThiefStealingFramesPerSecond = 12f;
        private const float EntranceSlidingGateHoldSeconds = 4.5f;
        private const float EntranceElectricGateHoldSeconds = 3.5f;
        private const float ExitSlidingGateHoldSeconds = 4.5f;
        private const float EntranceLaneX = 4.965f;
        private const float ExitLaneX = -5.585f;
        private const float EntranceBetweenGatesY = -3.82f;
        private const float GateInsideY = -1.85f;
        private const float QueueLeftX = -0.66f;
        private const float QueueRightX = 0.54f;
        private const float QueueApproachX = QueueRightX;
        private const float QueueTopY = -1.66f;
        private const float QueueBottomY = -2.35f;
        private const float CheckoutCorridorY = -3.55f;
        private const float ExitGateWaitY = -3.85f;
        private const float PersonalSpaceRadius = 0.34f;
        private const float PersonalSpaceDiameter = PersonalSpaceRadius * 2f;
        private const float ThiefBarrierClearance = 0.02f;
        private const float Target3CheckoutContactOffset = 0.34f;
        private const float AmbientBrowseSeconds = 2.6f;
        private const float MainAisleTolerance = 0.08f;
        private const float LocalTheftAisleHorizontalSpan = 1.6f;
        private const int CharacterDepthBaseOrder = 20;
        private const float CharacterDepthOrdersPerWorldUnit = 5f;
        private const float PocketPhoneHeight = 0.14f;
        private const float PocketSidePhoneHeight = 0.22f;
        private const float PocketSidePhoneOutwardOffset = 0.055f;
        private const float BackpackPhoneHeight = 0.16f;
        private const int PocketPhoneSortingOrder = 36;
        private const float BackgroundNpcNameLabelY = 2.12f;
        private const string BackgroundNpcResourceRoot =
            "Prototype/Art/Scene1Ambient";
        private const string Target1FindingPhoneResourceRoot =
            "Prototype/Art/Scene1Ambient/target-backpocket-03/east/" +
            "FindingPhone/Action";
        private const string Target1WalkingUnhappyStartResourceRoot =
            "Prototype/Art/Scene1Ambient/target-backpocket-03/east/" +
            "WalkingUnhappy/Start";
        private const string Target1WalkingUnhappyLoopResourceRoot =
            "Prototype/Art/Scene1Ambient/target-backpocket-03/east/" +
            "WalkingUnhappy/Loop";
        private const string Target1WalkingUnhappySouthLoopResourceRoot =
            "Prototype/Art/Scene1Ambient/target-backpocket-03/south/" +
            "WalkingUnhappy/Loop";
        private const string Target1WalkingUnhappySouthHoldResourceRoot =
            "Prototype/Art/Scene1Ambient/target-backpocket-03/south/" +
            "WalkingUnhappy/Hold";
        private const int Target1FindingPhoneFrameCount = 35;
        // Authored cue timing is one-based: frame 26 is array index 25.
        private const int Target1MissingPhoneReactionSoundFrame = 26;
        private const int Target1WalkingUnhappyStartFrameCount = 5;
        private const int Target1WalkingUnhappyLoopFrameCount = 12;
        private const int Target1WalkingUnhappySouthLoopFrameCount = 12;
        private const int Target1WalkingUnhappySouthHoldFrameCount = 1;
        private const float Target1FindingPhoneDuration =
            Target1FindingPhoneFrameCount / BackgroundNpcFramesPerSecond;
        private const float Target1MissingPhoneReactionSoundDelay =
            (Target1MissingPhoneReactionSoundFrame - 1) /
            BackgroundNpcFramesPerSecond;
        private const float Target1WalkingUnhappyStartDuration =
            Target1WalkingUnhappyStartFrameCount /
            BackgroundNpcFramesPerSecond;
        private const string ThiefIdleSouthResourceRoot =
            "Prototype/Art/Thief03/IdleSouth";
        private const string ThiefIdleNorthResourceRoot =
            "Prototype/Art/Thief03/IdleNorth";
        private const string ThiefIdleWestResourceRoot =
            "Prototype/Art/Thief03/IdleWest";
        private const string ThiefIdleEastResourceRoot =
            "Prototype/Art/Thief03/IdleEast";
        private const string ThiefWalkingSouthResourceRoot =
            "Prototype/Art/Thief03Scene134/WalkingSouth/Loop";
        private const string ThiefWalkingNorthResourceRoot =
            "Prototype/Art/Thief03Scene134/WalkingNorth/Loop";
        private const string ThiefWalkingWestResourceRoot =
            "Prototype/Art/Thief03/WalkingWest/Loop";
        private const string ThiefWalkingEastResourceRoot =
            "Prototype/Art/Thief03/WalkingEast/Loop";
        private const string ThiefStealingWestResourceRoot =
            "Prototype/Art/Thief03/StealingWest/Action";
        private const string ThiefStealingEastResourceRoot =
            "Prototype/Art/Thief03/StealingEast/Action";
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
        private const float Target3JoinQueue = 56.5f;
        private const float Target3QueueAdvance = 66f;
        private const float Target3CheckoutStart = 75f;
        private const float Target3OpportunityStart = 80f;
        private const float Target3OpportunityEnd = 98f;
        private const float Target3Exit = 102f;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color WarningColor = new(1f, 0.62f, 0.2f, 1f);
        private static readonly Rect CheckoutBarrierBottomRailBounds =
            Rect.MinMaxRect(-7.6f, -1.85f, -1.25f, -1.75f);
        private static readonly NoGoMap SceneNoGoMap = new(
            new NoGoZone(
                "CHECKOUT BARRIER BOTTOM RAIL",
                CheckoutBarrierBottomRailBounds));
        private static readonly InterventionOpportunityId[] Scene1Opportunities =
        {
            InterventionOpportunityId.Scene1BrowsingFridges,
            InterventionOpportunityId.Scene1ComparingProducts,
            InterventionOpportunityId.Scene1PayingAtCheckout
        };
        private static readonly Vector3 ThiefStart = new(3.55f, -2.65f, 0f);
        private static readonly Vector3 EntranceSpawn =
            new(EntranceLaneX, -6.5f, 0f);
        private static readonly Vector3 QueueShopperStart = new(2.25f, 0.55f, 0f);
        private static readonly Vector3 Target3ShelfStop = new(4.52f, 0.65f, 0f);
        private static readonly Vector3 Target3FruitApproach = new(-5.02f, -0.35f, 0f);
        private static readonly Vector3 Target3FruitStop = new(-5.65f, -0.35f, 0f);
        private static readonly Vector3 QueueSpot1 =
            new(QueueLeftX, QueueBottomY, 0f);
        private static readonly Vector3 QueueSpot2 =
            new(QueueLeftX, QueueTopY, 0f);
        private static readonly Vector3 QueueSpot3 =
            new(QueueRightX, QueueTopY, 0f);
        private static readonly Vector3 QueueSpot4 =
            new(QueueRightX, QueueBottomY, 0f);
        private static readonly Vector3 CheckoutQueueEntry =
            new(QueueApproachX, MainAisleY, 0f);
        private static readonly Vector3 Target1StopA = new(5.85f, -0.55f, 0f);
        private static readonly Vector3 Target1StopB = new(5.85f, 0.65f, 0f);
        private static readonly Vector3 Target2Start = new(2.8f, -0.8f, 0f);
        private static readonly Vector3 Target2StopA = new(0.58f, 0.1f, 0f);
        private static readonly Vector3 Target2StopB = new(0.58f, 1.35f, 0f);
        private static readonly Vector3 CheckoutRegister =
            new(-3.02f, -3.25f, 0f);
        private static readonly Vector3 CheckoutRegister2 =
            new(-5.77f, -3.25f, 0f);
        private static readonly Vector3 QueueFront = QueueSpot1;
        private static readonly Vector3 QueueBack = QueueSpot2;
        private static readonly Vector3 StoreExit =
            new(ExitLaneX, -6.5f, 0f);
        private static readonly Vector3 Target3Waiting = QueueBack;
        private static readonly Vector3 Target3QueueFront = QueueFront;
        private static readonly Vector3 Target3Position = CheckoutRegister;
        private static readonly Vector3 Target3CheckoutContact =
            CheckoutRegister +
            new Vector3(-Target3CheckoutContactOffset, 0f, 0f);
        private static readonly PrototypeSceneRouteMap SceneRouteMap =
            CreateRouteMap();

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
            CaughtReaction,
            Retreating,
            Ended
        }

        private enum GatePassageKind
        {
            None,
            EntranceSliding,
            EntranceElectric,
            Exit
        }

        private enum CheckoutRouteStage
        {
            None,
            Queue1,
            Queue2,
            Queue3,
            Queue4,
            Register
        }

        private readonly struct PostTheftTargetContinuation
        {
            public readonly bool StopCurrentMover;
            public readonly bool ReplaceCurrentAnimation;

            public PostTheftTargetContinuation(
                bool stopCurrentMover,
                bool replaceCurrentAnimation)
            {
                StopCurrentMover = stopCurrentMover;
                ReplaceCurrentAnimation = replaceCurrentAnimation;
            }
        }

        private sealed class GateTrigger
        {
            public int PointIndex;
            public GatePassageKind Passage;
            public bool Triggered;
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
            public readonly List<GateTrigger> GateTriggers = new();
            public int PointIndex;
            public float GateWaitRemaining;
            public float Speed;

            public bool IsMoving => Person != null && PointIndex < Points.Count;

            public void Stop()
            {
                Points.Clear();
                GateTriggers.Clear();
                PointIndex = 0;
                GateWaitRemaining = 0f;
            }
        }

        private sealed class AmbientPatrol
        {
            public TutorialGeometryPerson Person;
            public Vector3[] Waypoints;
            public Vector2 PauseFacingOverride;
            public int WaypointIndex = 1;
            public int LastReachedWaypointIndex;
            public int ShoppingWaypointIndex = -1;
            public float Speed;
            public float InitialDelay;
            public float WaitUntil;
            public float EntranceTime = -1f;
            public bool EntryStarted;
            public bool EnteredStore = true;
            public GeometryMover EntryMover;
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

        private sealed class DirectionalNpcPhoneSet
        {
            public Vector3[] NorthLoop;
            public Vector3[] SouthLoop;
            public Vector3[] WestLoop;
            public Vector3[] EastLoop;
            public bool NorthVisible;
            public bool SouthVisible;
            public bool WestVisible;
            public bool EastVisible;
            public float Height;
        }

        private sealed class BackgroundNpcVisual
        {
            public TutorialGeometryPerson Person;
            public DirectionalNpcSpriteSet Sprites;
            public string NpcId;
            public Sprite[] LookingAction;
            public Sprite[] ShoppingAction;
            public Vector3[] LookingPhoneSockets;
            public Vector3[] ShoppingPhoneSockets;
            public bool ShoppingPhoneVisible;
            public DirectionalNpcPhoneSet PhoneSockets;
            public PrototypePhoneSpriteSet PhoneAssets;
            public PrototypePhoneSpriteSet SidePhoneAssets;
            public float SidePhoneHeight;
            public float SidePhoneOutwardOffset;
            public TextMesh NameLabel;
            public CardinalDirection Direction;
            public bool Walking;
            public bool PersistentPhoneOnlyCue;
        }

        private enum CardinalDirection
        {
            North,
            South,
            West,
            East
        }

        private TutorialGeometryPerson _thief;
        private Scene1GateAnimation _entranceSlidingGate;
        private Scene1GateAnimation _exitSlidingGate;
        private Scene1GateAnimation _entranceElectricGate;
        private Sprite[] _thiefIdleSouthFrames;
        private Sprite[] _thiefIdleNorthFrames;
        private Sprite[] _thiefIdleWestFrames;
        private Sprite[] _thiefIdleEastFrames;
        private Sprite[] _thiefWalkingSouthFrames;
        private Sprite[] _thiefWalkingNorthFrames;
        private Sprite[] _thiefWalkingWestFrames;
        private Sprite[] _thiefWalkingEastFrames;
        private Sprite[] _thiefStealingWestFrames;
        private Sprite[] _thiefStealingEastFrames;
        private Sprite[] _target1FindingPhoneFrames;
        private Sprite[] _target1WalkingUnhappyStartFrames;
        private Sprite[] _target1WalkingUnhappyLoopFrames;
        private Sprite[] _target1WalkingUnhappySouthLoopFrames;
        private Sprite[] _target1WalkingUnhappySouthHoldFrames;
        private CardinalDirection _thiefDirection = CardinalDirection.West;
        private bool _thiefDirectionInitialized;
        private bool _thiefWalking;
        private TutorialGeometryPerson _checkoutPayingShopper;
        private TutorialGeometryPerson _queueFrontShopper;
        private TutorialGeometryPerson _queueBackShopper;
        private TutorialGeometryPerson _queueShopper;
        private TargetSlot[] _targets;
        private SupermarketScene1HUD _hud;
        private SupermarketScene1Audio _audio;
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
        private TutorialGeometryPerson _activePerson;
        private CheckoutRouteStage _activeCheckoutRouteStage;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _arrivalElapsed;
        private float _stealElapsed;
        private float _caughtElapsed;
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
        private bool _target1MissingPhoneReactionSoundPlayed;
        private bool _target1ExitStarted;
        private float _target1ReactionStartedAt = -1f;
        private float _target1UnhappyExitStartedAt = -1f;
        private bool _target1UsesUnhappyExitAnimation;
        private bool _target1UnhappyLoopStarted;
        private int _target1MoveCycle = -1;
        private int _target2MoveCycle = -1;
        private bool _debugVisible;
        private bool _backgroundNpcNamesVisible;
        private bool _endAfterRetreat;
        private bool _isSeekingTimeline;
        private bool _awaitingStart;
        private bool _caughtPhoneExposed;
        private Vector3 _currentAnchor = ThiefStart;
        private Vector3 _returnAnchor;
        private string _returnAnchorName = "ENTRANCE";
        private string _currentAnchorName = "ENTRANCE";

        public void Initialize(Transform root, SupermarketScene1Audio audio)
        {
            _audio = audio;
            _entranceSlidingGate = FindGate(
                root,
                SupermarketScene1Bootstrap.RightEntranceSlidingGateName);
            _exitSlidingGate = FindGate(
                root,
                SupermarketScene1Bootstrap.LeftExitSlidingGateName);
            _entranceElectricGate = FindGate(
                root,
                SupermarketScene1Bootstrap.RightEntranceElectricGateName);
            BuildPeople(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<SupermarketScene1HUD>();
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

        private static Scene1GateAnimation FindGate(
            Transform root,
            string gateName)
        {
            var gateTransform = root.Find(gateName);
            var gate = gateTransform != null
                ? gateTransform.GetComponent<Scene1GateAnimation>()
                : null;
            if (gate == null)
            {
                Debug.LogError(
                    $"[SupermarketScene1] Missing runtime gate: {gateName}");
            }

            return gate;
        }

        private void ForceGatesClosed()
        {
            _entranceSlidingGate?.ForceClosed();
            _exitSlidingGate?.ForceClosed();
            _entranceElectricGate?.ForceClosed();
        }

        private void TickGates(float deltaTime)
        {
            _entranceSlidingGate?.Tick(deltaTime);
            _exitSlidingGate?.Tick(deltaTime);
            _entranceElectricGate?.Tick(deltaTime);
        }

        private float RequestGatePassage(GatePassageKind gatePassage)
        {
            var openingDuration = 0f;
            if (gatePassage == GatePassageKind.EntranceSliding)
            {
                if (_entranceSlidingGate != null)
                {
                    _entranceSlidingGate.RequestPass(
                        EntranceSlidingGateHoldSeconds);
                    openingDuration =
                        _entranceSlidingGate.OpeningDuration;
                }
            }
            else if (gatePassage == GatePassageKind.EntranceElectric)
            {
                if (_entranceElectricGate != null)
                {
                    _entranceElectricGate.RequestPass(
                        EntranceElectricGateHoldSeconds);
                    openingDuration =
                        _entranceElectricGate.OpeningDuration;
                }
            }
            else if (gatePassage == GatePassageKind.Exit &&
                     _exitSlidingGate != null)
            {
                _exitSlidingGate.RequestPass(ExitSlidingGateHoldSeconds);
                openingDuration = _exitSlidingGate.OpeningDuration;
            }

            return openingDuration;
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
                    AttentionDirection = Vector2.right,
                    SafeAnchor = CheckoutQueueEntry,
                    SafeAnchorName = "CHECKOUT QUEUE ENTRANCE"
                }
            };
            _target1Mover.Person = target1;
            _target2Mover.Person = target2;
            _target3Mover.Person = target3;
            ConfigureBackgroundNpc(
                target1,
                "target-backpocket-03",
                Vector2.right);
            ConfigureTarget1CheckoutAnimations();
            ConfigureBackpackTarget(target2);
            ConfigureBackgroundNpc(
                target3,
                "npc-28-coat",
                Vector2.left);
            ConfigureTrouserPocketPhone(target1);
            ConfigureBackpackPocketPhone(target2);
            ConfigureCoatPocketPhone(target3);

            _thief = CreatePerson(
                root,
                "Crew Thief",
                string.Empty,
                ThiefStart,
                new Color(0.94f, 0.25f, 0.27f, 1f),
                false,
                false,
                PersonScale);
            _thiefMover.Person = _thief;
            ConfigureThief();
            _thief.SetFocusVisualBounds(
                new Vector2(0f, SceneCharacterVisibleHeight * 0.5f),
                new Vector2(0.76f, SceneCharacterVisibleHeight));
            _thief.SetCrewRole(PrototypeCrewRole.Operative);
            _thief.EnsureClickCollider();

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
                SceneRouteMap.Route("ambient.produce").Positions(),
                new Color(0.38f, 0.55f, 0.88f, 1f),
                0.42f,
                0.2f);
            AddPatrol(
                root,
                "Ambient Bakery Shopper",
                "npc-13",
                SceneRouteMap.Route("ambient.bakery").Positions(),
                new Color(0.82f, 0.48f, 0.55f, 1f),
                0.38f,
                1f);
            // The two targets, four checkout-area shoppers, and the first two
            // patrols make eight visible NPCs at scene start. The remaining
            // patrols enter through both right-side gates over time.
            AddPatrol(
                root,
                "Ambient Wall Fridge Shopper",
                "npc-14",
                SceneRouteMap.Route("ambient.wall-fridge").Positions(),
                new Color(0.32f, 0.72f, 0.68f, 1f),
                0.35f,
                0.6f,
                entranceTime: 18f);
            AddPatrol(
                root,
                "Ambient Centre-Left Aisle Shopper",
                "npc-15",
                SceneRouteMap.Route("ambient.centre-left").Positions(),
                new Color(0.88f, 0.62f, 0.28f, 1f),
                0.4f,
                1.8f,
                entranceTime: 40f,
                pauseFacingOverride: Vector2.right);
            AddPatrol(
                root,
                "Ambient Fridge And Centre-Aisle Shopper",
                "npc-07",
                SceneRouteMap.Route("ambient.fridge-centre").Positions(),
                new Color(0.48f, 0.42f, 0.86f, 1f),
                0.5f,
                0.4f,
                entranceTime: 64f);
            AddPatrol(
                root,
                "Ambient Jacket Shelf Shopper",
                "npc-25-jacket",
                SceneRouteMap.Route("ambient.jacket-shelf").Positions(),
                new Color(0.86f, 0.38f, 0.48f, 1f),
                0.44f,
                1.4f,
                2,
                88f);
        }

        private void AddPatrol(
            Transform root,
            string name,
            string npcId,
            Vector3[] waypoints,
            Color color,
            float speed,
            float initialDelay,
            int shoppingWaypointIndex = -1,
            float entranceTime = -1f,
            Vector2? pauseFacingOverride = null)
        {
            if (waypoints == null || waypoints.Length < 2)
            {
                Debug.LogError($"[Scene1] Patrol {name} requires at least two waypoints.");
                return;
            }

            ValidateCardinalPatrolRoute(name, waypoints);
            var start = waypoints[0];
            var initialDirection = waypoints[1] - start;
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
                initialDirection);
            if (shoppingWaypointIndex >= 0 &&
                _backgroundNpcVisuals.TryGetValue(person, out var visual))
            {
                visual.ShoppingAction = LoadBackgroundNpcFrames(
                    $"{BackgroundNpcResourceRoot}/{npcId}/west/Shopping",
                    npcId,
                    "shopping-west");
            }
            if (npcId == "npc-25-jacket" &&
                _backgroundNpcVisuals.TryGetValue(person, out var jacketVisual))
            {
                ConfigureJacketPocketPhone(jacketVisual);
            }
            person.ClearActionLabel();
            _ambientShoppers.Add(person);
            _civilianDecoys.Add(person);
            _ambientPatrols.Add(new AmbientPatrol
            {
                Person = person,
                Waypoints = (Vector3[])waypoints.Clone(),
                PauseFacingOverride = pauseFacingOverride ?? Vector2.zero,
                ShoppingWaypointIndex = shoppingWaypointIndex,
                Speed = speed,
                InitialDelay = initialDelay,
                WaitUntil = initialDelay,
                EntranceTime = entranceTime,
                EnteredStore = entranceTime < 0f,
                EntryMover = new GeometryMover
                {
                    Person = person
                }
            });
        }

        private static void ValidateCardinalPatrolRoute(
            string name,
            IReadOnlyList<Vector3> waypoints)
        {
            for (var index = 0; index < waypoints.Count; index++)
            {
                var nextIndex = (index + 1) % waypoints.Count;
                var delta = waypoints[nextIndex] - waypoints[index];
                if (Mathf.Abs(delta.x) > 0.03f && Mathf.Abs(delta.y) > 0.03f)
                {
                    Debug.LogError(
                        $"[Scene1] Patrol {name} has a non-cardinal segment: " +
                        $"{waypoints[index]} -> {waypoints[nextIndex]}");
                }
            }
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
                NpcId = npcId,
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
                BackgroundNpcCanvasHeightFor(
                    npcId,
                    direction,
                    false),
                Vector3.zero);
            SetBackgroundNpcMotion(
                person,
                initialDirection,
                false,
                true);
        }

        private void ConfigureThief()
        {
            const string thiefId = "thief-03";
            _thiefIdleSouthFrames = LoadBackgroundNpcFrames(
                ThiefIdleSouthResourceRoot,
                thiefId,
                "idle-south");
            _thiefIdleNorthFrames = LoadBackgroundNpcFrames(
                ThiefIdleNorthResourceRoot,
                thiefId,
                "idle-north");
            _thiefIdleWestFrames = LoadBackgroundNpcFrames(
                ThiefIdleWestResourceRoot,
                thiefId,
                "idle-west");
            _thiefIdleEastFrames = LoadBackgroundNpcFrames(
                ThiefIdleEastResourceRoot,
                thiefId,
                "idle-east");
            _thiefWalkingSouthFrames = LoadBackgroundNpcFrames(
                ThiefWalkingSouthResourceRoot,
                thiefId,
                "walking-south");
            _thiefWalkingNorthFrames = LoadBackgroundNpcFrames(
                ThiefWalkingNorthResourceRoot,
                thiefId,
                "walking-north");
            _thiefWalkingWestFrames = LoadBackgroundNpcFrames(
                ThiefWalkingWestResourceRoot,
                thiefId,
                "walking-west");
            _thiefWalkingEastFrames = LoadBackgroundNpcFrames(
                ThiefWalkingEastResourceRoot,
                thiefId,
                "walking-east");
            _thiefStealingWestFrames = LoadBackgroundNpcFrames(
                ThiefStealingWestResourceRoot,
                thiefId,
                "stealing-west");
            _thiefStealingEastFrames = LoadBackgroundNpcFrames(
                ThiefStealingEastResourceRoot,
                thiefId,
                "stealing-east");

            if (_thiefIdleWestFrames.Length == 0)
            {
                return;
            }

            _thief.ConfigureSpriteVisual(
                _thiefIdleWestFrames,
                1f,
                ThiefIdleWestCanvasHeight,
                Vector3.zero);
            SetThiefMotion(Vector2.left, false, true);
        }

        private void ConfigureBackpackTarget(TutorialGeometryPerson person)
        {
            const string npcId = "target-backpack-01";
            var spriteSet = LoadBackgroundNpcSpriteSet(npcId);
            var visual = new BackgroundNpcVisual
            {
                Person = person,
                Sprites = spriteSet,
                NpcId = npcId,
                LookingAction = LoadBackgroundNpcFrames(
                    $"{BackgroundNpcResourceRoot}/{npcId}/west/Looking",
                    npcId,
                    "looking-west"),
                ShoppingAction = LoadBackgroundNpcFrames(
                    $"{BackgroundNpcResourceRoot}/{npcId}/west/Shopping",
                    npcId,
                    "shopping-west"),
                NameLabel = CreateBackgroundNpcNameLabel(person, npcId),
                Direction = CardinalDirection.West
            };
            _backgroundNpcVisuals[person] = visual;

            var idleFrames = BackgroundNpcFramesFor(
                spriteSet,
                CardinalDirection.West,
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
                Vector2.left,
                false,
                true);
        }

        private void ConfigureTarget1CheckoutAnimations()
        {
            const string npcId = "target-backpocket-03";
            _target1FindingPhoneFrames = LoadBackgroundNpcFrames(
                Target1FindingPhoneResourceRoot,
                npcId,
                "finding-phone-east",
                FilterMode.Bilinear);
            _target1WalkingUnhappyStartFrames = LoadBackgroundNpcFrames(
                Target1WalkingUnhappyStartResourceRoot,
                npcId,
                "walking-unhappy-east-start");
            _target1WalkingUnhappyLoopFrames = LoadBackgroundNpcFrames(
                Target1WalkingUnhappyLoopResourceRoot,
                npcId,
                "walking-unhappy-east-loop");
            _target1WalkingUnhappySouthLoopFrames = LoadBackgroundNpcFrames(
                Target1WalkingUnhappySouthLoopResourceRoot,
                npcId,
                "walking-unhappy-south-loop");
            _target1WalkingUnhappySouthHoldFrames = LoadBackgroundNpcFrames(
                Target1WalkingUnhappySouthHoldResourceRoot,
                npcId,
                "walking-unhappy-south-hold");
        }

        private void ApplyBackpackTargetStateAnimation(TargetSlot target)
        {
            if (target?.Index != 1 ||
                target.Person == null ||
                !_backgroundNpcVisuals.TryGetValue(
                    target.Person,
                    out var visual))
            {
                return;
            }

            var frames = target.State switch
            {
                TargetState.Settling => visual.LookingAction,
                TargetState.Opportunity => visual.ShoppingAction,
                _ => Array.Empty<Sprite>()
            };
            if (frames == null || frames.Length == 0)
            {
                SetBackgroundNpcMotion(
                    target.Person,
                    Vector2.left,
                    false,
                    true);
                return;
            }

            visual.Direction = CardinalDirection.West;
            visual.Walking = false;
            target.Person.SetSpriteClipAtHeight(
                frames,
                BackpackActionFramesPerSecond,
                BackgroundNpcCanvasHeight,
                true,
                0,
                false);
            var phoneSockets = target.State == TargetState.Settling
                ? visual.LookingPhoneSockets
                : visual.ShoppingPhoneSockets;
            ApplyPhoneSockets(
                visual,
                phoneSockets,
                true);
        }

        private void ConfigureTrouserPocketPhone(TutorialGeometryPerson person)
        {
            if (!_backgroundNpcVisuals.TryGetValue(person, out var visual))
            {
                return;
            }

            visual.PhoneSockets = LoadDirectionalPhoneSockets(
                "target-backpocket-03",
                visual.Sprites,
                PocketPhoneHeight);
            ConfigurePhoneSprite(
                visual,
                PrototypePhoneContext.HalfExposedHighContrastV3,
                CardinalDirection.East);
        }

        private void ConfigureBackpackPocketPhone(TutorialGeometryPerson person)
        {
            if (!_backgroundNpcVisuals.TryGetValue(person, out var visual))
            {
                return;
            }

            var northSockets = LoadCatalogPhoneSockets(
                "target-backpack-01",
                "walking/north/Loop",
                visual.Sprites.NorthLoop?.Length ?? 0,
                BackpackPhoneHeight,
                out var northVisible);
            var southSockets = LoadCatalogPhoneSockets(
                "target-backpack-01",
                "walking/south/Loop",
                visual.Sprites.SouthLoop?.Length ?? 0,
                BackpackPhoneHeight,
                out var southVisible);
            var westSockets = LoadCatalogPhoneSockets(
                "target-backpack-01",
                "walking/west/Loop",
                visual.Sprites.WestLoop?.Length ?? 0,
                BackpackPhoneHeight,
                out var westVisible);
            var eastSockets = LoadCatalogPhoneSockets(
                "target-backpack-01",
                "walking/east/Loop",
                visual.Sprites.EastLoop?.Length ?? 0,
                BackpackPhoneHeight,
                out var eastVisible);
            visual.PhoneSockets = new DirectionalNpcPhoneSet
            {
                NorthLoop = northSockets,
                SouthLoop = southSockets,
                WestLoop = westSockets,
                EastLoop = eastSockets,
                NorthVisible = northVisible,
                SouthVisible = southVisible,
                WestVisible = westVisible,
                EastVisible = eastVisible,
                Height = BackpackPhoneHeight
            };
            visual.LookingPhoneSockets = LoadCatalogPhoneSockets(
                "target-backpack-01",
                "action/looking/west/Loop",
                visual.LookingAction?.Length ?? 0,
                BackpackPhoneHeight,
                out _);
            visual.ShoppingPhoneSockets = LoadCatalogPhoneSockets(
                "target-backpack-01",
                "action/shopping/west/Loop",
                visual.ShoppingAction?.Length ?? 0,
                BackpackPhoneHeight,
                out _);
            ConfigurePhoneSprite(
                visual,
                PrototypePhoneContext.HalfExposedHighContrastV3,
                CardinalDirection.West);
        }

        private void ConfigureCoatPocketPhone(TutorialGeometryPerson person)
        {
            if (!_backgroundNpcVisuals.TryGetValue(person, out var visual))
            {
                return;
            }

            var sockets = LoadDirectionalPhoneSockets(
                "npc-28-coat",
                visual.Sprites,
                PocketPhoneHeight);
            visual.PhoneSockets = sockets;
            visual.SidePhoneAssets = PrototypePhoneAssetCatalog.Load(
                PrototypePhoneContext.PocketSideHighContrastV4);
            visual.SidePhoneHeight = PocketSidePhoneHeight;
            visual.SidePhoneOutwardOffset = PocketSidePhoneOutwardOffset;
            ConfigurePhoneSprite(
                visual,
                PrototypePhoneContext.HalfExposedHighContrastV3,
                CardinalDirection.East);
        }

        private void ConfigureJacketPocketPhone(BackgroundNpcVisual visual)
        {
            if (visual == null)
            {
                return;
            }

            visual.PhoneSockets = LoadDirectionalPhoneSockets(
                "npc-25-jacket",
                visual.Sprites,
                PocketPhoneHeight);
            visual.ShoppingPhoneSockets = LoadCatalogPhoneSockets(
                "npc-25-jacket",
                "action/shopping/west/Loop",
                visual.ShoppingAction?.Length ?? 0,
                PocketPhoneHeight,
                out var shoppingPhoneVisible);
            visual.ShoppingPhoneVisible = shoppingPhoneVisible;
            visual.PersistentPhoneOnlyCue = true;
            ConfigurePhoneSprite(
                visual,
                PrototypePhoneContext.HalfExposedHighContrastV3,
                CardinalDirection.South);
        }

        private void ConfigurePhoneSprite(
            BackgroundNpcVisual visual,
            PrototypePhoneContext phoneContext,
            CardinalDirection initialDirection)
        {
            if (visual?.PhoneSockets == null)
            {
                return;
            }

            var phoneAssets = PrototypePhoneAssetCatalog.Load(phoneContext);
            if (!phoneAssets.IsValid)
            {
                return;
            }
            visual.PhoneAssets = phoneAssets;

            var initialSockets = DirectionalPhoneSocketsFor(
                visual.PhoneSockets,
                initialDirection);
            visual.Person.ConfigurePhoneSprite(
                phoneAssets.Phone,
                phoneAssets.Highlight,
                visual.PhoneSockets.Height,
                FirstSocketOrZero(initialSockets),
                PocketPhoneSortingOrder);
            ApplyBackgroundNpcPhoneAttachment(
                visual,
                initialDirection,
                false);
        }

        private static DirectionalNpcPhoneSet LoadDirectionalPhoneSockets(
            string npcId,
            DirectionalNpcSpriteSet sprites,
            float phoneHeight)
        {
            var north = LoadCatalogPhoneSockets(
                npcId,
                "walking/north/Loop",
                sprites.NorthLoop?.Length ?? 0,
                phoneHeight,
                out var northVisible);
            var south = LoadCatalogPhoneSockets(
                npcId,
                "walking/south/Loop",
                sprites.SouthLoop?.Length ?? 0,
                phoneHeight,
                out var southVisible);
            var west = LoadCatalogPhoneSockets(
                npcId,
                "walking/west/Loop",
                sprites.WestLoop?.Length ?? 0,
                phoneHeight,
                out var westVisible);
            var east = LoadCatalogPhoneSockets(
                npcId,
                "walking/east/Loop",
                sprites.EastLoop?.Length ?? 0,
                phoneHeight,
                out var eastVisible);
            return new DirectionalNpcPhoneSet
            {
                NorthLoop = north,
                SouthLoop = south,
                WestLoop = west,
                EastLoop = east,
                NorthVisible = northVisible,
                SouthVisible = southVisible,
                WestVisible = westVisible,
                EastVisible = eastVisible,
                Height = phoneHeight
            };
        }

        private static Vector3[] LoadCatalogPhoneSockets(
            string characterId,
            string animationName,
            int frameCount,
            float phoneHeight,
            out bool visible)
        {
            var sockets = PrototypePhoneSocketCatalog.LocalPositions(
                characterId,
                animationName,
                frameCount,
                BackgroundNpcCanvasHeight,
                phoneHeight,
                out visible);
            if (sockets.Length == 0)
            {
                Debug.LogError(
                    $"[Scene1] Missing catalog phone sockets for " +
                    $"{characterId} / {animationName}.");
            }

            return sockets;
        }

        private static Vector3[] RepeatSocket(Vector3 socket, int count)
        {
            var sockets = new Vector3[Mathf.Max(0, count)];
            for (var index = 0; index < sockets.Length; index++)
            {
                sockets[index] = socket;
            }

            return sockets;
        }

        private static Vector3[] OffsetSockets(
            Vector3[] sockets,
            Vector3 offset)
        {
            if (sockets == null || sockets.Length == 0)
            {
                return Array.Empty<Vector3>();
            }

            var offsetSockets = new Vector3[sockets.Length];
            for (var index = 0; index < sockets.Length; index++)
            {
                offsetSockets[index] = sockets[index] + offset;
            }

            return offsetSockets;
        }

        private static Vector3 FirstSocketOrZero(Vector3[] sockets)
        {
            return sockets != null && sockets.Length > 0
                ? sockets[0]
                : Vector3.zero;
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

        private void SetThiefMotion(
            Vector2 direction,
            bool walking,
            bool force = false)
        {
            if (_thief == null)
            {
                return;
            }

            var resolvedDirection = direction.sqrMagnitude > 0.0001f
                ? ResolveCardinalDirection(direction)
                : _thiefDirection;
            if (!force &&
                _thiefDirectionInitialized &&
                resolvedDirection == _thiefDirection &&
                walking == _thiefWalking)
            {
                return;
            }

            var frames = (resolvedDirection, walking) switch
            {
                (CardinalDirection.North, true) => _thiefWalkingNorthFrames,
                (CardinalDirection.North, false) => _thiefIdleNorthFrames,
                (CardinalDirection.South, true) => _thiefWalkingSouthFrames,
                (CardinalDirection.South, false) => _thiefIdleSouthFrames,
                (CardinalDirection.West, true) => _thiefWalkingWestFrames,
                (CardinalDirection.West, false) => _thiefIdleWestFrames,
                (CardinalDirection.East, true) => _thiefWalkingEastFrames,
                _ => _thiefIdleEastFrames
            };
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            var canvasHeight = (resolvedDirection, walking) switch
            {
                (CardinalDirection.North, true) => ThiefWalkingNorthCanvasHeight,
                (CardinalDirection.North, false) => ThiefIdleNorthCanvasHeight,
                (CardinalDirection.South, true) => ThiefWalkingSouthCanvasHeight,
                (CardinalDirection.South, false) => ThiefIdleSouthCanvasHeight,
                (CardinalDirection.West, true) => ThiefWalkingWestCanvasHeight,
                (CardinalDirection.West, false) => ThiefIdleWestCanvasHeight,
                (CardinalDirection.East, true) => ThiefWalkingEastCanvasHeight,
                _ => ThiefIdleEastCanvasHeight
            };
            _thiefDirection = resolvedDirection;
            _thiefDirectionInitialized = true;
            _thiefWalking = walking;
            _thief.SetSpriteClipAtHeight(
                frames,
                walking ? ThiefWalkingFramesPerSecond : 1f,
                canvasHeight,
                walking);
        }

        private void SetThiefStealProgress(float normalizedProgress)
        {
            if (_thief == null || _activeTarget?.Person == null)
            {
                return;
            }

            var stealingEast =
                _activeTarget.Person.transform.position.x >=
                _thief.transform.position.x;
            var frames = stealingEast
                ? _thiefStealingEastFrames
                : _thiefStealingWestFrames;
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(
                    Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _thiefDirection = stealingEast
                ? CardinalDirection.East
                : CardinalDirection.West;
            _thiefDirectionInitialized = true;
            _thiefWalking = false;
            _thief.SetFacing(
                stealingEast ? Vector2.right : Vector2.left,
                true);
            _thief.SetSpriteClipAtHeight(
                frames,
                ThiefStealingFramesPerSecond,
                ThiefStealingCanvasHeight,
                false,
                frameIndex);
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

            if (_target1UsesUnhappyExitAnimation &&
                _targets != null &&
                _targets.Length > 0 &&
                person == _targets[0].Person)
            {
                SetTarget1UnhappyExitMotion(
                    person,
                    visual,
                    direction,
                    walking,
                    force);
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
            person.SetSpriteClipAtHeight(
                frames,
                BackgroundNpcFramesPerSecond,
                BackgroundNpcCanvasHeightFor(
                    visual.NpcId,
                    resolvedDirection,
                    walking),
                walking);
            ApplyBackgroundNpcPhoneAttachment(
                visual,
                resolvedDirection,
                walking);
        }

        private void SetTarget1UnhappyExitMotion(
            TutorialGeometryPerson person,
            BackgroundNpcVisual visual,
            Vector2 direction,
            bool walking,
            bool force)
        {
            var resolvedDirection = direction.sqrMagnitude > 0.0001f
                ? ResolveCardinalDirection(direction)
                : visual.Direction;
            if (resolvedDirection == CardinalDirection.South)
            {
                if (!walking &&
                    force &&
                    _target1WalkingUnhappySouthHoldFrames?.Length > 0)
                {
                    if (visual.Direction != CardinalDirection.South ||
                        visual.Walking)
                    {
                        PlayTarget1CheckoutClip(
                            _target1WalkingUnhappySouthHoldFrames,
                            false,
                            false,
                            CardinalDirection.South);
                    }
                    return;
                }

                if (walking &&
                    _target1WalkingUnhappySouthLoopFrames?.Length > 0)
                {
                    if (force ||
                        visual.Direction != CardinalDirection.South ||
                        !visual.Walking)
                    {
                        PlayTarget1CheckoutClip(
                            _target1WalkingUnhappySouthLoopFrames,
                            true,
                            true,
                            CardinalDirection.South);
                    }
                    return;
                }
            }

            // The East-authored side walk is mirrored while travelling west.
            // Reapply it after a South segment so the turn reads immediately.
            if (walking &&
                (resolvedDirection == CardinalDirection.West ||
                 resolvedDirection == CardinalDirection.East) &&
                _target1WalkingUnhappyLoopFrames?.Length > 0 &&
                (force ||
                 visual.Direction != CardinalDirection.East ||
                 !visual.Walking))
            {
                PlayTarget1CheckoutClip(
                    _target1WalkingUnhappyLoopFrames,
                    true,
                    true);
            }

            if (resolvedDirection == CardinalDirection.West)
            {
                person.SetSpriteFlipX(true);
            }
            else if (resolvedDirection == CardinalDirection.East)
            {
                person.SetSpriteFlipX(false);
            }
        }

        private bool PlayTarget1CheckoutClip(
            Sprite[] frames,
            bool walking,
            bool loop,
            CardinalDirection direction = CardinalDirection.East)
        {
            if (_targets == null ||
                _targets.Length == 0 ||
                frames == null ||
                frames.Length == 0)
            {
                return false;
            }

            var person = _targets[0].Person;
            if (person == null ||
                !_backgroundNpcVisuals.TryGetValue(person, out var visual))
            {
                return false;
            }

            visual.Direction = direction;
            visual.Walking = walking;
            person.SetFacing(
                direction switch
                {
                    CardinalDirection.North => Vector2.up,
                    CardinalDirection.South => Vector2.down,
                    CardinalDirection.West => Vector2.left,
                    _ => Vector2.right
                },
                true);
            person.SetSpriteFlipX(false);
            person.SetPhoneAttachmentVisible(false);
            person.SetSpriteClipAtHeight(
                frames,
                BackgroundNpcFramesPerSecond,
                BackgroundNpcCanvasHeight,
                true,
                0,
                loop);
            return true;
        }

        private void ApplyBackgroundNpcPhoneAttachment(
            BackgroundNpcVisual visual,
            CardinalDirection direction,
            bool walking)
        {
            if (visual?.PhoneSockets == null)
            {
                return;
            }

            var directionalSockets = DirectionalPhoneSocketsFor(
                visual.PhoneSockets,
                direction);
            var sockets = walking
                ? directionalSockets
                : RepeatSocket(FirstSocketOrZero(directionalSockets), 1);
            var visible = DirectionalPhoneVisibleFor(
                visual.PhoneSockets,
                direction);
            var isSideFacing = direction == CardinalDirection.West ||
                               direction == CardinalDirection.East;
            if (isSideFacing && visual.SidePhoneOutwardOffset > 0f)
            {
                var outwardDirection = direction == CardinalDirection.East
                    ? Vector3.left
                    : Vector3.right;
                sockets = OffsetSockets(
                    sockets,
                    outwardDirection * visual.SidePhoneOutwardOffset);
            }
            var phoneAssets = isSideFacing && visual.SidePhoneAssets.IsValid
                ? visual.SidePhoneAssets
                : visual.PhoneAssets;
            var phoneHeight = isSideFacing &&
                              visual.SidePhoneAssets.IsValid &&
                              visual.SidePhoneHeight > 0f
                ? visual.SidePhoneHeight
                : visual.PhoneSockets.Height;
            if (phoneAssets.IsValid)
            {
                visual.Person.SetPhoneSpriteAssets(
                    phoneAssets.Phone,
                    phoneAssets.Highlight);
            }
            if (_targets != null &&
                _targets.Length > 2 &&
                visual.Person == _targets[2].Person)
            {
                visible = visible &&
                          (direction == CardinalDirection.South ||
                           direction == CardinalDirection.East);
            }

            ApplyPhoneSockets(
                visual,
                sockets,
                visible,
                phoneHeight);
        }

        private static void ApplyPhoneSockets(
            BackgroundNpcVisual visual,
            Vector3[] sockets,
            bool visible,
            float targetHeight = -1f)
        {
            if (visual?.PhoneSockets == null ||
                visual.Person == null ||
                sockets == null ||
                sockets.Length == 0)
            {
                return;
            }

            visual.Person.SetPhoneSpritePresentation(
                targetHeight > 0f
                    ? targetHeight
                    : visual.PhoneSockets.Height,
                sockets[0],
                PocketPhoneSortingOrder);
            visual.Person.SetPhoneSpriteFrameSockets(sockets);
            visual.Person.SetPhoneAttachmentVisible(visible);
        }

        private static Vector3[] DirectionalPhoneSocketsFor(
            DirectionalNpcPhoneSet sockets,
            CardinalDirection direction)
        {
            if (sockets == null)
            {
                return Array.Empty<Vector3>();
            }

            return direction switch
            {
                CardinalDirection.North => sockets.NorthLoop,
                CardinalDirection.South => sockets.SouthLoop,
                CardinalDirection.West => sockets.WestLoop,
                _ => sockets.EastLoop
            } ?? Array.Empty<Vector3>();
        }

        private static bool DirectionalPhoneVisibleFor(
            DirectionalNpcPhoneSet sockets,
            CardinalDirection direction)
        {
            if (sockets == null)
            {
                return false;
            }

            return direction switch
            {
                CardinalDirection.North => sockets.NorthVisible,
                CardinalDirection.South => sockets.SouthVisible,
                CardinalDirection.West => sockets.WestVisible,
                _ => sockets.EastVisible
            };
        }

        private static float BackgroundNpcCanvasHeightFor(
            string npcId,
            CardinalDirection direction,
            bool walking)
        {
            // Median opaque head-to-foot heights measured from each imported
            // runtime clip. Compensating transparent padding here keeps the
            // visible characters the same size without resampling pixel art.
            var visibleHeight = npcId switch
            {
                "npc-07" => direction switch
                {
                    CardinalDirection.South => walking ? 122.5f : 123f,
                    CardinalDirection.North => 128f,
                    CardinalDirection.West => walking ? 121f : 125f,
                    _ => walking ? 121f : 125f
                },
                "npc-09" => direction switch
                {
                    CardinalDirection.South => walking ? 128f : 127f,
                    CardinalDirection.North => walking ? 126.5f : 128f,
                    CardinalDirection.West => walking ? 131f : 132f,
                    _ => walking ? 131f : 132f
                },
                "npc-10" => direction switch
                {
                    CardinalDirection.South => 127f,
                    CardinalDirection.North => walking ? 129f : 127f,
                    CardinalDirection.West => walking ? 124f : 125f,
                    _ => walking ? 124f : 125f
                },
                "npc-11" => direction switch
                {
                    CardinalDirection.South => walking ? 127f : 128f,
                    CardinalDirection.North => walking ? 129.5f : 131f,
                    CardinalDirection.West => walking ? 120f : 121f,
                    _ => walking ? 120f : 121f
                },
                "npc-12" => direction switch
                {
                    CardinalDirection.South => walking ? 115f : 117f,
                    CardinalDirection.North => walking ? 117.5f : 118f,
                    CardinalDirection.West => walking ? 129f : 132f,
                    _ => walking ? 129f : 132f
                },
                "npc-13" => direction switch
                {
                    CardinalDirection.South => walking ? 125.5f : 126f,
                    CardinalDirection.North => walking ? 130f : 131f,
                    CardinalDirection.West => walking ? 110.5f : 113f,
                    _ => walking ? 115f : 117f
                },
                "npc-14" => direction switch
                {
                    CardinalDirection.South => 131f,
                    CardinalDirection.North => 111f,
                    CardinalDirection.West => walking ? 107f : 109f,
                    _ => walking ? 107f : 109f
                },
                "npc-15" => direction switch
                {
                    CardinalDirection.South => walking ? 123f : 124f,
                    CardinalDirection.North => walking ? 130f : 131f,
                    CardinalDirection.West => walking ? 121f : 122f,
                    _ => walking ? 121f : 122f
                },
                "npc-25-jacket" => direction switch
                {
                    CardinalDirection.South => walking ? 130.5f : 132f,
                    CardinalDirection.North => 130f,
                    CardinalDirection.West => walking ? 130.5f : 132f,
                    _ => walking ? 130f : 132f
                },
                _ => 0f
            };
            return visibleHeight > 0f
                ? SceneCharacterVisibleHeight * RuntimeFrameSize / visibleHeight
                : BackgroundNpcCanvasHeight;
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
            string clipName,
            FilterMode filterMode = FilterMode.Point)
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
                texture.filterMode = filterMode;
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
            person.SetWorldLabelsVisible(false);
            person.SetGeometryPhoneVisualsVisible(false);
            return person;
        }

        private void Restart()
        {
            var showBriefing = !_isSeekingTimeline;
            _timelineDebug?.SetPlaybackSpeed(1f);
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.ResetForGameplay();
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene1Supermarket);
            ForceGatesClosed();
            _sceneElapsed = 0f;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _caughtElapsed = 0f;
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
            _target1MissingPhoneReactionSoundPlayed = false;
            _target1ExitStarted = false;
            _target1ReactionStartedAt = -1f;
            _target1UnhappyExitStartedAt = -1f;
            _target1UsesUnhappyExitAnimation = false;
            _target1UnhappyLoopStarted = false;
            _target1MoveCycle = -1;
            _target2MoveCycle = -1;
            _endAfterRetreat = false;
            _caughtPhoneExposed = false;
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
            _activePerson = null;
            _activeCheckoutRouteStage = CheckoutRouteStage.None;
            _hud.SetActionTarget(null);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.left, true);
            SetThiefMotion(Vector2.left, false, true);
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
                patrol.EntryMover?.Stop();
                patrol.EntryStarted = false;
                patrol.EnteredStore = patrol.EntranceTime < 0f;
                patrol.WaypointIndex = 1;
                patrol.LastReachedWaypointIndex = 0;
                if (!patrol.EnteredStore)
                {
                    patrol.Person.transform.position = EntranceSpawn;
                    patrol.Person.gameObject.SetActive(false);
                    patrol.WaitUntil = patrol.EntranceTime;
                    continue;
                }

                patrol.Person.gameObject.SetActive(true);
                patrol.Person.transform.position = patrol.Waypoints[0];
                BeginAmbientBrowse(patrol, 0, patrol.InitialDelay);
            }

            ResetCheckoutShopper(
                _checkoutPayingShopper,
                CheckoutRegister,
                "PAYING",
                Vector2.right);
            SetBackgroundNpcMotion(
                _checkoutPayingShopper,
                Vector2.right,
                false,
                true);
            ResetCheckoutShopper(
                _queueFrontShopper,
                QueueFront,
                "QUEUE 1",
                Vector2.left);
            SetBackgroundNpcMotion(
                _queueFrontShopper,
                Vector2.left,
                false,
                true);
            ResetCheckoutShopper(
                _queueBackShopper,
                QueueBack,
                "QUEUE 2",
                Vector2.left);
            SetBackgroundNpcMotion(
                _queueBackShopper,
                Vector2.left,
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
            _targets[0].Person.SetSpriteFlipX(false);
            SetBackgroundNpcMotion(
                _targets[0].Person,
                _targets[0].AttentionDirection,
                false,
                true);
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
            _targets[2].Person.SetPhoneExposed(true);
            _targets[2].Person.SetAttention(false, Vector2.down, true);
            _targets[2].Person.SetAwarenessVisible(false);
            _targets[2].Person.SetActionLabel("ENTERING STORE / TO FIRST SHELF");
            StartMover(
                _target3Mover,
                BuildStoreEntryRoute(Target3ShelfStop),
                0.85f);
            PrepareGatePassage(
                _target3Mover,
                0,
                GatePassageKind.EntranceSliding);
            PrepareGatePassage(
                _target3Mover,
                1,
                GatePassageKind.EntranceElectric);

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _hud.HideSummary();
            _hud.HideJobReport();
            _timelineDebug?.SetTime(0f);
            UpdateDecoyCues();
            UpdateCheckoutPhoneStates();
            UpdateTargetTracker();
            UpdateWorldDepthSorting();
            _awaitingStart = showBriefing;
            _hud.SetIntroVisible(showBriefing);
            Time.timeScale = showBriefing
                ? 0f
                : _timelineDebug?.PlaybackSpeed ?? 1f;
        }

        private void StartScene()
        {
            if (!_awaitingStart)
            {
                return;
            }

            _awaitingStart = false;
            _hud.SetIntroVisible(false);
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
        }

        private void NextJob()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Scene2HighStreet");
        }

        private void SeekToTime(float seconds)
        {
            _isSeekingTimeline = true;
            Restart();
            var destination = Mathf.Clamp(seconds, 0f, SceneDuration);
            const float simulationStep = 0.05f;
            while (_sceneElapsed + 0.001f < destination)
            {
                var delta = Mathf.Min(simulationStep, destination - _sceneElapsed);
                _sceneElapsed += delta;
                TickGates(delta);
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

            _isSeekingTimeline = false;

            UpdateDecoyCues();
            UpdateCheckoutPhoneStates();
            UpdateTargetTracker();
            UpdateWorldDepthSorting();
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
            if (_awaitingStart || _flow == FlowState.Ended)
            {
                return;
            }

            if (_flow == FlowState.CaughtReaction)
            {
                // Freeze the scene choreography while keeping one real-time
                // second for the angry exclamation to read clearly.
                UpdateAttempt();
                UpdateWorldDepthSorting();
                return;
            }

            _sceneElapsed = Mathf.Min(SceneDuration, _sceneElapsed + Time.deltaTime);
            TickGates(Time.deltaTime);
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
            UpdateWorldDepthSorting();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);

            if ((_selectedTarget != null &&
                 !_selectedTarget.Person.gameObject.activeInHierarchy ||
                 _selectedCivilian != null &&
                 !_selectedCivilian.gameObject.activeInHierarchy) &&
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

        private void UpdateWorldDepthSorting()
        {
            ApplyWorldDepthSorting(_thief);
            foreach (var visual in _backgroundNpcVisuals.Values)
            {
                ApplyWorldDepthSorting(visual?.Person);
            }
        }

        private static void ApplyWorldDepthSorting(
            TutorialGeometryPerson person)
        {
            if (person == null || !person.gameObject.activeInHierarchy)
            {
                return;
            }

            var order = CharacterDepthBaseOrder - Mathf.RoundToInt(
                person.transform.position.y *
                CharacterDepthOrdersPerWorldUnit);
            person.SetWorldSortingOrder(Mathf.Clamp(order, 5, 39));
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
                _timelineDebug.Toggle();
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartWithAudio();
            }

        }

        private void RestartWithAudio()
        {
            _audio?.PlayRestart();
            Restart();
        }

        private void SetDebugPlaybackSpeed(float speed)
        {
            Time.timeScale = _awaitingStart || _flow == FlowState.Ended
                ? 0f
                : speed;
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
                if (ResolvePostTheftTargetContinuation(target.Index).
                    StopCurrentMover)
                {
                    _target1Mover.Stop();
                }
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
                if (ResolvePostTheftTargetContinuation(target.Index).
                    StopCurrentMover)
                {
                    _target2Mover.Stop();
                }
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
                if (!patrol.EnteredStore)
                {
                    UpdateAmbientStoreEntry(patrol, step);
                    continue;
                }

                var destination = patrol.Waypoints[patrol.WaypointIndex];
                if (_sceneElapsed < patrol.WaitUntil)
                {
                    continue;
                }

                var delta = destination - patrol.Person.transform.position;
                if (delta.sqrMagnitude > 0.0001f)
                {
                    patrol.Person.SetFacing(delta, true);
                    SetBackgroundNpcMotion(
                        patrol.Person,
                        delta,
                        true);
                }

                var nextPosition = PrototypeMovementModule.StepRouteSegment(
                    patrol.Person.transform.position,
                    destination,
                    patrol.Speed * step);
                if (!CanNpcOccupy(patrol.Person, nextPosition))
                {
                    SetBackgroundNpcMotion(
                        patrol.Person,
                        delta,
                        false);
                    continue;
                }

                patrol.Person.transform.position = nextPosition;
                if (Vector3.Distance(patrol.Person.transform.position, destination) > 0.02f)
                {
                    continue;
                }

                patrol.Person.transform.position = destination;
                patrol.LastReachedWaypointIndex = patrol.WaypointIndex;
                patrol.WaypointIndex =
                    (patrol.WaypointIndex + 1) % patrol.Waypoints.Length;
                var nextDirection =
                    patrol.Waypoints[patrol.WaypointIndex] - destination;
                if (IsAmbientTransitWaypoint(destination))
                {
                    patrol.WaitUntil = _sceneElapsed;
                    patrol.Person.SetFacing(nextDirection, true);
                    SetBackgroundNpcMotion(
                        patrol.Person,
                        nextDirection,
                        true,
                        true);
                }
                else
                {
                    BeginAmbientBrowse(patrol, patrol.LastReachedWaypointIndex);
                }
            }
        }

        private static bool IsAmbientTransitWaypoint(Vector3 waypoint)
        {
            return Mathf.Abs(waypoint.y - MainAisleY) <= MainAisleTolerance;
        }

        private static Vector2 AmbientBrowseFacing(Vector3 waypoint)
        {
            if (waypoint.y >= 2.05f)
            {
                return Vector2.up;
            }

            if (waypoint.x <= -4.8f)
            {
                return waypoint.y <= 0.8f ? Vector2.left : Vector2.right;
            }

            if (waypoint.x >= 4.8f)
            {
                return Vector2.right;
            }

            return waypoint.x < 0f ? Vector2.right : Vector2.left;
        }

        private void BeginAmbientBrowse(
            AmbientPatrol patrol,
            int waypointIndex,
            float additionalDelay = 0f)
        {
            var waypoint = patrol.Waypoints[waypointIndex];
            var facing = patrol.PauseFacingOverride.sqrMagnitude > 0.001f
                ? patrol.PauseFacingOverride.normalized
                : waypointIndex == patrol.ShoppingWaypointIndex
                    ? Vector2.left
                    : AmbientBrowseFacing(waypoint);
            patrol.Person.SetFacing(facing, true);
            if (waypointIndex == patrol.ShoppingWaypointIndex)
            {
                ApplyAmbientShoppingAnimation(patrol);
            }
            else
            {
                SetBackgroundNpcMotion(
                    patrol.Person,
                    facing,
                    false,
                    true);
            }

            patrol.WaitUntil = _sceneElapsed + additionalDelay +
                AmbientBrowseSeconds + 0.25f * (waypointIndex % 3);
        }

        private void UpdateAmbientStoreEntry(
            AmbientPatrol patrol,
            float deltaTime)
        {
            if (!patrol.EntryStarted)
            {
                if (_sceneElapsed < patrol.EntranceTime)
                {
                    return;
                }

                patrol.EntryStarted = true;
                patrol.Person.gameObject.SetActive(true);
                patrol.Person.transform.position = EntranceSpawn;
                patrol.Person.ClearActionLabel();
                StartMover(
                    patrol.EntryMover,
                    BuildStoreEntryRoute(patrol.Waypoints[0]),
                    0.95f);
                PrepareGatePassage(
                    patrol.EntryMover,
                    0,
                    GatePassageKind.EntranceSliding);
                PrepareGatePassage(
                    patrol.EntryMover,
                    1,
                    GatePassageKind.EntranceElectric);
            }

            if (!TickMover(patrol.EntryMover, deltaTime))
            {
                return;
            }

            patrol.EnteredStore = true;
            patrol.EntryStarted = false;
            patrol.WaypointIndex = 1;
            patrol.LastReachedWaypointIndex = 0;
            BeginAmbientBrowse(patrol, 0, patrol.InitialDelay);
        }

        private void ApplyAmbientShoppingAnimation(AmbientPatrol patrol)
        {
            if (patrol?.Person == null ||
                !_backgroundNpcVisuals.TryGetValue(
                    patrol.Person,
                    out var visual) ||
                visual.ShoppingAction == null ||
                visual.ShoppingAction.Length == 0)
            {
                return;
            }

            visual.Direction = CardinalDirection.West;
            visual.Walking = false;
            patrol.Person.SetFacing(Vector2.left, true);
            patrol.Person.SetSpriteClipAtHeight(
                visual.ShoppingAction,
                BackgroundNpcFramesPerSecond,
                SceneCharacterVisibleHeight * RuntimeFrameSize / 132f,
                true);
            ApplyPhoneSockets(
                visual,
                visual.ShoppingPhoneSockets,
                visual.ShoppingPhoneVisible);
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
                var persistentPhoneOnly =
                    _backgroundNpcVisuals.TryGetValue(person, out var visual) &&
                    visual.PersistentPhoneOnlyCue;
                person.SetPhoneExposed(persistentPhoneOnly || phoneOnly);
                person.SetCarryingPhone(false);
                person.SetAttention(
                    !persistentPhoneOnly && distractedOnly,
                    person.Facing,
                    false);
                person.SetAwarenessVisible(person == _selectedCivilian);
            }
        }

        private void UpdateQueueStory()
        {
            if (!_initialCheckoutLeaving && _sceneElapsed >= 6f)
            {
                _initialCheckoutLeaving = true;
                _checkoutPayingShopper.SetActionLabel("LEAVING");
                StartStoreExitMover(_checkoutPayingMover, 1.35f);

                _queueFrontShopper.SetActionLabel("TO CHECKOUT");
                StartMover(
                    _queueFrontMover,
                    BuildQueueToCheckoutRoute(
                        _queueFrontShopper.transform.position),
                    1.05f);

                _queueBackShopper.SetActionLabel("QUEUE FORWARD");
                StartMover(
                    _queueBackMover,
                    BuildDirectCardinalRoute(
                        _queueBackShopper.transform.position,
                        QueueFront),
                    1.05f);
            }

            if (!_queueFrontLeaving && _sceneElapsed >= 18f)
            {
                _queueFrontLeaving = true;
                _queueFrontShopper.SetActionLabel("LEAVING");
                StartStoreExitMover(_queueFrontMover, 1.35f);

                _queueBackShopper.SetActionLabel("TO CHECKOUT");
                StartMover(
                    _queueBackMover,
                    BuildQueueToCheckoutRoute(
                        _queueBackShopper.transform.position),
                    1.05f);
            }

            if (!_newQueueSpawned && _sceneElapsed >= 20f)
            {
                _newQueueSpawned = true;
                _queueShopper.SetFacing(Vector2.down, true);
                _queueShopper.SetActionLabel("FINISHED SHOPPING / TO CHECKOUT");
                StartMover(
                    _queueMover,
                    BuildCheckoutQueueJoinRoute(
                        _queueShopper.transform.position,
                        QueueFront),
                    1.15f);
            }

            if (!_queueBackLeaving && _sceneElapsed >= 34f)
            {
                _queueBackLeaving = true;
                _queueBackShopper.SetActionLabel("LEAVING");
                StartStoreExitMover(_queueBackMover, 1.35f);

                _queueShopper.SetActionLabel("TO CHECKOUT");
                StartMover(
                    _queueMover,
                    BuildQueueToCheckoutRoute(
                        _queueShopper.transform.position),
                    1.05f);
            }

            if (!_newQueueLeaving && _sceneElapsed >= 54f)
            {
                _newQueueLeaving = true;
                _queueShopper.SetActionLabel("LEAVING");
                StartStoreExitMover(_queueMover, 1.35f);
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
                    BuildTarget3FruitRoute(target.Person.transform.position),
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

            if (!_target3Advanced &&
                _sceneElapsed >= Target3QueueAdvance &&
                !_target3Mover.IsMoving &&
                Vector3.Distance(
                    target.Person.transform.position,
                    Target3Waiting) < 0.18f)
            {
                _target3Advanced = true;
                target.Person.SetActionLabel("QUEUE MOVES FORWARD");
                StartMover(
                    _target3Mover,
                    BuildDirectCardinalRoute(
                        target.Person.transform.position,
                        Target3QueueFront),
                    1.15f);
            }

            if (!_target3CheckoutStarted &&
                _sceneElapsed >= Target3CheckoutStart &&
                !_target3Mover.IsMoving &&
                Vector3.Distance(
                    target.Person.transform.position,
                    Target3QueueFront) < 0.18f)
            {
                _target3CheckoutStarted = true;
                target.Person.SetActionLabel("MOVING TO CHECKOUT");
                StartMover(
                    _target3Mover,
                    BuildQueueToCheckoutRoute(
                        target.Person.transform.position),
                    1.15f);
            }

            if (!_target3Spawned)
            {
                target.State = TargetState.Alert;
                target.Initialized = true;
                target.Person.SetPhoneExposed(true);
                target.Person.SetAttention(false, Vector2.down, true);
                UpdateAwarenessVisibility(target);
                if (!_target3Mover.IsMoving)
                {
                    target.Person.SetFacing(Vector2.left, true);
                    SetBackgroundNpcMotion(target.Person, Vector2.left, false, true);
                }

                if (_sceneElapsed < Target3MoveToFruit)
                {
                    target.Person.SetActionLabel(
                        _target3Mover.IsMoving
                            ? "ENTERING STORE / TO FIRST SHELF"
                            : "BROWSING FIRST SHELF / FACING SHELF");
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
                if (_sceneElapsed < Target3OpportunityStart &&
                    !_target3Mover.IsMoving &&
                    IsAtCheckout(target.Person))
                {
                    target.Initialized = true;
                    target.State = TargetState.Settling;
                    target.Person.SetPhoneExposed(true);
                    target.Person.SetCarryingPhone(false);
                    target.Person.SetFacing(Vector2.right, false);
                    target.Person.SetAttention(true, Vector2.right, false);
                    SetBackgroundNpcMotion(
                        target.Person,
                        Vector2.right,
                        false,
                        true);
                    target.Person.SetActionLabel("PHONE OUT / ATTENTION NARROWING");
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
                    StartStoreExitMover(_target3Mover, 1.35f);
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
                _target1Mover.Stop();
                if (target.State != TargetState.Stolen)
                {
                    target.State = TargetState.Checkout;
                    target.Person.SetPhoneExposed(false);
                }

                target.Person.SetActionLabel("WALKING TO CHECKOUT");
                StartMover(
                    _target1Mover,
                    BuildCheckoutQueueJoinRoute(
                        target.Person.transform.position,
                        QueueFront),
                    1.15f);
            }

            if (!_target1CheckoutStarted)
            {
                return;
            }

            if (!_target1CheckoutAdvanced &&
                _sceneElapsed >= Target1CheckoutAdvance &&
                !_target1Mover.IsMoving &&
                Vector3.Distance(
                    target.Person.transform.position,
                    QueueFront) < 0.18f)
            {
                _target1CheckoutAdvanced = true;
                target.Person.SetActionLabel("MOVING TO CHECKOUT");
                StartMover(
                    _target1Mover,
                    BuildQueueToCheckoutRoute(
                        target.Person.transform.position),
                    1.05f);
            }

            if (_sceneElapsed >= Target1CheckoutAdvance + 2f &&
                _sceneElapsed < Target1CheckoutReaction &&
                !_target1ReactionShown &&
                !_target1Mover.IsMoving &&
                IsAtCheckout(target.Person))
            {
                target.Person.SetFacing(Vector2.right, false);
                target.Person.SetAttention(true, Vector2.right, false);
                SetBackgroundNpcMotion(
                    target.Person,
                    Vector2.right,
                    false,
                    true);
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

            if (!_target1ReactionShown &&
                _sceneElapsed >= Target1CheckoutReaction &&
                !_target1Mover.IsMoving &&
                IsAtCheckout(target.Person))
            {
                _target1ReactionShown = true;
                _target1ReactionStartedAt = _sceneElapsed;
                target.Person.SetFacing(Vector2.right, false);
                SetBackgroundNpcMotion(
                    target.Person,
                    Vector2.right,
                    false,
                    true);
                target.Person.SetReaching(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetPhoneExposed(false);
                if (target.State == TargetState.Stolen)
                {
                    target.Person.SetAngry(false);
                    if (PlayTarget1CheckoutClip(
                            _target1FindingPhoneFrames,
                            false,
                            false))
                    {
                        target.Person.SetActionLabel(
                            "PHONE MISSING / SEARCHING");
                    }
                    else
                    {
                        // Preserve the old readable reaction if the authored
                        // action cannot be loaded for any reason.
                        target.Person.SetAngry(true);
                    }
                }
                else
                {
                    target.Person.SetActionLabel("PAYMENT COMPLETE / PHONE PUT AWAY");
                }
            }

            if (!_target1MissingPhoneReactionSoundPlayed &&
                target.State == TargetState.Stolen &&
                _target1ReactionShown &&
                _target1ReactionStartedAt >= 0f &&
                _sceneElapsed >=
                _target1ReactionStartedAt +
                Target1MissingPhoneReactionSoundDelay)
            {
                // Mark the cue consumed even during a debug seek so it does
                // not play late when normal timeline playback resumes.
                _target1MissingPhoneReactionSoundPlayed = true;
                if (!_isSeekingTimeline)
                {
                    _audio?.PlayMissingPhoneReaction();
                }
            }

            var stolenExitReady =
                target.State == TargetState.Stolen &&
                Target1FindingPhoneComplete(
                    _sceneElapsed,
                    _target1ReactionStartedAt);
            var safeExitReady =
                target.State != TargetState.Stolen &&
                _sceneElapsed >= Target1CheckoutExit;
            if (!_target1ExitStarted && (stolenExitReady || safeExitReady))
            {
                _target1ExitStarted = true;
                if (target.State == TargetState.Stolen &&
                    _target1WalkingUnhappyStartFrames?.Length > 0 &&
                    _target1WalkingUnhappyLoopFrames?.Length > 0 &&
                    PlayTarget1CheckoutClip(
                        _target1WalkingUnhappyStartFrames,
                        true,
                        false))
                {
                    _target1UsesUnhappyExitAnimation = true;
                    _target1UnhappyExitStartedAt = _sceneElapsed;
                }
                target.Person.SetActionLabel(
                    target.State == TargetState.Stolen
                        ? "LEAVING STORE / UPSET"
                        : "CHECKOUT COMPLETE / LEAVING");
                StartStoreExitMover(_target1Mover, 1.35f);
            }

            if (_target1UsesUnhappyExitAnimation &&
                !_target1UnhappyLoopStarted &&
                Target1WalkingUnhappyStartComplete(
                    _sceneElapsed,
                    _target1UnhappyExitStartedAt))
            {
                _target1UnhappyLoopStarted = PlayTarget1CheckoutClip(
                    _target1WalkingUnhappyLoopFrames,
                    true,
                    true);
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
                    SetCheckoutFacing(_queueFrontShopper, Vector2.right);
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
                    if (IsAtCheckout(_queueBackShopper))
                    {
                        SetCheckoutFacing(
                            _queueBackShopper,
                            Vector2.right);
                    }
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
                    if (IsAtCheckout(_queueShopper))
                    {
                        SetCheckoutFacing(_queueShopper, Vector2.right);
                    }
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
                SetCheckoutFacing(person, Vector2.right);
                person.SetAttention(true, Vector2.right, false);
                person.SetAwarenessVisible(person == _selectedCivilian);
                person.SetActionLabel("PAYING BY PHONE");
                return;
            }

            if (!checkoutComplete)
            {
                if (IsInCheckoutQueue(person))
                {
                    SetCheckoutFacing(person, Vector2.left);
                }
                return;
            }

            person.SetCarryingPhone(false);
            person.SetPhoneExposed(leavePhoneExposed);
            person.SetAttention(false, Vector2.down, false);
            person.SetAwarenessVisible(person == _selectedCivilian);
            person.SetActionLabel(
                leavePhoneExposed
                    ? "LEAVING / PHONE STILL EXPOSED"
                    : "LEAVING / PHONE PUT AWAY");
        }

        private static bool IsAtCheckout(TutorialGeometryPerson person)
        {
            if (person == null)
            {
                return false;
            }

            var position = person.transform.position;
            return Vector3.Distance(position, CheckoutRegister) < 0.18f ||
                   Vector3.Distance(position, CheckoutRegister2) < 0.18f;
        }

        private static bool IsInCheckoutQueue(TutorialGeometryPerson person)
        {
            if (person == null)
            {
                return false;
            }

            var position = person.transform.position;
            return Vector3.Distance(position, QueueSpot1) < 0.18f ||
                   Vector3.Distance(position, QueueSpot2) < 0.18f ||
                   Vector3.Distance(position, QueueSpot3) < 0.18f ||
                   Vector3.Distance(position, QueueSpot4) < 0.18f;
        }

        private void SetCheckoutFacing(
            TutorialGeometryPerson person,
            Vector2 facing)
        {
            person.SetFacing(facing, true);
            SetBackgroundNpcMotion(person, facing, false, true);
        }

        private static void ResetCheckoutShopper(
            TutorialGeometryPerson person,
            Vector3 position,
            string action,
            Vector2 facing)
        {
            person.gameObject.SetActive(true);
            person.transform.position = position;
            person.SetFacing(facing, true);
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
            // Phone exposure is part of the target-window presentation, not
            // merely a side effect of entering a new state. Keep it in sync
            // even when the logical state is already Alert/Opportunity.
            target.Person.SetPhoneExposed(true);
            if (target.Initialized && target.State == nextState)
            {
                return;
            }

            var immediate = !target.Initialized;
            target.Initialized = true;
            target.State = nextState;
            target.Person.SetFacing(target.AttentionDirection, true);
            target.Person.SetAttention(open, target.AttentionDirection, immediate);
            target.Person.SetActionLabel(ActionLabelFor(target.Index, open));
            if (target.Index == 1)
            {
                ApplyBackpackTargetStateAnimation(target);
            }
            else
            {
                SetBackgroundNpcMotion(
                    target.Person,
                    target.AttentionDirection,
                    false,
                    true);
            }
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
            if (target.Index == 1)
            {
                ApplyBackpackTargetStateAnimation(target);
            }
            else
            {
                SetBackgroundNpcMotion(
                    target.Person,
                    target.AttentionDirection,
                    false,
                    true);
            }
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
            var selectionPhase =
                _flow == FlowState.Observe || _flow == FlowState.Focus;
            if (target == null ||
                !CanOfferTheftAction(
                    target.State,
                    target.Person.gameObject.activeInHierarchy,
                    selectionPhase))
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
            _hud.SetActionTarget(_selectedTarget.Person);
            SetFlow(FlowState.Focus);
            _audio?.PlaySelection();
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
            _hud.SetActionTarget(person);
            SetFlow(FlowState.Focus);
            _audio?.PlaySelection();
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
            _hud.SetActionTarget(null);
            SetFlow(FlowState.Observe);
            if (!_isSeekingTimeline)
            {
                _audio?.PlayCancel();
            }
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
                _audio?.PlayNoPhone();
                ShowFeedback("Select a shopper before attempting the theft.", WaitingColor, 2.2f);
                return;
            }

            _audio?.PlayConfirm();

            _selectedTarget = null;
            _returnAnchor = _activeTarget != null
                ? _activeTarget.SafeAnchor
                : _currentAnchor;
            _returnAnchorName = _activeTarget != null
                ? _activeTarget.SafeAnchorName
                : _currentAnchorName;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetActionLabel("APPROACHING");

            var contact = ContactPoint(_activeTarget, _activePerson);
            _activeCheckoutRouteStage = ResolveTheftCheckoutStage(
                _activeTarget,
                CheckoutStageFor(_activePerson));
            var route = BuildTheftApproachRoute(
                _thief.transform.position,
                contact,
                _activeCheckoutRouteStage,
                _activeTarget?.Index == 2 &&
                _activeCheckoutRouteStage == CheckoutRouteStage.Register);
            _plannedRouteLength = RouteLength(_thief.transform.position, route);
            StartMover(_thiefMover, route, ApproachSpeed);
            _thief.PulseCrewMarker();
            SetFlow(FlowState.Approaching);
            if (!_thiefMover.IsMoving)
            {
                SetFlow(FlowState.ArrivalPause);
            }

            ShowFeedback(
                "Attempt in progress — keep watching the target.",
                WaitingColor,
                2f);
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
            _returnAnchor = TheftAttemptPositioning.ShortAbortDestination(
                _thief.transform.position,
                _activePerson != null
                    ? _activePerson.transform.position
                    : _thief.transform.position + Vector3.up);
            _returnAnchorName = "ABORT HOLD";
            _audio?.StopInteraction();
            _audio?.PlayCancel();
            ShowFeedback("Good abort — stepping back and holding position.", OpenColor, 3f);
            BeginRetreat(true);
        }

        private void UpdateAttempt()
        {
            if ((_flow == FlowState.Approaching ||
                 _flow == FlowState.ArrivalPause ||
                 _flow == FlowState.Stealing) &&
                _activePerson != null &&
                !_activePerson.gameObject.activeInHierarchy)
            {
                _thief.SetReaching(false);
                _thief.SetCarryingPhone(false);
                _audio?.StopInteraction();
                _audio?.PlayCancel();
                ShowFeedback(
                    TheftAttemptFeedback.TooLateToSteal,
                    MissedColor,
                    3f);
                BeginRetreat();
                return;
            }

            switch (_flow)
            {
                case FlowState.Approaching:
                    if (TickMover(_thiefMover))
                    {
                        _arrivalElapsed = 0f;
                        _thief.SetActionLabel("ARRIVED / CHECKING MOMENT");
                        SetFlow(FlowState.ArrivalPause);
                    }
                    break;

                case FlowState.ArrivalPause:
                    _arrivalElapsed += Time.deltaTime;
                    if (_arrivalElapsed >= ArrivalPause)
                    {
                        _stealElapsed = 0f;
                        _thief.SetReaching(true);
                        _thief.SetActionLabel("STEALING");
                        SetThiefStealProgress(0f);
                        SetFlow(FlowState.Stealing);
                        ResolveActiveTheft(false);
                    }
                    break;

                case FlowState.Stealing:
                    if (ResolveActiveTheft(false))
                    {
                        break;
                    }

                    _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                    _hud.SetStealProgress(_stealElapsed / StealDuration);
                    SetThiefStealProgress(_stealElapsed / StealDuration);
                    if (_stealElapsed >= StealDuration)
                    {
                        ResolveActiveTheft(true);
                    }
                    break;

                case FlowState.CaughtReaction:
                    _caughtElapsed += Time.deltaTime;
                    if (CaughtRetryReady(_caughtElapsed))
                    {
                        FailScene();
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

        private bool ResolveActiveTheft(bool progressComplete)
        {
            if (_activePerson == null)
            {
                return false;
            }

            switch (TheftWindowEvaluator.Evaluate(
                        _activePerson.HasExposedPhone,
                        _activePerson.CurrentAttentionPhase,
                        true,
                        progressComplete))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    return true;
                case TheftWindowResult.NoPhone:
                    _audio?.PlayNoPhone();
                    _thief.SetReaching(false);
                    _thief.SetCarryingPhone(false);
                    _hud.SetStealProgress(0f);
                    ShowFeedback(
                        "NO PHONE — the shopper was distracted, but no phone was exposed.",
                        WaitingColor,
                        3.5f);
                    BeginRetreat();
                    return true;
                case TheftWindowResult.Caught:
                    ResolveCaught(_activePerson.HasExposedPhone
                        ? "CAUGHT — the phone was exposed, but the shopper was alert."
                        : "CAUGHT — the shopper was alert, and no phone was exposed.");
                    return true;
                default:
                    return false;
            }
        }

        private void ResolveSuccess()
        {
            if (_activePerson == null ||
                _activeTarget != null && _activeTarget.State == TargetState.Stolen)
            {
                return;
            }

            if (_activeTarget != null)
            {
                _activeTarget.State = TargetState.Stolen;
                if (ResolvePostTheftTargetContinuation(_activeTarget.Index).
                    ReplaceCurrentAnimation)
                {
                    ApplyBackpackTargetStateAnimation(_activeTarget);
                }
                InterventionSession.Current.RecordSecured(
                    Scene1Opportunities[_activeTarget.Index]);
            }

            _activePerson.SetPhoneExposed(false);
            _activePerson.SetCarryingPhone(false);
            _activePerson.SetAwarenessVisible(false);
            _activePerson.SetActionLabel("PHONE SECURED");
            _audio?.PlayPhoneSecured();
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene1Supermarket);
            _hud.SetStars(_stars);

            var message = _stars == 1
                ? "PHONE SECURED  ★  Keep going for all 3 opportunities."
                : $"PHONE SECURED  ★  {_stars} / 3 stars.";
            ShowFeedback(message, StarColor, 4f);
            _endAfterRetreat = ShouldCompleteAfterRetreat(_stars);
            BeginRetreat();
        }

        private void ResolveCaught(string message)
        {
            if (_activePerson == null)
            {
                return;
            }

            _audio?.PlayCaught();
            _thiefMover.Stop();
            SetThiefMotion(Vector2.zero, false, true);
            _activePerson.SetAngry(true);
            _activePerson.SetSelected(false);
            _activePerson.SetAwarenessVisible(false);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel("CAUGHT");
            _hud.SetStealProgress(0f);
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            _caughtElapsed = 0f;
            _caughtPhoneExposed = _activePerson.HasExposedPhone;
            ShowFeedback(message, MissedColor, CaughtReactionDuration);
            SetFlow(FlowState.CaughtReaction);
        }

        private void BeginRetreat(bool directShortRetreat = false)
        {
            _thiefMover.Stop();
            _activeTarget?.Person.SetSelected(false);
            _activeTarget?.Person.SetAwarenessVisible(false);
            if (_activePerson != null)
            {
                _activePerson.SetSelected(false);
                _activePerson.SetAwarenessVisible(false);
            }
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            _thief.SetActionLabel("RETURNING TO SAFE POSITION");
            List<Vector3> route;
            if (directShortRetreat)
            {
                route = BuildSafeShortAbortRoute(
                    _thief.transform.position,
                    _returnAnchor,
                    out var safeAbortAnchor);
                _returnAnchor = safeAbortAnchor;
            }
            else
            {
                route = BuildTheftRetreatRoute(
                    _thief.transform.position,
                    _returnAnchor,
                    _activeCheckoutRouteStage);
            }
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
            _activePerson = null;
            _activeCheckoutRouteStage = CheckoutRouteStage.None;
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

            target.State = TargetState.Missed;
            var remainsSelected = _selectedTarget == target;
            target.Person.SetSelected(remainsSelected);
            target.Person.SetAwarenessVisible(remainsSelected);
            target.Person.SetActionLabel("MISSED / LEAVING");
        }

        private static bool CanOfferTheftAction(
            TargetState _,
            bool personActive,
            bool selectionPhase) =>
            personActive && selectionPhase;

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
            _activePerson = null;
            _hud.SetActionTarget(null);
            _feedbackUntil = 0f;
            _hud.SetFeedback(string.Empty, Color.white);
            InterventionSession.Current.CloseScene(
                InterventionSceneId.Scene1Supermarket);
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene1Supermarket);
            SetFlow(FlowState.Ended);
            _hud.SetClock(Mathf.Max(0f, SceneDuration - _sceneElapsed));
            _hud.ShowJobReport(InterventionSession.Current);
            _audio?.EnterSummary(_stars);
            Time.timeScale = 0f;
        }

        private void FailScene()
        {
            if (_flow == FlowState.Ended)
            {
                return;
            }

            _thiefMover.Stop();
            SetThiefMotion(Vector2.zero, false, true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _selectedTarget?.Person.SetSelected(false);
            _selectedTarget?.Person.SetAwarenessVisible(false);
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _activeCheckoutRouteStage = CheckoutRouteStage.None;
            _hud.SetActionTarget(null);
            _feedbackUntil = 0f;
            _hud.SetFeedback(string.Empty, Color.white);
            SetFlow(FlowState.Ended);
            _hud.SetInstruction("Caught — retry the current level.");
            _hud.SetClock(Mathf.Max(0f, SceneDuration - _sceneElapsed));
            _hud.ShowCaught(_caughtPhoneExposed);
            _audio?.EnterFailure();
            Time.timeScale = 0f;
        }

        private void SetFlow(FlowState state)
        {
            if (_flow != state)
            {
                switch (state)
                {
                    case FlowState.Approaching:
                    case FlowState.Retreating:
                        _audio?.StartFootsteps();
                        break;
                    case FlowState.ArrivalPause:
                        _audio?.StopFootsteps();
                        break;
                    case FlowState.Stealing:
                        _audio?.StartTheft();
                        break;
                    case FlowState.CaughtReaction:
                        _audio?.StopFootsteps();
                        _audio?.StopInteraction();
                        break;
                    case FlowState.Observe:
                    case FlowState.Ended:
                        _audio?.StopFootsteps();
                        _audio?.StopInteraction();
                        break;
                }
            }

            _flow = state;
            var hudPhase = state switch
            {
                FlowState.Observe => AttemptPhase.Observe,
                FlowState.Focus => AttemptPhase.Focus,
                FlowState.Approaching => AttemptPhase.Approaching,
                FlowState.ArrivalPause => AttemptPhase.Approaching,
                FlowState.Stealing => AttemptPhase.Stealing,
                FlowState.CaughtReaction => AttemptPhase.Resolved,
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
            if (person == _thief)
            {
                _hud.SetContextFeedback(
                    "Your thief — select a shopper to inspect.",
                    pointer);
                return;
            }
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
                        _target1ExitStarted
                            ? "T1 • CHECKOUT  •  PHONE MISSING / LEAVING UPSET"
                            : "T1 • CHECKOUT  •  PHONE MISSING / SEARCHING",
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
                        ? "T3 • SHOPPING  •  AT FIRST SHELF"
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
            else if (_target3Mover.IsMoving || !IsAtCheckout(target3.Person))
            {
                _hud.SetTargetStatus(2, "T3 • CHECKOUT  •  MOVING TO REGISTER", WaitingColor);
            }
            else if (_sceneElapsed < Target3OpportunityStart)
            {
                _hud.SetTargetStatus(
                    2,
                    "T3 • CHECKOUT  •  PHONE OUT / ATTENTION NARROWING",
                    WaitingColor);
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

        private static Vector3 ContactPoint(
            TargetSlot target,
            TutorialGeometryPerson person)
        {
            if (target == null)
            {
                return person.transform.position + new Vector3(-0.52f, 0f, 0f);
            }

            if (target.Index == 2)
            {
                return target.Person.transform.position +
                       new Vector3(
                           -Target3CheckoutContactOffset,
                           0f,
                           0f);
            }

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

        private static List<Vector3> BuildTheftApproachRoute(
            Vector3 start,
            Vector3 destination,
            CheckoutRouteStage checkoutStage,
            bool useTarget3CheckoutApproach = false)
        {
            if (checkoutStage == CheckoutRouteStage.None)
            {
                return BuildScene1NoGoSafeRoute(
                    start,
                    BuildTheftFloorRoute(start, destination));
            }

            // Queue thefts call the same authored route builder as shoppers.
            // This keeps the operative out of the barrier art and prevents
            // the two route policies from drifting apart later.
            List<Vector3> route;
            switch (checkoutStage)
            {
                case CheckoutRouteStage.Queue3:
                    route = BuildCheckoutQueueJoinRoute(start, QueueSpot3);
                    break;
                case CheckoutRouteStage.Queue4:
                    route = BuildCheckoutQueueJoinRoute(start, QueueSpot4);
                    break;
                case CheckoutRouteStage.Queue2:
                    route = BuildCheckoutQueueJoinRoute(start, QueueSpot2);
                    break;
                case CheckoutRouteStage.Queue1:
                    route = BuildCheckoutQueueJoinRoute(start, QueueSpot1);
                    break;
                case CheckoutRouteStage.Register:
                    if (useTarget3CheckoutApproach)
                    {
                        route = BuildTarget3ThiefCheckoutRoute(
                            start,
                            destination);
                    }
                    else
                    {
                        route = BuildCheckoutQueueJoinRoute(
                            start,
                            QueueSpot1);
                        AppendRoute(
                            route,
                            BuildQueueToCheckoutRoute(QueueSpot1));
                    }
                    break;
                default:
                    route = BuildTheftFloorRoute(start, destination);
                    break;
            }

            AppendRoutePoint(route, destination);
            return BuildScene1NoGoSafeRoute(start, route);
        }

        private static List<Vector3> BuildTheftRetreatRoute(
            Vector3 start,
            Vector3 destination,
            CheckoutRouteStage checkoutStage)
        {
            if (checkoutStage == CheckoutRouteStage.None)
            {
                return BuildScene1NoGoSafeRoute(
                    start,
                    BuildTheftFloorRoute(start, destination));
            }

            // Leave through the queue in reverse instead of taking a new
            // generic path across the barrier after the theft resolves.
            var route = new List<Vector3>();
            switch (checkoutStage)
            {
                case CheckoutRouteStage.Queue1:
                    AppendRoutePoint(route, QueueSpot1);
                    AppendRoutePoint(route, QueueSpot2);
                    break;
                case CheckoutRouteStage.Queue2:
                    AppendRoutePoint(route, QueueSpot2);
                    break;
                case CheckoutRouteStage.Queue3:
                    break;
                case CheckoutRouteStage.Queue4:
                    AppendRoutePoint(route, QueueSpot4);
                    break;
                case CheckoutRouteStage.Register:
                    AppendRoutePoint(route, CheckoutRegister);
                    AppendRoutePoint(
                        route,
                        new Vector3(
                            CheckoutRegister.x,
                            CheckoutCorridorY,
                            0f));
                    AppendRoutePoint(
                        route,
                        new Vector3(
                            QueueLeftX,
                            CheckoutCorridorY,
                            0f));
                    AppendRoutePoint(route, QueueSpot1);
                    AppendRoutePoint(route, QueueSpot2);
                    break;
            }

            AppendRoutePoint(route, QueueSpot3);
            AppendRoutePoint(route, CheckoutQueueEntry);
            AppendRoute(
                route,
                BuildTheftFloorRoute(CheckoutQueueEntry, destination));
            return BuildScene1NoGoSafeRoute(start, route);
        }

        private static List<Vector3> BuildTheftFloorRoute(
            Vector3 start,
            Vector3 destination)
        {
            // Nearby contacts in the same vertical shopping aisle should not
            // be forced down to the cross-store main aisle first. Cross-aisle
            // travel still uses the main aisle so shelving remains avoided.
            return Mathf.Abs(start.x - destination.x) <=
                   LocalTheftAisleHorizontalSpan
                ? BuildDirectCardinalRoute(start, destination)
                : BuildAisleRoute(start, destination);
        }

        private static void AppendRoute(
            List<Vector3> destination,
            IReadOnlyList<Vector3> points)
        {
            for (var index = 0; index < points.Count; index++)
            {
                AppendRoutePoint(destination, points[index]);
            }
        }

        private static void AppendRoutePoint(
            List<Vector3> route,
            Vector3 point)
        {
            if (route.Count == 0 ||
                Vector3.Distance(route[^1], point) > 0.02f)
            {
                route.Add(point);
            }
        }

        private static List<Vector3> BuildScene1NoGoSafeRoute(
            Vector3 start,
            IReadOnlyList<Vector3> authoredRoute)
        {
            var safeRoute = new List<Vector3>();
            var current = start;
            for (var index = 0; index < authoredRoute.Count; index++)
            {
                var destination = authoredRoute[index];
                if (SceneNoGoMap.IsSegmentClear(
                        current,
                        destination,
                        Vector2.zero,
                        ThiefBarrierClearance))
                {
                    AppendRoutePoint(safeRoute, destination);
                    current = destination;
                    continue;
                }

                // The checkout barrier's long lower edge ends left of
                // Queue.2. Align with Queue.2 while remaining on the current
                // side, pass the open end, then continue on the destination
                // side. This preserves the requested destination without
                // ever stepping through the rail art.
                var bypassOnCurrentSide = new Vector3(
                    QueueLeftX,
                    current.y,
                    current.z);
                var bypassOnDestinationSide = new Vector3(
                    QueueLeftX,
                    destination.y,
                    destination.z);
                if (!SceneNoGoMap.IsSegmentClear(
                        current,
                        bypassOnCurrentSide,
                        Vector2.zero,
                        ThiefBarrierClearance) ||
                    !SceneNoGoMap.IsSegmentClear(
                        bypassOnCurrentSide,
                        bypassOnDestinationSide,
                        Vector2.zero,
                        ThiefBarrierClearance) ||
                    !SceneNoGoMap.IsSegmentClear(
                        bypassOnDestinationSide,
                        destination,
                        Vector2.zero,
                        ThiefBarrierClearance))
                {
                    // A hard geometry rule is safer than silently restoring
                    // an illegal straight segment. The regression gate keeps
                    // every authored theft route out of this branch.
                    break;
                }

                AppendRoutePoint(safeRoute, bypassOnCurrentSide);
                AppendRoutePoint(safeRoute, bypassOnDestinationSide);
                AppendRoutePoint(safeRoute, destination);
                current = destination;
            }
            return safeRoute;
        }

        private static List<Vector3> BuildSafeShortAbortRoute(
            Vector3 start,
            Vector3 desiredDestination,
            out Vector3 safeDestination)
        {
            var authoredRoute = BuildDirectCardinalRoute(
                start,
                desiredDestination);
            if (authoredRoute.Count == 0 &&
                Vector3.Distance(start, desiredDestination) > 0.001f)
            {
                authoredRoute.Add(desiredDestination);
            }

            var safeRoute = new List<Vector3>();
            var current = start;
            for (var index = 0; index < authoredRoute.Count; index++)
            {
                var point = authoredRoute[index];
                if (SceneNoGoMap.IsSegmentClear(
                        current,
                        point,
                        Vector2.zero,
                        ThiefBarrierClearance))
                {
                    AppendRoutePoint(safeRoute, point);
                    current = point;
                    continue;
                }

                var clipped = FurthestClearPointBeforeScene1NoGo(
                    current,
                    point);
                if (Vector3.Distance(current, clipped) > 0.01f)
                {
                    AppendRoutePoint(safeRoute, clipped);
                    current = clipped;
                }
                break;
            }

            safeDestination = safeRoute.Count > 0
                ? safeRoute[^1]
                : start;
            return safeRoute;
        }

        private static Vector3 FurthestClearPointBeforeScene1NoGo(
            Vector3 start,
            Vector3 blockedDestination)
        {
            var low = 0f;
            var high = 1f;
            for (var iteration = 0; iteration < 24; iteration++)
            {
                var middle = (low + high) * 0.5f;
                var candidate = Vector3.Lerp(
                    start,
                    blockedDestination,
                    middle);
                if (SceneNoGoMap.IsSegmentClear(
                        start,
                        candidate,
                        Vector2.zero,
                        ThiefBarrierClearance))
                {
                    low = middle;
                }
                else
                {
                    high = middle;
                }
            }

            var segmentDistance = Vector3.Distance(
                start,
                blockedDestination);
            var safetyFraction = segmentDistance > 0.0001f
                ? Mathf.Min(low, 0.01f / segmentDistance)
                : 0f;
            return Vector3.Lerp(
                start,
                blockedDestination,
                Mathf.Max(0f, low - safetyFraction));
        }

        private static CheckoutRouteStage CheckoutStageFor(
            TutorialGeometryPerson person)
        {
            if (person == null)
            {
                return CheckoutRouteStage.None;
            }

            var position = person.transform.position;
            if (Vector3.Distance(position, CheckoutRegister) < 0.18f ||
                Vector3.Distance(position, CheckoutRegister2) < 0.18f)
            {
                return CheckoutRouteStage.Register;
            }
            if (Vector3.Distance(position, QueueSpot1) < 0.18f)
            {
                return CheckoutRouteStage.Queue1;
            }
            if (Vector3.Distance(position, QueueSpot2) < 0.18f)
            {
                return CheckoutRouteStage.Queue2;
            }
            if (Vector3.Distance(position, QueueSpot3) < 0.18f)
            {
                return CheckoutRouteStage.Queue3;
            }
            return Vector3.Distance(position, QueueSpot4) < 0.18f
                ? CheckoutRouteStage.Queue4
                : CheckoutRouteStage.None;
        }

        private CheckoutRouteStage ResolveTheftCheckoutStage(
            TargetSlot target,
            CheckoutRouteStage positionalStage)
        {
            if (target?.Index != 2)
            {
                return positionalStage;
            }

            return ResolveTarget3TheftCheckoutStage(
                positionalStage,
                _target3Spawned,
                _target3Advanced,
                _target3CheckoutStarted,
                _target3ExitStarted);
        }

        private static CheckoutRouteStage ResolveTarget3TheftCheckoutStage(
            CheckoutRouteStage positionalStage,
            bool joinedQueue,
            bool advancedToFront,
            bool checkoutStarted,
            bool exitStarted)
        {
            if (!joinedQueue || exitStarted)
            {
                return positionalStage;
            }
            if (checkoutStarted)
            {
                return CheckoutRouteStage.Register;
            }
            return advancedToFront
                ? CheckoutRouteStage.Queue1
                : CheckoutRouteStage.Queue2;
        }

        public static PrototypeSceneRouteMap DescribeRouteMap() =>
            SceneRouteMap;

        private static PrototypeSceneRouteMap CreateRouteMap()
        {
            PrototypeNamedRoute Patrol(
                string name,
                string actorId,
                float spawnTime,
                float speed,
                params PrototypeRoutePoint[] points) =>
                new(
                    name,
                    actorId,
                    PrototypeRouteRole.Ambient,
                    spawnTime,
                    speed,
                    "收起",
                    "Loop；停下時使用 directional idle anchor",
                    points);

            return new PrototypeSceneRouteMap(
                "scene-1",
                "Scene 1 — Supermarket",
                "Floor uses local cardinal travel or MainAisleY; queue and " +
                "checkout use the shoppers' authored corridor.",
                new[]
                {
                    Patrol(
                        "ambient.produce",
                        "npc-12",
                        0f,
                        0.42f,
                        new("Produce.South", new Vector3(-5.35f, 0.75f, 0f)),
                        new("Produce.Middle", new Vector3(-5.35f, 1.55f, 0f)),
                        new("Produce.North", new Vector3(-5.35f, 2.4f, 0f))),
                    Patrol(
                        "ambient.bakery",
                        "npc-13",
                        0f,
                        0.38f,
                        new("Bakery.South", new Vector3(5.4f, 1.45f, 0f)),
                        new("Bakery.Middle", new Vector3(5.4f, 2f, 0f)),
                        new("Bakery.North", new Vector3(5.4f, 2.55f, 0f))),
                    Patrol(
                        "ambient.wall-fridge",
                        "npc-14",
                        18f,
                        0.35f,
                        new("WallFridge.South", new Vector3(-1.75f, -0.35f, 0f)),
                        new("WallFridge.Middle", new Vector3(-1.75f, 0.9f, 0f)),
                        new("WallFridge.North", new Vector3(-1.75f, 2.15f, 0f))),
                    Patrol(
                        "ambient.centre-left",
                        "npc-15",
                        40f,
                        0.4f,
                        new("CentreLeft.South", new Vector3(2.35f, -0.25f, 0f)),
                        new("CentreLeft.Middle", new Vector3(2.35f, 0.95f, 0f)),
                        new("CentreLeft.North", new Vector3(2.35f, 2.15f, 0f))),
                    Patrol(
                        "ambient.fridge-centre",
                        "npc-07",
                        64f,
                        0.5f,
                        new("FridgeCentre.South", new Vector3(4.65f, -0.35f, 0f)),
                        new("FridgeCentre.Middle", new Vector3(4.65f, 0.9f, 0f)),
                        new("FridgeCentre.North", new Vector3(4.65f, 2.2f, 0f))),
                    Patrol(
                        "ambient.jacket-shelf",
                        "npc-25-jacket",
                        88f,
                        0.44f,
                        new("JacketShelf.South", new Vector3(-2.8f, -0.35f, 0f)),
                        new("JacketShelf.Middle", new Vector3(-2.8f, 0.9f, 0f)),
                        new("JacketShelf.North", new Vector3(-2.8f, 2.15f, 0f))),
                    new PrototypeNamedRoute(
                        "queue.checkout-corridor",
                        "Queue / thief-03",
                        PrototypeRouteRole.Queue,
                        0f,
                        1.4f,
                        "依角色狀態",
                        "Queue3 → Queue2 → Queue1；由 barrier opening 進 checkout corridor",
                        new("Queue.Entry", CheckoutQueueEntry),
                        new("Queue.3", QueueSpot3),
                        new("Queue.2", QueueSpot2),
                        new("Queue.1", QueueSpot1),
                        new("Checkout.CorridorTurn", new Vector3(QueueLeftX, CheckoutCorridorY, 0f)),
                        new("Checkout.RegisterTurn", new Vector3(CheckoutRegister.x, CheckoutCorridorY, 0f)),
                        new("Checkout.Register", CheckoutRegister)),
                    new PrototypeNamedRoute(
                        "thief.target3-checkout-approach",
                        "thief-03 → target 3",
                        PrototypeRouteRole.Thief,
                        Target3OpportunityStart,
                        ApproachSpeed,
                        "偷竊中",
                        "Always go to Queue 2, then CorridorTurn; move left past Target 3 X before aligning Y",
                        new("Queue.2", QueueSpot2),
                        new("Checkout.CorridorTurn", new Vector3(QueueLeftX, CheckoutCorridorY, 0f)),
                        new("Target3.ContactCorridorTurn", new Vector3(Target3CheckoutContact.x, CheckoutCorridorY, 0f)),
                        new("Target3.LeftContact", Target3CheckoutContact)),
                    new PrototypeNamedRoute(
                        "store.entry-to-target3-shelf",
                        "target / ambient",
                        PrototypeRouteRole.Target,
                        0f,
                        0.85f,
                        "依角色狀態",
                        "Entrance gates preserve their authored waits",
                        new("Entrance.Outside", EntranceSpawn),
                        new("Entrance.BetweenGates", new Vector3(EntranceLaneX, EntranceBetweenGatesY, 0f)),
                        new("Entrance.InsideGate", new Vector3(EntranceLaneX, GateInsideY, 0f)),
                        new("Entrance.MainAisle", new Vector3(EntranceLaneX, MainAisleY, 0f)),
                        new("Target3.ShelfTurn", new Vector3(Target3ShelfStop.x, MainAisleY, 0f)),
                        new("Target3.Shelf", Target3ShelfStop)),
                    new PrototypeNamedRoute(
                        "target3.fruit-to-checkout",
                        "target-3",
                        PrototypeRouteRole.Target,
                        Target3JoinQueue,
                        1.1f,
                        "依劇情階段",
                        "FruitStop goes directly to Queue 2; it does not use Queue.Entry or Queue 3",
                        new("Target3.FruitStop", Target3FruitStop),
                        new("Target3.FruitMainAisle", new Vector3(Target3FruitStop.x, MainAisleY, 0f)),
                        new("Target3.Queue2Approach", new Vector3(QueueSpot2.x, MainAisleY, 0f)),
                        new("Queue.2", QueueSpot2),
                        new("Queue.1", QueueSpot1),
                        new("Checkout.CorridorTurn", new Vector3(QueueLeftX, CheckoutCorridorY, 0f)),
                        new("Checkout.RegisterTurn", new Vector3(CheckoutRegister.x, CheckoutCorridorY, 0f)),
                        new("Checkout.Register", CheckoutRegister)),
                    new PrototypeNamedRoute(
                        "store.checkout-to-exit",
                        "target / ambient",
                        PrototypeRouteRole.Target,
                        0f,
                        0.85f,
                        "依角色狀態",
                        "Continue along checkout corridor and use the left exit gate",
                        new("Checkout.Register", CheckoutRegister),
                        new("Exit.CorridorDrop", new Vector3(CheckoutRegister.x, CheckoutCorridorY, 0f)),
                        new("Exit.CorridorLeft", new Vector3(ExitLaneX, CheckoutCorridorY, 0f)),
                        new("Exit.GateWait", new Vector3(ExitLaneX, ExitGateWaitY, 0f)),
                        new("Exit.Outside", StoreExit))
                },
                new[]
                {
                    new PrototypeRouteZone(
                        "CheckoutBarrier.BottomRail",
                        CheckoutBarrierBottomRailBounds)
                });
        }

        public static bool ValidateTheftRoutePolicy(out string failure)
        {
            if (ThiefStart.x >= EntranceLaneX ||
                EntranceLaneX - ThiefStart.x < PersonalSpaceDiameter)
            {
                failure =
                    "The thief start must stay left of the entrance lane " +
                    "with enough personal-space clearance for incoming NPCs.";
                return false;
            }

            var barrierCrossingStart =
                new Vector3(-3f, -2.65f, 0f);
            var barrierCrossingDestination =
                new Vector3(-3f, MainAisleY, 0f);
            var barrierSafeRoute = BuildTheftApproachRoute(
                barrierCrossingStart,
                barrierCrossingDestination,
                CheckoutRouteStage.None);
            if (SceneNoGoMap.IsSegmentClear(
                    barrierCrossingStart,
                    barrierCrossingDestination,
                    Vector2.zero,
                    ThiefBarrierClearance))
            {
                failure =
                    "The Scene 1 checkout barrier bottom-rail No-go zone " +
                    "does not block a direct crossing.";
                return false;
            }
            if (barrierSafeRoute.Count == 0 ||
                Vector3.Distance(
                    barrierSafeRoute[^1],
                    barrierCrossingDestination) > 0.03f)
            {
                failure =
                    "The Scene 1 checkout barrier detour does not reach " +
                    "the original destination.";
                return false;
            }
            if (!Scene1ThiefRouteClearsNoGo(
                    barrierCrossingStart,
                    barrierSafeRoute))
            {
                failure =
                    "The Scene 1 checkout barrier detour still intersects " +
                    "the bottom-rail No-go zone.";
                return false;
            }


            var abortStart = new Vector3(-3f, -1.6f, 0f);
            var abortTarget = new Vector3(-3f, -0.9f, 0f);
            var rawAbortDestination =
                TheftAttemptPositioning.ShortAbortDestination(
                    abortStart,
                    abortTarget);
            var safeAbortRoute = BuildSafeShortAbortRoute(
                abortStart,
                rawAbortDestination,
                out var safeAbortDestination);
            if (safeAbortRoute.Count == 0 ||
                Vector3.Distance(
                    safeAbortRoute[^1],
                    safeAbortDestination) > 0.001f ||
                Vector3.Distance(
                    safeAbortDestination,
                    rawAbortDestination) <= 0.01f ||
                !Scene1ThiefRouteClearsNoGo(
                    abortStart,
                    safeAbortRoute))
            {
                failure =
                    "A short Scene 1 abort must finish at a reachable point " +
                    "on the current side of the checkout rail; it may not " +
                    "leave the thief permanently blocked in Retreating.";
                return false;
            }

            var nearbyStart = new Vector3(5.15f, -0.72f, 0f);
            var nearbyContact = new Vector3(5.37f, -0.55f, 0f);
            var nearbyRoute = BuildTheftApproachRoute(
                nearbyStart,
                nearbyContact,
                CheckoutRouteStage.None);
            if (nearbyRoute.Count == 0 ||
                Mathf.Abs(nearbyRoute[0].y - MainAisleY) < 0.03f ||
                RouteLength(nearbyStart, nearbyRoute) > 0.5f)
            {
                failure =
                    "A nearby Target 1 approach still detours through the fixed main aisle.";
                return false;
            }

            var queueStart = new Vector3(5.15f, -0.72f, 0f);
            var queueContact = QueueSpot1 + new Vector3(-0.52f, 0f, 0f);
            var queueRoute = BuildTheftApproachRoute(
                queueStart,
                queueContact,
                CheckoutRouteStage.Queue1);
            if (!RouteContains(queueRoute, QueueSpot3) ||
                !RouteContains(queueRoute, QueueSpot2) ||
                !RouteContains(queueRoute, QueueSpot1) ||
                !RouteVisitsInOrder(
                    queueRoute,
                    QueueSpot3,
                    QueueSpot2,
                    QueueSpot1) ||
                !RouteIsCardinal(queueStart, queueRoute))
            {
                failure =
                    "A queue theft does not enter through the shoppers' Queue 3 -> Queue 2 -> Queue 1 route.";
                return false;
            }

            var checkoutContact =
                CheckoutRegister + new Vector3(-0.48f, 0f, 0f);
            var checkoutRoute = BuildTheftApproachRoute(
                queueStart,
                checkoutContact,
                CheckoutRouteStage.Register);
            var corridorTurn =
                new Vector3(QueueLeftX, CheckoutCorridorY, 0f);
            if (!RouteVisitsInOrder(
                    checkoutRoute,
                    QueueSpot3,
                    QueueSpot2,
                    QueueSpot1,
                    corridorTurn,
                    CheckoutRegister,
                    checkoutContact) ||
                !RouteIsCardinal(queueStart, checkoutRoute))
            {
                failure =
                    "A checkout theft does not continue from the queue through the authored checkout corridor.";
                return false;
            }

            var target3LeftStart = new Vector3(-4.5f, -0.72f, 0f);
            var target3Contact = CheckoutRegister +
                                 new Vector3(
                                     -Target3CheckoutContactOffset,
                                     0f,
                                     0f);
            var target3ContactTurn = new Vector3(
                target3Contact.x,
                CheckoutCorridorY,
                0f);
            var target3Route = BuildTheftApproachRoute(
                target3LeftStart,
                target3Contact,
                CheckoutRouteStage.Register,
                true);
            var target3RightStart = ThiefStart;
            var target3RightRoute = BuildTheftApproachRoute(
                target3RightStart,
                target3Contact,
                CheckoutRouteStage.Register,
                true);
            if (!Target3TheftRouteMatchesPolicy(
                    target3LeftStart,
                    target3Route,
                    target3ContactTurn,
                    target3Contact) ||
                !Target3TheftRouteMatchesPolicy(
                    target3RightStart,
                    target3RightRoute,
                    target3ContactTurn,
                    target3Contact))
            {
                failure =
                    "Target 3 theft does not always use Queue 2 -> " +
                    "CorridorTurn -> left contact X -> contact Y.";
                return false;
            }

            var target3NpcQueueRoute =
                BuildTarget3QueueRoute(Target3FruitStop);
            if (!RouteVisitsInOrder(
                    target3NpcQueueRoute,
                    Target3Waiting) ||
                RouteContains(target3NpcQueueRoute, CheckoutQueueEntry) ||
                RouteContains(target3NpcQueueRoute, QueueSpot3) ||
                !RouteIsCardinal(Target3FruitStop, target3NpcQueueRoute))
            {
                failure =
                    "Target 3 does not move directly from FruitStop to " +
                    "Queue 2 without joining through Queue.Entry / Queue 3.";
                return false;
            }

            if (ResolveTarget3TheftCheckoutStage(
                    CheckoutRouteStage.None,
                    true,
                    true,
                    true,
                    false) != CheckoutRouteStage.Register ||
                ResolveTarget3TheftCheckoutStage(
                    CheckoutRouteStage.None,
                    true,
                    true,
                    false,
                    false) != CheckoutRouteStage.Queue1 ||
                ResolveTarget3TheftCheckoutStage(
                    CheckoutRouteStage.None,
                    true,
                    false,
                    false,
                    false) != CheckoutRouteStage.Queue2)
            {
                failure =
                    "Target 3 loses the authored queue route while moving " +
                    "between its named queue and checkout anchors.";
                return false;
            }

            var retreatRoute = BuildTheftRetreatRoute(
                checkoutContact,
                nearbyStart,
                CheckoutRouteStage.Register);
            if (!RouteVisitsInOrder(
                    retreatRoute,
                    CheckoutRegister,
                    corridorTurn,
                    QueueSpot1,
                    QueueSpot2,
                    QueueSpot3,
                    CheckoutQueueEntry) ||
                !RouteIsCardinal(checkoutContact, retreatRoute))
            {
                failure =
                    "A checkout retreat does not reverse through the queue exit.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        public static bool ValidateCaughtRetryPolicy(out string failure)
        {
            if (CaughtRetryReady(0.999f) ||
                !CaughtRetryReady(1f))
            {
                failure =
                    "Caught must preserve the angry reaction for one second, then open Retry Level.";
                return false;
            }

            if (ShouldCompleteAfterRetreat(0) ||
                ShouldCompleteAfterRetreat(1) ||
                ShouldCompleteAfterRetreat(2) ||
                !ShouldCompleteAfterRetreat(3))
            {
                failure =
                    "Only all three secured opportunities may complete Scene 1 early after retreat.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        public static bool ValidateTheftActionAvailabilityPolicy(
            out string failure)
        {
            foreach (TargetState state in System.Enum.GetValues(
                         typeof(TargetState)))
            {
                if (!CanOfferTheftAction(state, true, true))
                {
                    failure =
                        $"A visible {state} shopper lost the STEAL action " +
                        "during an otherwise selectable phase.";
                    return false;
                }
            }

            if (CanOfferTheftAction(TargetState.Alert, false, true) ||
                CanOfferTheftAction(TargetState.Alert, true, false))
            {
                failure =
                    "STEAL must remain unavailable only without a visible " +
                    "shopper or while interaction is locked.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        public static bool ValidatePostTheftTargetContinuationPolicy(
            out string failure)
        {
            for (var targetIndex = 0; targetIndex < 3; targetIndex++)
            {
                var continuation = ResolvePostTheftTargetContinuation(
                    targetIndex);
                if (continuation.StopCurrentMover ||
                    continuation.ReplaceCurrentAnimation)
                {
                    failure =
                        $"Target {targetIndex + 1} replaces its current " +
                        "movement or animation after a successful theft.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        public static bool ValidateTarget1MissingPhoneExitSequencePolicy(
            out string failure)
        {
            if (!ValidateTarget1CheckoutFrames(
                    Target1FindingPhoneResourceRoot,
                    "finding_phone_action",
                    Target1FindingPhoneFrameCount,
                    out failure) ||
                !ValidateTarget1CheckoutFrames(
                    Target1WalkingUnhappyStartResourceRoot,
                    "walk_unhappy_start",
                    Target1WalkingUnhappyStartFrameCount,
                    out failure) ||
                !ValidateTarget1CheckoutFrames(
                    Target1WalkingUnhappyLoopResourceRoot,
                    "walk_unhappy_loop",
                    Target1WalkingUnhappyLoopFrameCount,
                    out failure) ||
                !ValidateTarget1CheckoutFrames(
                    Target1WalkingUnhappySouthLoopResourceRoot,
                    "walk_unhappy_loop",
                    Target1WalkingUnhappySouthLoopFrameCount,
                    out failure) ||
                !ValidateTarget1CheckoutFrames(
                    Target1WalkingUnhappySouthHoldResourceRoot,
                    "walk_unhappy_hold",
                    Target1WalkingUnhappySouthHoldFrameCount,
                    out failure))
            {
                return false;
            }

            const float testStart = 10f;
            if (Target1FindingPhoneComplete(
                    testStart + Target1FindingPhoneDuration - 0.001f,
                    testStart) ||
                !Target1FindingPhoneComplete(
                    testStart + Target1FindingPhoneDuration,
                    testStart))
            {
                failure =
                    "Target 1 must finish all finding-phone frames before leaving.";
                return false;
            }

            if (Target1WalkingUnhappyStartComplete(
                    testStart + Target1WalkingUnhappyStartDuration - 0.001f,
                    testStart) ||
                !Target1WalkingUnhappyStartComplete(
                    testStart + Target1WalkingUnhappyStartDuration,
                    testStart))
            {
                failure =
                    "Target 1's unhappy Start phase does not hand off to Loop at its exact boundary.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateTarget1CheckoutFrames(
            string resourcePath,
            string expectedPrefix,
            int expectedCount,
            out string failure)
        {
            var textures = Resources.LoadAll<Texture2D>(resourcePath);
            Array.Sort(
                textures,
                (left, right) =>
                    string.CompareOrdinal(left.name, right.name));
            if (textures.Length != expectedCount)
            {
                failure =
                    $"Resources/{resourcePath} has {textures.Length} frames; " +
                    $"expected {expectedCount}.";
                return false;
            }

            for (var index = 0; index < textures.Length; index++)
            {
                var texture = textures[index];
                var expectedName = $"{expectedPrefix}_{index:00}";
                if (texture.name != expectedName ||
                    texture.width != (int)RuntimeFrameSize ||
                    texture.height != (int)RuntimeFrameSize)
                {
                    failure =
                        $"Resources/{resourcePath} frame {index} is " +
                        $"{texture.name} ({texture.width}x{texture.height}); " +
                        $"expected {expectedName} (160x160).";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static PostTheftTargetContinuation
            ResolvePostTheftTargetContinuation(int _) =>
            new(
                stopCurrentMover: false,
                replaceCurrentAnimation: false);

        private static bool Target1FindingPhoneComplete(
            float sceneElapsed,
            float reactionStartedAt)
        {
            return reactionStartedAt >= 0f &&
                   sceneElapsed >=
                   reactionStartedAt + Target1FindingPhoneDuration;
        }

        private static bool Target1WalkingUnhappyStartComplete(
            float sceneElapsed,
            float unhappyExitStartedAt)
        {
            return unhappyExitStartedAt >= 0f &&
                   sceneElapsed >=
                   unhappyExitStartedAt +
                   Target1WalkingUnhappyStartDuration;
        }

        private static bool CaughtRetryReady(float elapsed)
        {
            return elapsed >= CaughtReactionDuration;
        }

        private static bool ShouldCompleteAfterRetreat(int securedCount)
        {
            return securedCount >= 3;
        }

        private static bool RouteContains(
            IReadOnlyList<Vector3> route,
            Vector3 expected)
        {
            for (var index = 0; index < route.Count; index++)
            {
                if (Vector3.Distance(route[index], expected) < 0.03f)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool RouteVisitsInOrder(
            IReadOnlyList<Vector3> route,
            params Vector3[] expected)
        {
            var routeIndex = 0;
            for (var expectedIndex = 0;
                 expectedIndex < expected.Length;
                 expectedIndex++)
            {
                var found = false;
                while (routeIndex < route.Count)
                {
                    if (Vector3.Distance(
                            route[routeIndex++],
                            expected[expectedIndex]) < 0.03f)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool RouteIsCardinal(
            Vector3 start,
            IReadOnlyList<Vector3> route)
        {
            var current = start;
            for (var index = 0; index < route.Count; index++)
            {
                var delta = route[index] - current;
                if (Mathf.Abs(delta.x) > 0.03f &&
                    Mathf.Abs(delta.y) > 0.03f)
                {
                    return false;
                }

                current = route[index];
            }

            return true;
        }

        private static bool Scene1ThiefRouteClearsNoGo(
            Vector3 start,
            IReadOnlyList<Vector3> route)
        {
            var current = start;
            for (var index = 0; index < route.Count; index++)
            {
                if (!SceneNoGoMap.IsSegmentClear(
                        current,
                        route[index],
                        Vector2.zero,
                        ThiefBarrierClearance))
                {
                    return false;
                }
                current = route[index];
            }
            return true;
        }

        private static List<Vector3> BuildStoreEntryRoute(Vector3 destination)
        {
            return new List<Vector3>
            {
                new(EntranceLaneX, EntranceBetweenGatesY, 0f),
                new(EntranceLaneX, GateInsideY, 0f),
                new(EntranceLaneX, MainAisleY, 0f),
                new(destination.x, MainAisleY, 0f),
                destination
            };
        }

        private static List<Vector3> BuildTarget3FruitRoute(Vector3 start)
        {
            var route = BuildAisleRoute(start, Target3FruitApproach);
            route.Add(Target3FruitStop);
            return route;
        }

        private static List<Vector3> BuildTarget3QueueRoute(Vector3 start)
        {
            return BuildAisleRoute(start, Target3Waiting);
        }

        private static List<Vector3> BuildCheckoutQueueJoinRoute(
            Vector3 start,
            Vector3 queuePosition)
        {
            // Enter above the right queue column, then advance only as far as
            // the assigned spot. This avoids making every arriving shopper
            // walk down to spot 4, reverse to spot 3, then double back again.
            var route = BuildAisleRoute(
                start,
                new Vector3(QueueApproachX, MainAisleY, 0f));
            route.Add(QueueSpot3);

            if (Vector3.Distance(queuePosition, QueueSpot3) < 0.03f)
            {
                return route;
            }

            if (Vector3.Distance(queuePosition, QueueSpot4) < 0.03f)
            {
                route.Add(QueueSpot4);
                return route;
            }

            route.Add(QueueSpot2);
            if (Vector3.Distance(queuePosition, QueueSpot1) < 0.03f)
            {
                route.Add(QueueSpot1);
            }

            return route;
        }

        private static List<Vector3> BuildQueueToCheckoutRoute(Vector3 start)
        {
            // At the front of the queue, turn down through the barrier opening
            // before moving left along the checkout corridor.
            var route = new List<Vector3>();
            var current = start;
            var queueTurn = QueueSpot1;
            if (Vector3.Distance(current, queueTurn) > 0.03f)
            {
                if (Mathf.Abs(current.x - queueTurn.x) > 0.03f)
                {
                    current = new Vector3(
                        queueTurn.x,
                        current.y,
                        0f);
                    route.Add(current);
                }

                if (Mathf.Abs(current.y - queueTurn.y) > 0.03f)
                {
                    current = queueTurn;
                    route.Add(current);
                }
            }

            var corridorTurn =
                new Vector3(QueueLeftX, CheckoutCorridorY, 0f);
            if (Vector3.Distance(current, corridorTurn) > 0.03f)
            {
                route.Add(corridorTurn);
                current = corridorTurn;
            }

            var registerTurn =
                new Vector3(CheckoutRegister.x, CheckoutCorridorY, 0f);
            if (Vector3.Distance(current, registerTurn) > 0.03f)
            {
                route.Add(registerTurn);
            }

            if (Vector3.Distance(registerTurn, CheckoutRegister) > 0.03f)
            {
                route.Add(CheckoutRegister);
            }
            return route;
        }

        private static List<Vector3> BuildTarget3ThiefCheckoutRoute(
            Vector3 start,
            Vector3 contact)
        {
            // Target 3 does not follow the shopper queue. From any current
            // thief position, first converge on Queue 2, then take the direct
            // vertical lane to the checkout corridor. Move left to a contact
            // X slightly beyond the register before moving up to target Y.
            var route = BuildAisleRoute(start, QueueSpot2);

            var corridorTurn =
                new Vector3(QueueLeftX, CheckoutCorridorY, 0f);
            AppendRoutePoint(route, corridorTurn);
            AppendRoutePoint(
                route,
                new Vector3(contact.x, CheckoutCorridorY, 0f));
            AppendRoutePoint(route, contact);
            return route;
        }

        private static bool Target3TheftRouteMatchesPolicy(
            Vector3 start,
            IReadOnlyList<Vector3> route,
            Vector3 contactTurn,
            Vector3 contact)
        {
            var corridorTurn =
                new Vector3(QueueLeftX, CheckoutCorridorY, 0f);
            return RouteVisitsInOrder(
                       route,
                       QueueSpot2,
                       corridorTurn,
                       contactTurn,
                       contact) &&
                   !RouteContains(route, CheckoutQueueEntry) &&
                   !RouteContains(route, QueueSpot3) &&
                   !RouteContains(route, QueueSpot1) &&
                   !RouteContains(route, CheckoutRegister) &&
                   RouteIsCardinal(start, route);
        }

        private static List<Vector3> BuildStoreExitRoute(Vector3 start)
        {
            // Continue left from the self-checkout corridor, matching the
            // marked path, then turn down through the left exit gate.
            var route = new List<Vector3>();
            var current = start;
            if (Mathf.Abs(current.y - CheckoutCorridorY) > 0.03f)
            {
                current = new Vector3(
                    current.x,
                    CheckoutCorridorY,
                    0f);
                route.Add(current);
            }

            if (Mathf.Abs(current.x - ExitLaneX) > 0.03f)
            {
                current = new Vector3(
                    ExitLaneX,
                    CheckoutCorridorY,
                    0f);
                route.Add(current);
            }

            route.Add(new Vector3(ExitLaneX, ExitGateWaitY, 0f));
            route.Add(StoreExit);
            return route;
        }

        private static List<Vector3> BuildDirectCardinalRoute(
            Vector3 start,
            Vector3 destination)
        {
            var route = new List<Vector3>();
            var current = start;
            if (Mathf.Abs(current.x - destination.x) > 0.03f)
            {
                current = new Vector3(destination.x, current.y, 0f);
                route.Add(current);
            }

            if (Mathf.Abs(current.y - destination.y) > 0.03f)
            {
                route.Add(destination);
            }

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
            var current = mover.Person.transform.position;
            for (var index = 0; index < points.Count; index++)
            {
                var point = points[index];
                var delta = point - current;
                if (Mathf.Abs(delta.x) > 0.03f && Mathf.Abs(delta.y) > 0.03f)
                {
                    Debug.LogError(
                        $"[Scene1] Non-cardinal route segment for " +
                        $"{mover.Person.name}: {current} -> {point}");
                }

                if (Vector3.Distance(current, point) > 0.02f)
                {
                    mover.Points.Add(point);
                    current = point;
                }
            }
        }

        private void StartStoreExitMover(GeometryMover mover, float speed)
        {
            if (mover?.Person == null)
            {
                return;
            }

            StartMover(
                mover,
                BuildStoreExitRoute(mover.Person.transform.position),
                speed);
            PrepareGatePassage(
                mover,
                mover.Points.Count - 1,
                GatePassageKind.Exit);
        }

        private static void PrepareGatePassage(
            GeometryMover mover,
            int gatePointIndex,
            GatePassageKind gatePassage)
        {
            if (mover == null || mover.Points.Count == 0)
            {
                return;
            }

            mover.GateTriggers.Add(new GateTrigger
            {
                PointIndex = Mathf.Clamp(
                    gatePointIndex,
                    0,
                    mover.Points.Count - 1),
                Passage = gatePassage,
                Triggered = false
            });
        }

        private bool TickMover(GeometryMover mover, float deltaTime = -1f)
        {
            if (!mover.IsMoving)
            {
                return false;
            }

            var step = deltaTime >= 0f ? deltaTime : Time.deltaTime;
            var destination = mover.Points[mover.PointIndex];
            var delta = destination - mover.Person.transform.position;
            GateTrigger gateTrigger = null;
            for (var index = 0; index < mover.GateTriggers.Count; index++)
            {
                var candidate = mover.GateTriggers[index];
                if (!candidate.Triggered &&
                    candidate.PointIndex == mover.PointIndex)
                {
                    gateTrigger = candidate;
                    break;
                }
            }

            if (gateTrigger != null)
            {
                gateTrigger.Triggered = true;
                mover.GateWaitRemaining = RequestGatePassage(
                    gateTrigger.Passage);

                if (delta.sqrMagnitude > 0.0001f)
                {
                    mover.Person.SetFacing(delta, true);
                    if (mover.Person == _thief)
                    {
                        SetThiefMotion(delta, false, true);
                    }
                    else
                    {
                        SetBackgroundNpcMotion(
                            mover.Person,
                            delta,
                            false,
                            true);
                    }
                }
            }

            if (mover.GateWaitRemaining > 0f)
            {
                mover.GateWaitRemaining = Mathf.Max(
                    0f,
                    mover.GateWaitRemaining - step);
                return false;
            }

            if (delta.sqrMagnitude > 0.0001f)
            {
                mover.Person.SetFacing(delta, true);
                if (mover.Person == _thief)
                {
                    SetThiefMotion(delta, true);
                }
                else
                {
                    SetBackgroundNpcMotion(
                        mover.Person,
                        delta,
                        true);
                }
            }

            var nextPosition = PrototypeMovementModule.StepRouteSegment(
                mover.Person.transform.position,
                destination,
                mover.Speed * step);
            if (!CanNpcOccupy(
                    mover.Person,
                    nextPosition,
                    mover.Person == _thief ? _activePerson : null))
            {
                if (mover.Person == _thief)
                {
                    SetThiefMotion(delta, false);
                }
                else
                {
                    SetBackgroundNpcMotion(
                        mover.Person,
                        delta,
                        false);
                }
                return false;
            }

            mover.Person.transform.position = nextPosition;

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
            if (mover.Person == _thief)
            {
                SetThiefMotion(delta, false);
            }
            else
            {
                SetBackgroundNpcMotion(
                    mover.Person,
                    delta,
                    false);
            }
            ApplyTargetArrivalFacing(mover.Person);
            return true;
        }

        private bool CanNpcOccupy(
            TutorialGeometryPerson person,
            Vector3 nextPosition,
            TutorialGeometryPerson ignoredPerson = null)
        {
            if (person == null)
            {
                return false;
            }
            if (person == _thief)
            {
                // The operative follows scene geometry but never waits for,
                // or blocks, another character's personal-space footprint.
                return SceneNoGoMap.IsSegmentClear(
                    person.transform.position,
                    nextPosition,
                    Vector2.zero,
                    ThiefBarrierClearance);
            }

            var currentPosition = person.transform.position;
            foreach (var visual in _backgroundNpcVisuals.Values)
            {
                var other = visual?.Person;
                if (other == null ||
                    other == person ||
                    other == ignoredPerson ||
                    !other.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (PrototypeMovementModule.
                    CanLeaveExistingPersonalSpaceOverlap(
                    currentPosition,
                    nextPosition,
                    other.transform.position,
                    PersonalSpaceDiameter))
                {
                    continue;
                }
                return false;
            }

            return true;
        }

        private void ApplyTargetArrivalFacing(TutorialGeometryPerson person)
        {
            if (IsAtCheckout(person))
            {
                SetCheckoutFacing(person, Vector2.right);
                return;
            }

            if (IsInCheckoutQueue(person))
            {
                SetCheckoutFacing(person, Vector2.left);
                return;
            }

            var target = TargetFor(person);
            if (target == null)
            {
                return;
            }

            Vector2 facing;
            if (target.Index == 0 && !_target1CheckoutStarted)
            {
                facing = Vector2.right;
            }
            else if (target.Index == 1)
            {
                facing = Vector2.left;
            }
            else if (target.Index == 2 && !_target3Spawned)
            {
                facing = Vector2.left;
            }
            else if (target.Index == 2 && !_target3ExitStarted)
            {
                facing = Vector2.up;
            }
            else
            {
                return;
            }

            person.SetFacing(facing, true);
            SetBackgroundNpcMotion(person, facing, false, true);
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
