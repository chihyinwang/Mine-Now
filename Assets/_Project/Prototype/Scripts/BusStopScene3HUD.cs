using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class BusStopScene3HUD : MonoBehaviour
    {
        internal const string ObserveInstruction =
            "Besides watching your accomplice, also look for chances to steal " +
            "from other people nearby.";

        private PrototypeGameplayHUD _shared;
        private PrototypeJobReportPanel _jobReport;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action retryLevel,
            Action nextJob,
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
                        Title = "USE YOUR ACCOMPLICE",
                        Body =
                            "Your accomplice is in position, ready to draw attention away.\n\n" +
                            "They can create an opening—but the whole bus stop is in play. " +
                            "Look for anyone distracted with an exposed phone.\n\n" +
                            "Pick the target. Send your thief.",
                        Pointer = "◇  ACCOMPLICE",
                        CardPosition = new Vector2(0f, 15f),
                        PointerPosition = new Vector2(445f, 95f)
                    }
                },
                send,
                cancel,
                abort,
                retryLevel,
                startScene);
            _shared.SetSummaryAction("RETRY LEVEL", retryLevel);

            _jobReport =
                canvas.gameObject.AddComponent<PrototypeJobReportPanel>();
            _jobReport.Initialize(canvas, "Scene 3", retryLevel, nextJob);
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

        public void ShowJobReport(InterventionSessionState session)
        {
            var secured = session.SecuredCount(
                InterventionSceneId.Scene3BusStop);
            var reaction = secured switch
            {
                3 => "All three openings were clean. Here's what made them work.",
                0 => "No phones secured this time. Read the three openings before the next job.",
                _ => $"{secured} secured. The complete three moments are below."
            };

            _jobReport.Show(
                "BUS STOP",
                reaction,
                secured,
                new[]
                {
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene3AnsweringDirections,
                        "BUS STOP  •  01",
                        "ASKING FOR DIRECTIONS",
                        "Your accomplice pretended to ask for directions. While " +
                        "the target was busy answering, the phone stayed exposed " +
                        "in their jacket pocket, letting your thief reach in from " +
                        "behind before the conversation ended.",
                        "Your accomplice pretended to ask for directions. While " +
                        "the target was busy answering, the phone stayed exposed " +
                        "in their jacket pocket. Your thief could have reached in " +
                        "from behind before the conversation ended.",
                        "directions-annotated",
                        "The thief reaches from behind while the target answers the accomplice."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene3JoiningConversation,
                        "BUS STOP  •  02",
                        "STREET DISTRACTION",
                        "Your accomplice stopped nearby pedestrians to ask for " +
                        "directions, drawing the target's attention across the " +
                        "stop. With the phone still visible in their hand, your " +
                        "thief used the distraction to approach from behind.",
                        "Your accomplice stopped nearby pedestrians to ask for " +
                        "directions, drawing the target's attention across the " +
                        "stop. With the phone still visible in their hand, your " +
                        "thief could have approached from behind.",
                        "street-distraction-annotated",
                        "The thief approaches while the target watches the accomplice question pedestrians."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene3BoardingBus,
                        "BUS STOP  •  03",
                        "BOARDING THE BUS",
                        "At the front of the queue, your accomplice pretended they " +
                        "could not find their Oyster card. The target watched the delay " +
                        "with a phone exposed in their tote bag, letting your " +
                        "thief reach from behind.",
                        "At the front of the queue, your accomplice pretended they " +
                        "could not find their Oyster card. The target watched the delay " +
                        "with a phone exposed in their tote bag. Your thief " +
                        "could have reached from behind.",
                        "boarding-annotated",
                        "The thief reaches from behind while the accomplice stalls at the front of the queue.")
                });
        }

        public void ShowCaught(bool phoneExposed) =>
            _shared.ShowCaught(phoneExposed, "target");

        public void HideSummary() => _shared.HideSummary();

        public void HideJobReport() => _jobReport.Hide();

        private static PrototypeJobReportCardDefinition BuildReportCard(
            InterventionSessionState session,
            InterventionOpportunityId id,
            string identity,
            string title,
            string securedExplanation,
            string missedExplanation,
            string snapshotName,
            string snapshotCaption)
        {
            var status = session.StatusOf(id);
            var snapshot = Resources.Load<Texture2D>(
                $"Prototype/UI/JobReport/Scene3/{snapshotName}");
            return new PrototypeJobReportCardDefinition
            {
                Identity = identity,
                Title = title,
                Status = status,
                Explanation = status == InterventionOpportunityStatus.Secured
                    ? securedExplanation
                    : missedExplanation,
                Snapshot = snapshot,
                SnapshotCaption = snapshotCaption
            };
        }

        private static string InstructionFor(AttemptPhase phase)
        {
            return phase switch
            {
                AttemptPhase.Observe =>
                    ObserveInstruction,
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
