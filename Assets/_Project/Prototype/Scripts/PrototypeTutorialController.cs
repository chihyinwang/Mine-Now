using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeTutorialController : MonoBehaviour
    {
        private enum TutorialBeat
        {
            Inactive,
            AwaitASelection,
            ExplainA,
            RetryA,
            AwaitBSelection,
            AwaitBSend,
            ResolveB,
            CelebrateB,
            AwaitCSelection,
            AwaitCSend,
            ResolveC,
            RetryC,
            Complete
        }

        private PrototypeEncounterController _encounter;
        private PrototypeHUD _hud;
        private TargetRiskController _targetA;
        private TargetRiskController _targetB;
        private TargetRiskController _targetC;
        private Transform _friend;
        private TutorialBeat _beat;
        private float _beatElapsed;

        public bool IsActive => _beat != TutorialBeat.Inactive;
        public string BeatLabel => _beat.ToString();

        public void Initialize(
            PrototypeEncounterController encounter,
            PrototypeHUD hud,
            TargetRiskController targetA,
            TargetRiskController targetB,
            TargetRiskController targetC,
            Transform friend)
        {
            _encounter = encounter;
            _hud = hud;
            _targetA = targetA;
            _targetB = targetB;
            _targetC = targetC;
            _friend = friend;
        }

        public void StartTutorial()
        {
            ClearMarkers();
            _beat = TutorialBeat.AwaitASelection;
            _beatElapsed = 0f;
            _encounter.Restart(PrototypeScenario.Stable);
            _encounter.SetSelectionRestriction(_targetA);
            _targetA.SetRiskState(true, false, Vector2.left, true);
            _targetA.SetTutorialMarked(true);
            _hud.SetTutorialMessage(
                "Start with the person in the red coat. Click them to enter Focus Mode.");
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
            _beat = TutorialBeat.Inactive;
            _beatElapsed = 0f;
            ClearMarkers();
            _encounter.SetSelectionRestriction(null);
            _hud.HideTutorialMessage();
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
                        ChangeBeat(
                            TutorialBeat.ExplainA,
                            "The phone is exposed, but the full yellow circle means they are alert. " +
                            "Exposure alone is not enough.");
                    }
                    break;

                case TutorialBeat.ExplainA:
                    if (_encounter.LastResolution == AttemptResolution.Caught)
                    {
                        ChangeBeat(
                            TutorialBeat.RetryA,
                            "Full awareness catches the thief immediately. " +
                            "This target is not safe to Send. Look again.");
                    }
                    else if (_encounter.CurrentPhase == AttemptPhase.Focus && _beatElapsed >= 4f)
                    {
                        SetupB();
                    }
                    break;

                case TutorialBeat.RetryA:
                    if (_beatElapsed >= 2.2f)
                    {
                        StartTutorial();
                    }
                    break;

                case TutorialBeat.AwaitBSelection:
                    if (IsFocused(_targetB))
                    {
                        ChangeBeat(
                            TutorialBeat.AwaitBSend,
                            "The 45° cone means their attention is narrowed. " +
                            "The phone is exposed too. Now press Send.");
                    }
                    break;

                case TutorialBeat.AwaitBSend:
                    if (_encounter.CurrentPhase == AttemptPhase.Approaching ||
                        _encounter.CurrentPhase == AttemptPhase.Stealing)
                    {
                        _beat = TutorialBeat.ResolveB;
                        _beatElapsed = 0f;
                        _hud.SetTutorialMessage(
                            "Keep watching the yellow awareness area after you Send.");
                    }
                    break;

                case TutorialBeat.ResolveB:
                    if (_encounter.LastResolution == AttemptResolution.Success)
                    {
                        ChangeBeat(
                            TutorialBeat.CelebrateB,
                            "Good call. The steal finished before their awareness returned.");
                    }
                    else if (_encounter.CurrentPhase == AttemptPhase.Resolved && _beatElapsed >= 1.5f)
                    {
                        SetupB();
                    }
                    break;

                case TutorialBeat.CelebrateB:
                    if (_beatElapsed >= 1.5f)
                    {
                        SetupC();
                    }
                    break;

                case TutorialBeat.AwaitCSelection:
                    if (IsFocused(_targetC))
                    {
                        ChangeBeat(
                            TutorialBeat.AwaitCSend,
                            "The phone is sticking out of the backpack, and their attention is on " +
                            "their friend. Send, then keep watching.");
                    }
                    break;

                case TutorialBeat.AwaitCSend:
                    if (_encounter.CurrentPhase == AttemptPhase.Approaching ||
                        _encounter.CurrentPhase == AttemptPhase.Stealing)
                    {
                        _beat = TutorialBeat.ResolveC;
                        _beatElapsed = 0f;
                        _hud.SetTutorialMessage(
                            "Keep watching the friend and the yellow awareness area after you Send. " +
                            "The situation can still change.");
                    }
                    break;

                case TutorialBeat.ResolveC:
                    if (_encounter.ActiveTarget != null &&
                        !_encounter.ActiveTarget.Snapshot.AttentionNarrowed &&
                        _encounter.CurrentPhase != AttemptPhase.Resolved)
                    {
                        _hud.SetTutorialMessage(
                            "The friend is leaving. The yellow cone is expanding; at 360°, " +
                            "the thief is caught immediately.");
                    }
                    HandleCResolution();
                    break;

                case TutorialBeat.RetryC:
                    if (_beatElapsed >= 2.2f)
                    {
                        SetupC();
                    }
                    break;

                case TutorialBeat.Complete:
                    if (_beatElapsed >= 4f)
                    {
                        StopTutorial();
                        _encounter.Restart(PrototypeScenario.Stable);
                    }
                    break;
            }
        }

        private void SetupB()
        {
            ClearMarkers();
            _encounter.SetSelectionRestriction(_targetB);
            _encounter.Restart(PrototypeScenario.Stable);
            _encounter.SetFriendConversationFacing(false);
            var direction = (Vector2)(_friend.position - _targetB.transform.position);
            _targetB.SetRiskState(true, true, direction, true);
            _targetB.SetTutorialMarked(true);
            ChangeBeat(
                TutorialBeat.AwaitBSelection,
                "The music has started. Who has an exposed phone and narrowed attention?");
        }

        private void SetupC()
        {
            ClearMarkers();
            _encounter.SetSelectionRestriction(_targetC);
            _encounter.Restart(PrototypeScenario.AttentionReturns);
            _encounter.SetFriendConversationFacing(true);
            _encounter.SetScenarioEventTime(4f);
            var direction = (Vector2)(_friend.position - _targetC.transform.position);
            _targetC.SetRiskState(true, true, direction, true);
            _targetC.SetTutorialMarked(true);
            ChangeBeat(
                TutorialBeat.AwaitCSelection,
                "Find one yourself. Look at the person with a backpack on the other side " +
                "of the friend.");
        }

        private void HandleCResolution()
        {
            if (_encounter.LastResolution == AttemptResolution.Aborted)
            {
                ClearMarkers();
                _encounter.SetSelectionRestriction(null);
                ChangeBeat(
                    TutorialBeat.Complete,
                    "Good abort. The full 45°–360° expansion is your reaction window. " +
                    "Tutorial complete.");
            }
            else if (_encounter.LastResolution == AttemptResolution.Caught)
            {
                ChangeBeat(
                    TutorialBeat.RetryC,
                    "The yellow area reached 360°, so the thief was caught immediately. " +
                    "Abort earlier next time.");
            }
            else if (_encounter.LastResolution == AttemptResolution.Success)
            {
                ClearMarkers();
                _encounter.SetSelectionRestriction(null);
                ChangeBeat(
                    TutorialBeat.Complete,
                    "You won the gamble: the steal finished first. If awareness reaches 360° " +
                    "first, the outcome reverses. Tutorial complete.");
            }
        }

        private bool IsFocused(TargetRiskController target)
        {
            return _encounter.CurrentPhase == AttemptPhase.Focus &&
                   _encounter.SelectedTarget == target;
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
    }
}
