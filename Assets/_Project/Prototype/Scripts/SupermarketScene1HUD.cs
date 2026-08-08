using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class SupermarketScene1HUD : MonoBehaviour
    {
        private PrototypeGameplayHUD _shared;
        private PrototypeJobReportPanel _jobReport;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action retryJob,
            Action nextJob,
            Action startScene)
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
                    InstructionForPhase = InstructionFor,
                    Intro = new PrototypeGameplayHUDIntroDefinition
                    {
                        Title = "YOUR FIRST JOB",
                        Body =
                            "Your thief is ready, waiting for your signal.\n\n" +
                            "Your goal is simple: steal three phones and earn " +
                            "★★★—one star for each successful theft.\n\n" +
                            "Remember: When a phone is exposed and its owner is " +
                            "distracted, send your thief!"
                    }
                },
                send,
                cancel,
                abort,
                retryJob,
                startScene);
            _shared.SetSummaryAction("RETRY LEVEL", retryJob);

            _jobReport =
                canvas.gameObject.AddComponent<PrototypeJobReportPanel>();
            _jobReport.Initialize(canvas, "Scene 1", retryJob, nextJob);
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

        public void SetIntroVisible(bool visible) =>
            _shared.SetIntroVisible(visible);

        public void ShowCaught(bool phoneExposed)
        {
            _shared.ShowCaught(phoneExposed, "shopper");
        }

        public void ShowJobReport(InterventionSessionState session)
        {
            var secured = session.SecuredCount(
                InterventionSceneId.Scene1Supermarket);
            var reaction = secured switch
            {
                3 => "All three moments were clean. Here's what made them work.",
                0 => "No phones secured this time. Read the three openings before the next job.",
                _ => $"{secured} secured. The complete three moments are below."
            };

            _jobReport.Show(
                "SUPERMARKET",
                reaction,
                secured,
                new[]
                {
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene1BrowsingFridges,
                        "SUPERMARKET  •  01",
                        "BROWSING THE FRIDGES",
                        "A shopper kept their phone in their back pocket while " +
                        "focusing on the fridges. Your thief moved in before they " +
                        "looked up.",
                        "A shopper kept their phone in their back pocket while " +
                        "focusing on the fridges. Your thief could have moved in " +
                        "before they looked up.",
                        "target-01-annotated",
                        "Thief reaches from behind."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene1ComparingProducts,
                        "SUPERMARKET  •  02",
                        "COMPARING PRODUCTS",
                        "A shopper left their phone visible in the outer pocket of " +
                        "their backpack while comparing products. Your thief moved " +
                        "while they were focused on choosing.",
                        "A shopper left their phone visible in the outer pocket of " +
                        "their backpack while comparing products. Your thief could " +
                        "have moved while they were focused on choosing.",
                        "target-02-annotated",
                        "Thief reaches into the exposed pocket."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene1PayingAtCheckout,
                        "SUPERMARKET  •  03",
                        "PAYING AT THE CHECKOUT",
                        "At the checkout, a shopper's phone was sticking out of " +
                        "their coat pocket while they focused on paying. Your thief " +
                        "moved before they finished.",
                        "At the checkout, a shopper's phone was sticking out of " +
                        "their coat pocket while they focused on paying. Your thief " +
                        "could have moved before they finished.",
                        "target-03-annotated",
                        "Thief reaches while payment holds attention.")
                });
        }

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
                $"Prototype/UI/JobReport/Scene1/{snapshotName}");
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
