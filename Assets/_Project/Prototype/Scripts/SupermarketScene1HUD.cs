using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class SupermarketScene1HUD : MonoBehaviour
    {
        private PrototypeGameplayHUD _shared;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart)
        {
            _shared = canvas.gameObject.AddComponent<PrototypeGameplayHUD>();
            _shared.Initialize(
                canvas,
                new PrototypeGameplayHUDDefinition
                {
                    ObjectPrefix = "Scene 1",
                    SceneTitle = "SCENE 1  •  SUPERMARKET",
                    ProgressPhase = AttemptPhase.Stealing,
                    ProgressLabel = "STEALING…",
                    InstructionForPhase = InstructionFor
                },
                send,
                cancel,
                abort,
                restart);
        }

        public void SetClock(float secondsRemaining) =>
            _shared.SetClock(secondsRemaining);

        public void SetStars(int count) => _shared.SetStars(count);

        public void SetTargetStatus(int index, string value, Color color)
        {
            // Scene 1 currently has no visible target tracker. Keep the adapter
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
                    "0 / 3 phones\n\nWatch for an exposed phone and 45° attention.");
            }
            else if (stars >= 3)
            {
                _shared.ShowSummary(
                    "FULL MASTERY  ★★★",
                    "3 / 3 phones\n\nYou read both repeating windows and the one-time queue window.");
            }
            else
            {
                _shared.ShowSummary(
                    "SCENE CLEARED",
                    $"{stars} / 3 phones\n\nOne star clears the scene. Replay for the remaining targets.");
            }
        }

        public void ShowFailure(int securedPhones)
        {
            _shared.ShowSummary(
                "GAME FAILED",
                "You were caught.\n\n" +
                $"Phones secured: {Mathf.Clamp(securedPhones, 0, 3)} / 3\n" +
                "Getting caught ends the run.");
        }

        public void HideSummary() => _shared.HideSummary();

        private static string InstructionFor(AttemptPhase phase)
        {
            return phase switch
            {
                AttemptPhase.Observe =>
                    "Click any shopper. Look for an exposed phone and distracted attention.",
                AttemptPhase.Focus =>
                    "Watch the shopper, then choose STEAL PHONE or CANCEL.",
                AttemptPhase.Approaching =>
                    "Approaching — keep watching. ABORT if attention returns.",
                AttemptPhase.Stealing =>
                    "Stealing — the scene clock and attention still move.",
                AttemptPhase.Resolved => "Returning to a nearby safe position…",
                _ => string.Empty
            };
        }
    }
}
