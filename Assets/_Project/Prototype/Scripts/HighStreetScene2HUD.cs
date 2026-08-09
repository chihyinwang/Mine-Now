using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class HighStreetScene2HUD : MonoBehaviour
    {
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
                    ObjectPrefix = "Scene 2",
                    SceneTitle = "02 / HIGH STREET",
                    ProgressPhase = AttemptPhase.Stealing,
                    ProgressLabel = "STEALING…",
                    InstructionForPhase = InstructionFor,
                    Intro = new PrototypeGameplayHUDIntroDefinition
                    {
                        Kicker = "SCENE 02  ·  BRIEFING",
                        Title = "MAKE THE CALL",
                        Body =
                            "Find a distracted target. Send your thief when the phone " +
                            "becomes exposed.",
                        Objective = "STEAL THREE PHONES"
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
            _jobReport.Initialize(canvas, "Scene 2", retryLevel, nextJob);
        }

        public void SetIntroVisible(bool visible) =>
            _shared.SetIntroVisible(visible);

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

        public void ShowJobReport(InterventionSessionState session)
        {
            var secured = session.SecuredCount(
                InterventionSceneId.Scene2HighStreet);
            var reaction = secured switch
            {
                3 => "All three high-street openings were clean. Here's what made them work.",
                0 => "No phones secured this time. Review the three openings before the next job.",
                _ => $"{secured} secured. The complete three moments are below."
            };

            _jobReport.Show(
                "HIGH STREET",
                reaction,
                secured,
                new[]
                {
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene2LookingAtShopWindow,
                        "HIGH STREET  •  01",
                        "SHOP WINDOW",
                        "The target slowed down to study the shop displays while the " +
                        "phone stayed visible in the backpack's side pocket. Your " +
                        "thief followed from behind before their attention returned.",
                        "The target slowed down to look at the window displays, leaving " +
                        "the phone visible in the backpack’s side pocket. Your thief " +
                        "could have approached from behind before they moved on.",
                        "shop-window-annotated",
                        "The thief follows from behind while the target studies the shop displays."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene2WatchingPerformer,
                        "HIGH STREET  •  02",
                        "STREET PERFORMER",
                        "The target kept watching the street performer after leaving " +
                        "the phone visible in the tote bag. Your thief followed from " +
                        "behind and reached in while they walked past.",
                        "The target kept watching the street performer after leaving " +
                        "the phone visible in the tote bag. Your thief could have " +
                        "followed from behind while they walked past.",
                        "street-performer-annotated",
                        "The thief follows from behind while the target watches the performer."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene2TalkingAtCafe,
                        "HIGH STREET  •  03",
                        "CAFÉ TABLE",
                        "While the target talked with a friend, your thief laid a " +
                        "newspaper over the exposed phone. The paper concealed the " +
                        "reach as the thief slipped the phone off the table.",
                        "While the target talked with a friend, the exposed phone " +
                        "could have been covered with a newspaper and slipped off " +
                        "the table under that concealment.",
                        "cafe-table-annotated",
                        "The thief covers the phone with a newspaper before slipping it away.")
                });
        }

        public void ShowCaught(bool phoneExposed) =>
            _shared.ShowCaught(phoneExposed, "pedestrian");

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
                $"Prototype/UI/JobReport/Scene2/{snapshotName}");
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
                    "Click any pedestrian.",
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
