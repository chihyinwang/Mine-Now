using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MineNow.Prototype
{
    public sealed class PrototypeEncounterController : MonoBehaviour
    {
        private const float ApproachDuration = 4f;
        private const float ScenarioChangeTime = 2.2f;

        private ThiefController _thief;
        private Transform _friend;
        private SpriteRenderer _friendRenderer;
        private PrototypeHUD _hud;
        private PrototypeDebugPanel _debugPanel;
        private Vector3 _friendStartPosition;
        private Vector3 _thiefStartPosition;
        private float _attemptElapsed;
        private bool _scenarioEventTriggered;

        public AttemptPhase CurrentPhase { get; private set; }
        public PrototypeScenario CurrentScenario { get; private set; }
        public TargetRiskController Target { get; private set; }

        public void Initialize(
            TargetRiskController target,
            ThiefController thief,
            Transform friend,
            SpriteRenderer friendRenderer,
            PrototypeHUD hud,
            PrototypeDebugPanel debugPanel,
            Vector3 thiefStartPosition)
        {
            Target = target;
            _thief = thief;
            _friend = friend;
            _friendRenderer = friendRenderer;
            _hud = hud;
            _debugPanel = debugPanel;
            _friendStartPosition = friend.position;
            _thiefStartPosition = thiefStartPosition;

            Restart(PrototypeScenario.AttentionReturns);
        }

        public void FocusTarget()
        {
            if (CurrentPhase != AttemptPhase.Observe)
            {
                return;
            }

            CurrentPhase = AttemptPhase.Focus;
            Target.SetHintsVisible(true);
            _hud.SetPhase(CurrentPhase, string.Empty);
            _debugPanel.Refresh();
        }

        public void Send()
        {
            if (CurrentPhase != AttemptPhase.Focus)
            {
                return;
            }

            CurrentPhase = AttemptPhase.Approaching;
            _attemptElapsed = 0f;
            _scenarioEventTriggered = false;
            _hud.SetPhase(CurrentPhase, string.Empty);

            var targetPosition = Target.transform.position;
            var route = new[]
            {
                new Vector3(0f, -2.05f, 0f),
                new Vector3(targetPosition.x - 1.35f, targetPosition.y - 0.65f, 0f),
                new Vector3(targetPosition.x - 0.52f, targetPosition.y, 0f)
            };
            _thief.BeginApproach(route, ApproachDuration, ResolveAtContact);
            _debugPanel.Refresh();
        }

        public void Abort()
        {
            if (CurrentPhase != AttemptPhase.Approaching)
            {
                return;
            }

            StopAllCoroutines();
            CurrentPhase = AttemptPhase.Resolved;
            Target.SetHintsVisible(false);

            var current = _thief.transform.position;
            var exitRoute = new[]
            {
                current + new Vector3(-0.85f, -0.35f, 0f),
                _thiefStartPosition
            };
            _thief.AbortTo(exitRoute, 1.25f);
            _hud.SetPhase(CurrentPhase, "撤得好。");
            _debugPanel.Refresh();
        }

        public void RestartCurrentScenario()
        {
            Restart(CurrentScenario);
        }

        public void Restart(PrototypeScenario scenario)
        {
            StopAllCoroutines();
            CurrentScenario = scenario;
            CurrentPhase = AttemptPhase.Observe;
            _attemptElapsed = 0f;
            _scenarioEventTriggered = false;

            _friend.position = _friendStartPosition;
            _friendRenderer.flipX = false;
            _friend.gameObject.SetActive(true);
            _thief.ResetToStart();

            var attentionDirection = (Vector2)(_friend.position - Target.transform.position);
            Target.SetRiskState(true, true, attentionDirection, true);
            Target.SetHintsVisible(false);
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
                _attemptElapsed += Time.deltaTime;
                if (!_scenarioEventTriggered && _attemptElapsed >= ScenarioChangeTime)
                {
                    _scenarioEventTriggered = true;
                    TriggerScenarioEvent();
                }

                return;
            }

            if (CurrentPhase != AttemptPhase.Observe || Mouse.current == null)
            {
                return;
            }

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
            if (hit != null && hit.GetComponentInParent<TargetRiskController>() == Target)
            {
                FocusTarget();
            }
        }

        private void TriggerScenarioEvent()
        {
            var direction = Target.Snapshot.AttentionDirection;
            switch (CurrentScenario)
            {
                case PrototypeScenario.Stable:
                    break;
                case PrototypeScenario.AttentionReturns:
                    Target.SetRiskState(true, false, direction);
                    StartCoroutine(MoveFriendAway());
                    break;
                case PrototypeScenario.PhoneHidden:
                    Target.SetRiskState(false, true, direction);
                    break;
            }

            _debugPanel.Refresh();
        }

        private IEnumerator MoveFriendAway()
        {
            var start = _friend.position;
            var destination = start + new Vector3(2.0f, 0.8f, 0f);
            _friendRenderer.flipX = true;
            var elapsed = 0f;
            const float duration = 1.2f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                _friend.position = Vector3.Lerp(start, destination, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }

            _friend.position = destination;
        }

        private void ResolveAtContact()
        {
            if (CurrentPhase != AttemptPhase.Approaching)
            {
                return;
            }

            CurrentPhase = AttemptPhase.Resolved;
            _thief.ShowReach();
            Target.SetHintsVisible(false);

            var outcome = RiskEvaluator.Evaluate(Target.Snapshot);
            var feedback = outcome switch
            {
                RiskOutcome.Success => "手機外露。注意力移開。乾淨。",
                RiskOutcome.Alert => "他在看。",
                RiskOutcome.NoPhone => "沒東西露出來。",
                _ => string.Empty
            };
            _hud.SetPhase(CurrentPhase, feedback);
            _debugPanel.Refresh();
        }
    }
}
