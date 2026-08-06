using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PhoneSnatchScene4HUD : MonoBehaviour
    {
        private PrototypeGameplayHUD _shared;
        private Action _finish;
        private Action _retryLevel;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action retryLevel,
            Action finish,
            Action startScene)
        {
            _finish = finish;
            _retryLevel = retryLevel;
            _shared = canvas.gameObject.AddComponent<PrototypeGameplayHUD>();
            _shared.Initialize(
                canvas,
                new PrototypeGameplayHUDDefinition
                {
                    ObjectPrefix = "Scene 4",
                    SceneTitle = "SCENE 4  •  PHONE SNATCHING",
                    SendLabel = "SNATCH PHONE",
                    ShowInstructionBar = false,
                    ProgressPhase = AttemptPhase.Approaching,
                    ProgressLabel = "SNATCHER APPROACHING…",
                    ProgressColor = new Color(1f, 0.62f, 0.18f, 1f),
                    Intro = new PrototypeGameplayHUDIntroDefinition
                    {
                        Title = "RIDER & RUNNER",
                        Body =
                            "Riders and runners can snatch phones directly from people's hands.",
                        CardPosition = new Vector2(0f, 15f)
                    }
                },
                send,
                cancel,
                abort,
                finish,
                startScene);
            _shared.SetSummaryAction("FINISH", finish);
        }

        public void SetIntroVisible(bool visible) =>
            _shared.SetIntroVisible(visible);

        public void SetClock(float secondsRemaining) =>
            _shared.SetClock(secondsRemaining);

        public void SetStars(int count) => _shared.SetStars(count);

        public void SetEventStatus(int index, string value, Color color)
        {
            // Scene 4 currently has no visible event tracker. Keep the adapter
            // call stable until tracker updates are removed from its controller.
        }

        public void SetPhase(AttemptPhase phase) => _shared.SetPhase(phase);

        public void SetActionTarget(IPrototypeFocusCardTarget target) =>
            _shared.SetActionTarget(target);

        public void SetSendInteractable(bool interactable) =>
            _shared.SetSendInteractable(interactable);

        public void SetFeedback(string value, Color color) =>
            _shared.SetFeedback(value, color);

        public void SetContextFeedback(string value, Vector2 screenPosition) =>
            _shared.SetContextFeedback(value, screenPosition);

        public void SetInterceptProgress(float normalizedProgress) =>
            _shared.SetProgress(normalizedProgress);

        public void ShowSummary(int stars)
        {
            _shared.SetSummaryAction("FINISH", _finish);
            _shared.ShowSummary(
                "INTERVENTION COMPLETE",
                $"{stars} / 3 successful phone snatches\n\nThe session is ready for researcher handoff.");
        }

        public void ShowCaught(bool phoneExposed)
        {
            _shared.SetSummaryAction("RETRY LEVEL", _retryLevel);
            _shared.ShowCaught(phoneExposed, "target");
        }

        public void HideSummary() => _shared.HideSummary();
    }
}
