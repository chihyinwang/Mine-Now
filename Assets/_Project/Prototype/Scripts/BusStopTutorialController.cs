using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public sealed class BusStopTutorialController : MonoBehaviour
    {
        private const float ApproachSpeed = 1.4f;
        private const float ReturnSpeed = 2.15f;
        private const float StealDuration = ThiefController.StealDurationSeconds;
        private const float AbortPromptProgress = (180f - 45f) / (360f - 45f);
        private const float ChatAttentionReturnTime = 1.65f;

        private static readonly Vector3 SignWatcherPosition = new(4.55f, 1.08f, 0f);
        private static readonly Vector3 WatcherExitPosition = new(8.9f, 0.95f, 0f);
        private static readonly Vector3 ReplacementWaitingPosition = new(4.65f, -1.25f, 0f);
        private static readonly Vector3 ThiefStartPosition = new(0.15f, -2.35f, 0f);
        private static readonly Vector3 ChatTargetStart = new(-0.25f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendStart = new(5.25f, -1.05f, 0f);
        private static readonly Vector3 ChatTargetPosition = new(1.65f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendPosition = new(2.78f, -1.05f, 0f);
        private static readonly Vector3 ChatFriendExit = new(6.5f, -1.05f, 0f);

        private enum TutorialBeat
        {
            Inactive,
            WatchSignDemonstration,
            WatchAttentionExpand,
            SwapAtBusStop,
            AwaitReplacementSelection,
            AwaitReplacementSend,
            ReplacementApproach,
            ReplacementSteal,
            ReplacementAbortWithdrawal,
            ChatEntrance,
            ChatGreeting,
            AwaitChatSelection,
            AwaitChatSend,
            ChatApproach,
            ChatSteal,
            AwaitChatAbort,
            ChatWithdrawal,
            Complete,
            AwaitContinue
        }

        private TutorialGeometryPerson _watcher;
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
        private bool _attemptIsChat;
        private bool _chatEnding;
        private bool _chatFriendLeaving;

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

            Restart();
        }

        private void BuildPeople(Transform root)
        {
            _watcher = CreatePerson(
                root,
                "Sign Reader — Demonstration",
                "PERSON 1",
                SignWatcherPosition,
                new Color(0.18f, 0.68f, 0.92f, 1f),
                true,
                false);
            _replacement = CreatePerson(
                root,
                "Replacement Target — Success",
                "TARGET 1",
                ReplacementWaitingPosition,
                new Color(0.24f, 0.78f, 0.55f, 1f),
                true,
                true);
            _chatTarget = CreatePerson(
                root,
                "Chat Target — Abort",
                "TARGET 2",
                ChatTargetStart,
                new Color(0.26f, 0.64f, 0.95f, 1f),
                true,
                true);
            _chatFriend = CreatePerson(
                root,
                "Chat Partner",
                "FRIEND",
                ChatFriendStart,
                new Color(0.72f, 0.42f, 0.94f, 1f),
                false,
                false);
            _thief = CreatePerson(
                root,
                "Player Thief",
                "PLAYER",
                ThiefStartPosition,
                new Color(0.94f, 0.26f, 0.28f, 1f),
                false,
                false);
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
            return person;
        }

        private void Restart()
        {
            Time.timeScale = 1f;
            _continueAction = null;
            _beatElapsed = 0f;
            _stealElapsed = 0f;
            _attemptIsChat = false;
            _chatEnding = false;
            _chatFriendLeaving = false;

            _watcher.gameObject.SetActive(true);
            _watcher.transform.position = SignWatcherPosition;
            _watcher.SetPhoneExposed(false);
            _watcher.SetSelected(false);
            _watcher.SetGreeting(false);
            _watcher.SetTalking(false, Vector2.left);
            _watcher.StartLookingAtSign(new Vector2(-1f, 0.15f));

            _replacement.gameObject.SetActive(true);
            _replacement.transform.position = ReplacementWaitingPosition;
            _replacement.SetPhoneExposed(true);
            _replacement.SetCarryingPhone(false);
            _replacement.SetSelected(false);
            _replacement.SetGreeting(false);
            _replacement.SetTalking(false, Vector2.left);
            _replacement.SetFacing(Vector2.down, true);
            _replacement.SetAttention(false, Vector2.down, true);
            _replacement.SetAwarenessVisible(false);
            _replacement.ClearActionLabel();

            _chatTarget.gameObject.SetActive(false);
            _chatFriend.gameObject.SetActive(false);

            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStartPosition;
            _thief.SetFacing(Vector2.right, true);
            _thief.SetCarryingPhone(false);
            _thief.SetReaching(false);
            _thief.ClearActionLabel();

            _selectionTarget = null;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetSendEnabled(true);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetInstruction("Watch the demonstration at the bus stop.");
            PauseForContinue(
                TutorialBeat.WatchSignDemonstration,
                "Part 1. The person on the right of the bus stop is reading the sign. " +
                "Their head scans up and down, and their monitoring is narrowed to 45 degrees.",
                BeginAttentionReturnDemonstration);
        }

        private void Update()
        {
            if (_beat == TutorialBeat.Inactive || _beat == TutorialBeat.AwaitContinue)
            {
                return;
            }

            _beatElapsed += Time.deltaTime;
            switch (_beat)
            {
                case TutorialBeat.WatchAttentionExpand:
                    if (_watcher.IsFullyAlert)
                    {
                        PauseForContinue(
                            TutorialBeat.WatchAttentionExpand,
                            "They stop reading the sign. The head stops scanning and monitoring " +
                            "returns to a full 360 degrees. This is not a safe moment to steal.",
                            BeginBusStopSwap);
                    }
                    break;

                case TutorialBeat.SwapAtBusStop:
                    MovePerson(_watcher, WatcherExitPosition, 1.35f);
                    MovePerson(_replacement, SignWatcherPosition, 1.15f);
                    if (Vector3.Distance(_replacement.transform.position, SignWatcherPosition) < 0.035f)
                    {
                        _watcher.gameObject.SetActive(false);
                        _replacement.StartLookingAtSign(new Vector2(-1f, 0.15f));
                        PauseForContinue(
                            TutorialBeat.SwapAtBusStop,
                            "The first person leaves. The person who was waiting nearby takes their " +
                            "place, reads the sign, and has an accessible phone. Continue, then select them.",
                            BeginReplacementSelection);
                    }
                    break;

                case TutorialBeat.ReplacementApproach:
                    UpdateApproach(_replacement, ReplacementContactPoint());
                    break;

                case TutorialBeat.ReplacementSteal:
                    UpdateSuccessfulSteal();
                    break;

                case TutorialBeat.ReplacementAbortWithdrawal:
                    UpdateReplacementAbortWithdrawal();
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

                case TutorialBeat.AwaitReplacementSelection:
                case TutorialBeat.AwaitReplacementSend:
                case TutorialBeat.AwaitChatSelection:
                case TutorialBeat.AwaitChatSend:
                    UpdateSelectionInput();
                    break;

                case TutorialBeat.AwaitChatAbort:
                case TutorialBeat.Complete:
                case TutorialBeat.WatchSignDemonstration:
                case TutorialBeat.Inactive:
                case TutorialBeat.AwaitContinue:
                    break;
            }
        }

        private void BeginAttentionReturnDemonstration()
        {
            _watcher.StopLookingAtSign(Vector2.down);
            _hud.SetInstruction("Watch 45 degrees expand back to 360 degrees.");
            ChangeBeat(TutorialBeat.WatchAttentionExpand);
        }

        private void BeginBusStopSwap()
        {
            _watcher.ClearActionLabel();
            _watcher.SetFacing(Vector2.right);
            _replacement.SetFacing((SignWatcherPosition - ReplacementWaitingPosition).normalized);
            _hud.SetInstruction("The first person leaves; another person moves to the sign.");
            ChangeBeat(TutorialBeat.SwapAtBusStop);
        }

        private void BeginReplacementSelection()
        {
            _selectionTarget = _replacement;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Select the person reading the sign.");
            _hud.SetTutorialMessage(
                "Click TARGET 1. Check the pink accessible phone and the 45-degree attention area.");
            _hud.SetContinueVisible(false);
            ChangeBeat(TutorialBeat.AwaitReplacementSelection);
        }

        private void BeginChatSection()
        {
            Time.timeScale = 1f;
            _replacement.gameObject.SetActive(false);
            _thief.transform.position = ThiefStartPosition;
            _thief.SetCarryingPhone(false);
            _thief.SetReaching(false);
            _thief.SetFacing(Vector2.right, true);

            _chatTarget.gameObject.SetActive(true);
            _chatFriend.gameObject.SetActive(true);
            _chatTarget.transform.position = ChatTargetStart;
            _chatFriend.transform.position = ChatFriendStart;
            _chatTarget.SetPhoneExposed(true);
            _chatTarget.SetSelected(false);
            _chatTarget.SetGreeting(false);
            _chatTarget.SetTalking(false, Vector2.right);
            _chatTarget.SetAttention(false, Vector2.right, true);
            _chatTarget.ClearActionLabel();
            _chatFriend.SetGreeting(false);
            _chatFriend.SetTalking(false, Vector2.left);
            _chatFriend.ClearActionLabel();
            _chatTarget.SetFacing(Vector2.right, true);
            _chatFriend.SetFacing(Vector2.left, true);

            _selectionTarget = null;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Part 2: watch two people approach and greet each other.");
            _hud.SetTutorialMessage(
                "Part 2. Two people notice each other from a short distance and move closer.");
            _hud.SetContinueVisible(false);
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

            _chatTarget.SetGreeting(true);
            _chatFriend.SetGreeting(true);
            _beatElapsed = 0f;
            ChangeBeat(TutorialBeat.ChatGreeting);
        }

        private void UpdateChatGreeting()
        {
            if (_beatElapsed < 1.1f)
            {
                return;
            }

            _chatTarget.SetGreeting(false);
            _chatFriend.SetGreeting(false);
            var targetToFriend = (Vector2)(_chatFriend.transform.position - _chatTarget.transform.position);
            var friendToTarget = -targetToFriend;
            _chatTarget.SetTalking(true, targetToFriend);
            _chatFriend.SetTalking(true, friendToTarget);
            _chatTarget.SetAttention(true, targetToFriend, true);
            PauseForContinue(
                TutorialBeat.ChatGreeting,
                "They greet each other and start chatting. TARGET 2 turns toward the friend, so " +
                "monitoring narrows to 45 degrees. Continue, then select TARGET 2.",
                BeginChatSelection);
        }

        private void BeginChatSelection()
        {
            _selectionTarget = _chatTarget;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Select TARGET 2 while they are chatting.");
            _hud.SetTutorialMessage(
                "Click TARGET 2. The phone is accessible and attention is currently on the friend.");
            _hud.SetContinueVisible(false);
            ChangeBeat(TutorialBeat.AwaitChatSelection);
        }

        private void Send()
        {
            if (_phase != AttemptPhase.Focus || _selectedTarget == null)
            {
                return;
            }

            _attemptIsChat = _selectedTarget == _chatTarget;
            _chatEnding = false;
            _chatFriendLeaving = false;
            _stealElapsed = 0f;
            SetPhase(AttemptPhase.Approaching, string.Empty);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetTutorialMessage(
                _attemptIsChat
                    ? "The thief is approaching. Keep watching the conversation and be ready to Abort."
                    : "The thief is approaching. TARGET 1 remains distracted by the bus stop sign.");
            ChangeBeat(_attemptIsChat
                ? TutorialBeat.ChatApproach
                : TutorialBeat.ReplacementApproach);
        }

        private void UpdateApproach(TutorialGeometryPerson target, Vector3 contactPoint)
        {
            MovePerson(_thief, contactPoint, ApproachSpeed);
            _thief.SetFacing((target.transform.position - _thief.transform.position).normalized);
            if (Vector3.Distance(_thief.transform.position, contactPoint) > 0.035f)
            {
                return;
            }

            _thief.SetFacing((target.transform.position - _thief.transform.position).normalized);
            _thief.SetReaching(true);
            _stealElapsed = 0f;
            SetPhase(AttemptPhase.Stealing, string.Empty);
            ChangeBeat(_attemptIsChat ? TutorialBeat.ChatSteal : TutorialBeat.ReplacementSteal);
        }

        private void UpdateSuccessfulSteal()
        {
            _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
            _hud.SetStealProgress(_stealElapsed / StealDuration);
            if (_stealElapsed < StealDuration)
            {
                return;
            }

            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            _replacement.SetPhoneExposed(false);
            _replacement.SetSelected(false);
            SetPhase(AttemptPhase.Resolved, "Success.");
            PauseForContinue(
                TutorialBeat.ReplacementSteal,
                "Success. The phone stayed accessible and monitoring stayed narrowed for the full attempt.",
                BeginChatSection);
        }

        private void UpdateChatAttempt(bool stealing)
        {
            if (!stealing)
            {
                UpdateApproach(_chatTarget, ChatContactPoint());
            }
            else
            {
                _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
                _hud.SetStealProgress(_stealElapsed / StealDuration);
            }

            if (!_chatEnding && _beatElapsed >= ChatAttentionReturnTime)
            {
                BeginChatAttentionReturn();
            }

            if (_chatEnding && !_chatFriendLeaving && _beatElapsed >= ChatAttentionReturnTime + 0.65f)
            {
                _chatFriend.SetGreeting(false);
                _chatFriend.SetFacing(Vector2.right);
                _chatFriendLeaving = true;
            }

            if (_chatFriendLeaving)
            {
                MovePerson(_chatFriend, ChatFriendExit, 1.25f);
            }

            if (_chatEnding && _chatTarget.AlertProgress >= AbortPromptProgress)
            {
                PauseForAbort();
            }
        }

        private void BeginChatAttentionReturn()
        {
            _chatEnding = true;
            _chatTarget.SetTalking(false, Vector2.right);
            _chatFriend.SetTalking(false, Vector2.left);
            _chatTarget.SetGreeting(true);
            _chatFriend.SetGreeting(true);
            _chatTarget.SetAttention(false, Vector2.down, false);
            _chatTarget.SetFacing(Vector2.down);
            _hud.SetTutorialMessage(
                "The conversation is ending. TARGET 2 is turning back and monitoring is expanding.");
        }

        private void PauseForAbort()
        {
            if (_beat == TutorialBeat.AwaitChatAbort)
            {
                return;
            }

            _beat = TutorialBeat.AwaitChatAbort;
            _hud.SetTutorialMessage(
                "Abort now. The target is no longer fully distracted and the yellow area is " +
                "already halfway back to 360 degrees.");
            _hud.SetContinueVisible(false);
            _hud.SetActionHighlight(TutorialActionHighlight.Abort);
            Time.timeScale = 0f;
        }

        private void Abort()
        {
            if (_phase != AttemptPhase.Approaching && _phase != AttemptPhase.Stealing)
            {
                return;
            }

            Time.timeScale = 1f;
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _thief.SetReaching(false);
            _selectedTarget?.SetSelected(false);
            SetPhase(AttemptPhase.Resolved, "Good abort.");
            _hud.SetTutorialMessage("Good abort. The thief is pulling back to safety.");
            ChangeBeat(_attemptIsChat
                ? TutorialBeat.ChatWithdrawal
                : TutorialBeat.ReplacementAbortWithdrawal);
        }

        private void UpdateReplacementAbortWithdrawal()
        {
            MovePerson(_thief, ThiefStartPosition, ReturnSpeed);
            if (Vector3.Distance(_thief.transform.position, ThiefStartPosition) > 0.035f)
            {
                return;
            }

            _thief.SetCarryingPhone(false);
            _replacement.SetPhoneExposed(true);
            _replacement.SetSelected(false);
            _selectionTarget = _replacement;
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetInstruction("Select TARGET 1 again to complete the success practice.");
            _hud.SetTutorialMessage(
                "Safe withdrawal. For this first practice, select TARGET 1 again and let the stable attempt finish.");
            ChangeBeat(TutorialBeat.AwaitReplacementSelection);
        }

        private void UpdateChatWithdrawal()
        {
            MovePerson(_thief, ThiefStartPosition, ReturnSpeed);
            if (Vector3.Distance(_thief.transform.position, ThiefStartPosition) > 0.035f)
            {
                return;
            }

            _thief.SetCarryingPhone(false);
            _chatTarget.SetGreeting(false);
            _chatTarget.SetSelected(false);
            _chatTarget.ClearActionLabel();
            _selectionTarget = null;
            _selectedTarget = null;
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetTutorialMessage(
                "Tutorial complete. You saw 45-degree distraction, 360-degree monitoring, " +
                "a successful steal, and a changing situation that required Abort.");
            _hud.SetInstruction("Tutorial complete.");
            ChangeBeat(TutorialBeat.Complete);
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
            var clicked = hit != null ? hit.GetComponentInParent<TutorialGeometryPerson>() : null;
            if (clicked == _selectionTarget)
            {
                SelectTarget(clicked);
            }
            else if (_phase == AttemptPhase.Focus)
            {
                CancelSelection();
            }
        }

        private void SelectTarget(TutorialGeometryPerson target)
        {
            _selectedTarget?.SetSelected(false);
            _selectedTarget = target;
            _selectedTarget.SetSelected(true);
            SetPhase(AttemptPhase.Focus, string.Empty);
            _hud.SetActionHighlight(TutorialActionHighlight.Send);

            if (target == _replacement)
            {
                _hud.SetTutorialMessage(
                    "TARGET 1 selected: phone accessible + monitoring narrowed to 45 degrees. Press Send.");
                ChangeBeat(TutorialBeat.AwaitReplacementSend);
            }
            else
            {
                _hud.SetTutorialMessage(
                    "TARGET 2 selected: phone accessible + attention on the conversation. Press Send, then keep watching.");
                ChangeBeat(TutorialBeat.AwaitChatSend);
            }
        }

        private void CancelSelection()
        {
            if (_phase != AttemptPhase.Focus)
            {
                return;
            }

            _selectedTarget?.SetSelected(false);
            _selectedTarget = null;
            SetPhase(AttemptPhase.Observe, string.Empty);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            ChangeBeat(_selectionTarget == _replacement
                ? TutorialBeat.AwaitReplacementSelection
                : TutorialBeat.AwaitChatSelection);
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

        private void PauseForContinue(
            TutorialBeat sourceBeat,
            string message,
            Action continuation)
        {
            _beat = TutorialBeat.AwaitContinue;
            _beatElapsed = 0f;
            _continueAction = continuation;
            _hud.SetTutorialMessage(message);
            _hud.SetContinueVisible(true);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            Time.timeScale = 0f;
        }

        private void ChangeBeat(TutorialBeat beat)
        {
            _beat = beat;
            _beatElapsed = 0f;
        }

        private void SetPhase(AttemptPhase phase, string feedback)
        {
            _phase = phase;
            _hud.SetPhase(phase, feedback);
        }

        private static void MovePerson(
            TutorialGeometryPerson person,
            Vector3 destination,
            float speed)
        {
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
}
