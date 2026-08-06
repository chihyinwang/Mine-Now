using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public sealed class PrototypeEncounterController : MonoBehaviour
    {
        private const float DefaultScenarioChangeTime = 5.4f;
        private const float AttentionRestoreDelay = 0.5f;
        private const float ArrivalPause = 0.3f;
        private const float ApproachWorldUnitsPerSecond = 1.05f;
        private const float StealDuration = ThiefController.StealDurationSeconds;

        private ThiefController _thief;
        private Transform _friend;
        private PrototypeFriendPerformer _friendPerformer;
        private PrototypeHUD _hud;
        private PrototypeDebugPanel _debugPanel;
        private TargetRiskController[] _targets;
        private RiskSnapshot[] _targetBaselines;
        private Vector3 _friendStartPosition;
        private Vector3 _thiefStartPosition;
        private TargetRiskController _selectedTarget;
        private TargetRiskController _attemptTarget;
        private TargetRiskController _selectionRestriction;
        private float _attemptElapsed;
        private float _stealElapsed;
        private float _scenarioChangeTime = DefaultScenarioChangeTime;
        private CardinalDirection _contactFacing = CardinalDirection.East;
        private bool _scenarioEventTriggered;
        private bool _hasStartedStealing;
        private bool _friendFacesRight;

        public AttemptPhase CurrentPhase { get; private set; }
        public PrototypeScenario CurrentScenario { get; private set; }
        public AttemptResolution LastResolution { get; private set; }
        public TargetRiskController Target { get; private set; }
        public TargetRiskController SelectedTarget => _selectedTarget;
        public TargetRiskController ActiveTarget => _attemptTarget != null ? _attemptTarget : _selectedTarget;
        public float StealProgress => Mathf.Clamp01(_stealElapsed / StealDuration);
        public float AwarenessProgress => ActiveTarget != null ? ActiveTarget.AlertProgress : 0f;
        public bool IsThiefMoving => _thief != null && _thief.IsMoving;

        public void Initialize(
            TargetRiskController target,
            TargetRiskController[] targets,
            RiskSnapshot[] targetBaselines,
            ThiefController thief,
            Transform friend,
            PrototypeFriendPerformer friendPerformer,
            PrototypeHUD hud,
            PrototypeDebugPanel debugPanel,
            Vector3 thiefStartPosition)
        {
            Target = target;
            _targets = targets;
            _targetBaselines = targetBaselines;
            _thief = thief;
            _friend = friend;
            _friendPerformer = friendPerformer;
            _hud = hud;
            _debugPanel = debugPanel;
            _friendStartPosition = friend.position;
            _thiefStartPosition = thiefStartPosition;

            Restart(PrototypeScenario.AttentionReturns);
        }

        public void FocusTarget()
        {
            SelectTarget(Target);
        }

        public void SelectTarget(TargetRiskController target)
        {
            if (target == null ||
                (CurrentPhase != AttemptPhase.Observe && CurrentPhase != AttemptPhase.Focus))
            {
                return;
            }

            if (_selectionRestriction != null && target != _selectionRestriction)
            {
                _hud.SetFeedback(
                    "This tutorial is asking you to inspect a different person.");
                return;
            }

            if (_selectedTarget != null && _selectedTarget != target)
            {
                _selectedTarget.SetHintsVisible(false);
            }

            // Clicking another selectable NPC directly switches selection. This
            // keeps comparison quick; empty ground and Cancel explicitly unselect.
            _selectedTarget = target;
            CurrentPhase = AttemptPhase.Focus;
            _selectedTarget.SetHintsVisible(true);
            _hud.SetActionTarget(_selectedTarget);
            _hud.SetPhase(CurrentPhase, string.Empty);
            _debugPanel.Refresh();
        }

        public void UnselectTarget()
        {
            if (CurrentPhase != AttemptPhase.Focus)
            {
                return;
            }

            _selectedTarget?.SetHintsVisible(false);
            _selectedTarget = null;
            _hud.SetActionTarget(null);
            CurrentPhase = AttemptPhase.Observe;
            _hud.SetPhase(CurrentPhase, string.Empty);
            _debugPanel.Refresh();
        }

        public void Send()
        {
            if (CurrentPhase != AttemptPhase.Focus || _selectedTarget == null)
            {
                return;
            }

            _attemptTarget = _selectedTarget;
            CurrentPhase = AttemptPhase.Approaching;
            _attemptElapsed = 0f;
            _stealElapsed = 0f;
            LastResolution = AttemptResolution.None;
            _hasStartedStealing = false;
            _scenarioEventTriggered = false;
            _hud.SetStealProgress(0f);
            _hud.SetPhase(CurrentPhase, string.Empty);

            var targetPosition = _attemptTarget.transform.position;
            var attentionDirection = _attemptTarget.Snapshot.AttentionDirection;
            Vector3 contactOffset;
            if (Mathf.Abs(attentionDirection.x) >= Mathf.Abs(attentionDirection.y))
            {
                contactOffset = new Vector3(-Mathf.Sign(attentionDirection.x) * 0.52f, 0f, 0f);
            }
            else
            {
                contactOffset = new Vector3(0f, -Mathf.Sign(attentionDirection.y) * 0.52f, 0f);
            }

            var contact = targetPosition + contactOffset;
            _contactFacing = FacingFromContact(contactOffset);
            var route = new[]
            {
                new Vector3(contact.x, _thief.transform.position.y, 0f),
                contact
            };
            _thief.BeginApproach(route, ApproachWorldUnitsPerSecond, OnArrivedAtTarget);
            _debugPanel.Refresh();
        }

        public void Abort()
        {
            if (CurrentPhase != AttemptPhase.Approaching && CurrentPhase != AttemptPhase.Stealing)
            {
                return;
            }

            StopAllCoroutines();
            _thief.StopMovement();
            CurrentPhase = AttemptPhase.Resolved;
            ActiveTarget?.SetHintsVisible(false);

            var current = _thief.transform.position;
            var retreatDestination = TheftAttemptPositioning.ShortAbortDestination(
                current,
                ActiveTarget != null
                    ? ActiveTarget.transform.position
                    : current + Vector3.up);
            var exitRoute = new[]
            {
                new Vector3(retreatDestination.x, current.y, 0f),
                retreatDestination
            };
            _thief.AbortTo(exitRoute, ApproachWorldUnitsPerSecond);
            LastResolution = AttemptResolution.Aborted;
            _hud.SetActionTarget(null);
            _hud.SetPhase(CurrentPhase, "Good abort.");
            StopFriendDeparturePerformance();
            _debugPanel.Refresh();
        }

        public void SetSelectionRestriction(TargetRiskController target)
        {
            if (_selectedTarget != null && target != null && _selectedTarget != target)
            {
                _selectedTarget.SetHintsVisible(false);
                _selectedTarget = null;
                _hud.SetActionTarget(null);
                if (CurrentPhase == AttemptPhase.Focus)
                {
                    CurrentPhase = AttemptPhase.Observe;
                    _hud.SetPhase(CurrentPhase, string.Empty);
                }
            }

            _selectionRestriction = target;
        }

        public void SetScenarioEventTime(float secondsAfterSend)
        {
            _scenarioChangeTime = Mathf.Max(0f, secondsAfterSend);
        }

        public void BeginAttentionReturnAfterGoodbye()
        {
            if (_scenarioEventTriggered || ActiveTarget == null)
            {
                return;
            }

            _scenarioEventTriggered = true;
            StartCoroutine(ReturnAttentionAfterFriendLeaves(
                ActiveTarget.Snapshot.AttentionDirection,
                false));
        }

        public void SetFriendConversationFacing(bool faceRight)
        {
            _friendFacesRight = faceRight;
            _friendPerformer.PlayConversation(faceRight);
        }

        public void SetAttentionSource(
            Transform friend,
            PrototypeFriendPerformer friendPerformer)
        {
            if (friend == null || friendPerformer == null)
            {
                return;
            }

            _friend = friend;
            _friendPerformer = friendPerformer;
            _friendStartPosition = friend.position;
            _friend.gameObject.SetActive(true);
        }

        public void RestartCurrentScenario()
        {
            Restart(CurrentScenario);
        }

        public void Restart(PrototypeScenario scenario, bool resetThief = true)
        {
            StopAllCoroutines();
            CurrentScenario = scenario;
            LastResolution = AttemptResolution.None;
            CurrentPhase = AttemptPhase.Observe;
            _attemptElapsed = 0f;
            _stealElapsed = 0f;
            _scenarioChangeTime = DefaultScenarioChangeTime;
            _hasStartedStealing = false;
            _scenarioEventTriggered = false;

            _selectedTarget?.SetHintsVisible(false);
            _attemptTarget?.SetHintsVisible(false);
            _selectedTarget = null;
            _attemptTarget = null;
            _hud.SetActionTarget(null);

            _friend.position = _friendStartPosition;
            _friend.gameObject.SetActive(true);
            _friendPerformer.PlayConversation(_friendFacesRight);
            if (resetThief)
            {
                _thief.ResetToStart();
            }
            else
            {
                _thief.HoldPosition();
            }

            for (var i = 0; i < _targets.Length; i++)
            {
                var baseline = _targetBaselines[i];
                _targets[i].SetRiskState(
                    baseline.PhoneExposed,
                    baseline.AttentionNarrowed,
                    baseline.AttentionDirection,
                    true);
                _targets[i].SetHintsVisible(false);
            }
            _hud.SetStealProgress(0f);
            _hud.SetPhase(CurrentPhase, string.Empty);
            _debugPanel.Refresh();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            {
                _debugPanel.Toggle();
            }

            if (_debugPanel.IsVisible)
            {
                _debugPanel.Refresh();
            }

            if (CurrentPhase == AttemptPhase.Approaching)
            {
                UpdateApproach();
                return;
            }

            if (CurrentPhase == AttemptPhase.Stealing)
            {
                UpdateSteal();
                return;
            }

            if ((CurrentPhase == AttemptPhase.Observe || CurrentPhase == AttemptPhase.Focus) &&
                Mouse.current != null)
            {
                UpdateSelectionInput();
            }
        }

        private void UpdateApproach()
        {
            _attemptElapsed += Time.deltaTime;
            if (!_scenarioEventTriggered && _attemptElapsed >= _scenarioChangeTime)
            {
                _scenarioEventTriggered = true;
                TriggerScenarioEvent();
            }

            EvaluateCommittedAttempt(false);
        }

        private void UpdateSteal()
        {
            EvaluateCommittedAttempt(false);
            if (CurrentPhase != AttemptPhase.Stealing)
            {
                return;
            }

            _stealElapsed = Mathf.Min(StealDuration, _stealElapsed + Time.deltaTime);
            _thief.ShowStealProgress(_contactFacing, StealProgress);
            _hud.SetStealProgress(StealProgress);
            EvaluateCommittedAttempt(StealProgress >= 1f);
        }

        private void EvaluateCommittedAttempt(bool progressComplete)
        {
            if (ActiveTarget == null)
            {
                return;
            }

            var result = TheftWindowEvaluator.Evaluate(
                ActiveTarget.Snapshot.PhoneExposed,
                ActiveTarget.CurrentAttentionPhase,
                _hasStartedStealing,
                progressComplete);

            switch (result)
            {
                case TheftWindowResult.Caught:
                    Resolve(AttemptResolution.Caught, "They're watching.");
                    break;
                case TheftWindowResult.Success:
                    Resolve(AttemptResolution.Success, "Phone exposed. Attention elsewhere. Clean.");
                    break;
                case TheftWindowResult.NoPhone:
                    Resolve(AttemptResolution.NoPhone, "Nothing exposed.");
                    break;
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
            var screenPoint = new Vector3(pointer.x, pointer.y, 0f);
            var worldPoint = Camera.main.ScreenToWorldPoint(screenPoint);
            var hit = Physics2D.OverlapPoint(worldPoint);
            var clickedTarget = hit != null
                ? hit.GetComponentInParent<TargetRiskController>()
                : null;

            if (clickedTarget != null)
            {
                SelectTarget(clickedTarget);
            }
            else if (CurrentPhase == AttemptPhase.Focus)
            {
                UnselectTarget();
            }
        }

        private void TriggerScenarioEvent()
        {
            var direction = ActiveTarget.Snapshot.AttentionDirection;
            switch (CurrentScenario)
            {
                case PrototypeScenario.Stable:
                    break;
                case PrototypeScenario.AttentionReturns:
                    StartCoroutine(ReturnAttentionAfterFriendLeaves(direction, true));
                    break;
                case PrototypeScenario.PhoneHidden:
                    ActiveTarget.SetRiskState(false, true, direction);
                    break;
            }

            _debugPanel.Refresh();
        }

        private IEnumerator ReturnAttentionAfterFriendLeaves(
            Vector2 previousDirection,
            bool playGoodbyeGesture)
        {
            StartCoroutine(MoveFriendAway(playGoodbyeGesture));
            yield return new WaitForSeconds(AttentionRestoreDelay);

            if (CurrentPhase == AttemptPhase.Approaching || CurrentPhase == AttemptPhase.Stealing)
            {
                ActiveTarget.SetRiskState(true, false, previousDirection);
                _debugPanel.Refresh();
            }
        }

        private IEnumerator MoveFriendAway(bool playGoodbyeGesture)
        {
            if (playGoodbyeGesture)
            {
                _friendPerformer.ShowGoodbyeGesture(_friendFacesRight);
                yield return new WaitForSeconds(0.45f);
            }
            else
            {
                // The tutorial has already paused on the raised-hand pose.
                yield return new WaitForSeconds(0.18f);
            }

            var start = _friend.position;
            var corner = start + new Vector3(-2f, 0f, 0f);
            var destination = corner + new Vector3(-0.8f, 0f, 0f);
            _friendPerformer.PlayWalkingLeft();

            yield return MoveFriendSegment(corner, 1.6f);
            _friendPerformer.PlayWalkingLeft();
            yield return MoveFriendSegment(destination, 0.64f);
            _friendPerformer.StandLeft();
        }

        private IEnumerator MoveFriendSegment(Vector3 destination, float duration)
        {
            var start = _friend.position;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                _friend.position = Vector3.Lerp(start, destination, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }

            _friend.position = destination;
        }

        private void OnArrivedAtTarget()
        {
            if (CurrentPhase == AttemptPhase.Approaching)
            {
                StartCoroutine(BeginStealAfterArrival());
            }
        }

        private IEnumerator BeginStealAfterArrival()
        {
            // A short readable beat separates arrival (safe) from reaching in.
            yield return new WaitForSeconds(ArrivalPause);
            if (CurrentPhase != AttemptPhase.Approaching)
            {
                yield break;
            }

            _hasStartedStealing = true;
            _stealElapsed = 0f;
            CurrentPhase = AttemptPhase.Stealing;
            _thief.ShowReach(_contactFacing);
            _hud.SetStealProgress(0f);
            _hud.SetPhase(CurrentPhase, string.Empty);
            _debugPanel.Refresh();
        }

        private void Resolve(AttemptResolution resolution, string feedback)
        {
            if (CurrentPhase == AttemptPhase.Resolved)
            {
                return;
            }

            StopAllCoroutines();
            _thief.HoldPosition();
            CurrentPhase = AttemptPhase.Resolved;
            LastResolution = resolution;
            if (resolution == AttemptResolution.Success && ActiveTarget != null)
            {
                ActiveTarget.SetPhoneExposed(false);
            }
            ActiveTarget?.SetHintsVisible(false);
            StopFriendDeparturePerformance();
            _hud.SetActionTarget(null);
            _hud.SetPhase(CurrentPhase, feedback);
            _debugPanel.Refresh();
        }

        private void StopFriendDeparturePerformance()
        {
            if (_scenarioEventTriggered && CurrentScenario == PrototypeScenario.AttentionReturns)
            {
                _friendPerformer.StandLeft();
            }
        }

        private static CardinalDirection FacingFromContact(Vector3 contactOffset)
        {
            if (Mathf.Abs(contactOffset.x) >= Mathf.Abs(contactOffset.y))
            {
                return contactOffset.x < 0f
                    ? CardinalDirection.East
                    : CardinalDirection.West;
            }

            return contactOffset.y < 0f
                ? CardinalDirection.North
                : CardinalDirection.South;
        }

    }
}
