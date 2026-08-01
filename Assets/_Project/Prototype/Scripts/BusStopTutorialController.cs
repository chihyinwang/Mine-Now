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
        [Serializable]
        private sealed class RuntimePhoneSocketDocument
        {
            public RuntimePhoneSocketPlacement[] placements =
                Array.Empty<RuntimePhoneSocketPlacement>();
        }

        [Serializable]
        private sealed class RuntimePhoneSocketPlacement
        {
            public RuntimePhoneSocketFrame[] frames =
                Array.Empty<RuntimePhoneSocketFrame>();
        }

        [Serializable]
        private sealed class RuntimePhoneSocketFrame
        {
            public string clip = string.Empty;
            public int clipIndex = -1;
            public int x = -1;
            public int y = -1;
            public bool visible = false;
        }

        private const float WelcomeDuration = 3.5f;
        private const float AttentionDemoLeadIn = 0.65f;
        private const float ApproachSpeed = 1.4f;
        private const float ReturnSpeed = 2.15f;
        private const float StealDuration = ThiefController.StealDurationSeconds;
        private const float ChatAttentionReturnTime = 1.65f;
        private const float ChatGreetingDuration = 2.25f;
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
        private const string TutorialTargetExposedPhoneResourcePath =
            "Prototype/Art/Phone/phone-tote-b-half-exposed";
        private const string TutorialTargetExposedPhoneHighlightResourcePath =
            "Prototype/Art/Phone/phone-tote-b-half-exposed-highlight";
        private const string ChatTargetWalkingResourceRoot =
            "Prototype/Art/TargetBackpocket01/WalkingEast/Loop";
        private const string ChatTargetGreetingResourceRoot =
            "Prototype/Art/TargetBackpocket01/GreetingEast/Loop";
        private const string ChatTargetTalkingResourceRoot =
            "Prototype/Art/TargetBackpocket01/TalkingEast/Loop";
        private const string ChatTargetAngryResourceRoot =
            "Prototype/Art/TargetBackpocket01/AngryWest/Action";
        private const string ChatTargetWalkingSocketsResourcePath =
            "Prototype/Art/TargetBackpocket01/WalkingEast/phone-sockets";
        private const string ChatTargetGreetingSocketsResourcePath =
            "Prototype/Art/TargetBackpocket01/GreetingEast/phone-sockets";
        private const string ChatTargetTalkingSocketsResourcePath =
            "Prototype/Art/TargetBackpocket01/TalkingEast/phone-sockets";
        private const string ChatTargetAngrySocketsResourcePath =
            "Prototype/Art/TargetBackpocket01/AngryWest/phone-sockets";
        private const string ChatFriendWalkingWestResourceRoot =
            "Prototype/Art/Npc08/WalkingWest/Loop";
        private const string ChatFriendWalkingEastResourceRoot =
            "Prototype/Art/Npc08/WalkingEast/Loop";
        private const string ChatFriendGreetingResourceRoot =
            "Prototype/Art/Npc08/GreetingWest/Loop";
        private const string ChatFriendTalkingResourceRoot =
            "Prototype/Art/Npc08/TalkingWest/Loop";
        private const string BackpocketPhoneResourcePath =
            "Prototype/Art/Phone/phone-backpocket-half-exposed";
        private const string BackpocketPhoneHighlightResourcePath =
            "Prototype/Art/Phone/phone-backpocket-half-exposed-highlight";
        private const string ThiefIdleSouthResourceRoot =
            "Prototype/Art/Thief03/IdleSouth";
        private const string ThiefIdleNorthResourceRoot =
            "Prototype/Art/Thief03/IdleNorth";
        private const string ThiefIdleWestResourceRoot =
            "Prototype/Art/Thief03/IdleWest";
        private const string ThiefIdleEastResourceRoot =
            "Prototype/Art/Thief03/IdleEast";
        private const string ThiefWalkingSouthResourceRoot =
            "Prototype/Art/Thief03/WalkingSouth/Loop";
        private const string ThiefWalkingNorthResourceRoot =
            "Prototype/Art/Thief03/WalkingNorth/Loop";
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
        private const float TutorialTargetExposedPhoneHeight = 0.18f;
        private const int TutorialTargetPhoneSortingOrder = 36;
        private const float ReplacementWaitingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 125f;
        private const float ReplacementWalkingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 126.5f;
        private const float ReplacementReadingCanvasHeight =
            TutorialCharacterVisibleHeight * 139f / 132f;
        private const float ReplacementExposedPhoneHeight = 0.18f;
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
        private const float ThiefIdleSouthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 89f;
        private const float ThiefIdleNorthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 89f;
        private const float ThiefIdleWestCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 87f;
        private const float ThiefIdleEastCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 87f;
        private const float ThiefWalkingSouthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 92f;
        private const float ThiefWalkingNorthCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 90f;
        private const float ThiefWalkingWestCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 83f;
        private const float ThiefWalkingEastCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 83f;
        private const float ThiefStealingCanvasHeight =
            TutorialCharacterVisibleHeight * 160f / 86f;
        private const float RuntimeCharacterAnchorYFromTop = 138f;
        private const float OriginalTutorialCanvasHeight = 1.7f;
        private const float ThiefWalkingFramesPerSecond = 10f;
        private const float ThiefStealingFramesPerSecond = 12f;
        private const float RuntimeFrameSize = 160f;
        private const float RuntimeFrameCentreX = 80f;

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
        private static readonly string[] ThiefWalkingFrameNames =
            BuildSequentialFrameNames(10);
        private static readonly string[] ThiefStealingFrameNames =
            BuildSequentialFrameNames(41);

        private static readonly Vector2 SignDirection = new(-1f, 0.15f);
        private static readonly Vector3 TutorialTargetPhoneNorthSocket =
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.575f, 0f),
                TutorialTargetBackCanvasHeight);
        private static readonly Vector3 TutorialTargetPhoneWestSocket =
            ScaleTutorialSocket(
                new Vector3(0.135f, 0.770f, 0f),
                TutorialTargetReadingCanvasHeight);
        private static readonly Vector3 ReplacementPhoneWaitingNorthSocket =
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.807f, 0f),
                ReplacementWaitingCanvasHeight);
        private static readonly Vector3 ReplacementPhoneReadingWestSocket =
            ScaleTutorialSocket(
                new Vector3(0.159f, 0.783f, 0f),
                ReplacementReadingCanvasHeight);
        private static readonly Vector3[] ReplacementPhoneWalkingNorthSockets =
        {
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.807f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.795f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.795f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.795f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.795f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.196f, 0.807f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.196f, 0.807f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.196f, 0.795f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.196f, 0.807f, 0f),
                ReplacementWalkingCanvasHeight),
            ScaleTutorialSocket(
                new Vector3(-0.208f, 0.807f, 0f),
                ReplacementWalkingCanvasHeight)
        };
        private static readonly Vector3 SignTargetPosition = new(4.55f, 1.08f, 0f);
        private static readonly Vector3 SignTargetExitPosition = new(8.9f, 0.95f, 0f);
        private static readonly Vector3 ReplacementWaitingPosition = new(4.55f, -1.25f, 0f);
        private static readonly Vector3 ThiefStartPosition = new(0.15f, -2.35f, 0f);
        private static readonly Vector3 ChatTargetStart = new(-0.25f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendStart = new(5.25f, -1.05f, 0f);
        private static readonly Vector3 ChatTargetPosition = new(1.65f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendPosition = new(2.78f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendExit = new(6.5f, -1.05f, 0f);

        private enum TutorialBeat
        {
            Inactive,
            Welcome,
            AwaitSignSelection,
            AttentionDemoFull,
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
        private Vector3[] _chatTargetAngryPhoneSockets;
        private Sprite _tutorialTargetExposedPhone;
        private Sprite _tutorialTargetExposedPhoneHighlight;
        private Sprite _backpocketPhone;
        private Sprite _backpocketPhoneHighlight;
        private ThiefCardinalDirection _thiefDirection;
        private bool _thiefDirectionInitialized;
        private bool _thiefWalking;

        public void Initialize(Transform root)
        {
            BuildPeople(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<PrototypeHUD>();
            _hud.Initialize(
                canvas,
                Send,
                CancelSelection,
                Abort,
                Restart,
                ContinueTutorial);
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
                ThiefWalkingFrameNames,
                "thief-03-walking-south");
            _thiefWalkingNorthFrames = LoadThiefFrames(
                ThiefWalkingNorthResourceRoot,
                ThiefWalkingFrameNames,
                "thief-03-walking-north");
            _thiefWalkingWestFrames = LoadThiefFrames(
                ThiefWalkingWestResourceRoot,
                ThiefWalkingFrameNames,
                "thief-03-walking-west");
            _thiefWalkingEastFrames = LoadThiefFrames(
                ThiefWalkingEastResourceRoot,
                ThiefWalkingFrameNames,
                "thief-03-walking-east");
            _thiefStealingWestFrames = LoadThiefFrames(
                ThiefStealingWestResourceRoot,
                ThiefStealingFrameNames,
                "thief-03-stealing-west");
            _thiefStealingEastFrames = LoadThiefFrames(
                ThiefStealingEastResourceRoot,
                ThiefStealingFrameNames,
                "thief-03-stealing-east");
            _chatTargetWalkingPhoneSockets = LoadRuntimePhoneSockets(
                ChatTargetWalkingSocketsResourcePath,
                "Loop",
                ChatTargetWalkingFrameNames.Length,
                ChatTargetWalkingCanvasHeight);
            _chatTargetGreetingPhoneSockets = LoadRuntimePhoneSockets(
                ChatTargetGreetingSocketsResourcePath,
                "Loop",
                ChatTargetGreetingFrameNames.Length,
                ChatTargetGreetingCanvasHeight);
            _chatTargetTalkingPhoneSockets = LoadRuntimePhoneSockets(
                ChatTargetTalkingSocketsResourcePath,
                "Loop",
                ChatTargetTalkingFrameNames.Length,
                ChatTargetTalkingCanvasHeight);
            _chatTargetAngryPhoneSockets = LoadRuntimePhoneSockets(
                ChatTargetAngrySocketsResourcePath,
                "Action",
                ChatTargetAngryFrameNames.Length,
                ChatTargetAngryCanvasHeight);
            _tutorialTargetExposedPhone = LoadTutorialTargetSingleSprite(
                TutorialTargetExposedPhoneResourcePath,
                "phone-tote-b-half-exposed");
            _tutorialTargetExposedPhoneHighlight = LoadTutorialTargetSingleSprite(
                TutorialTargetExposedPhoneHighlightResourcePath,
                "phone-tote-b-half-exposed-highlight");
            _backpocketPhone = LoadTutorialTargetSingleSprite(
                BackpocketPhoneResourcePath,
                "phone-backpocket-half-exposed");
            _backpocketPhoneHighlight = LoadTutorialTargetSingleSprite(
                BackpocketPhoneHighlightResourcePath,
                "phone-backpocket-half-exposed-highlight");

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
            _signTarget.ConfigurePhoneSprite(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight,
                TutorialTargetExposedPhoneHeight,
                TutorialTargetPhoneNorthSocket,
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
            _replacement.ConfigurePhoneSprite(
                _tutorialTargetExposedPhone,
                _tutorialTargetExposedPhoneHighlight,
                ReplacementExposedPhoneHeight,
                ReplacementPhoneWaitingNorthSocket,
                ReplacementPhoneSortingOrder);
            _chatTarget = CreatePerson(
                root,
                "Chat Target — Abort Practice",
                "TARGET 2",
                ChatTargetStart,
                new Color(0.26f, 0.64f, 0.95f, 1f),
                false,
                true);
            _chatTarget.ConfigureSpriteVisual(
                _chatTargetWalkingFrames,
                ChatCharacterFramesPerSecond,
                ChatTargetWalkingCanvasHeight,
                Vector3.zero);
            _chatTarget.ConfigurePhoneSprite(
                _backpocketPhone,
                _backpocketPhoneHighlight,
                ChatTargetPhoneHeight,
                FirstSocketOrZero(_chatTargetWalkingPhoneSockets),
                ChatTargetPhoneSortingOrder);
            _chatFriend = CreatePerson(
                root,
                "Chat Partner",
                "FRIEND",
                ChatFriendStart,
                new Color(0.72f, 0.42f, 0.94f, 1f),
                false,
                false);
            _chatFriend.ConfigureSpriteVisual(
                _chatFriendWalkingWestFrames,
                ChatCharacterFramesPerSecond,
                ChatFriendWalkingCanvasHeight,
                Vector3.zero);
            _thief = CreatePerson(
                root,
                "Player Thief",
                "PLAYER",
                ThiefStartPosition,
                new Color(0.94f, 0.26f, 0.28f, 1f),
                false,
                false);
            _thief.ConfigureSpriteVisual(
                _thiefIdleEastFrames,
                1f,
                ThiefIdleEastCanvasHeight,
                Vector3.zero);
            _signTarget.SetActionLabelsVisible(false);
            _replacement.SetActionLabelsVisible(false);
            _chatTarget.SetActionLabelsVisible(false);
            _chatFriend.SetActionLabelsVisible(false);
            _thief.SetActionLabelsVisible(false);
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
            _continueAction = null;
            _beatElapsed = 0f;
            _stealElapsed = 0f;
            _chatAttemptElapsed = 0f;
            _attemptIsChat = false;
            _chatEnding = false;
            _chatFriendLeaving = false;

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
                TutorialTargetPhoneNorthSocket,
                TutorialTargetPhoneSortingOrder);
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
                ReplacementPhoneWaitingNorthSocket,
                ReplacementPhoneSortingOrder);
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
            _hud.SetInstruction("Take a look around the bus stop.");
            _hud.SetTutorialMessage(
                "Welcome! Let's get you ready for your first job.");
            SetDebugMoment("01  WELCOME");
            ChangeBeat(TutorialBeat.Welcome);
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
                case TutorialBeat.Welcome:
                    if (_beatElapsed >= WelcomeDuration)
                    {
                        BeginSignSelection();
                    }
                    break;

                case TutorialBeat.AwaitSignSelection:
                case TutorialBeat.AwaitReplacementSelection:
                case TutorialBeat.AwaitReplacementSend:
                case TutorialBeat.AwaitChatSelection:
                case TutorialBeat.AwaitChatSend:
                    UpdateSelectionInput();
                    break;

                case TutorialBeat.AttentionDemoFull:
                    if (_beatElapsed >= AttentionDemoLeadIn)
                    {
                        _signTarget.StartLookingAtSign(SignDirection, false);
                        _signTarget.SetSpriteAnimationPlaying(true);
                        ChangeBeat(TutorialBeat.AttentionDemoNarrowing);
                    }
                    break;

                case TutorialBeat.AttentionDemoNarrowing:
                    if (_signTarget.IsFullyNarrowed)
                    {
                        PauseForContinue(
                            DistractedLessonCopy(),
                            BeginAttentionRecovery);
                    }
                    break;

                case TutorialBeat.AttentionDemoExpanding:
                    if (_signTarget.IsFullyAlert)
                    {
                        PauseForContinue(
                            AlertLessonCopy(),
                            BeginBusStopSwap);
                    }
                    break;

                case TutorialBeat.SwapAtBusStop:
                    UpdateBusStopSwap();
                    break;

                case TutorialBeat.ReplacementApproach:
                    UpdateApproach(_replacement, ReplacementContactPoint());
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
            }
        }

        private void BeginSignSelection()
        {
            _selectionTarget = _signTarget;
            _hud.SetInstruction("Click the person at the front of the line.");
            _hud.SetTutorialMessage(
                "You're the thief. Your job is to find a suitable target and steal their " +
                "phone. Start with the person at the front of the line — click them to " +
                "take a closer look.");
            _hud.SetContinueVisible(false);
            SetDebugMoment("02  FIND A SUITABLE TARGET");
            ChangeBeat(TutorialBeat.AwaitSignSelection);
        }

        private void SelectSignTarget()
        {
            _selectedTarget = _signTarget;
            _signTarget.SetSelected(true);
            _signTarget.SetAwarenessVisible(false);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Notice the phone sticking out of their tote bag.");
            SetDebugMoment("03  PHONE OUT IN THE OPEN");
            PauseForContinue(
                "Good eye. Now that you've selected them, their exposed phone flashes " +
                "bright pink as a visual hint. A phone out in the open is the first " +
                "sign of a suitable target.",
                BeginAttentionDemo);
        }

        private void BeginAttentionDemo()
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
                TutorialTargetPhoneWestSocket,
                TutorialTargetPhoneSortingOrder);
            _signTarget.SetTalking(false, Vector2.up);
            _signTarget.SetFacing(Vector2.up, true);
            _signTarget.SetAttention(false, Vector2.up, true);
            _signTarget.SetAwarenessVisible(true);
            _signTarget.SetActionLabel("READING BUS INFO");
            _hud.SetInstruction("Watch the yellow area shrink from 360° to 45°.");
            _hud.SetTutorialMessage(DistractedLessonCopy());
            _hud.SetContinueVisible(false);
            SetDebugMoment("04  DISTRACTED: 360° → 45°");
            ChangeBeat(TutorialBeat.AttentionDemoFull);
        }

        private static string DistractedLessonCopy()
        {
            return "Watch their movements closely. They're focused on the bus-stop " +
                   "information, not on what's happening around them — that means " +
                   "they're distracted. When the yellow area narrows to 45°, that " +
                   "confirms they're distracted.";
        }

        private void BeginAttentionRecovery()
        {
            _signTarget.SetSpriteAnimationPlaying(
                false,
                TutorialTargetReadingFrameNames.Length - 1);
            _signTarget.StopLookingAtSign(Vector2.left);
            _signTarget.SetAwarenessVisible(true);
            _hud.SetInstruction("Watch the yellow area return from 45° to 360°.");
            _hud.SetTutorialMessage(AlertLessonCopy());
            _hud.SetContinueVisible(false);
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
                ReplacementPhoneWalkingNorthSockets[0],
                ReplacementPhoneSortingOrder);
            _replacement.SetPhoneSpriteFrameSockets(
                ReplacementPhoneWalkingNorthSockets);
            _replacement.SetPhoneExposed(true);
            _replacement.SetFacing(
                (SignTargetPosition - ReplacementWaitingPosition).normalized);
            _replacement.SetActionLabel("MOVING FORWARD");
            _selectionTarget = null;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("The first person leaves; the next person moves forward.");
            _hud.SetTutorialMessage(
                "Let this one go. The person behind them is moving up to the sign.");
            _hud.SetContinueVisible(false);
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
                ReplacementPhoneReadingWestSocket,
                ReplacementPhoneSortingOrder);
            _replacement.SetPhoneExposed(true);
            _replacement.StartLookingAtSign(SignDirection);
            _replacement.SetAwarenessVisible(false);
            _selectionTarget = _replacement;
            _selectedTarget = null;
            _hud.SetInstruction("Click the person now reading the sign.");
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
            _replacement.SetAwarenessVisible(true);
            _hud.SetActionTarget(_replacement.transform);
            SetPhase(AttemptPhase.Focus, string.Empty);
            _hud.SetInstruction("Both clues are there. Press Send.");
            _hud.SetTutorialMessage(
                "This is the opening you want: the phone is out, and their attention is " +
                "on the sign. Press SEND.");
            _hud.SetActionHighlight(TutorialActionHighlight.Send);
            SetDebugMoment("08  SEND");
            ChangeBeat(TutorialBeat.AwaitReplacementSend);
        }

        private void Send()
        {
            if (_phase != AttemptPhase.Focus || _selectedTarget == null)
            {
                _hud.SetFeedback(
                    "SEND is unavailable until you select the person named in the instruction.");
                return;
            }

            _attemptIsChat = _selectedTarget == _chatTarget;
            _stealElapsed = 0f;
            _chatAttemptElapsed = 0f;
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            SetPhase(AttemptPhase.Approaching, string.Empty);

            if (_attemptIsChat)
            {
                _hud.SetAbortVisible(true);
                _hud.SetInstruction("Keep watching the target.");
                _hud.SetTutorialMessage(
                    "You're moving in. Keep an eye on that yellow area; if it starts " +
                    "opening up, her attention is coming back.");
                SetDebugMoment("13  WATCH THE ABORT ATTEMPT");
                ChangeBeat(TutorialBeat.ChatApproach);
            }
            else
            {
                _hud.SetAbortVisible(false);
                _hud.SetInstruction("The thief is moving in.");
                _hud.SetTutorialMessage(
                    "You're on the move. The phone is still out, and they're still busy " +
                    "with the sign.");
                SetDebugMoment("09  SUCCESSFUL ATTEMPT");
                ChangeBeat(TutorialBeat.ReplacementApproach);
            }
        }

        private void UpdateApproach(
            TutorialGeometryPerson target,
            Vector3 contactPoint)
        {
            MovePerson(_thief, contactPoint, ApproachSpeed);
            if (Vector3.Distance(_thief.transform.position, contactPoint) > 0.035f)
            {
                return;
            }

            _thief.transform.position = contactPoint;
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
            _hud.SetInstruction("Watch the two people meet.");
            _hud.SetTutorialMessage(
                "One more thing: a safe-looking moment can change fast. Watch these two " +
                "greet each other.");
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
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Click the person with the exposed phone.");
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
            _chatTarget.SetAwarenessVisible(true);
            _hud.SetActionTarget(_chatTarget.transform);
            SetPhase(AttemptPhase.Focus, string.Empty);
            _hud.SetInstruction("Press Send, then keep watching.");
            _hud.SetTutorialMessage(
                "Looks good for now. Press SEND — but don't look away. This moment " +
                "might not last.");
            _hud.SetActionHighlight(TutorialActionHighlight.Send);
            SetDebugMoment("13  SEND, THEN KEEP WATCHING");
            ChangeBeat(TutorialBeat.AwaitChatSend);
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
            _hud.SetInstruction("Abort before the yellow area reaches 360°.");
            _hud.SetTutorialMessage(
                "She's turning back — that yellow area is opening up. ABORT now, " +
                "before it reaches 360°!");
            SetDebugMoment("14  ABORT NOW");
        }

        private void Abort()
        {
            if (!_attemptIsChat)
            {
                _hud.SetFeedback(
                    "No need to ABORT here — the phone is still exposed and the target is still distracted.");
                return;
            }

            if (_phase != AttemptPhase.Approaching &&
                _phase != AttemptPhase.Stealing)
            {
                _hud.SetFeedback(
                    "ABORT is only available after the thief has started approaching.");
                return;
            }

            if (!_chatEnding)
            {
                _hud.SetFeedback(
                    "Not yet — she is still distracted. ABORT when the yellow area starts opening.");
                return;
            }

            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _thief.SetReaching(false);
            SetThiefMotion(CurrentThiefDirection(), false, true);
            _selectedTarget?.SetSelected(false);
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("The thief is backing away.");
            _hud.SetTutorialMessage(
                "Good call. You spotted the change and pulled out in time.");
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
            SetPhase(AttemptPhase.Resolved, "CAUGHT!");
            _hud.SetRestartLabel("RETRY");
            _hud.SetInstruction("Press Retry and try the Abort once more.");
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

            _thief.SetCarryingPhone(false);
            _chatTarget.SetGreeting(false);
            _chatTarget.SetSelected(false);
            _chatTarget.SetAwarenessVisible(false);
            _selectionTarget = null;
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Resolved, string.Empty);
            SetDebugMoment("16  TUTORIAL COMPLETE");
            PauseForContinue(
                "Perfect. You backed out before she noticed. That's the whole loop: " +
                "spot the opening, SEND, and ABORT when it disappears. You're ready.",
                FinishTutorial);
        }

        private void FinishTutorial()
        {
            Time.timeScale = 1f;
            if (Application.CanStreamedLevelBeLoaded("Scene1Supermarket"))
            {
                SceneManager.LoadScene("Scene1Supermarket");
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
                var feedback = clicked == null
                    ? "Selection cancelled — click the person again when you're ready."
                    : "That is not the person this tutorial is checking. Your selection was cancelled.";
                CancelSelection();
                _hud.SetFeedback(feedback);
            }
            else if (clicked == null)
            {
                _hud.SetFeedback("Select the person, not the background.");
            }
            else
            {
                _hud.SetFeedback(WrongTutorialSelectionMessage());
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
            cancelledTarget?.SetSelected(false);
            cancelledTarget?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetActionHighlight(TutorialActionHighlight.None);

            if (cancelledTarget == _replacement)
            {
                _hud.SetInstruction("Click the person again when you're ready.");
                _hud.SetTutorialMessage(
                    "No rush. Click the person again when you're ready to send the thief.");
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
                case TutorialBeat.Welcome:
                    BeginSignSelection();
                    break;

                case TutorialBeat.AwaitSignSelection:
                    SelectSignTarget();
                    break;

                case TutorialBeat.AttentionDemoFull:
                case TutorialBeat.AttentionDemoNarrowing:
                    _signTarget.StartLookingAtSign(SignDirection);
                    _signTarget.SetSpriteAnimationPlaying(true);
                    _signTarget.SetAwarenessVisible(true);
                    SetDebugMoment("04  DISTRACTED: 360° → 45°");
                    PauseForContinue(
                        DistractedLessonCopy(),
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
                case TutorialBeat.ChatGreeting:
                    _chatTarget.transform.position = ChatTargetPosition;
                    _chatFriend.transform.position = ChatFriendPosition;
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

            Time.timeScale = 1f;
            _hud.SetContinueVisible(false);
            var continuation = _continueAction;
            _continueAction = null;
            continuation?.Invoke();
        }

        private void PauseForContinue(string message, Action continuation)
        {
            _beat = TutorialBeat.AwaitContinue;
            _beatElapsed = 0f;
            _continueAction = continuation;
            _hud.SetTutorialMessage(message);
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

        private static Sprite LoadTutorialTargetSingleSprite(
            string resourcePath,
            string spriteName)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError(
                    $"[BusStopTutorial] Missing sprite at Resources/{resourcePath}");
                return null;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = spriteName;
            return sprite;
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

        private static Vector3[] LoadRuntimePhoneSockets(
            string resourcePath,
            string clipName,
            int frameCount,
            float characterCanvasHeight)
        {
            var socketAsset = Resources.Load<TextAsset>(resourcePath);
            if (socketAsset == null)
            {
                Debug.LogError(
                    $"[BusStopTutorial] Missing phone socket data at Resources/{resourcePath}");
                return Array.Empty<Vector3>();
            }

            var document =
                JsonUtility.FromJson<RuntimePhoneSocketDocument>(socketAsset.text);
            if (document?.placements == null ||
                document.placements.Length == 0 ||
                document.placements[0]?.frames == null)
            {
                Debug.LogError(
                    $"[BusStopTutorial] Invalid phone socket data at Resources/{resourcePath}");
                return Array.Empty<Vector3>();
            }

            var sockets = new Vector3[Mathf.Max(0, frameCount)];
            var found = new bool[sockets.Length];
            var pixelToWorld = characterCanvasHeight / RuntimeFrameSize;
            foreach (var frame in document.placements[0].frames)
            {
                if (frame == null ||
                    frame.clip != clipName ||
                    frame.clipIndex < 0 ||
                    frame.clipIndex >= sockets.Length ||
                    !frame.visible)
                {
                    continue;
                }

                sockets[frame.clipIndex] = new Vector3(
                    (frame.x - RuntimeFrameCentreX) * pixelToWorld,
                    (RuntimeCharacterAnchorYFromTop - frame.y) * pixelToWorld +
                    ChatTargetPhoneHeight * 0.5f,
                    0f);
                found[frame.clipIndex] = true;
            }

            for (var index = 0; index < found.Length; index++)
            {
                if (found[index])
                {
                    continue;
                }

                Debug.LogError(
                    "[BusStopTutorial] Missing visible rear-pocket socket " +
                    $"{clipName}[{index}] at Resources/{resourcePath}");
                return Array.Empty<Vector3>();
            }

            return sockets;
        }

        private static Vector3 FirstSocketOrZero(Vector3[] sockets)
        {
            return sockets != null && sockets.Length > 0
                ? sockets[0]
                : Vector3.zero;
        }

        private static Vector3 ScaleTutorialSocket(
            Vector3 originalSocket,
            float normalizedCanvasHeight)
        {
            var scale = normalizedCanvasHeight / OriginalTutorialCanvasHeight;
            var pivotShift =
                (139f - RuntimeCharacterAnchorYFromTop) *
                normalizedCanvasHeight /
                139f;
            return new Vector3(
                originalSocket.x * scale,
                originalSocket.y * scale - pivotShift,
                originalSocket.z);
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

        private Vector3 ChatContactPoint()
        {
            return _chatTarget.transform.position + Vector3.left * 0.62f;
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
