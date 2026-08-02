using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PhoneSnatchScene4HUD : MonoBehaviour
    {
        private PrototypeGameplayHUD _shared;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart,
            Action startScene)
        {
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
                restart,
                startScene);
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

        public void SetFeedback(string value, Color color) =>
            _shared.SetFeedback(value, color);

        public void SetContextFeedback(string value, Vector2 screenPosition) =>
            _shared.SetContextFeedback(value, screenPosition);

        public void SetInterceptProgress(float normalizedProgress) =>
            _shared.SetProgress(normalizedProgress);

        public void ShowSummary(int stars)
        {
            if (stars <= 0)
            {
                _shared.ShowSummary(
                    "TRY AGAIN",
                    "0 / 3 phones\n\nCheck the whole street for phone-in-hand plus 45° distraction.");
            }
            else if (stars >= 3)
            {
                _shared.ShowSummary(
                    "FULL MASTERY  ★★★",
                    "3 / 3 phones\n\nYou found both kerbside rider windows and the inland runner window.");
            }
            else
            {
                _shared.ShowSummary(
                    "SCENE CLEARED",
                    $"{stars} / 3 phones\n\nReplay to compare rider and runner approaches.");
            }
        }

        public void HideSummary() => _shared.HideSummary();
    }
}
