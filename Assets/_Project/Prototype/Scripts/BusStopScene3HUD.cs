using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class BusStopScene3HUD : MonoBehaviour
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
                    ObjectPrefix = "Scene 3",
                    SceneTitle = "SCENE 3  •  BUS STOP TEAMWORK",
                    ProgressPhase = AttemptPhase.Stealing,
                    ProgressLabel = "STEALING…",
                    InstructionForPhase = InstructionFor,
                    Intro = new PrototypeGameplayHUDIntroDefinition
                    {
                        Title = "YOUR ACCOMPLICE",
                        Body =
                            "Your accomplice sometimes creates distractions.\n" +
                            "The bus stop can distract people too.\n\n" +
                            "A theft succeeds only when the phone is exposed\n" +
                            "and the target is distracted at contact.",
                        Pointer = "◇  ACCOMPLICE",
                        CardPosition = new Vector2(-180f, 70f),
                        PointerPosition = new Vector2(445f, 95f)
                    }
                },
                send,
                cancel,
                abort,
                restart,
                startScene);
            _shared.SetSummaryAction("RETRY LEVEL", restart);
        }

        public void SetIntroVisible(bool visible) =>
            _shared.SetIntroVisible(visible);

        public void SetClock(float secondsRemaining) =>
            _shared.SetClock(secondsRemaining);

        public void SetStars(int count) => _shared.SetStars(count);

        public void SetEventStatus(int index, string value, Color color)
        {
            // Scene 3 currently has no visible event tracker. Keep the adapter
            // call stable until tracker updates are removed from its controller.
        }

        public void SetPhase(AttemptPhase phase) => _shared.SetPhase(phase);

        public void SetActionTarget(IPrototypeFocusCardTarget target) =>
            _shared.SetActionTarget(target);

        public void SetInstruction(string value) =>
            _shared.SetInstruction(value);

        public void SetFeedback(string value, Color color) =>
            _shared.SetFeedback(value, color);

        public void SetContextFeedback(string value, Vector2 screenPosition) =>
            _shared.SetContextFeedback(value, screenPosition);

        public void SetStealProgress(float normalizedProgress) =>
            _shared.SetProgress(normalizedProgress);

        public void ShowSummary(int stars)
        {
            if (stars <= 0)
            {
                _shared.ShowSummary(
                    "TRY AGAIN",
                    "0 / 3 phones\n\nA distraction alone is not enough. " +
                    "Check whether a phone is also exposed.");
            }
            else if (stars >= 3)
            {
                _shared.ShowSummary(
                    "FULL MASTERY  ★★★",
                    "3 / 3 phones\n\nYou recognised the full cue combination " +
                    "during directions, conversation, and boarding.");
            }
            else
            {
                _shared.ShowSummary(
                    "SCENE CLEARED",
                    $"{stars} / 3 phones\n\nReplay to practise the remaining teamwork events.");
            }
        }

        public void ShowCaught(bool phoneExposed) =>
            _shared.ShowCaught(phoneExposed, "target");

        public void HideSummary() => _shared.HideSummary();

        private static string InstructionFor(AttemptPhase phase)
        {
            return phase switch
            {
                AttemptPhase.Observe =>
                    "Watch the whole stop — distractions can come from people or events.",
                AttemptPhase.Focus =>
                    "Check the same two cues: exposed phone and 45° attention.",
                AttemptPhase.Approaching =>
                    "Approaching from behind — ABORT if attention starts returning.",
                AttemptPhase.Stealing =>
                    "Stealing — finish before attention reaches a full 360°.",
                AttemptPhase.Resolved => "Returning to a safe position…",
                _ => string.Empty
            };
        }
    }
}
