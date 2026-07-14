using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeTutorialController : MonoBehaviour
    {
        private const float HalfAwarenessProgress = (180f - 45f) / (360f - 45f);

        private enum TutorialBeat
        {
            Inactive,
            AwaitASelection,
            AwaitContinue,
            RaiseAPhone,
            LowerAPhone,
            PrepareB,
            PrepareBConversation,
            AwaitBSelection,
            AwaitBSend,
            ObserveBApproach,
            ResolveB,
            PrepareC,
            AwaitCSelection,
            AwaitCSend,
            PrepareCGoodbyePose,
            WatchCAwareness,
            AwaitCAbort,
            WaitCWithdrawal,
            Complete
        }

        private PrototypeEncounterController _encounter;
        private PrototypeHUD _hud;
        private TargetRiskController _targetA;
        private TargetRiskController _targetB;
        private TargetRiskController _targetC;
        private PrototypeTarget01TutorialPerformer _targetAPerformer;
        private Transform _friendB;
        private Transform _friendC;
        private PrototypeTarget02TutorialPerformer _targetBPerformer;
        private PrototypeTarget02TutorialPerformer _targetCPerformer;
        private PrototypeFriendPerformer _friendBPerformer;
        private PrototypeFriendPerformer _friendCPerformer;
        private TutorialBeat _beat;
        private Action _continueAction;
        private float _beatElapsed;
        private bool _friendBGreetingStarted;
        private bool _friendCGreetingStarted;

        public bool IsActive => _beat != TutorialBeat.Inactive;
        public string BeatLabel => _beat.ToString();

        public void Initialize(
            PrototypeEncounterController encounter,
            PrototypeHUD hud,
            TargetRiskController targetA,
            PrototypeTarget01TutorialPerformer targetAPerformer,
            TargetRiskController targetB,
            TargetRiskController targetC,
            Transform friendB,
            PrototypeTarget02TutorialPerformer targetBPerformer,
            PrototypeFriendPerformer friendBPerformer,
            Transform friendC,
            PrototypeTarget02TutorialPerformer targetCPerformer,
            PrototypeFriendPerformer friendCPerformer)
        {
            _encounter = encounter;
            _hud = hud;
            _targetA = targetA;
            _targetAPerformer = targetAPerformer;
            _targetB = targetB;
            _targetC = targetC;
            _friendB = friendB;
            _friendC = friendC;
            _targetBPerformer = targetBPerformer;
            _targetCPerformer = targetCPerformer;
            _friendBPerformer = friendBPerformer;
            _friendCPerformer = friendCPerformer;
        }

        public void StartTutorial()
        {
            StartTutorial(true);
        }

        public void ContinueTutorial()
        {
            if (_beat != TutorialBeat.AwaitContinue)
            {
                return;
            }

            _hud.SetContinueVisible(false);
            Time.timeScale = 1f;
            var continuation = _continueAction;
            _continueAction = null;
            continuation?.Invoke();
        }

        public void PlayScenario(PrototypeScenario scenario)
        {
            StopTutorial();
            _encounter.Restart(scenario);
        }

        public void RestartCurrent()
        {
            if (IsActive)
            {
                StartTutorial();
            }
            else
            {
                _encounter.RestartCurrentScenario();
            }
        }

        public void StopTutorial()
        {
            Time.timeScale = 1f;
            _beat = TutorialBeat.Inactive;
            _beatElapsed = 0f;
            _continueAction = null;
            ClearMarkers();
            _encounter.SetSelectionRestriction(null);
            _hud.HideTutorialMessage();
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetSendEnabled(true);
            _targetB.gameObject.SetActive(true);
            _targetBPerformer?.FinishAtDestination();
            _friendB.gameObject.SetActive(true);
            _friendBPerformer?.FinishAtDestination();
            _targetC.gameObject.SetActive(true);
            _targetCPerformer?.FinishAtDestination();
            _friendC.gameObject.SetActive(true);
            _friendCPerformer?.FinishAtDestination();
        }

        private void StartTutorial(bool resetThief)
        {
            Time.timeScale = 1f;
            _continueAction = null;
            _hud.SetContinueVisible(false);
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            _hud.SetSendEnabled(false);
            ClearMarkers();

            _encounter.SetAttentionSource(_friendB, _friendBPerformer);
            _encounter.SetFriendConversationFacing(true);
            _encounter.Restart(PrototypeScenario.Stable, resetThief);
            _encounter.SetSelectionRestriction(_targetA);
            _targetAPerformer.ShowPhoneDownAlert();

            _targetBPerformer?.PrepareForTutorial();
            _friendBPerformer?.PrepareForTutorial();
            _targetB.gameObject.SetActive(false);
            _friendB.gameObject.SetActive(false);

            _targetCPerformer?.PrepareForTutorial();
            _friendCPerformer?.PrepareForTutorial();
            _targetC.gameObject.SetActive(false);
            _friendC.gameObject.SetActive(false);

            _friendBGreetingStarted = false;
            _friendCGreetingStarted = false;
            ChangeBeat(
                TutorialBeat.AwaitASelection,
                "Start with the person in the red jacket. Click them.");
        }

        private void Update()
        {
            if (!IsActive)
            {
                return;
            }

            _beatElapsed += Time.deltaTime;
            switch (_beat)
            {
                case TutorialBeat.AwaitASelection:
                    if (IsFocused(_targetA))
                    {
                        PauseForContinue(
                            "The full yellow area means they are watching everything around them. " +
                            "They are alert, so they are a poor target.",
                            BeginARaise);
                    }
                    break;

                case TutorialBeat.RaiseAPhone:
                    if (_targetAPerformer.IsWatchingPhone && _targetA.AlertProgress <= 0.01f)
                    {
                        PauseForContinue(
                            "The yellow area has narrowed because the phone is holding their " +
                            "attention. They are distracted, so this is a chance to steal.",
                            BeginALower);
                    }
                    break;

                case TutorialBeat.LowerAPhone:
                    if (_targetAPerformer.IsPhoneDown && _targetA.IsFullyAlert)
                    {
                        PauseForContinue(
                            "They put the phone away and started watching their surroundings again. " +
                            "Do not steal from them now.",
                            BeginBEntrance);
                    }
                    break;

                case TutorialBeat.PrepareB:
                    if (!_friendBGreetingStarted &&
                        (_targetBPerformer == null || _targetBPerformer.IsGreeting))
                    {
                        _friendBPerformer?.PlayGreetingEast();
                        _friendBGreetingStarted = true;
                        PauseForContinue(
                            "Watch closely. These two have just greeted each other. Once they start " +
                            "talking, their attention will be elsewhere.",
                            () => ChangeBeat(
                                TutorialBeat.PrepareBConversation,
                                "Watch them settle into the conversation."));
                    }
                    break;

                case TutorialBeat.PrepareBConversation:
                    if (_targetBPerformer == null || _targetBPerformer.IsTalking)
                    {
                        SetupB();
                    }
                    break;

                case TutorialBeat.AwaitBSelection:
                    if (IsFocused(_targetB))
                    {
                        _hud.SetActionHighlight(TutorialActionHighlight.Send);
                        ChangeBeat(
                            TutorialBeat.AwaitBSend,
                            "This is the moment. Their yellow area is narrow, so press Send.");
                    }
                    break;

                case TutorialBeat.AwaitBSend:
                    if (IsAttemptInProgress())
                    {
                        _hud.SetActionHighlight(TutorialActionHighlight.None);
                        ChangeBeat(
                            TutorialBeat.ObserveBApproach,
                            "Keep watching the target while the thief approaches.");
                    }
                    break;

                case TutorialBeat.ObserveBApproach:
                    if (_beatElapsed >= 0.45f)
                    {
                        PauseForContinue(
                            "Keep checking that the target stays distracted. If they become alert " +
                            "again, press Abort immediately.",
                            () => ChangeBeat(
                                TutorialBeat.ResolveB,
                                "The target is still distracted. Let the attempt finish."));
                    }
                    break;

                case TutorialBeat.ResolveB:
                    if (_encounter.LastResolution == AttemptResolution.Success)
                    {
                        PauseForContinue(
                            "Success. The phone is gone, and the thief is ready to move on.",
                            BeginCEntrance);
                    }
                    else if (_encounter.CurrentPhase == AttemptPhase.Resolved)
                    {
                        SetupB();
                    }
                    break;

                case TutorialBeat.PrepareC:
                    if (!_friendCGreetingStarted &&
                        (_targetCPerformer == null || _targetCPerformer.IsGreeting))
                    {
                        _friendCPerformer?.PlayGreetingEast();
                        _friendCGreetingStarted = true;
                    }

                    if (_targetCPerformer == null || _targetCPerformer.IsTalking)
                    {
                        SetupC();
                    }
                    break;

                case TutorialBeat.AwaitCSelection:
                    if (IsFocused(_targetC))
                    {
                        _hud.SetActionHighlight(TutorialActionHighlight.Send);
                        ChangeBeat(
                            TutorialBeat.AwaitCSend,
                            "They still look distracted. Press Send, then keep watching them.");
                    }
                    break;

                case TutorialBeat.AwaitCSend:
                    if (IsAttemptInProgress())
                    {
                        _hud.SetActionHighlight(TutorialActionHighlight.None);
                        _targetCPerformer?.PlayGreeting();
                        _friendCPerformer?.PlayGreetingEast();
                        ChangeBeat(
                            TutorialBeat.PrepareCGoodbyePose,
                            "Watch their goodbye carefully.");
                    }
                    break;

                case TutorialBeat.PrepareCGoodbyePose:
                    if ((_targetCPerformer == null ||
                         _targetCPerformer.IsGreetingHandRaised) &&
                        (_friendCPerformer == null ||
                         _friendCPerformer.IsGreetingHandRaised))
                    {
                        PauseForContinue(
                            "They are saying goodbye. They are about to watch their surroundings " +
                            "again, so keep an eye on the yellow area.",
                            BeginCAttentionReturn);
                    }
                    break;

                case TutorialBeat.WatchCAwareness:
                    if (_encounter.LastResolution == AttemptResolution.Aborted)
                    {
                        BeginWithdrawalMessage();
                    }
                    else if (_targetC.AlertProgress >= HalfAwarenessProgress)
                    {
                        PauseForAbort();
                    }
                    break;

                case TutorialBeat.AwaitCAbort:
                    if (_encounter.LastResolution == AttemptResolution.Aborted)
                    {
                        BeginWithdrawalMessage();
                    }
                    break;

                case TutorialBeat.WaitCWithdrawal:
                    if (!_encounter.IsThiefMoving)
                    {
                        ChangeBeat(
                            TutorialBeat.Complete,
                            "Now you know how to spot a good target and when to back out. " +
                            "You are ready to begin.");
                    }
                    break;

                case TutorialBeat.AwaitContinue:
                case TutorialBeat.Complete:
                case TutorialBeat.Inactive:
                    break;
            }
        }

        private void BeginARaise()
        {
            _targetAPerformer.RaisePhone();
            ChangeBeat(
                TutorialBeat.RaiseAPhone,
                "Watch what changes when they pick up the phone.");
        }

        private void BeginALower()
        {
            _targetAPerformer.LowerPhone();
            ChangeBeat(
                TutorialBeat.LowerAPhone,
                "Now watch what happens when they put the phone away.");
        }

        private void BeginBEntrance()
        {
            _targetAPerformer.StartAutomaticRoutine();
            _hud.SetSendEnabled(true);
            _encounter.UnselectTarget();
            _encounter.SetSelectionRestriction(null);
            _targetB.gameObject.SetActive(true);
            _friendB.gameObject.SetActive(true);
            _targetBPerformer?.PrepareForTutorial();
            _friendBPerformer?.PrepareForTutorial();
            _targetBPerformer?.PlayTutorialEntrance();
            _friendBPerformer?.PlayTutorialEntrance();
            _friendBGreetingStarted = false;
            ChangeBeat(
                TutorialBeat.PrepareB,
                "Two people are approaching each other nearby.");
        }

        private void SetupB()
        {
            _friendBPerformer?.FinishAtDestination();
            _encounter.SetAttentionSource(_friendB, _friendBPerformer);
            _encounter.SetFriendConversationFacing(true);
            _encounter.Restart(PrototypeScenario.Stable, false);
            _encounter.SetSelectionRestriction(_targetB);
            var direction = (Vector2)(_friendB.position - _targetB.transform.position);
            _targetB.SetRiskState(true, true, direction, true);
            PauseForContinue(
                "They have started talking. Click the person carrying the phone to check whether " +
                "they are really distracted.",
                () => ChangeBeat(
                    TutorialBeat.AwaitBSelection,
                    "Click the person carrying the phone."));
        }

        private void BeginCEntrance()
        {
            _targetC.gameObject.SetActive(true);
            _friendC.gameObject.SetActive(true);
            _targetCPerformer?.PrepareForTutorial();
            _friendCPerformer?.PrepareForTutorial();
            _targetCPerformer?.PlayTutorialEntrance();
            _friendCPerformer?.PlayTutorialEntrance();
            _friendCGreetingStarted = false;
            ChangeBeat(
                TutorialBeat.PrepareC,
                "Another pair is meeting below. Watch how this conversation develops.");
        }

        private void SetupC()
        {
            _friendCPerformer?.FinishAtDestination();
            _encounter.SetAttentionSource(_friendC, _friendCPerformer);
            _encounter.SetFriendConversationFacing(true);
            _encounter.Restart(PrototypeScenario.AttentionReturns, false);
            _targetB.SetPhoneExposed(false);
            _encounter.SetScenarioEventTime(float.PositiveInfinity);
            _encounter.SetSelectionRestriction(_targetC);
            var direction = (Vector2)(_friendC.position - _targetC.transform.position);
            _targetC.SetRiskState(true, true, direction, true);
            PauseForContinue(
                "Look at the next target. They are chatting too, but watch for any sign that their " +
                "attention is returning.",
                () => ChangeBeat(
                    TutorialBeat.AwaitCSelection,
                    "Click the person carrying the phone."));
        }

        private void PauseForContinue(string message, Action continuation)
        {
            _beat = TutorialBeat.AwaitContinue;
            _beatElapsed = 0f;
            _continueAction = continuation;
            _hud.SetTutorialMessage(message);
            _hud.SetContinueVisible(true);
            Time.timeScale = 0f;
        }

        private void BeginCAttentionReturn()
        {
            _encounter.BeginAttentionReturnAfterGoodbye();
            ChangeBeat(
                TutorialBeat.WatchCAwareness,
                "Watch the yellow area as their attention returns.");
        }

        private void PauseForAbort()
        {
            _beat = TutorialBeat.AwaitCAbort;
            _beatElapsed = 0f;
            _continueAction = null;
            _hud.SetContinueVisible(false);
            _hud.SetTutorialMessage(
                "Abort now. Their yellow area is already halfway open, and they are about to be " +
                "fully alert.");
            _hud.SetActionHighlight(TutorialActionHighlight.Abort);
            Time.timeScale = 0f;
        }

        private void BeginWithdrawalMessage()
        {
            Time.timeScale = 1f;
            _hud.SetActionHighlight(TutorialActionHighlight.None);
            ChangeBeat(
                TutorialBeat.WaitCWithdrawal,
                "Good abort. The thief is pulling back to safety.");
        }

        private bool IsFocused(TargetRiskController target)
        {
            return _encounter.CurrentPhase == AttemptPhase.Focus &&
                   _encounter.SelectedTarget == target;
        }

        private bool IsAttemptInProgress()
        {
            return _encounter.CurrentPhase == AttemptPhase.Approaching ||
                   _encounter.CurrentPhase == AttemptPhase.Stealing;
        }

        private void ChangeBeat(TutorialBeat beat, string message)
        {
            _beat = beat;
            _beatElapsed = 0f;
            _hud.SetTutorialMessage(message);
        }

        private void ClearMarkers()
        {
            _targetA?.SetTutorialMarked(false);
            _targetB?.SetTutorialMarked(false);
            _targetC?.SetTutorialMarked(false);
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
