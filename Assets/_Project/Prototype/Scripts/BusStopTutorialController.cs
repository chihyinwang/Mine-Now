using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class BusStopTutorialController : MonoBehaviour
    {
        private const float ApproachSpeed = 1.4f;
        private const float ReturnSpeed = 2.15f;
        private const float StealDuration = ThiefController.StealDurationSeconds;
        private const float ChatAttentionReturnTime = 1.65f;
        private const float ChatGreetingDuration = 2.25f;
        private const float ReplacementApproachLaneY = -0.85f;
        private const string TutorialTargetReadingResourceRoot =
            "Prototype/Art/TargetTotebag01/ReadingBusInfoWest";
        private const string TutorialTargetBackResourceRoot =
            "Prototype/Art/TargetTotebag01/BackNorth";
        private const string TutorialTargetEastWalkResourceRoot =
            "Prototype/Art/TargetTotebag01/ExitEast";
        private const string ReplacementWaitingResourceRoot =
            "Prototype/Art/TargetTotebag03/WaitingNorth";
        private const string ReplacementNorthWalkResourceRoot =
            "Prototype/Art/TargetTotebag03/MoveNorth";
        private const string ReplacementReadingResourceRoot =
            "Prototype/Art/TargetTotebag03/ReadingBusInfoWest";
        private const string ChatTargetWalkingResourceRoot =
            "Prototype/Art/TargetBackpocket01/WalkingEast/Loop";
        private const string ChatTargetGreetingResourceRoot =
            "Prototype/Art/TargetBackpocket01/GreetingEast/Loop";
        private const string ChatTargetTalkingResourceRoot =
            "Prototype/Art/TargetBackpocket01/TalkingEast/Loop";
        private const string ChatTargetAngryResourceRoot =
            "Prototype/Art/TargetBackpocket01/AngryWest/Action";
        private const string ChatFriendWalkingWestResourceRoot =
            "Prototype/Art/Npc08/WalkingWest/Loop";
        private const string ChatFriendWalkingEastResourceRoot =
            "Prototype/Art/Npc08/WalkingEast/Loop";
        private const string ChatFriendGreetingResourceRoot =
            "Prototype/Art/Npc08/GreetingWest/Loop";
        private const string ChatFriendTalkingResourceRoot =
            "Prototype/Art/Npc08/TalkingWest/Loop";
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
        // Canvas heights compensate for each clip's transparent padding so the
        // median opaque head-to-foot height stays constant across characters.
        private const float TutorialCharacterVisibleHeight = 1.4f;
        private const float TutorialTargetBackCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 114f;
        private const float TutorialTargetReadingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 132f;
        private const float TutorialTargetExitCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 118.5f;
        private const float TutorialTargetExposedPhoneHeight = 0.15f;
        private const int TutorialTargetPhoneSortingOrder = 36;
        private const float ReplacementWaitingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 125f;
        private const float ReplacementWalkingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 126.5f;
        private const float ReplacementReadingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 132f;
        private const float ReplacementExposedPhoneHeight = 0.15f;
        private const int ReplacementPhoneSortingOrder = 36;
        private const float ChatTargetWalkingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 129f;
        private const float ChatTargetGreetingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 132f;
        private const float ChatTargetTalkingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 131f;
        private const float ChatTargetAngryCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 128f;
        private const float ChatFriendWalkingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 110.5f;
        private const float ChatFriendGreetingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 132f;
        private const float ChatFriendTalkingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 132f;
        private const float ChatCharacterFramesPerSecond = 10f;
        private const float ChatTargetAngryFramesPerSecond = 12f;
        private const float ChatTargetPhoneHeight = 0.12f;
        private const int ChatTargetPhoneSortingOrder = 36;
        private const float FinalSuccessPhoneHeight = 0.16f;
        private const float TutorialThiefRoleLabelHeight = 1.92f;
        private const float ThiefIdleSouthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 89f;
        private const float ThiefIdleNorthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 89f;
        private const float ThiefIdleWestCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 87f;
        private const float ThiefIdleEastCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 87f;
        private const float ThiefWalkingSouthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 132f;
        private const float ThiefWalkingNorthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 132f;
        private const float ThiefWalkingWestCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 83f;
        private const float ThiefWalkingEastCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 83f;
        private const float ThiefStealingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 86f;
        private const float RuntimeCharacterAnchorYFromTop = 138f;
        private const float ThiefWalkingFramesPerSecond = 10f;
        private const float ThiefStealingFramesPerSecond = 12f;
        private const float RuntimeFrameSize = 160f;

        private static readonly string[] TutorialTargetReadingFrameNames =
            BuildSequentialFrameNames(40);
        private static readonly string[] TutorialTargetBackFrameNames =
            BuildSequentialFrameNames(1);
        private static readonly string[] TutorialTargetEastWalkFrameNames =
            BuildSequentialFrameNames(10);
        private static readonly string[] ReplacementWaitingFrameNames =
            BuildSequentialFrameNames(1);
        private static readonly string[] ReplacementNorthWalkFrameNames =
            BuildSequentialFrameNames(10);
        private static readonly string[] ReplacementReadingFrameNames =
            BuildSequentialFrameNames(40);
        private static readonly string[] ChatTargetWalkingFrameNames =
            BuildIndexedFrameNames("walk_loop", 10);
        private static readonly string[] ChatTargetGreetingFrameNames =
            BuildIndexedFrameNames("greet_loop", 16);
        private static readonly string[] ChatTargetTalkingFrameNames =
            BuildIndexedFrameNames("talk_loop", 10);
        private static readonly string[] ChatTargetAngryFrameNames =
            BuildIndexedFrameNames("angry_action", 21);
        private static readonly string[] ChatFriendWalkingFrameNames =
            BuildIndexedFrameNames("walk_loop", 10);
        private static readonly string[] ChatFriendGreetingFrameNames =
            BuildIndexedFrameNames("greet_loop", 16);
        private static readonly string[] ChatFriendTalkingFrameNames =
            BuildIndexedFrameNames("talk_loop", 15);
        private static readonly string[] ThiefIdleFrameNames =
            BuildSequentialFrameNames(1);
        private static readonly string[] ThiefWalkingSouthFrameNames =
            BuildIndexedFrameNames("walk_loop", 11);
        private static readonly string[] ThiefWalkingNorthFrameNames =
            BuildIndexedFrameNames("walk_loop", 10);
        private static readonly string[] ThiefWalkingHorizontalFrameNames =
            BuildSequentialFrameNames(10);
        private static readonly string[] ThiefStealingFrameNames =
            BuildSequentialFrameNames(41);

        private static readonly Vector2 SignDirection = new(-1f, 0.15f);
        private static readonly Vector2 TutorialTargetPhoneOffsetPixels =
            new(-2f, 2f);
        private static readonly Vector2 ChatTargetPhoneOffsetPixels =
            new(-4f, 0f);
        private static readonly Vector3 SignTargetPosition = new(4.55f, 1.08f, 0f);
        private static readonly Vector3 SignTargetExitPosition = new(8.9f, 0.95f, 0f);
        private static readonly Vector3 ReplacementWaitingPosition = new(4.55f, -1.25f, 0f);
        private static readonly Vector3 ThiefStartPosition = new(0.15f, -2.35f, 0f);
        private static readonly Vector3 ChatTargetStart = new(-0.25f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendStart = new(5.25f, -1.05f, 0f);
        private static readonly Vector3 ChatTargetPosition = new(1.65f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendPosition = new(2.78f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendExit = new(6.5f, -1.05f, 0f);
        private static readonly Vector3 FinalAlertPosition = new(-3.65f, 0.35f, 0f);
        private static readonly Vector3 FinalNoPhonePosition = new(-0.75f, 0.35f, 0f);
        private static readonly Vector3 FinalSuccessPosition = new(2.35f, 0.35f, 0f);
        private static readonly Vector3 FinalConversationPartnerPosition = new(3.55f, 0.35f, 0f);

        private enum TutorialBeat
        {
            Inactive,
            AwaitSignSelection,
            AttentionDemoNarrowing,
            AttentionDemoExpanding,
            SwapAtBusStop,
            AwaitReplacementSelection,
            AwaitReplacementSend,
            ReplacementApproach,
            ReplacementSteal,
            ChatEntrance,
            ChatGreeting,
            AwaitChatSelection,
            AwaitChatSend,
            ChatApproach,
            ChatSteal,
            ChatWithdrawal,
            AbortFailed,
            FinalTestSelection,
            FinalTestApproach,
            FinalTestSteal,
            AwaitContinue
        }

        private enum ThiefCardinalDirection
        {
            South,
            North,
            West,
            East
        }

        private TutorialGeometryPerson _signTarget;
        private TutorialGeometryPerson _replacement;
        private TutorialGeometryPerson _chatTarget;
        private TutorialGeometryPerson _chatFriend;
        private TutorialGeometryPerson _thief;
        private PrototypeHUD _hud;
        private BusStopTutorialAudio _audio;
        private TutorialGeometryPerson _selectionTarget;
        private TutorialGeometryPerson _selectedTarget;
        private TutorialBeat _beat;
        private AttemptPhase _phase;
        private Action _continueAction;
        private float _beatElapsed;
        private float _stealElapsed;
        private float _chatAttemptElapsed;
        private bool _attemptIsChat;
        private bool _chatEnding;
        private bool _chatFriendLeaving;
        private TutorialGeometryPerson _finalTestTarget;
        private string _debugMomentLabel;
        private Sprite[] _tutorialTargetBackFrames;
        private Sprite[] _tutorialTargetReadingFrames;
        private Sprite[] _tutorialTargetEastWalkFrames;
        private Sprite[] _replacementWaitingFrames;
        private Sprite[] _replacementNorthWalkFrames;
        private Sprite[] _replacementReadingFrames;
        private Sprite[] _chatTargetWalkingFrames;
        private Sprite[] _chatTargetGreetingFrames;
        private Sprite[] _chatTargetTalkingFrames;
        private Sprite[] _chatTargetAngryFrames;
        private Sprite[] _chatFriendWalkingWestFrames;
        private Sprite[] _chatFriendWalkingEastFrames;
        private Sprite[] _chatFriendGreetingFrames;
        private Sprite[] _chatFriendTalkingFrames;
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
        private Vector3[] _chatTargetWalkingPhoneSockets;
        private Vector3[] _chatTargetGreetingPhoneSockets;
        private Vector3[] _chatTargetTalkingPhoneSockets;
        private Vector3[] _finalSuccessPhoneSockets;
        private Vector3[] _chatTargetAngryPhoneSockets;
        private Vector3[] _signTargetBackPhoneSockets;
        private Vector3[] _signTargetReadingPhoneSockets;
        private Vector3[] _replacementWaitingPhoneSockets;
        private Vector3[] _replacementWalkingPhoneSockets;
        private Vector3[] _replacementReadingPhoneSockets;
        private Sprite _tutorialTargetExposedPhone;
        private Sprite _tutorialTargetExposedPhoneHighlight;
        private Sprite _backpocketPhone;
        private Sprite _backpocketPhoneHighlight;
        private ThiefCardinalDirection _thiefDirection;
        private bool _thiefDirectionInitialized;
        private bool _thiefWalking;
        private bool _finalTestPreviewPrepared;

        public void Initialize(Transform root, BusStopTutorialAudio audio)
        {
            _audio = audio;
            if (!ValidateTutorialRules(out var ruleFailure))
            {
                Debug.LogError($"[BusStopTutorial] {ruleFailure}");
            }

            BuildPeople(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<PrototypeHUD>();
            _hud.Initialize(
                canvas,
                Send,
                CancelSelection,
                Abort,
                RestartWithAudio,
                ContinueTutorial);
            _hud.SetInstructionVisible(false);
            var momentDebug =
                canvas.gameObject.AddComponent<PrototypeTutorialMomentDebugPanel>();
            momentDebug.Initialize(
                canvas,
                CurrentDebugMoment,
                SkipToNextMoment,
                RestartTutorialFromDebug);

            Restart();
        }

        private void BuildPeople(Transform root)
        {
            _tutorialTargetBackFrames = LoadTutorialTargetFrames(
                TutorialTargetBackResourceRoot,
                TutorialTargetBackFrameNames,
                "back");
            _tutorialTargetReadingFrames = LoadTutorialTargetFrames(
                TutorialTargetReadingResourceRoot,
                TutorialTargetReadingFrameNames,
                "reading");
            _tutorialTargetEastWalkFrames = LoadTutorialTargetFrames(
                TutorialTargetEastWalkResourceRoot,
                TutorialTargetEastWalkFrameNames,
                "east-walk");
            _replacementWaitingFrames = LoadTutorialTargetFrames(
                ReplacementWaitingResourceRoot,
                ReplacementWaitingFrameNames,
                "target-totebag-03-waiting-north");
            _replacementNorthWalkFrames = LoadTutorialTargetFrames(
                ReplacementNorthWalkResourceRoot,
                ReplacementNorthWalkFrameNames,
                "target-totebag-03-walking-north");
            _replacementReadingFrames = LoadTutorialTargetFrames(
                ReplacementReadingResourceRoot,
                ReplacementReadingFrameNames,
                "target-totebag-03-reading-west");
            _chatTargetWalkingFrames = LoadTutorialTargetFrames(
                ChatTargetWalkingResourceRoot,
                ChatTargetWalkingFrameNames,
                "target-backpocket-01-walking-east");
            _chatTargetGreetingFrames = LoadTutorialTargetFrames(
                ChatTargetGreetingResourceRoot,
                ChatTargetGreetingFrameNames,
                "target-backpocket-01-greeting-east");
            _chatTargetTalkingFrames = LoadTutorialTargetFrames(
                ChatTargetTalkingResourceRoot,
                ChatTargetTalkingFrameNames,
                "target-backpocket-01-talking-east");
            _chatTargetAngryFrames = LoadTutorialTargetFrames(
                ChatTargetAngryResourceRoot,
                ChatTargetAngryFrameNames,
                "target-backpocket-01-angry-west");
            _chatFriendWalkingWestFrames = LoadTutorialTargetFrames(
                ChatFriendWalkingWestResourceRoot,
                ChatFriendWalkingFrameNames,
                "npc-08-walking-west");
            _chatFriendWalkingEastFrames = LoadTutorialTargetFrames(
                ChatFriendWalkingEastResourceRoot,
                ChatFriendWalkingFrameNames,
                "npc-08-walking-east");
            _chatFriendGreetingFrames = LoadTutorialTargetFrames(
                ChatFriendGreetingResourceRoot,
                ChatFriendGreetingFrameNames,
                "npc-08-greeting-west");
            _chatFriendTalkingFrames = LoadTutorialTargetFrames(
                ChatFriendTalkingResourceRoot,
                ChatFriendTalkingFrameNames,
                "npc-08-talking-west");
            _thiefIdleSouthFrames = LoadThiefFrames(
                ThiefIdleSouthResourceRoot,
                ThiefIdleFrameNames,
                "thief-03-idle-south");
            _thiefIdleNorthFrames = LoadThiefFrames(
                ThiefIdleNorthResourceRoot,
                ThiefIdleFrameNames,
                "thief-03-idle-north");
            _thiefIdleWestFrames = LoadThiefFrames(
                ThiefIdleWestResourceRoot,
                ThiefIdleFrameNames,
                "thief-03-idle-west");
            _thiefIdleEastFrames = LoadThiefFrames(
                ThiefIdleEastResourceRoot,
                ThiefIdleFrameNames,
                "thief-03-idle-east");
            _thiefWalkingSouthFrames = LoadThiefFrames(
                ThiefWalkingSouthResourceRoot,
                ThiefWalkingSouthFrameNames,
                "thief-03-walking-south");
            _thiefWalkingNorthFrames = LoadThiefFrames(
                ThiefWalkingNorthResourceRoot,
                ThiefWalkingNorthFrameNames,
                "thief-03-walking-north");
            _thiefWalkingWestFrames = LoadThiefFrames(
                ThiefWalkingWestResourceRoot,
                ThiefWalkingHorizontalFrameNames,
                "thief-03-walking-west");
            _thiefWalkingEastFrames = LoadThiefFrames(
                ThiefWalkingEastResourceRoot,
                ThiefWalkingHorizontalFrameNames,
                "thief-03-walking-east");
            _thiefStealingWestFrames = LoadThiefFrames(
                ThiefStealingWestResourceRoot,
                ThiefStealingFrameNames,
                "thief-03-stealing-west");
            _thiefStealingEastFrames = LoadThiefFrames(
                ThiefStealingEastResourceRoot,
                ThiefStealingFrameNames,
                "thief-03-stealing-east");
            _signTargetBackPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-totebag-01",
                    "idle/north/Idle",
                    TutorialTargetBackFrameNames.Length,
                    TutorialTargetBackCanvasHeight,
                    TutorialTargetExposedPhoneHeight),
                TutorialTargetBackCanvasHeight,
                TutorialTargetPhoneOffsetPixels);
            _signTargetReadingPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-totebag-01",
                    "action/reading-bus-info/west/Loop",
                    TutorialTargetReadingFrameNames.Length,
                    TutorialTargetReadingCanvasHeight,
                    TutorialTargetExposedPhoneHeight),
                TutorialTargetReadingCanvasHeight,
                TutorialTargetPhoneOffsetPixels);
            _replacementWaitingPhoneSockets = LoadCatalogPhoneSockets(
                "target-totebag-03",
                "idle/north/Idle",
                ReplacementWaitingFrameNames.Length,
                ReplacementWaitingCanvasHeight,
                ReplacementExposedPhoneHeight);
            _replacementWalkingPhoneSockets = LoadCatalogPhoneSockets(
                "target-totebag-03",
                "walking/north/Loop",
                ReplacementNorthWalkFrameNames.Length,
                ReplacementWalkingCanvasHeight,
                ReplacementExposedPhoneHeight);
            _replacementReadingPhoneSockets = LoadCatalogPhoneSockets(
                "target-totebag-03",
                "action/reading-bus-info/west/Loop",
                ReplacementReadingFrameNames.Length,
                ReplacementReadingCanvasHeight,
                ReplacementExposedPhoneHeight);
            _chatTargetWalkingPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-backpocket-01",
                    "walking/east/Loop",
                    ChatTargetWalkingFrameNames.Length,
                    ChatTargetWalkingCanvasHeight,
                    ChatTargetPhoneHeight),
                ChatTargetWalkingCanvasHeight,
                ChatTargetPhoneOffsetPixels);
            _chatTargetGreetingPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-backpocket-01",
                    "action/greeting/east/Loop",
                    ChatTargetGreetingFrameNames.Length,
                    ChatTargetGreetingCanvasHeight,
                    ChatTargetPhoneHeight),
                ChatTargetGreetingCanvasHeight,
                ChatTargetPhoneOffsetPixels);
            _chatTargetTalkingPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-backpocket-01",
                    "action/talking/east/Loop",
                    ChatTargetTalkingFrameNames.Length,
                    ChatTargetTalkingCanvasHeight,
                    ChatTargetPhoneHeight),
                ChatTargetTalkingCanvasHeight,
                ChatTargetPhoneOffsetPixels);
            _finalSuccessPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-backpocket-01",
                    "action/talking/east/Loop",
                    ChatTargetTalkingFrameNames.Length,
                    ChatTargetTalkingCanvasHeight,
                    FinalSuccessPhoneHeight),
                ChatTargetTalkingCanvasHeight,
                ChatTargetPhoneOffsetPixels);
            _chatTargetAngryPhoneSockets = OffsetPhoneSockets(
                LoadCatalogPhoneSockets(
                    "target-backpocket-01",
                    "action/angry/west/Action",
                    ChatTargetAngryFrameNames.Length,
                    ChatTargetAngryCanvasHeight,
                    ChatTargetPhoneHeight),
                ChatTargetAngryCanvasHeight,
                ChatTargetPhoneOffsetPixels);
            var halfExposedAssets = PrototypePhoneAssetCatalog.Load(
                PrototypePhoneContext.HalfExposedHighContrastV3);
            _tutorialTargetExposedPhone = halfExposedAssets.Phone;
            _tutorialTargetExposedPhoneHighlight = halfExposedAssets.Highlight;
            _backpocketPhone = halfExposedAssets.Phone;
            _backpocketPhoneHighlight = halfExposedAssets.Highlight;
            _signTarget = CreatePerson(
                root,
                "Sign Reader — Cue Demonstration",
                string.Empty,
                SignTargetPosition,
                new Color(0.18f, 0.68f, 0.92f, 1f),
                false,
                true);
            _signTarget.ConfigureSpriteVisual(
                _tutorialTargetBackFrames,
                1f,
                TutorialTargetBackCanvasHeight,
                Vector3.zero);
            _signTarget.SetFocusVisualBounds(
                new Vector2(0f, TutorialCharacterVisibleHeight * 0.5f),
                new Vector2(0.72f, TutorialCharacterVisibleHeight));
            _signTarget.ConfigurePhoneSprite(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight,
                TutorialTargetExposedPhoneHeight,
                FirstSocketOrZero(_signTargetBackPhoneSockets),
                TutorialTargetPhoneSortingOrder);
            _replacement = CreatePerson(
                root,
                "Queued Person — Success Target",
                string.Empty,
                ReplacementWaitingPosition,
                new Color(0.24f, 0.78f, 0.55f, 1f),
                false,
                true);
            _replacement.ConfigureSpriteVisual(
                _replacementWaitingFrames,
                1f,
                ReplacementWaitingCanvasHeight,
                Vector3.zero);
            _replacement.SetFocusVisualBounds(
                new Vector2(0f, TutorialCharacterVisibleHeight * 0.5f),
                new Vector2(0.7f, TutorialCharacterVisibleHeight));
            _replacement.ConfigurePhoneSprite(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight,
                ReplacementExposedPhoneHeight,
                FirstSocketOrZero(_replacementWaitingPhoneSockets),
                ReplacementPhoneSortingOrder);
            _chatTarget = CreatePerson(
                root,
                "Chat Target — Abort Practice",
                string.Empty,
                ChatTargetStart,
                new Color(0.26f, 0.64f, 0.95f, 1f),
                false,
                true);
            _chatTarget.ConfigureSpriteVisual(
                _chatTargetWalkingFrames,
                ChatCharacterFramesPerSecond,
                ChatTargetWalkingCanvasHeight,
                Vector3.zero);
            _chatTarget.SetFocusVisualBounds(
                new Vector2(0.08f, TutorialCharacterVisibleHeight * 0.5f),
                new Vector2(0.72f, TutorialCharacterVisibleHeight));
            _chatTarget.SetFocusCardSide(PrototypeFocusCardSide.North);
            _chatTarget.ConfigurePhoneSprite(
                _backpocketPhone,
                _backpocketPhoneHighlight,
                ChatTargetPhoneHeight,
                FirstSocketOrZero(_chatTargetWalkingPhoneSockets),
                ChatTargetPhoneSortingOrder);
            _chatFriend = CreatePerson(
                root,
                "Chat Partner",
                string.Empty,
                ChatFriendStart,
                new Color(0.72f, 0.42f, 0.94f, 1f),
                false,
                false);
            _chatFriend.ConfigureSpriteVisual(
                _chatFriendWalkingWestFrames,
                ChatCharacterFramesPerSecond,
                ChatFriendWalkingCanvasHeight,
                Vector3.zero);
            _chatFriend.SetFocusVisualBounds(
                new Vector2(-0.02f, TutorialCharacterVisibleHeight * 0.5f),
                new Vector2(0.65f, TutorialCharacterVisibleHeight));
            _thief = CreatePerson(
                root,
                "Crew Thief",
                "YOUR THIEF",
                ThiefStartPosition,
                new Color(0.94f, 0.26f, 0.28f, 1f),
                false,
                false);
            _thief.ConfigureSpriteVisual(
                _thiefIdleEastFrames,
                1f,
                ThiefIdleEastCanvasHeight,
                Vector3.zero);
            _thief.SetFocusVisualBounds(
                new Vector2(0f, TutorialCharacterVisibleHeight * 0.5f),
                new Vector2(0.62f, TutorialCharacterVisibleHeight));
            _signTarget.SetActionLabelsVisible(false);
            _replacement.SetActionLabelsVisible(false);
            _chatTarget.SetActionLabelsVisible(false);
            _chatFriend.SetActionLabelsVisible(false);
            _thief.SetActionLabelsVisible(false);
            _signTarget.SetRoleLabelVisible(false);
            _replacement.SetRoleLabelVisible(false);
            _chatTarget.SetRoleLabelVisible(false);
            _chatFriend.SetRoleLabelVisible(false);
            _thief.SetRoleLabelVisible(true);
            _thief.SetRoleLabelLocalHeight(TutorialThiefRoleLabelHeight);
            _thief.SetCrewRoleAboveVisibleSprite(
                PrototypeCrewRole.Operative,
                TutorialCharacterVisibleHeight,
                0.62f);
            _chatFriend.EnsureClickCollider();
            _thief.EnsureClickCollider();
            SetThiefMotion(Vector2.right, false, true);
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
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(role, color, showAwareness, selectable);
            person.SetGeometryPhoneVisualsVisible(false);
            return person;
        }

        private void Restart()
        {
            if (_beat == TutorialBeat.AbortFailed)
            {
                BeginChatSection();
                return;
            }

            Time.timeScale = 1f;
            _audio?.ResetForTutorial();
            _continueAction = null;
            _beatElapsed = 0f;
            _stealElapsed = 0f;
            _chatAttemptElapsed = 0f;
            _attemptIsChat = false;
            _chatEnding = false;
            _chatFriendLeaving = false;
            _finalTestTarget = null;
            _finalTestPreviewPrepared = false;
            _hud.SetTutorialHeading("TUTORIAL");

            _signTarget.gameObject.SetActive(true);
            _signTarget.transform.position = SignTargetPosition;
            _signTarget.SetSpriteClipAtHeight(
                _tutorialTargetBackFrames,
                1f,
                TutorialTargetBackCanvasHeight,
                false);
            _signTarget.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _signTarget.SetPhoneSpritePresentation(
                TutorialTargetExposedPhoneHeight,
                FirstSocketOrZero(_signTargetBackPhoneSockets),
                TutorialTargetPhoneSortingOrder);
            _signTarget.SetPhoneSpriteFrameSockets(
                _signTargetBackPhoneSockets);
            _signTarget.SetPhoneExposed(true);
            _signTarget.SetSpriteAnimationPlaying(false);
            _signTarget.SetPhoneHighlight(false);
            _signTarget.SetCarryingPhone(false);
            _signTarget.SetSelected(false);
            _signTarget.SetAngry(false);
            _signTarget.SetGreeting(false);
            _signTarget.SetTalking(false, Vector2.up);
            _signTarget.SetFacing(Vector2.up, true);
            _signTarget.SetAttention(false, Vector2.up, true);
            _signTarget.SetAwarenessVisible(false);
            _signTarget.SetActionLabel("WAITING IN LINE");

            _replacement.gameObject.SetActive(true);
            _replacement.transform.position = ReplacementWaitingPosition;
            _replacement.SetSpriteClipAtHeight(
                _replacementWaitingFrames,
                1f,
                ReplacementWaitingCanvasHeight,
                false);
            _replacement.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _replacement.SetPhoneSpritePresentation(
                ReplacementExposedPhoneHeight,
                FirstSocketOrZero(_replacementWaitingPhoneSockets),
                ReplacementPhoneSortingOrder);
            _replacement.SetPhoneSpriteFrameSockets(
                _replacementWaitingPhoneSockets);
            _replacement.SetPhoneExposed(true);
            _replacement.SetSpriteAnimationPlaying(false);
            _replacement.SetPhoneHighlight(false);
            _replacement.SetCarryingPhone(false);
            _replacement.SetSelected(false);
            _replacement.SetAngry(false);
            _replacement.SetGreeting(false);
            _replacement.SetTalking(false, Vector2.up);
            _replacement.SetFacing(Vector2.up, true);
            _replacement.SetAttention(false, Vector2.up, true);
            _replacement.SetAwarenessVisible(false);
            _replacement.SetActionLabel("WAITING IN LINE");

            _chatTarget.gameObject.SetActive(false);
            _chatFriend.gameObject.SetActive(false);

            ResetThief();

            _selectionTarget = null;
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetRestartLabel("RESTART");
            _hud.SetContinueVisible(false);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.HideWorldPrompt();
            _hud.SetActionOperative(string.Empty);
            _thief.SetRoleLabel("YOUR THIEF");
            _thief.SetRoleLabelVisible(true);
            _thief.PulseCrewMarker();
            SetDebugMoment("01  WELCOME");
            PauseForContinue(
                "You're calling the shots for a theft crew at a busy bus stop. " +
                "Watch the people around you, choose a target, and decide when " +
                "your thief should act.\n\nA good opportunity needs two things: " +
                "an exposed phone and a distracted person. You'll learn how to " +
                "recognise both.",
                BeginSignSelection);
        }

        private void RestartWithAudio()
        {
            _audio?.PlayRestart();
            Restart();
        }

        private void Update()
        {
            if (_beat == TutorialBeat.Inactive ||
                _beat == TutorialBeat.AwaitContinue ||
                _beat == TutorialBeat.AbortFailed)
            {
                return;
            }

            _beatElapsed += Time.deltaTime;
            switch (_beat)
            {
                case TutorialBeat.AwaitSignSelection:
                case TutorialBeat.AwaitReplacementSelection:
                case TutorialBeat.AwaitReplacementSend:
                case TutorialBeat.AwaitChatSelection:
                case TutorialBeat.AwaitChatSend:
                case TutorialBeat.FinalTestSelection:
                    UpdateSelectionInput();
                    break;

                case TutorialBeat.AttentionDemoNarrowing:
                    if (_signTarget.IsFullyNarrowed)
                    {
                        _hud.HideWorldPrompt();
                        PauseForContinue(
                            DistractedResultCopy(),
                            BeginAttentionRecovery);
                    }
                    break;

                case TutorialBeat.AttentionDemoExpanding:
                    if (_signTarget.IsFullyAlert)
                    {
                        _hud.HideWorldPrompt();
                        PauseForContinue(
                            AlertLessonCopy(),
                            BeginBusStopSwap);
                    }
                    break;

                case TutorialBeat.SwapAtBusStop:
                    UpdateBusStopSwap();
                    break;

                case TutorialBeat.ReplacementApproach:
                    UpdateApproach(
                        _replacement,
                        ReplacementContactPoint(),
                        true);
                    break;

                case TutorialBeat.ReplacementSteal:
                    UpdateSuccessfulSteal();
                    break;

                case TutorialBeat.ChatEntrance:
                    UpdateChatEntrance();
                    break;

                case TutorialBeat.ChatGreeting:
                    UpdateChatGreeting();
                    break;

                case TutorialBeat.ChatApproach:
                    UpdateChatAttempt(false);
                    break;

                case TutorialBeat.ChatSteal:
                    UpdateChatAttempt(true);
                    break;

                case TutorialBeat.ChatWithdrawal:
                    UpdateChatWithdrawal();
                    break;

                case TutorialBeat.FinalTestApproach:
                    UpdateFinalTestApproach();
                    break;

                case TutorialBeat.FinalTestSteal:
                    UpdateFinalTestSteal();
                    break;
            }
        }

        private void BeginSignSelection()
        {
            _thief.SetRoleLabelVisible(false);
            _selectionTarget = _signTarget;
            _hud.SetTutorialMessage(
                "Start by inspecting the person at the front of the line. Click them " +
                "to enter Focus and look more closely.");
            _hud.SetContinueVisible(false);
            SetDebugMoment("02  INSPECT THE FRONT PERSON");
            ChangeBeat(TutorialBeat.AwaitSignSelection);
        }

        private void SelectSignTarget()
        {
            _selectedTarget = _signTarget;
            _signTarget.SetSelected(true);
            _audio?.PlaySelection();
            _signTarget.SetAwarenessVisible(false);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Notice the phone sticking out of their tote bag.");
            SetDebugMoment("03  PHONE OUT IN THE OPEN");
            PauseForContinue(
                "Good eye. Now that you've selected them, their exposed phone flashes " +
                "bright pink as a visual hint. An exposed phone is one you can see " +
                "and reach — for example, sticking out of a pocket or left on a " +
                "table. It's the first part of a good opportunity.",
                ExplainAttentionDemo);
        }

        private void ExplainAttentionDemo()
        {
            _signTarget.SetPhoneHighlight(false);
            _signTarget.SetSpriteClipAtHeight(
                _tutorialTargetReadingFrames,
                10f,
                TutorialTargetReadingCanvasHeight,
                false);
            _signTarget.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _signTarget.SetPhoneSpritePresentation(
                TutorialTargetExposedPhoneHeight,
                FirstSocketOrZero(_signTargetReadingPhoneSockets),
                TutorialTargetPhoneSortingOrder);
            _signTarget.SetPhoneSpriteFrameSockets(
                _signTargetReadingPhoneSockets);
            _signTarget.SetTalking(false, Vector2.up);
            _signTarget.SetFacing(Vector2.up, true);
            _signTarget.SetAttention(false, Vector2.up, true);
            _signTarget.SetAwarenessVisible(true);
            _signTarget.SetActionLabel("READING BUS INFO");
            PauseForContinue(
                DistractedLessonCopy(),
                BeginAttentionDemo);
        }

        private void BeginAttentionDemo()
        {
            _hud.HideTutorialMessage();
            SetDebugMoment("04  DISTRACTED: 360° → 45°");
            _signTarget.StartLookingAtSign(SignDirection, false);
            _signTarget.SetSpriteAnimationPlaying(true);
            ChangeBeat(TutorialBeat.AttentionDemoNarrowing);
        }

        private static string DistractedLessonCopy()
        {
            return "The yellow area begins at 360°, which means the person is alert. " +
                   "Press CONTINUE, then watch it narrow as they focus on the bus-stop " +
                   "information.";
        }

        private static string DistractedResultCopy()
        {
            return "The yellow area has narrowed to 45°. Their attention is on the " +
                   "sign, so they are distracted. Next, watch what happens when their " +
                   "attention returns.";
        }

        private void BeginAttentionRecovery()
        {
            _hud.HideTutorialMessage();
            _signTarget.SetSpriteAnimationPlaying(
                false,
                TutorialTargetReadingFrameNames.Length - 1);
            _signTarget.StopLookingAtSign(Vector2.left);
            _signTarget.SetAwarenessVisible(true);
            SetDebugMoment("05  ALERT AGAIN: 45° → 360°");
            ChangeBeat(TutorialBeat.AttentionDemoExpanding);
        }

        private static string AlertLessonCopy()
        {
            return "They're not paying attention to the bus-stop information anymore. " +
                   "The yellow area is opening back to 360°, which means they're alert " +
                   "again. This is not the time to try stealing from them.";
        }

        private void BeginBusStopSwap()
        {
            _hud.HideWorldPrompt();
            _hud.HideTutorialMessage();
            _signTarget.SetSelected(false);
            _signTarget.SetSpriteClipAtHeight(
                _tutorialTargetEastWalkFrames,
                10f,
                TutorialTargetExitCanvasHeight,
                true);
            _signTarget.SetPhoneExposed(false);
            _signTarget.SetAwarenessVisible(false);
            _signTarget.ClearActionLabel();
            _signTarget.SetFacing(Vector2.right);
            _replacement.SetSpriteClipAtHeight(
                _replacementNorthWalkFrames,
                10f,
                ReplacementWalkingCanvasHeight,
                true);
            _replacement.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _replacement.SetPhoneSpritePresentation(
                ReplacementExposedPhoneHeight,
                FirstSocketOrZero(_replacementWalkingPhoneSockets),
                ReplacementPhoneSortingOrder);
            _replacement.SetPhoneSpriteFrameSockets(
                _replacementWalkingPhoneSockets);
            _replacement.SetPhoneExposed(true);
            _replacement.SetFacing(
                (SignTargetPosition - ReplacementWaitingPosition).normalized);
            _replacement.SetActionLabel("MOVING FORWARD");
            _selectionTarget = null;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _audio?.StartMovement();
            SetDebugMoment("06  QUEUE MOVES FORWARD");
            ChangeBeat(TutorialBeat.SwapAtBusStop);
        }

        private void UpdateBusStopSwap()
        {
            MovePerson(_signTarget, SignTargetExitPosition, 1.35f);
            MovePerson(_replacement, SignTargetPosition, 1.15f);
            if (Vector3.Distance(_replacement.transform.position, SignTargetPosition) >= 0.035f)
            {
                return;
            }

            CompleteBusStopSwap();
        }

        private void CompleteBusStopSwap()
        {
            _audio?.StopMovement();
            _signTarget.gameObject.SetActive(false);
            _replacement.transform.position = SignTargetPosition;
            _replacement.SetSpriteClipAtHeight(
                _replacementReadingFrames,
                10f,
                ReplacementReadingCanvasHeight,
                true);
            _replacement.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _replacement.SetPhoneSpritePresentation(
                ReplacementExposedPhoneHeight,
                FirstSocketOrZero(_replacementReadingPhoneSockets),
                ReplacementPhoneSortingOrder);
            _replacement.SetPhoneSpriteFrameSockets(
                _replacementReadingPhoneSockets);
            _replacement.SetPhoneExposed(true);
            _replacement.StartLookingAtSign(SignDirection);
            _replacement.SetAwarenessVisible(false);
            _selectionTarget = _replacement;
            _selectedTarget = null;
            _hud.HideWorldPrompt();
            _hud.SetTutorialMessage(
                "Now look at the person who just stepped forward. Their phone is out, " +
                "and they're busy reading the sign. Click them.");
            SetDebugMoment("07  SELECT THE NEXT PERSON");
            ChangeBeat(TutorialBeat.AwaitReplacementSelection);
        }

        private void SelectReplacementTarget()
        {
            _selectedTarget = _replacement;
            _replacement.SetSelected(true);
            _audio?.PlaySelection();
            _replacement.SetAwarenessVisible(true);
            _hud.SetActionTarget(_replacement);
            SetPhase(AttemptPhase.Focus, string.Empty);
            _hud.SetTutorialMessage(
                "The phone is exposed and their attention has narrowed. STEAL " +
                "PHONE sends your thief toward the selected person. Press it now.");
            _hud.SetActionHighlight(TutorialActionHighlight.Send);
            SetDebugMoment("08  STEAL PHONE");
            ChangeBeat(TutorialBeat.AwaitReplacementSend);
        }

        private void Send()
        {
            if (_phase != AttemptPhase.Focus || _selectedTarget == null)
            {
                _audio?.PlayInvalid();
                _hud.SetFeedback(
                    "STEAL PHONE is available after you Focus the person named in the instruction.");
                return;
            }

            if (_beat == TutorialBeat.FinalTestSelection)
            {
                BeginFinalTestAttempt();
                return;
            }

            _attemptIsChat = _selectedTarget == _chatTarget;
            _audio?.PlaySend();
            _stealElapsed = 0f;
            _chatAttemptElapsed = 0f;
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            SetPhase(AttemptPhase.Approaching, string.Empty);
            _hud.SetAbortVisible(_attemptIsChat);
            _hud.HideTutorialMessage();
            if (_attemptIsChat)
            {
                SetDebugMoment("13  INTRODUCE ABORT");
                PauseForContinue(
                    "ABORT is now available while your thief is approaching. It " +
                    "stops the attempt if the opportunity disappears. Press " +
                    "CONTINUE, then keep an eye on the yellow attention area.",
                    BeginChatApproach);
            }
            else
            {
                _audio?.StartMovement();
                SetDebugMoment("09  SUCCESSFUL ATTEMPT");
                ChangeBeat(TutorialBeat.ReplacementApproach);
            }
        }

        private void UpdateApproach(
            TutorialGeometryPerson target,
            Vector3 contactPoint,
            bool useReplacementRoute = false)
        {
            var routeDestination = useReplacementRoute
                ? ReplacementApproachDestination(
                    _thief.transform.position,
                    contactPoint)
                : contactPoint;
            MovePerson(_thief, routeDestination, ApproachSpeed);
            if (Vector3.Distance(_thief.transform.position, routeDestination) > 0.035f ||
                Vector3.Distance(_thief.transform.position, contactPoint) > 0.035f)
            {
                return;
            }

            _thief.transform.position = contactPoint;
            _audio?.StopMovement();
            _audio?.StartTheft();
            SetThiefMotion(
                (target.transform.position - _thief.transform.position).normalized,
                false,
                true);
            _thief.SetReaching(false);
            _stealElapsed = 0f;
            SetThiefStealProgress(0f);
            SetPhase(AttemptPhase.Stealing, string.Empty);
            _hud.SetAbortVisible(_attemptIsChat);
            ChangeBeat(_attemptIsChat
                ? TutorialBeat.ChatSteal
                : TutorialBeat.ReplacementSteal);
        }

        private void UpdateSuccessfulSteal()
        {
            _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
            var stealProgress = _stealElapsed / StealDuration;
            SetThiefStealProgress(stealProgress);
            _hud.SetStealProgress(stealProgress);
            if (_stealElapsed < StealDuration)
            {
                return;
            }

            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _thief.SetCarryingPhone(true);
            _replacement.SetPhoneExposed(false);
            _replacement.SetSelected(false);
            _replacement.SetAwarenessVisible(false);
            _audio?.PlayPhoneSecured();
            _hud.HideWorldPrompt();
            SetPhase(AttemptPhase.Resolved, "SUCCESS");
            SetDebugMoment("10  SUCCESS");
            PauseForContinue(
                "Nice — you got it. The phone stayed exposed, and they kept looking at " +
                "the sign all the way through.",
                BeginChatSection);
        }

        private void BeginChatSection()
        {
            Time.timeScale = 1f;
            _continueAction = null;
            _hud.SetContinueVisible(false);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetRestartLabel("RESTART");
            _hud.SetTutorialHeading("TUTORIAL");

            _signTarget.gameObject.SetActive(false);
            _replacement.gameObject.SetActive(false);
            ResetThief();

            _chatTarget.gameObject.SetActive(true);
            _chatFriend.gameObject.SetActive(true);
            _chatTarget.transform.position = ChatTargetStart;
            _chatFriend.transform.position = ChatFriendStart;
            PlayChatTargetClip(
                _chatTargetWalkingFrames,
                _chatTargetWalkingPhoneSockets,
                ChatTargetWalkingCanvasHeight);
            PlayChatFriendClip(
                _chatFriendWalkingWestFrames,
                ChatFriendWalkingCanvasHeight);
            _chatTarget.SetPhoneExposed(true);
            _chatTarget.SetCarryingPhone(false);
            _chatTarget.SetSelected(false);
            _chatTarget.SetAngry(false);
            _chatTarget.SetAwarenessDanger(false);
            _chatTarget.SetGreeting(false);
            _chatTarget.SetTalking(false, Vector2.right);
            _chatTarget.SetFacing(Vector2.right, true);
            _chatTarget.SetAttention(false, Vector2.right, true);
            _chatTarget.SetAwarenessVisible(false);
            _chatTarget.ClearActionLabel();

            _chatFriend.SetGreeting(false);
            _chatFriend.SetTalking(false, Vector2.left);
            _chatFriend.SetFacing(Vector2.left, true);
            _chatFriend.ClearActionLabel();

            _selectionTarget = null;
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            _attemptIsChat = false;
            _chatEnding = false;
            _chatFriendLeaving = false;
            _chatAttemptElapsed = 0f;
            _stealElapsed = 0f;
            SetPhase(AttemptPhase.Observe, string.Empty);
            SetDebugMoment("11  PREPARE TO WATCH THE GREETING");
            PauseForContinue(
                "A good-looking opportunity can change quickly. Press CONTINUE, then " +
                "watch what happens when these two people meet.",
                StartChatEntrance);
        }

        private void StartChatEntrance()
        {
            _hud.HideTutorialMessage();
            _audio?.StartMovement();
            SetDebugMoment("11  WATCH THE GREETING");
            ChangeBeat(TutorialBeat.ChatEntrance);
        }

        private void UpdateChatEntrance()
        {
            MovePerson(_chatTarget, ChatTargetPosition, 1.05f);
            MovePerson(_chatFriend, ChatFriendPosition, 1.05f);
            if (Vector3.Distance(_chatTarget.transform.position, ChatTargetPosition) >= 0.035f ||
                Vector3.Distance(_chatFriend.transform.position, ChatFriendPosition) >= 0.035f)
            {
                return;
            }

            _audio?.StopMovement();
            PlayChatTargetClip(
                _chatTargetGreetingFrames,
                _chatTargetGreetingPhoneSockets,
                ChatTargetGreetingCanvasHeight);
            PlayChatFriendClip(
                _chatFriendGreetingFrames,
                ChatFriendGreetingCanvasHeight);
            _chatTarget.SetGreeting(true);
            _chatFriend.SetGreeting(true);
            ChangeBeat(TutorialBeat.ChatGreeting);
        }

        private void UpdateChatGreeting()
        {
            if (_beatElapsed < ChatGreetingDuration)
            {
                return;
            }

            PrepareChatSelection();
        }

        private void PrepareChatSelection()
        {
            _chatTarget.SetGreeting(false);
            _chatFriend.SetGreeting(false);
            PlayChatTargetClip(
                _chatTargetTalkingFrames,
                _chatTargetTalkingPhoneSockets,
                ChatTargetTalkingCanvasHeight);
            PlayChatFriendClip(
                _chatFriendTalkingFrames,
                ChatFriendTalkingCanvasHeight);
            var targetToFriend =
                (Vector2)(_chatFriend.transform.position - _chatTarget.transform.position);
            _chatTarget.SetTalking(true, targetToFriend);
            _chatFriend.SetTalking(true, -targetToFriend);
            _chatTarget.SetAttention(true, targetToFriend, true);
            _chatTarget.SetAwarenessVisible(false);

            _selectionTarget = _chatTarget;
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            _hud.HideWorldPrompt();
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetTutorialMessage(
                "Her phone is out, and she's caught up in the conversation. Click her " +
                "to take a closer look.");
            SetDebugMoment("12  SELECT THE ABORT TARGET");
            ChangeBeat(TutorialBeat.AwaitChatSelection);
        }

        private void SelectChatTarget()
        {
            _selectedTarget = _chatTarget;
            _chatTarget.SetSelected(true);
            _audio?.PlaySelection();
            _chatTarget.SetAwarenessVisible(true);
            _hud.SetActionTarget(_chatTarget);
            SetPhase(AttemptPhase.Focus, string.Empty);
            _hud.SetTutorialMessage(
                "Her phone is exposed. Her narrowed attention shows that she's " +
                "distracted. Press STEAL PHONE, then keep an eye on the yellow " +
                "attention area.");
            _hud.SetActionHighlight(TutorialActionHighlight.Send);
            SetDebugMoment("13  STEAL PHONE, THEN KEEP WATCHING");
            ChangeBeat(TutorialBeat.AwaitChatSend);
        }

        private void BeginChatApproach()
        {
            _audio?.StartMovement();
            SetDebugMoment("13  ATTEMPT IN PROGRESS");
            ChangeBeat(TutorialBeat.ChatApproach);
        }

        private void UpdateChatAttempt(bool stealing)
        {
            _chatAttemptElapsed += Time.deltaTime;

            if (!stealing)
            {
                UpdateApproach(_chatTarget, ChatContactPoint());
            }
            else
            {
                _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                var stealProgress = _stealElapsed / StealDuration;
                SetThiefStealProgress(stealProgress);
                _hud.SetStealProgress(stealProgress);
            }

            if (!_chatEnding && _chatAttemptElapsed >= ChatAttentionReturnTime)
            {
                BeginChatAttentionReturn();
            }

            if (_chatEnding &&
                !_chatFriendLeaving &&
                _chatAttemptElapsed >= ChatAttentionReturnTime + 0.65f)
            {
                _chatFriend.SetGreeting(false);
                _chatFriend.SetFacing(Vector2.right);
                PlayChatFriendClip(
                    _chatFriendWalkingEastFrames,
                    ChatFriendWalkingCanvasHeight);
                _chatFriendLeaving = true;
            }

            if (_chatFriendLeaving)
            {
                MovePerson(_chatFriend, ChatFriendExit, 1.25f);
            }

            if (_chatEnding && _chatTarget.IsFullyAlert)
            {
                FailAbortPractice();
            }
        }

        private void BeginChatAttentionReturn()
        {
            _chatEnding = true;
            _chatTarget.SetTalking(false, Vector2.right);
            _chatFriend.SetTalking(false, Vector2.left);
            PlayChatTargetClip(
                _chatTargetGreetingFrames,
                _chatTargetGreetingPhoneSockets,
                ChatTargetGreetingCanvasHeight);
            PlayChatFriendClip(
                _chatFriendGreetingFrames,
                ChatFriendGreetingCanvasHeight);
            _chatTarget.SetGreeting(true);
            _chatFriend.SetGreeting(true);
            _chatTarget.SetFacing(Vector2.down);
            _chatTarget.SetAttention(false, Vector2.down, false);
            _chatTarget.SetAwarenessVisible(true);
            _hud.SetAbortVisible(true);
            _hud.SetActionHighlight(TutorialActionHighlight.Abort);
            SetDebugMoment("14  ABORT NOW");
        }

        private void Abort()
        {
            if (!_attemptIsChat)
            {
                _audio?.PlayInvalid();
                _hud.SetFeedback(
                    "No need to ABORT here — the phone is still exposed and the target is still distracted.");
                return;
            }

            if (_phase != AttemptPhase.Approaching &&
                _phase != AttemptPhase.Stealing)
            {
                _audio?.PlayInvalid();
                _hud.SetFeedback(
                    "ABORT is only available after the thief has started approaching.");
                return;
            }

            if (!_chatEnding)
            {
                _audio?.PlayInvalid();
                _hud.SetFeedback(
                    "Not yet — she is still distracted. ABORT when the yellow area starts opening.");
                return;
            }

            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _audio?.PlayAbort();
            _audio?.StartMovement();
            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _selectedTarget?.SetSelected(false);
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.HideTutorialMessage();
            SetDebugMoment("15  SAFE WITHDRAWAL");
            ChangeBeat(TutorialBeat.ChatWithdrawal);
        }

        private void FailAbortPractice()
        {
            if (_beat == TutorialBeat.AbortFailed)
            {
                return;
            }

            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _chatTarget.SetGreeting(false);
            _chatTarget.SetSelected(false);
            _chatTarget.SetAngry(false);
            PlayChatTargetAngryClip();
            _chatTarget.ClearActionLabel();
            _chatTarget.SetAwarenessDanger(true);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.HideWorldPrompt();
            _audio?.PlayCaught();
            SetPhase(AttemptPhase.Resolved, "CAUGHT!");
            _hud.SetRestartLabel("RETRY");
            _hud.SetTutorialMessage(
                "Too late — she spotted you. That's okay. Reset and try again; " +
                "hit ABORT before the yellow area fills into a full circle.");
            SetDebugMoment("14  MISSED ABORT — RETRY");
            ChangeBeat(TutorialBeat.AbortFailed);
        }

        private void UpdateChatWithdrawal()
        {
            MovePerson(_thief, ThiefStartPosition, ReturnSpeed);
            if (_chatFriendLeaving)
            {
                MovePerson(_chatFriend, ChatFriendExit, 1.25f);
            }

            if (Vector3.Distance(_thief.transform.position, ThiefStartPosition) > 0.035f)
            {
                return;
            }

            _thief.transform.position = ThiefStartPosition;
            _audio?.StopMovement();
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _thief.SetCarryingPhone(false);
            _chatTarget.SetGreeting(false);
            _chatTarget.SetSelected(false);
            _chatTarget.SetAwarenessVisible(false);
            _selectionTarget = null;
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            _hud.HideWorldPrompt();
            SetPhase(AttemptPhase.Resolved, string.Empty);
            _hud.SetTutorialHeading("TUTORIAL");
            SetDebugMoment("16  ABORT LESSON COMPLETE");
            PauseForContinue(
                "Great job. You pulled your thief back before the person became " +
                "fully alert. Now you know how to keep your thief from getting caught.",
                PrepareFinalTestIntro);
        }

        private void PrepareFinalTestIntro()
        {
            _audio?.EnterFinalTest();
            PrepareFinalTestCast();
            _finalTestPreviewPrepared = FinalTestCastMatchesPreviewAnchors();
            Debug.Assert(
                _finalTestPreviewPrepared,
                "Final-test candidates, conversation partner, and thief must " +
                "be visible at their gameplay anchors before CONTINUE.");
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetTutorialHeading("ONE FINAL TEST");
            SetDebugMoment("16  ONE FINAL TEST");
            PauseForContinue(
                "Let's see if you're ready for your first job. Watch the three people, " +
                "spot the best opportunity, and tell your thief when to move.",
                StartFinalTest);
        }

        private void StartFinalTest()
        {
            Time.timeScale = 1f;
            _finalTestTarget = null;
            _attemptIsChat = false;
            _chatEnding = false;
            _chatFriendLeaving = false;
            _selectionTarget = null;
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetAbortVisible(false);
            _hud.SetSendEnabled(true);
            _hud.SetTutorialHeading("ONE FINAL TEST");

            var reusePreviewCast =
                _finalTestPreviewPrepared &&
                FinalTestCastMatchesPreviewAnchors();
            _finalTestPreviewPrepared = false;
            if (!reusePreviewCast)
            {
                PrepareFinalTestCast();
            }

            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetTutorialMessage(
                "Select any of the three people to inspect their phone and yellow " +
                "attention area. Choose carefully, then press STEAL PHONE.");
            _hud.SetContinueVisible(false);
            SetDebugMoment("17  FINAL TEST — CHOOSE A TARGET");
            ChangeBeat(TutorialBeat.FinalTestSelection);
        }

        private void PrepareFinalTestCast()
        {
            ConfigureFinalAlertCandidate();
            ConfigureFinalNoPhoneCandidate();
            ConfigureFinalSuccessCandidate();
            ConfigureFinalConversationPartner();
            ResetThief();
        }

        private bool FinalTestCastMatchesPreviewAnchors()
        {
            return _signTarget.gameObject.activeSelf &&
                   _replacement.gameObject.activeSelf &&
                   _chatTarget.gameObject.activeSelf &&
                   _chatFriend.gameObject.activeSelf &&
                   _thief.gameObject.activeSelf &&
                   Vector3.Distance(
                       _signTarget.transform.position,
                       FinalAlertPosition) <= 0.001f &&
                   Vector3.Distance(
                       _replacement.transform.position,
                       FinalNoPhonePosition) <= 0.001f &&
                   Vector3.Distance(
                       _chatTarget.transform.position,
                       FinalSuccessPosition) <= 0.001f &&
                   Vector3.Distance(
                       _chatFriend.transform.position,
                       FinalConversationPartnerPosition) <= 0.001f &&
                   Vector3.Distance(
                       _thief.transform.position,
                       ThiefStartPosition) <= 0.001f;
        }

        private void ConfigureFinalAlertCandidate()
        {
            _signTarget.gameObject.SetActive(true);
            _signTarget.transform.position = FinalAlertPosition;
            _signTarget.SetSpriteClipAtHeight(
                _tutorialTargetBackFrames,
                1f,
                TutorialTargetBackCanvasHeight,
                false);
            _signTarget.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _signTarget.SetPhoneSpritePresentation(
                TutorialTargetExposedPhoneHeight,
                FirstSocketOrZero(_signTargetBackPhoneSockets),
                TutorialTargetPhoneSortingOrder);
            _signTarget.SetPhoneSpriteFrameSockets(_signTargetBackPhoneSockets);
            _signTarget.SetPhoneExposed(true);
            _signTarget.SetPhoneHighlight(false);
            _signTarget.SetCarryingPhone(false);
            _signTarget.SetSelected(false);
            _signTarget.SetAngry(false);
            _signTarget.SetAwarenessDanger(false);
            _signTarget.SetGreeting(false);
            _signTarget.SetTalking(false, Vector2.up);
            _signTarget.SetFacing(Vector2.up, true);
            _signTarget.SetAttention(false, Vector2.up, true);
            _signTarget.SetAwarenessVisible(false);
            _signTarget.ClearActionLabel();
        }

        private void ConfigureFinalNoPhoneCandidate()
        {
            _replacement.gameObject.SetActive(true);
            _replacement.transform.position = FinalNoPhonePosition;
            _replacement.SetSpriteClipAtHeight(
                _replacementReadingFrames,
                10f,
                ReplacementReadingCanvasHeight,
                true);
            _replacement.SetPhoneSpriteAssets(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight);
            _replacement.SetPhoneSpritePresentation(
                ReplacementExposedPhoneHeight,
                FirstSocketOrZero(_replacementReadingPhoneSockets),
                ReplacementPhoneSortingOrder);
            _replacement.SetPhoneSpriteFrameSockets(_replacementReadingPhoneSockets);
            _replacement.SetPhoneExposed(false);
            _replacement.SetPhoneHighlight(false);
            _replacement.SetCarryingPhone(false);
            _replacement.SetSelected(false);
            _replacement.SetAngry(false);
            _replacement.SetAwarenessDanger(false);
            _replacement.SetGreeting(false);
            _replacement.SetTalking(false, Vector2.left);
            _replacement.SetFacing(Vector2.left, true);
            _replacement.StartLookingAtSign(Vector2.left);
            _replacement.SetAwarenessVisible(false);
            _replacement.ClearActionLabel();
        }

        private void ConfigureFinalSuccessCandidate()
        {
            _chatTarget.gameObject.SetActive(true);
            _chatTarget.transform.position = FinalSuccessPosition;
            PlayChatTargetClip(
                _chatTargetTalkingFrames,
                _chatTargetTalkingPhoneSockets,
                ChatTargetTalkingCanvasHeight);
            _chatTarget.SetPhoneSpriteAssets(
                _backpocketPhone,
                _backpocketPhoneHighlight);
            _chatTarget.SetPhoneSpritePresentation(
                FinalSuccessPhoneHeight,
                FirstSocketOrZero(_finalSuccessPhoneSockets),
                ChatTargetPhoneSortingOrder);
            _chatTarget.SetPhoneSpriteFrameSockets(_finalSuccessPhoneSockets);
            _chatTarget.SetPhoneExposed(true);
            _chatTarget.SetPhoneHighlight(false);
            _chatTarget.SetCarryingPhone(false);
            _chatTarget.SetSelected(false);
            _chatTarget.SetAngry(false);
            _chatTarget.SetAwarenessDanger(false);
            _chatTarget.SetGreeting(false);
            var toConversationPartner =
                (Vector2)(FinalConversationPartnerPosition - FinalSuccessPosition);
            _chatTarget.SetFacing(toConversationPartner, true);
            _chatTarget.SetTalking(true, toConversationPartner);
            _chatTarget.SetAttention(true, toConversationPartner, true);
            _chatTarget.SetAwarenessVisible(false);
            _chatTarget.ClearActionLabel();
        }

        private void ConfigureFinalConversationPartner()
        {
            _chatFriend.gameObject.SetActive(true);
            _chatFriend.transform.position = FinalConversationPartnerPosition;
            PlayChatFriendClip(
                _chatFriendTalkingFrames,
                ChatFriendTalkingCanvasHeight);
            var toTarget =
                (Vector2)(FinalSuccessPosition - FinalConversationPartnerPosition);
            _chatFriend.SetGreeting(false);
            _chatFriend.SetFacing(toTarget, true);
            _chatFriend.SetTalking(true, toTarget);
            _chatFriend.ClearActionLabel();
        }

        private void SelectFinalTestTarget(TutorialGeometryPerson target)
        {
            if (!IsFinalTestCandidate(target))
            {
                return;
            }

            foreach (var candidate in FinalTestCandidates())
            {
                candidate.SetSelected(false);
                candidate.SetAwarenessVisible(false);
            }

            _selectedTarget = target;
            target.SetSelected(true);
            _audio?.PlaySelection();
            target.SetAwarenessVisible(true);
            _hud.SetActionTarget(target);
            SetPhase(AttemptPhase.Focus, string.Empty);
            _hud.SetTutorialHeading("ONE FINAL TEST");
            _hud.SetTutorialMessage(
                "Check both clues. Is there an exposed phone? Is this person " +
                "distracted? Press STEAL PHONE when you've made your decision, " +
                "or select someone else.");
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            SetDebugMoment("17  FINAL TEST — INSPECTING");
            ChangeBeat(TutorialBeat.FinalTestSelection);
        }

        private void BeginFinalTestAttempt()
        {
            _finalTestTarget = _selectedTarget;
            _audio?.PlaySend();
            _audio?.StartMovement();
            _stealElapsed = 0f;
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.HideTutorialMessage();
            SetPhase(AttemptPhase.Approaching, string.Empty);
            _hud.SetAbortVisible(false);
            SetDebugMoment("18  FINAL TEST — THIEF APPROACHING");
            ChangeBeat(TutorialBeat.FinalTestApproach);
        }

        private void UpdateFinalTestApproach()
        {
            if (_finalTestTarget == null)
            {
                StartFinalTest();
                return;
            }

            var contactPoint = FinalTestContactPoint(_finalTestTarget);
            MovePerson(_thief, contactPoint, ApproachSpeed);
            if (Vector3.Distance(_thief.transform.position, contactPoint) > 0.035f)
            {
                return;
            }

            _thief.transform.position = contactPoint;
            _audio?.StopMovement();
            SetThiefMotion(
                (_finalTestTarget.transform.position - _thief.transform.position).normalized,
                false,
                true);
            _stealElapsed = 0f;
            SetThiefStealProgress(0f);
            _hud.SetStealProgress(0f);

            var result = TheftWindowEvaluator.Evaluate(
                _finalTestTarget.HasExposedPhone,
                _finalTestTarget.CurrentAttentionPhase,
                true,
                false);
            if (result == TheftWindowResult.Caught)
            {
                ResolveFinalTestCaught();
                return;
            }

            _audio?.StartTheft();
            SetPhase(AttemptPhase.Stealing, string.Empty);
            _hud.SetAbortVisible(false);
            SetDebugMoment("18  FINAL TEST — CHECKING BOTH CONDITIONS");
            ChangeBeat(TutorialBeat.FinalTestSteal);
        }

        private void UpdateFinalTestSteal()
        {
            if (_finalTestTarget == null)
            {
                StartFinalTest();
                return;
            }

            _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
            var progress = _stealElapsed / StealDuration;
            SetThiefStealProgress(progress);
            _hud.SetStealProgress(progress);
            var result = TheftWindowEvaluator.Evaluate(
                _finalTestTarget.HasExposedPhone,
                _finalTestTarget.CurrentAttentionPhase,
                true,
                _stealElapsed >= StealDuration);
            switch (result)
            {
                case TheftWindowResult.Caught:
                    ResolveFinalTestCaught();
                    break;

                case TheftWindowResult.NoPhone:
                    ResolveFinalTestNoPhone();
                    break;

                case TheftWindowResult.Success:
                    ResolveFinalTestSuccess();
                    break;
            }
        }

        private void ResolveFinalTestCaught()
        {
            _audio?.PlayCaught();
            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _finalTestTarget.SetAwarenessDanger(true);
            SetPhase(AttemptPhase.Resolved, "CAUGHT!");
            _hud.SetTutorialHeading("TRY AGAIN");
            SetDebugMoment("18  FINAL TEST — ALERT TARGET");
            PauseForContinue(
                "The phone was exposed, but this person was alert and spotted your " +
                "thief. Wait until the person is distracted, then try again.",
                StartFinalTest);
        }

        private void ResolveFinalTestNoPhone()
        {
            _audio?.PlayNoPhone();
            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            SetPhase(AttemptPhase.Resolved, "NO PHONE");
            _hud.SetTutorialHeading("TRY AGAIN");
            SetDebugMoment("18  FINAL TEST — NO EXPOSED PHONE");
            PauseForContinue(
                "They were distracted, but there was no exposed phone to steal. " +
                "Look for a phone you can see and reach, then try again.",
                StartFinalTest);
        }

        private void ResolveFinalTestSuccess()
        {
            _audio?.PlayFinalSuccess();
            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _thief.SetCarryingPhone(true);
            _finalTestTarget.SetPhoneExposed(false);
            _finalTestTarget.SetSelected(false);
            _finalTestTarget.SetAwarenessVisible(false);
            SetPhase(AttemptPhase.Resolved, "SUCCESS");
            _hud.SetTutorialHeading("YOU'RE READY");
            SetDebugMoment("19  FINAL TEST COMPLETE");
            PauseForContinue(
                "You got it. You spotted an exposed phone and a distracted person, " +
                "then sent your thief at the right moment. You're ready for your first job.",
                FinishTutorial,
                "LET'S DO IT");
        }

        private bool IsFinalTestCandidate(TutorialGeometryPerson person)
        {
            return person == _signTarget ||
                   person == _replacement ||
                   person == _chatTarget;
        }

        private TutorialGeometryPerson[] FinalTestCandidates()
        {
            return new[] { _signTarget, _replacement, _chatTarget };
        }

        public static bool ValidateTutorialRules(out string failure)
        {
            var replacementContactPoint =
                SignTargetPosition + Vector3.right * 0.62f;
            var firstPoint = ReplacementApproachDestination(
                ThiefStartPosition,
                replacementContactPoint);
            var secondPoint = ReplacementApproachDestination(
                firstPoint,
                replacementContactPoint);
            var thirdPoint = ReplacementApproachDestination(
                secondPoint,
                replacementContactPoint);
            if (Vector3.Distance(
                    firstPoint,
                    new Vector3(
                        ThiefStartPosition.x,
                        ReplacementApproachLaneY,
                        0f)) > 0.001f ||
                Vector3.Distance(
                    secondPoint,
                    new Vector3(
                        replacementContactPoint.x,
                        ReplacementApproachLaneY,
                        0f)) > 0.001f ||
                Vector3.Distance(thirdPoint, replacementContactPoint) > 0.001f)
            {
                failure =
                    "Replacement approach must move north, then east, then " +
                    "north to contact.";
                return false;
            }

            if (TheftWindowEvaluator.EvaluateAtTheft(true, false) !=
                    TheftWindowResult.Caught ||
                TheftWindowEvaluator.EvaluateAtTheft(false, true) !=
                    TheftWindowResult.NoPhone ||
                TheftWindowEvaluator.EvaluateAtTheft(true, true) !=
                    TheftWindowResult.Success)
            {
                failure =
                    "Final test must resolve exposed+alert as Caught, " +
                    "distracted+no-phone as No Phone, and " +
                    "exposed+distracted as Success.";
                return false;
            }

            if (FinalAlertPosition.x >= FinalNoPhonePosition.x ||
                FinalNoPhonePosition.x >= FinalSuccessPosition.x ||
                FinalSuccessPosition.x >=
                    FinalConversationPartnerPosition.x ||
                Mathf.Abs(
                    FinalAlertPosition.y - FinalNoPhonePosition.y) > 0.001f ||
                Mathf.Abs(
                    FinalNoPhonePosition.y - FinalSuccessPosition.y) > 0.001f)
            {
                failure =
                    "Final-test briefing actors must be laid out at the same " +
                    "ordered gameplay anchors used after CONTINUE.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private void FinishTutorial()
        {
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded(
                    SupermarketScene1Bootstrap.SceneName))
            {
                SceneManager.LoadScene(SupermarketScene1Bootstrap.SceneName);
                return;
            }

            _hud.HideTutorialMessage();
            _hud.SetInstruction("Tutorial complete.");
            ChangeBeat(TutorialBeat.Inactive);
        }

        private void UpdateSelectionInput()
        {
            if ((_phase != AttemptPhase.Observe && _phase != AttemptPhase.Focus) ||
                Mouse.current == null ||
                !Mouse.current.leftButton.wasPressedThisFrame)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            var pointer = Mouse.current.position.ReadValue();
            var world = Camera.main.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y));
            var hit = Physics2D.OverlapPoint(world);
            var clicked = hit != null
                ? hit.GetComponentInParent<TutorialGeometryPerson>()
                : null;

            if (_beat == TutorialBeat.FinalTestSelection)
            {
                if (IsFinalTestCandidate(clicked))
                {
                    SelectFinalTestTarget(clicked);
                }
                else
                {
                    _audio?.PlayInvalid();
                    var feedback = clicked == _chatFriend
                        ? "Select one of the three candidates, not the person they're talking to."
                        : clicked == _thief
                            ? "That's your thief. Select one of the three civilians."
                            : "Select one of the three civilians to inspect.";
                    _hud.SetContextFeedback(feedback, pointer);
                }

                return;
            }

            if (clicked == _selectionTarget)
            {
                if (clicked == _signTarget)
                {
                    SelectSignTarget();
                }
                else if (clicked == _replacement)
                {
                    SelectReplacementTarget();
                }
                else
                {
                    SelectChatTarget();
                }
            }
            else if (_phase == AttemptPhase.Focus)
            {
                _audio?.PlayInvalid();
                var feedback = clicked == _thief
                    ? "Crew member — select a civilian to inspect."
                    : clicked == null
                        ? "Focus stays on the current person. Use CANCEL to choose again."
                        : "This practice keeps the current person in Focus. Use CANCEL to choose again.";
                _hud.SetContextFeedback(feedback, pointer);
            }
            else if (clicked == null)
            {
                _audio?.PlayInvalid();
                _hud.SetContextFeedback("Select a person, not the background.", pointer);
            }
            else
            {
                _audio?.PlayInvalid();
                var feedback = clicked == _thief
                    ? "Crew member — select a civilian to inspect."
                    : WrongTutorialSelectionMessage();
                _hud.SetContextFeedback(feedback, pointer);
            }
        }

        private string WrongTutorialSelectionMessage()
        {
            return _beat switch
            {
                TutorialBeat.AwaitSignSelection =>
                    "That is not the person at the front of the line. Click the person closest to the bus-stop sign.",
                TutorialBeat.AwaitReplacementSelection =>
                    "Wait for the person who moved up to the sign, then click them.",
                TutorialBeat.AwaitChatSelection =>
                    "The friend is the distraction. Select the person with the exposed phone.",
                _ => "Follow the current instruction and select the highlighted situation."
            };
        }

        private void CancelSelection()
        {
            if (_phase != AttemptPhase.Focus)
            {
                return;
            }

            var cancelledTarget = _selectedTarget;
            _audio?.PlayCancel();
            cancelledTarget?.SetSelected(false);
            cancelledTarget?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetActionHighlight(TutorialActionHighlight.None);

            if (_beat == TutorialBeat.FinalTestSelection)
            {
                _hud.SetTutorialHeading("ONE FINAL TEST");
                _hud.SetTutorialMessage(
                    "Select any of the three people to inspect their phone and yellow " +
                    "attention area. Choose carefully, then press STEAL PHONE.");
                ChangeBeat(TutorialBeat.FinalTestSelection);
                return;
            }

            if (cancelledTarget == _replacement)
            {
                _hud.SetInstruction("Click the person again when you're ready.");
                _hud.SetTutorialMessage(
                    "No rush. Click the person again when you're ready to inspect them.");
                ChangeBeat(TutorialBeat.AwaitReplacementSelection);
            }
            else
            {
                _hud.SetInstruction("Click the person again when you're ready.");
                _hud.SetTutorialMessage(
                    "Take another look when you're ready. Click her again to continue.");
                ChangeBeat(TutorialBeat.AwaitChatSelection);
            }
        }

        private string CurrentDebugMoment()
        {
            return $"{_debugMomentLabel}  •  {_beat}";
        }

        private void SetDebugMoment(string label)
        {
            _debugMomentLabel = label;
        }

        private void RestartTutorialFromDebug()
        {
            Time.timeScale = 1f;
            _beat = TutorialBeat.Inactive;
            Restart();
        }

        private void SkipToNextMoment()
        {
            Time.timeScale = 1f;
            _hud.SetContinueVisible(false);

            switch (_beat)
            {
                case TutorialBeat.AwaitSignSelection:
                    SelectSignTarget();
                    break;

                case TutorialBeat.AttentionDemoNarrowing:
                    _signTarget.StartLookingAtSign(SignDirection);
                    _signTarget.SetSpriteAnimationPlaying(true);
                    _signTarget.SetAwarenessVisible(true);
                    SetDebugMoment("04  DISTRACTED: 360° → 45°");
                    PauseForContinue(
                        DistractedResultCopy(),
                        BeginAttentionRecovery);
                    break;

                case TutorialBeat.AttentionDemoExpanding:
                    _signTarget.SetSpriteAnimationPlaying(
                        false,
                        TutorialTargetReadingFrameNames.Length - 1);
                    _signTarget.StopLookingAtSign(Vector2.left);
                    _signTarget.SetAttention(false, Vector2.left, true);
                    _signTarget.SetAwarenessVisible(true);
                    SetDebugMoment("05  ALERT AGAIN: 45° → 360°");
                    PauseForContinue(
                        AlertLessonCopy(),
                        BeginBusStopSwap);
                    break;

                case TutorialBeat.SwapAtBusStop:
                    _signTarget.transform.position = SignTargetExitPosition;
                    _replacement.transform.position = SignTargetPosition;
                    CompleteBusStopSwap();
                    break;

                case TutorialBeat.AwaitReplacementSelection:
                    SelectReplacementTarget();
                    break;

                case TutorialBeat.AwaitReplacementSend:
                    Send();
                    break;

                case TutorialBeat.ReplacementApproach:
                case TutorialBeat.ReplacementSteal:
                    _stealElapsed = StealDuration;
                    UpdateSuccessfulSteal();
                    break;

                case TutorialBeat.ChatEntrance:
                    _chatTarget.transform.position = ChatTargetPosition;
                    _chatFriend.transform.position = ChatFriendPosition;
                    UpdateChatEntrance();
                    break;

                case TutorialBeat.ChatGreeting:
                    PrepareChatSelection();
                    break;

                case TutorialBeat.AwaitChatSelection:
                    SelectChatTarget();
                    break;

                case TutorialBeat.AwaitChatSend:
                    Send();
                    break;

                case TutorialBeat.ChatApproach:
                case TutorialBeat.ChatSteal:
                    if (_chatEnding)
                    {
                        Abort();
                    }
                    else
                    {
                        BeginChatAttentionReturn();
                    }
                    break;

                case TutorialBeat.ChatWithdrawal:
                    _thief.transform.position = ThiefStartPosition;
                    UpdateChatWithdrawal();
                    break;

                case TutorialBeat.AbortFailed:
                    BeginChatSection();
                    break;

                case TutorialBeat.FinalTestSelection:
                    if (_selectedTarget == null)
                    {
                        SelectFinalTestTarget(_chatTarget);
                    }
                    else
                    {
                        Send();
                    }
                    break;

                case TutorialBeat.FinalTestApproach:
                    _thief.transform.position = FinalTestContactPoint(_finalTestTarget);
                    UpdateFinalTestApproach();
                    break;

                case TutorialBeat.FinalTestSteal:
                    _stealElapsed = StealDuration;
                    UpdateFinalTestSteal();
                    break;

                case TutorialBeat.AwaitContinue:
                    ContinueTutorial();
                    break;

                case TutorialBeat.Inactive:
                    RestartTutorialFromDebug();
                    break;
            }
        }

        private void ContinueTutorial()
        {
            if (_beat != TutorialBeat.AwaitContinue)
            {
                return;
            }

            _audio?.PlayContinue();
            Time.timeScale = 1f;
            _hud.SetContinueVisible(false);
            _hud.HideTutorialMessage();
            var continuation = _continueAction;
            _continueAction = null;
            continuation?.Invoke();
        }

        private void PauseForContinue(
            string message,
            Action continuation,
            string continueLabel = "CONTINUE")
        {
            _beat = TutorialBeat.AwaitContinue;
            _beatElapsed = 0f;
            _continueAction = continuation;
            _hud.HideWorldPrompt();
            _hud.SetTutorialMessage(message);
            _hud.SetContinueLabel(continueLabel);
            _hud.SetContinueVisible(true);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            Time.timeScale = 0f;
        }

        private void ResetThief()
        {
            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStartPosition;
            _thiefDirectionInitialized = false;
            _thiefWalking = false;
            SetThiefMotion(Vector2.right, false, true);
            _thief.SetCarryingPhone(false);
            _thief.SetReaching(false);
            _thief.SetAngry(false);
            _thief.ClearActionLabel();
        }

        private void SetPhase(AttemptPhase phase, string feedback)
        {
            _phase = phase;
            _hud.SetPhase(phase, feedback);
        }

        private void ChangeBeat(TutorialBeat beat)
        {
            _beat = beat;
            _beatElapsed = 0f;
        }

        private static string[] BuildSequentialFrameNames(int frameCount)
        {
            var frameNames = new string[Mathf.Max(0, frameCount)];
            for (var index = 0; index < frameNames.Length; index++)
            {
                frameNames[index] = (index + 1).ToString("D4");
            }

            return frameNames;
        }

        private static string[] BuildIndexedFrameNames(string prefix, int frameCount)
        {
            var frameNames = new string[Mathf.Max(0, frameCount)];
            for (var index = 0; index < frameNames.Length; index++)
            {
                frameNames[index] = $"{prefix}_{index:D2}";
            }

            return frameNames;
        }

        private static Sprite[] LoadTutorialTargetFrames(
            string resourceRoot,
            string[] frameNames,
            string clipName)
        {
            var frames = new Sprite[frameNames.Length];
            for (var index = 0; index < frameNames.Length; index++)
            {
                var frameName = frameNames[index];
                var resourcePath = $"{resourceRoot}/{frameName}";
                var texture = Resources.Load<Texture2D>(resourcePath);
                if (texture == null)
                {
                    Debug.LogError(
                        "[BusStopTutorial] Missing tutorial character frame at " +
                        $"Resources/{resourcePath}");
                    return Array.Empty<Sprite>();
                }

                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                var pivot = new Vector2(
                    0.5f,
                    Mathf.Clamp01(
                        (texture.height - RuntimeCharacterAnchorYFromTop) /
                        texture.height));
                var sprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    pivot,
                    100f);
                sprite.name = $"{clipName}-{frameName}";
                frames[index] = sprite;
            }

            return frames;
        }

        private static Sprite[] LoadThiefFrames(
            string resourceRoot,
            string[] frameNames,
            string clipName)
        {
            var frames = new Sprite[frameNames.Length];
            for (var index = 0; index < frameNames.Length; index++)
            {
                var frameName = frameNames[index];
                var resourcePath = $"{resourceRoot}/{frameName}";
                var texture = Resources.Load<Texture2D>(resourcePath);
                if (texture == null)
                {
                    Debug.LogError(
                        "[BusStopTutorial] Missing thief-03 frame at " +
                        $"Resources/{resourcePath}");
                    return Array.Empty<Sprite>();
                }

                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                var pivot = new Vector2(
                    0.5f,
                    Mathf.Clamp01(
                        (texture.height - RuntimeCharacterAnchorYFromTop) /
                        texture.height));
                var sprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    pivot,
                    100f);
                sprite.name = $"{clipName}-{frameName}";
                frames[index] = sprite;
            }

            return frames;
        }

        private static Vector3[] LoadCatalogPhoneSockets(
            string characterId,
            string animationName,
            int frameCount,
            float characterCanvasHeight,
            float phoneHeight)
        {
            var sockets = PrototypePhoneSocketCatalog.LocalPositions(
                characterId,
                animationName,
                frameCount,
                characterCanvasHeight,
                phoneHeight,
                out _);
            if (sockets.Length == 0)
            {
                Debug.LogError(
                    $"[BusStopTutorial] Missing catalog phone sockets for " +
                    $"{characterId} / {animationName}.");
            }

            return sockets;
        }

        private static Vector3 FirstSocketOrZero(Vector3[] sockets)
        {
            return sockets != null && sockets.Length > 0
                ? sockets[0]
                : Vector3.zero;
        }

        private static Vector3[] OffsetPhoneSockets(
            Vector3[] sockets,
            float characterCanvasHeight,
            Vector2 runtimePixelOffset)
        {
            if (sockets == null || sockets.Length == 0)
            {
                return sockets;
            }

            var pixelsToWorld = characterCanvasHeight / RuntimeFrameSize;
            var localOffset = new Vector3(
                runtimePixelOffset.x * pixelsToWorld,
                runtimePixelOffset.y * pixelsToWorld,
                0f);
            for (var index = 0; index < sockets.Length; index++)
            {
                sockets[index] += localOffset;
            }

            return sockets;
        }

        private void PlayChatTargetClip(
            Sprite[] frames,
            Vector3[] phoneSockets,
            float canvasHeight)
        {
            _chatTarget.SetPhoneSpriteFrameSockets(phoneSockets);
            _chatTarget.SetSpriteClipAtHeight(
                frames,
                ChatCharacterFramesPerSecond,
                canvasHeight,
                true);
        }

        private void PlayChatTargetAngryClip()
        {
            _chatTarget.SetPhoneSpriteFrameSockets(_chatTargetAngryPhoneSockets);
            _chatTarget.SetSpriteClipAtHeight(
                _chatTargetAngryFrames,
                ChatTargetAngryFramesPerSecond,
                ChatTargetAngryCanvasHeight,
                true,
                0,
                false);
        }

        private void PlayChatFriendClip(
            Sprite[] frames,
            float canvasHeight)
        {
            _chatFriend.SetSpriteClipAtHeight(
                frames,
                ChatCharacterFramesPerSecond,
                canvasHeight,
                true);
        }

        private void SetThiefMotion(
            Vector2 direction,
            bool walking,
            bool force = false)
        {
            if (_thief == null || direction.sqrMagnitude <= 0.001f)
            {
                return;
            }

            _thief.SetFacing(direction, force);
            var resolvedDirection = Mathf.Abs(direction.x) >= Mathf.Abs(direction.y)
                ? direction.x < 0f
                    ? ThiefCardinalDirection.West
                    : ThiefCardinalDirection.East
                : direction.y < 0f
                    ? ThiefCardinalDirection.South
                    : ThiefCardinalDirection.North;
            if (!force &&
                _thiefDirectionInitialized &&
                _thiefDirection == resolvedDirection &&
                _thiefWalking == walking)
            {
                return;
            }

            var frames = walking
                ? resolvedDirection switch
                {
                    ThiefCardinalDirection.South => _thiefWalkingSouthFrames,
                    ThiefCardinalDirection.North => _thiefWalkingNorthFrames,
                    ThiefCardinalDirection.West => _thiefWalkingWestFrames,
                    _ => _thiefWalkingEastFrames
                }
                : resolvedDirection switch
                {
                    ThiefCardinalDirection.South => _thiefIdleSouthFrames,
                    ThiefCardinalDirection.North => _thiefIdleNorthFrames,
                    ThiefCardinalDirection.West => _thiefIdleWestFrames,
                    _ => _thiefIdleEastFrames
                };
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            var canvasHeight = walking
                ? resolvedDirection switch
                {
                    ThiefCardinalDirection.South => ThiefWalkingSouthCanvasHeight,
                    ThiefCardinalDirection.North => ThiefWalkingNorthCanvasHeight,
                    ThiefCardinalDirection.West => ThiefWalkingWestCanvasHeight,
                    _ => ThiefWalkingEastCanvasHeight
                }
                : resolvedDirection switch
                {
                    ThiefCardinalDirection.South => ThiefIdleSouthCanvasHeight,
                    ThiefCardinalDirection.North => ThiefIdleNorthCanvasHeight,
                    ThiefCardinalDirection.West => ThiefIdleWestCanvasHeight,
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
            var frames = _thiefDirection == ThiefCardinalDirection.East
                ? _thiefStealingEastFrames
                : _thiefStealingWestFrames;
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _thiefWalking = false;
            _thief.SetSpriteClipAtHeight(
                frames,
                ThiefStealingFramesPerSecond,
                ThiefStealingCanvasHeight,
                false,
                frameIndex);
        }

        private Vector2 CurrentThiefDirection()
        {
            return _thiefDirection switch
            {
                ThiefCardinalDirection.South => Vector2.down,
                ThiefCardinalDirection.North => Vector2.up,
                ThiefCardinalDirection.West => Vector2.left,
                _ => Vector2.right
            };
        }

        private void MovePerson(
            TutorialGeometryPerson person,
            Vector3 destination,
            float speed)
        {
            if (person == _thief)
            {
                MoveThiefCardinal(destination, speed);
                return;
            }

            var direction = destination - person.transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                person.SetFacing(direction.normalized);
            }

            person.transform.position = Vector3.MoveTowards(
                person.transform.position,
                destination,
                speed * Time.deltaTime);
        }

        private void MoveThiefCardinal(Vector3 destination, float speed)
        {
            var current = _thief.transform.position;
            var delta = destination - current;
            Vector3 legDestination;
            if (Mathf.Abs(delta.x) > 0.001f)
            {
                legDestination = new Vector3(destination.x, current.y, destination.z);
            }
            else if (Mathf.Abs(delta.y) > 0.001f)
            {
                legDestination = new Vector3(current.x, destination.y, destination.z);
            }
            else
            {
                _thief.transform.position = destination;
                SetThiefMotion(CurrentThiefDirection(), false);
                return;
            }

            var legDirection = legDestination - current;
            Debug.Assert(
                Mathf.Abs(legDirection.x) <= 0.001f ||
                Mathf.Abs(legDirection.y) <= 0.001f,
                "Tutorial thief movement must stay on one cardinal axis.");
            SetThiefMotion(legDirection, true);
            _thief.transform.position = Vector3.MoveTowards(
                current,
                legDestination,
                speed * Time.deltaTime);
        }

        private Vector3 ReplacementContactPoint()
        {
            return _replacement.transform.position + Vector3.right * 0.62f;
        }

        private static Vector3 ReplacementApproachDestination(
            Vector3 current,
            Vector3 contactPoint)
        {
            if (current.y < ReplacementApproachLaneY - 0.001f)
            {
                return new Vector3(current.x, ReplacementApproachLaneY, contactPoint.z);
            }

            if (Mathf.Abs(current.x - contactPoint.x) > 0.001f)
            {
                return new Vector3(
                    contactPoint.x,
                    ReplacementApproachLaneY,
                    contactPoint.z);
            }

            return contactPoint;
        }

        private Vector3 ChatContactPoint()
        {
            return _chatTarget.transform.position + Vector3.left * 0.62f;
        }

        private static Vector3 FinalTestContactPoint(TutorialGeometryPerson target)
        {
            var approachSide = target.transform.position.x >= ThiefStartPosition.x
                ? Vector3.left
                : Vector3.right;
            return target.transform.position + approachSide * 0.62f;
        }

        private void OnDisable()
        {
            if (Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
        }
    }

    /// <summary>
    /// PROTOTYPE-ONLY tutorial moment controller. Press P to show or hide it.
    /// </summary>
    public sealed class PrototypeTutorialMomentDebugPanel : MonoBehaviour
    {
        private GameObject _panel;
        private Text _momentText;
        private Func<string> _currentMoment;
        private Action _nextMoment;
        private Action _restartTutorial;

        public void Initialize(
            Canvas canvas,
            Func<string> currentMoment,
            Action nextMoment,
            Action restartTutorial)
        {
            _currentMoment = currentMoment;
            _nextMoment = nextMoment;
            _restartTutorial = restartTutorial;
            BuildPanel(canvas);
            _panel.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.pKey.wasPressedThisFrame)
            {
                _panel.SetActive(!_panel.activeSelf);
            }

            if (_panel.activeSelf && _momentText != null)
            {
                _momentText.text = _currentMoment?.Invoke() ?? "Moment unavailable";
            }
        }

        private void BuildPanel(Canvas canvas)
        {
            _panel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "[DEBUG] Tutorial Moment Controls",
                Vector2.zero,
                Vector2.zero,
                new Vector2(20f, 26f),
                new Vector2(500f, 164f),
                new Color(0.025f, 0.06f, 0.065f, 0.97f));
            _panel.transform.SetAsLastSibling();

            PrototypeUIFactory.CreateText(
                _panel.transform,
                "Tutorial Moment Debug Title",
                "DEBUG TUTORIAL MOMENTS  •  P: HIDE",
                18,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -12f),
                new Vector2(450f, 28f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            _momentText = PrototypeUIFactory.CreateText(
                _panel.transform,
                "Current Tutorial Moment",
                string.Empty,
                21,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -48f),
                new Vector2(460f, 34f),
                Color.white);

            PrototypeUIFactory.CreateButton(
                _panel.transform,
                "Next Tutorial Moment",
                "NEXT MOMENT  ▶",
                new Vector2(-116f, 18f),
                new Vector2(230f, 48f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                () =>
                {
                    _nextMoment?.Invoke();
                    if (_momentText != null)
                    {
                        _momentText.text =
                            _currentMoment?.Invoke() ?? "Moment unavailable";
                    }
                });

            PrototypeUIFactory.CreateButton(
                _panel.transform,
                "Restart Tutorial Debug",
                "RESTART",
                new Vector2(134f, 18f),
                new Vector2(190f, 48f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                () =>
                {
                    _restartTutorial?.Invoke();
                    if (_momentText != null)
                    {
                        _momentText.text =
                            _currentMoment?.Invoke() ?? "Moment unavailable";
                    }
                });
        }
    }
}
