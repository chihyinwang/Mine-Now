using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class HighStreetScene2HUD : MonoBehaviour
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
                    ObjectPrefix = "Scene 2",
                    SceneTitle = "SCENE 2  •  HIGH STREET",
                    ProgressPhase = AttemptPhase.Stealing,
                    ProgressLabel = "STEALING…",
                    InstructionForPhase = InstructionFor
                },
                send,
                cancel,
                abort,
                restart);
            _shared.SetSummaryAction("RETRY LEVEL", restart);
        }

        public void SetClock(float secondsRemaining) =>
            _shared.SetClock(secondsRemaining);

        public void SetStars(int count) => _shared.SetStars(count);

        public void SetTargetStatus(int index, string value, Color color)
        {
            // Scene 2 currently has no visible target tracker. Keep the adapter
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
                    "0 / 3 phones\n\nRead both conditions: a takeable phone and fully narrowed attention.");
            }
            else if (stars >= 3)
            {
                _shared.ShowSummary(
                    "FULL MASTERY  ★★★",
                    "3 / 3 phones\n\nYou read the shop-window, performer, and cafe-table opportunities.");
            }
            else
            {
                _shared.ShowSummary(
                    "SCENE CLEARED",
                    $"{stars} / 3 phones\n\nOne star clears the scene. Replay to master the remaining moving targets.");
            }
        }

        public void ShowCaught(bool phoneExposed) =>
            _shared.ShowCaught(phoneExposed, "pedestrian");

        public void HideSummary() => _shared.HideSummary();

        private static string InstructionFor(AttemptPhase phase)
        {
            return phase switch
            {
                AttemptPhase.Observe =>
                    "Click any pedestrian; many show only one cue, not both.",
                AttemptPhase.Focus =>
                    "Compare phone exposure with a fully narrowed 45° attention cone.",
                AttemptPhase.Approaching =>
                    "Approaching the phone — ABORT if their attention starts returning.",
                AttemptPhase.Stealing =>
                    "Stealing — finish before attention reaches a full 360°.",
                AttemptPhase.Resolved => "Returning to your last safe position…",
                _ => string.Empty
            };
        }
    }
}
