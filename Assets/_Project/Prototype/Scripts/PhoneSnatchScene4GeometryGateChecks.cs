namespace MineNow.Prototype
{
    /// <summary>
    /// Fast deterministic checks for Geometry Gameplay Gate 1. These exercise
    /// stable domain and scenario-flow seams without adding a scenario driver.
    /// </summary>
    public static class PhoneSnatchScene4GeometryGateChecks
    {
        public static bool Validate(out string failure)
        {
            if (!PhoneSnatchScene4Scenario.Validate(out failure))
            {
                return false;
            }

            if (TheftWindowEvaluator.EvaluateAtTheft(true, true) !=
                    TheftWindowResult.Success ||
                TheftWindowEvaluator.EvaluateAtTheft(true, false) !=
                    TheftWindowResult.Caught ||
                TheftWindowEvaluator.EvaluateAtTheft(false, true) !=
                    TheftWindowResult.NoPhone)
            {
                failure = "Scene 4 contact-result coverage failed.";
                return false;
            }

            var flow = new PhoneSnatchScene4FlowOrchestrator();
            flow.Reset();
            var expiry = flow.Tick(
                PhoneSnatchScene4Scenario.Segment(0).FinalWindowEnd,
                true,
                false);
            if (!expiry.PassiveMissed ||
                flow.FinalResolution != PhoneSnatchScene4FinalResolution.Missed)
            {
                failure = "Scene 4 passive expiry did not record one final Missed.";
                return false;
            }
            if (flow.TryRecordResolution(PhoneSnatchScene4FinalResolution.Success))
            {
                failure = "Scene 4 accepted a second final segment resolution.";
                return false;
            }

            if (!ValidateNaturalAbortBranch(1, out failure) ||
                !ValidateNaturalAbortBranch(2, out failure))
            {
                return false;
            }

            if (PhoneSnatchScene4AftermathTiming.TrippedHoldDuration != 5f ||
                PhoneSnatchScene4Scenario.Segment(1).Reaction !=
                    PhoneSnatchScene4ReactionKind.ChaseTripped ||
                PhoneSnatchScene4AftermathTiming.BlockedChaseDuration >
                    PhoneSnatchScene4Scenario.Segment(2).TotalDuration -
                    PhoneSnatchScene4Scenario.Segment(2).FinalWindowEnd ||
                PhoneSnatchScene4AftermathTiming.CanRiderReturn(true, false) ||
                !PhoneSnatchScene4AftermathTiming.CanRiderReturn(true, true))
            {
                failure =
                    "Scene 4 target 2 must remain down for five seconds and leave before the rider returns.";
                return false;
            }

            if (PhoneSnatchScene4Scenario.AmbientIdentityCount != 3 ||
                PhoneSnatchScene4Scenario.AmbientIdentityCount + 1 >
                    PhoneSnatchScene4Scenario.Segment(0).PopulationCap ||
                PhoneSnatchScene4Scenario.AmbientIdentityCount + 3 >
                    PhoneSnatchScene4Scenario.Segment(1).PopulationCap ||
                PhoneSnatchScene4Scenario.AmbientIdentityCount + 3 >
                    PhoneSnatchScene4Scenario.Segment(2).PopulationCap)
            {
                failure =
                    "Scene 4 fixed recurring ambient cast exceeds a segment crowd cap.";
                return false;
            }

            if (!PhoneSnatchScene4RiderGeometry.PatrolRigRemainsVisible ||
                PhoneSnatchScene4RiderGeometry.ExitX <=
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth)
            {
                failure =
                    "Scene 4 rider patrol must remain in frame while escape endpoints remain off-screen.";
                return false;
            }

            var expectedSnatchSpeed =
                PhoneSnatchScene4Controller.RiderPatrolSpeed * 1.5f;
            if (UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.RiderInterceptSpeed -
                    expectedSnatchSpeed) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.RiderEscapeSpeed -
                    expectedSnatchSpeed) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.RiderTransitionSpeed -
                    PhoneSnatchScene4Controller.RiderPatrolSpeed) > 0.001f)
            {
                failure =
                    "Scene 4 rider must use only patrol speed or the 1.5x snatch speed.";
                return false;
            }

            var pedestrianSpeed = PhoneSnatchScene4MovementTiming.PedestrianSpeed;
            if (UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.RunnerPatrolSpeed -
                    pedestrianSpeed) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.BlockerSpeed -
                    pedestrianSpeed) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4AftermathTiming.DepartureSpeed -
                    pedestrianSpeed) > 0.001f)
            {
                failure =
                    "Scene 4 ordinary NPCs must share one normal walking speed.";
                return false;
            }

            for (var segmentIndex = 0;
                 segmentIndex < PhoneSnatchScene4Scenario.SegmentCount;
                 segmentIndex++)
            {
                var segment = PhoneSnatchScene4Scenario.Segment(segmentIndex);
                if (!CueWindowIsPhysicallyReachable(
                        segmentIndex,
                        segment.FirstWindowStart,
                        segment.FirstWindowEnd))
                {
                    failure =
                        $"Scene 4 segment {segmentIndex + 1} first cue window closes before its operative can reach contact.";
                    return false;
                }
                if (segment.HasSecondWindow &&
                    !CueWindowIsPhysicallyReachable(
                        segmentIndex,
                        segment.SecondWindowStart,
                        segment.FinalWindowEnd))
                {
                    failure =
                        $"Scene 4 segment {segmentIndex + 1} second cue window closes before its operative can reach contact.";
                    return false;
                }
            }

            var cardinalStep = PhoneSnatchScene4CardinalMovement.Step(
                UnityEngine.Vector3.zero,
                new UnityEngine.Vector3(2f, 3f, 0f),
                1f);
            if (cardinalStep != new UnityEngine.Vector3(1f, 0f, 0f))
            {
                failure =
                    "Scene 4 non-rider movement did not preserve a cardinal route leg.";
                return false;
            }

            var incidentStart =
                PhoneSnatchScene4Scenario.Segment3IncidentApproachStart;
            var incidentImpact =
                PhoneSnatchScene4Scenario.Segment3IncidentImpactTime;
            var carAStart = PhoneSnatchScene4TrafficGeometry.CarAPosition(
                incidentStart);
            var carBStart = PhoneSnatchScene4TrafficGeometry.CarBPosition(
                incidentStart);
            var carAPreSwerve = PhoneSnatchScene4TrafficGeometry.CarAPosition(
                incidentImpact - 1f);
            var carBPreSwerve = PhoneSnatchScene4TrafficGeometry.CarBPosition(
                incidentImpact - 1f);
            var carAImpact = PhoneSnatchScene4TrafficGeometry.CarAPosition(
                incidentImpact);
            var carBImpact = PhoneSnatchScene4TrafficGeometry.CarBPosition(
                incidentImpact);
            if (carAStart.x >= carAImpact.x ||
                carBStart.x <= carBImpact.x ||
                carAPreSwerve.y <= carBPreSwerve.y + 0.8f ||
                UnityEngine.Mathf.Abs(carAImpact.y - carBImpact.y) > 0.01f ||
                UnityEngine.Vector3.Distance(carAImpact, carBImpact) > 1.75f)
            {
                failure =
                    "Scene 4 traffic must approach from opposite UK lanes before one car swerves into the collision.";
                return false;
            }

            for (var time = incidentStart; time <= incidentImpact; time += 0.05f)
            {
                var carA = PhoneSnatchScene4TrafficGeometry.CarAPosition(time);
                var carB = PhoneSnatchScene4TrafficGeometry.CarBPosition(time);
                if (UnityEngine.Vector3.Distance(
                        PhoneSnatchScene4TrafficGeometry.RiderPatrolLeft,
                        carA) < 1.4f ||
                    UnityEngine.Vector3.Distance(
                        PhoneSnatchScene4TrafficGeometry.RiderPatrolLeft,
                        carB) < 1.4f ||
                    UnityEngine.Vector3.Distance(
                        PhoneSnatchScene4TrafficGeometry.RiderPatrolRight,
                        carA) < 1.4f ||
                    UnityEngine.Vector3.Distance(
                        PhoneSnatchScene4TrafficGeometry.RiderPatrolRight,
                        carB) < 1.4f)
                {
                    failure =
                        "Scene 4 traffic route overlaps the lower-left rider patrol.";
                    return false;
                }
            }

            var transitionTarget = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                0,
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                2f);
            var transitionDecoy = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                0,
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                2f);
            if (!transitionTarget.Active || !transitionDecoy.Active ||
                UnityEngine.Mathf.Abs(transitionTarget.Position.x) > 8.2f ||
                UnityEngine.Mathf.Abs(transitionDecoy.Position.x) > 8.2f)
            {
                failure =
                    "Scene 4 transition staging did not bring two incoming pedestrians naturally into view.";
                return false;
            }

            var witnessAtOne = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                1f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var witnessAtTwo = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                2f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (UnityEngine.Mathf.Abs(
                    UnityEngine.Vector3.Distance(
                        witnessAtOne.Position,
                        witnessAtTwo.Position) - 1f) > 0.01f)
            {
                failure =
                    "Scene 4 crash witnesses must approach at the shared pedestrian speed.";
                return false;
            }

            var retiredTarget = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration);
            if (!retiredTarget.Active || retiredTarget.Position.x > -11.5f)
            {
                failure =
                    "Scene 4 transition retired a civilian before reaching the off-screen edge.";
                return false;
            }

            flow.SeekAuthoredTime(PhoneSnatchScene4Scenario.AuthoredDuration);
            if (flow.Phase != PhoneSnatchScene4FlowPhase.Complete)
            {
                failure = "Scene 4 did not complete on its authored early-finish path.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateNaturalAbortBranch(
            int segmentIndex,
            out string failure)
        {
            var segment = PhoneSnatchScene4Scenario.Segment(segmentIndex);
            var segmentStart = 0f;
            for (var index = 0; index < segmentIndex; index++)
            {
                segmentStart +=
                    PhoneSnatchScene4Scenario.Segment(index).TotalDuration +
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            }

            var flow = new PhoneSnatchScene4FlowOrchestrator();
            flow.SeekAuthoredTime(segmentStart + segment.FirstWindowStart + 0.5f);
            var firstWindowFrame = PhoneSnatchScene4Scenario.Evaluate(
                segment.Target,
                segmentIndex,
                flow.SegmentElapsed,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (flow.SegmentIndex != segmentIndex ||
                !firstWindowFrame.Active ||
                firstWindowFrame.Stage != PhoneSnatchScene4CandidateStage.Open ||
                !firstWindowFrame.PhoneInHand ||
                !flow.TryRecordResolution(
                    PhoneSnatchScene4FinalResolution.Success))
            {
                failure =
                    $"Scene 4 segment {segmentIndex + 1} first presented window is not genuinely actionable.";
                return false;
            }

            flow = new PhoneSnatchScene4FlowOrchestrator();
            flow.SeekAuthoredTime(segmentStart + segment.FirstWindowEnd + 0.5f);
            var recoveryFrame = PhoneSnatchScene4Scenario.Evaluate(
                segment.Target,
                segmentIndex,
                flow.SegmentElapsed,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (!recoveryFrame.Active ||
                recoveryFrame.Stage != PhoneSnatchScene4CandidateStage.Recovering ||
                !recoveryFrame.PhoneInHand ||
                segment.RecoveryEnd - segment.FirstWindowEnd < 6f ||
                !flow.TryRecordCorrectAbort() ||
                flow.TryRecordCorrectAbort() ||
                !flow.CanAcceptAction)
            {
                failure =
                    $"Scene 4 segment {segmentIndex + 1} natural cue reversal was not recoverable with Abort.";
                return false;
            }

            flow.Tick(
                segment.SecondWindowStart - flow.SegmentElapsed + 0.1f,
                true,
                false);
            var secondWindowFrame = PhoneSnatchScene4Scenario.Evaluate(
                segment.Target,
                segmentIndex,
                flow.SegmentElapsed,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (!secondWindowFrame.Active ||
                secondWindowFrame.Stage != PhoneSnatchScene4CandidateStage.Open ||
                !secondWindowFrame.PhoneInHand ||
                !flow.TryRecordResolution(PhoneSnatchScene4FinalResolution.Success))
            {
                failure =
                    $"Scene 4 segment {segmentIndex + 1} second window was not actionable.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool CueWindowIsPhysicallyReachable(
            int segmentIndex,
            float windowStart,
            float windowEnd)
        {
            const float step = 1f / 120f;
            const float contactDistance = 0.08f;
            var segment = PhoneSnatchScene4Scenario.Segment(segmentIndex);
            var sceneSegmentStart = 0f;
            for (var index = 0; index < segmentIndex; index++)
            {
                sceneSegmentStart +=
                    PhoneSnatchScene4Scenario.Segment(index).TotalDuration +
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            }

            var firstContactSceneTime = sceneSegmentStart + windowStart;
            UnityEngine.Vector3 operativePosition;
            if (segment.Operative == PhoneSnatchScene4OperativeKind.Rider)
            {
                operativePosition = PhoneSnatchScene4Controller.RiderPatrolPosition(
                    -6.4f,
                    firstContactSceneTime,
                    out _);
            }
            else
            {
                operativePosition = PhoneSnatchScene4Controller.RunnerPatrolPosition(
                    firstContactSceneTime,
                    out _);
            }

            var available = windowEnd - windowStart;
            for (var elapsed = 0f; elapsed <= available; elapsed += step)
            {
                var target = PhoneSnatchScene4Scenario.Evaluate(
                    segment.Target,
                    segmentIndex,
                    windowStart + elapsed,
                    PhoneSnatchScene4FlowPhase.Segment,
                    0f);
                var contact = target.Position;
                float speed;
                if (segment.Operative == PhoneSnatchScene4OperativeKind.Rider)
                {
                    contact.y += target.Position.y > 0f ? -0.48f : 0.48f;
                    speed = PhoneSnatchScene4Controller.RiderInterceptSpeed;
                    operativePosition = UnityEngine.Vector3.MoveTowards(
                        operativePosition,
                        contact,
                        speed * step);
                }
                else
                {
                    contact.x -= 0.38f;
                    speed = 1.35f;
                    operativePosition = PhoneSnatchScene4CardinalMovement.Step(
                        operativePosition,
                        contact,
                        speed * step);
                }

                if (UnityEngine.Vector3.Distance(operativePosition, contact) <=
                    contactDistance)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
