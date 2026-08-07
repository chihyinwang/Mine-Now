using System;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PhoneSnatchScene4HUD : MonoBehaviour
    {
        private PrototypeGameplayHUD _shared;
        private PrototypeJobReportPanel _jobReport;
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
                        Title = "YOUR RIDER & RUNNER",
                        Body =
                            "You call the shots — your rider and runner do the snatching.\n\n" +
                            "Your rider strikes from the road. Your runner approaches on foot.\n" +
                            "Watch the scene, choose a target, and send your crew in\n" +
                            "when you see an opening.",
                        CardPosition = new Vector2(0f, 15f)
                    }
                },
                send,
                cancel,
                abort,
                finish,
                startScene);
            _shared.SetSummaryAction("FINISH", finish);

            _jobReport =
                canvas.gameObject.AddComponent<PrototypeJobReportPanel>();
            _jobReport.Initialize(
                canvas,
                "Scene 4",
                retryLevel,
                finish,
                "FINISH");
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

        public void ShowJobReport(InterventionSessionState session)
        {
            var secured = session.SecuredCount(
                InterventionSceneId.Scene4PhoneSnatching);
            var reaction = secured switch
            {
                3 => "All three snatches were clean. Here's what made them work.",
                0 => "No phones secured this time. Review the three openings before finishing.",
                _ => $"{secured} secured. The complete three moments are below."
            };

            _jobReport.Show(
                "PHONE SNATCHING",
                reaction,
                secured,
                new[]
                {
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene4WaitingByKerb,
                        "PHONE SNATCHING  •  01",
                        "WAITING NEAR THE ROAD",
                        "The target was standing near the road and looking at " +
                        "their phone. Your rider came alongside and " +
                        "snatched it from their hand without stopping.",
                        "The target was standing near the road and looking at " +
                        "their phone. Your rider could have come alongside and " +
                        "taken it from their hand without stopping.",
                        "stationary-kerbside-annotated",
                        "The rider reaches from the road while the target looks at their phone."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene4WalkingByKerb,
                        "PHONE SNATCHING  •  02",
                        "WALKING NEAR THE ROAD",
                        "The target was walking near the road and looking at " +
                        "their phone. Your rider moved alongside them and " +
                        "reached across as they drew level.",
                        "The target was walking near the road and looking at " +
                        "their phone. Your rider could have moved alongside " +
                        "them and reached across as they drew level.",
                        "moving-kerbside-annotated",
                        "The rider draws level and reaches while the target keeps walking with their phone."),
                    BuildReportCard(
                        session,
                        InterventionOpportunityId.Scene4WatchingTrafficIncident,
                        "PHONE SNATCHING  •  03",
                        "WATCHING THE CAR CRASH",
                        "The target was using their phone to record the car " +
                        "crash and focused on the road. Your " +
                        "runner approached from behind and took it from their hand.",
                        "The target was using their phone to record the car " +
                        "crash and focused on the road. Your " +
                        "runner could have approached from behind and taken it " +
                        "from their hand.",
                        "stationary-inland-annotated",
                        "The runner reaches from behind while the target records the car crash.")
                });
        }

        public void ShowCaught(bool phoneExposed)
        {
            _shared.SetSummaryAction("RETRY LEVEL", _retryLevel);
            _shared.ShowCaught(phoneExposed, "target");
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
                $"Prototype/UI/JobReport/Scene4/{snapshotName}");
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
    }
}
