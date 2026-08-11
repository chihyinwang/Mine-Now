namespace MineNow.Prototype
{
    /// <summary>
    /// Fast deterministic checks for Geometry Gameplay Gate 1. These exercise
    /// stable domain and scenario-flow seams without adding a scenario driver.
    /// </summary>
    public static class PhoneSnatchScene4GeometryGateChecks
    {
        private static string _cueWindowDiagnostic = string.Empty;

        public static bool Validate(out string failure)
        {
            if (!PhoneSnatchScene4Scenario.Validate(out failure))
            {
                return false;
            }
            if (!InterventionOpportunityCatalog.Validate(out failure) ||
                !InterventionSessionState.ValidateBehaviour(out failure))
            {
                return false;
            }
            if (!ValidateSharedPhoneAndReportAssets(out failure))
            {
                return false;
            }
            if (!ValidateCurrentRegressionContracts(out failure))
            {
                return false;
            }
            if (!ValidateCandidateRouteLifecycles(out failure))
            {
                return false;
            }
            if (!ValidateAmbientCrowdSpacing(out failure))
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

            if (!AttentionTransitionPolicy.ValidateBehaviour(out failure) ||
                !NpcOrientationPolicy.ValidateBehaviour(out failure) ||
                !TheftWindowEvaluator.ValidateBehaviour(out failure) ||
                TheftWindowEvaluator.Evaluate(
                    true,
                    AttentionPhase.Alert,
                    true,
                    false) != TheftWindowResult.Caught ||
                TheftWindowEvaluator.Evaluate(
                    true,
                    AttentionPhase.BecomingDistracted,
                    true,
                    false) != TheftWindowResult.Caught ||
                TheftWindowEvaluator.Evaluate(
                    true,
                    AttentionPhase.BecomingAlert,
                    true,
                    false) != TheftWindowResult.Stealing)
            {
                failure = string.IsNullOrEmpty(failure)
                    ? "Scene 4 continuous contact timing coverage failed."
                    : failure;
                return false;
            }

            if (!PhoneSnatchScene4Controller.
                    ShouldPreserveSelectionAtSegmentStart(
                        1,
                        1,
                        true,
                        false,
                        false) ||
                PhoneSnatchScene4Controller.
                    ShouldPreserveSelectionAtSegmentStart(
                        0,
                        1,
                        true,
                        false,
                        false) ||
                !PhoneSnatchScene4Controller.
                    ShouldPreserveSelectionAtSegmentStart(
                        true,
                        -1,
                        1,
                        true,
                        false,
                        false) ||
                !PhoneSnatchScene4Controller.CanBeginTheft(true) ||
                PhoneSnatchScene4Controller.CanBeginTheft(false) ||
                !PhoneSnatchScene4Controller.CanSelectNextCandidate(
                    true,
                    true) ||
                PhoneSnatchScene4Controller.CanSelectNextCandidate(
                    true,
                    false) ||
                PhoneSnatchScene4Controller.CanBeginTheft(true, true) ||
                !PhoneSnatchScene4Controller.CanBeginTheft(true, false) ||
                PhoneSnatchScene4Controller.CanBeginTheft(
                    true,
                    false,
                    false) ||
                !PhoneSnatchScene4Controller.CanBeginTheft(
                    true,
                    false,
                    true) ||
                PhoneSnatchScene4Controller.OperativeForAction(
                    PhoneSnatchScene4FlowPhase.Transition,
                    0) != PhoneSnatchScene4OperativeKind.Rider ||
                PhoneSnatchScene4Controller.OperativeForAction(
                    PhoneSnatchScene4FlowPhase.Transition,
                    1) != PhoneSnatchScene4OperativeKind.Runner ||
                PhoneSnatchScene4Controller.SnatchButtonLabel(
                    true,
                    PhoneSnatchScene4OperativeKind.Rider) !=
                    "RIDER RETURNING…" ||
                PhoneSnatchScene4Controller.SnatchButtonLabel(
                    true,
                    PhoneSnatchScene4OperativeKind.Runner) !=
                    "RUNNER RETURNING…" ||
                PhoneSnatchScene4Controller.SnatchButtonLabel(
                    false,
                    PhoneSnatchScene4OperativeKind.Runner) !=
                    "SNATCH PHONE" ||
                !PhoneSnatchScene4Controller.Target2TripContactReady(
                    PhoneSnatchScene4Controller.
                        Target2SurpriseLeadInDuration + 0.1f,
                    UnityEngine.Vector3.zero,
                    new UnityEngine.Vector3(1f, 0.38f, 0f)))
            {
                failure =
                    "Scene 4 selection continuity, return-time queued " +
                    "selection, directional attention, or touch-driven " +
                    "NPC06 trip contract failed.";
                return false;
            }

            if (PhoneSnatchScene4Controller.EvaluateInterceptOutcome(
                    true,
                    AttentionPhase.Alert,
                    false) != TheftWindowResult.Safe ||
                PhoneSnatchScene4Controller.EvaluateInterceptOutcome(
                    true,
                    AttentionPhase.Alert,
                    true) != TheftWindowResult.Caught ||
                PhoneSnatchScene4Controller.EvaluateInterceptOutcome(
                    true,
                    AttentionPhase.Distracted,
                    false) != TheftWindowResult.Safe ||
                PhoneSnatchScene4Controller.EvaluateInterceptOutcome(
                    true,
                    AttentionPhase.Distracted,
                    true) != TheftWindowResult.Success ||
                PhoneSnatchScene4Controller.EvaluateInterceptOutcome(
                    false,
                    AttentionPhase.Distracted,
                    false) != TheftWindowResult.Safe ||
                PhoneSnatchScene4Controller.EvaluateInterceptOutcome(
                    false,
                    AttentionPhase.Distracted,
                    true) != TheftWindowResult.NoPhone)
            {
                failure =
                    "Scene 4 runner/rider outcomes must remain unresolved " +
                    "during approach and resolve from live cues only at " +
                    "physical contact.";
                return false;
            }

            if (!Scene3SpriteActor.ShouldIgnoreTransientStop(
                    true,
                    1f / 60f,
                    false) ||
                Scene3SpriteActor.ShouldIgnoreTransientStop(
                    true,
                    0.2f,
                    false) ||
                PhoneSnatchScene4AftermathTiming.
                    UsesTargetOneDistressedWalk(false, true) ||
                PhoneSnatchScene4AftermathTiming.
                    UsesTargetOneDistressedWalk(true, false) ||
                !PhoneSnatchScene4AftermathTiming.
                    UsesTargetOneDistressedWalk(true, true) ||
                PhoneSnatchScene4AftermathTiming.CryLeadInDuration != 0.5f ||
                PhoneSnatchScene4AftermathTiming.CryHoldDuration < 2f ||
                !PhoneSnatchScene4Controller.
                    ShouldUseSouthAnchorForAmbientPlacement(false) ||
                PhoneSnatchScene4Controller.
                    ShouldUseSouthAnchorForAmbientPlacement(true) ||
                Scene4RiderSpriteActor.SnatchFrameForProgress(1f, 52) !=
                    Scene4RiderSpriteActor.SnatchContactFrameIndex ||
                Scene4RiderSpriteActor.SnatchFrameForProgress(0.999f, 52) >=
                    Scene4RiderSpriteActor.SnatchContactFrameIndex ||
                PhoneSnatchScene4Controller.InterceptProgressForDistance(
                    2f,
                    0.08f) != 1f ||
                PhoneSnatchScene4Controller.InterceptProgressForDistance(
                    2f,
                    0.081f) >= 1f ||
                Scene3SpriteActor.Npc32VisiblePixelHeight < 130f ||
                Scene3SpriteActor.Npc32VisiblePixelHeight > 133f)
            {
                failure =
                    "Scene 4 sprite scale, debounce, or rider contact-frame mapping failed.";
                return false;
            }

            if (!PhoneSnatchScene4Scenario.TryAmbientTravelDirection(
                    6,
                    0f,
                    out var npc10EntryFacing) ||
                npc10EntryFacing != UnityEngine.Vector2.left ||
                !PhoneSnatchScene4Scenario.TryAmbientTravelDirection(
                    7,
                    0f,
                    out var npc12EntryFacing) ||
                npc12EntryFacing != UnityEngine.Vector2.right ||
                !PhoneSnatchScene4Scenario.TryAmbientTravelDirection(
                    8,
                    11f,
                    out var npc23EntryFacing) ||
                npc23EntryFacing != UnityEngine.Vector2.right ||
                !PhoneSnatchScene4Scenario.TryAmbientTravelDirection(
                    2,
                    60f,
                    out var npc25MidRouteFacing) ||
                npc25MidRouteFacing != UnityEngine.Vector2.left)
            {
                failure =
                    "Scene 4 ambient placement and debug seek must derive " +
                    "NPC 10/12/23/25 facing from authored travel rather " +
                    "than a North/South focus anchor.";
                return false;
            }

            if (PhoneSnatchScene4Controller.ResolveAmbientMotionSignal(
                    "npc-10",
                    false,
                    true) != PhoneSnatchScene4NpcMotionSignal.Walking ||
                PhoneSnatchScene4Controller.ResolveAmbientMotionSignal(
                    "npc-12",
                    false,
                    true) != PhoneSnatchScene4NpcMotionSignal.Walking ||
                PhoneSnatchScene4Controller.ResolveAmbientMotionSignal(
                    "npc-23-jacket",
                    false,
                    true) != PhoneSnatchScene4NpcMotionSignal.Walking ||
                PhoneSnatchScene4Controller.ResolveAmbientMotionSignal(
                    "npc-25-jacket",
                    false,
                    true) != PhoneSnatchScene4NpcMotionSignal.Walking)
            {
                failure =
                    "Scene 4 NPC 10/12/23/25 must keep their authored " +
                    "side-facing walk presentation through a transient " +
                    "movement hold, without changing other ambient NPCs.";
                return false;
            }

            if (PhoneSnatchScene4Controller.ShouldAmbientYieldToCandidate(true))
            {
                failure =
                    "Scene 4 authored ambient routes must not mutually delay " +
                    "and deadlock after their checked spacing diverges.";
                return false;
            }

            var accompliceWestWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene1Ambient/npc-15/west/Loop");
            var accompliceEastWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene1Ambient/npc-15/east/Loop");
            if (accompliceWestWalk.Length != 11 ||
                accompliceEastWalk.Length != 11 ||
                Scene3SpriteActor.WalkFramesPerSecondFor("npc-15") != 12f)
            {
                failure =
                    "Scene 4 npc-15 requires the approved 11-frame " +
                    "West/East loops at 12 FPS.";
                return false;
            }

            var ambientSpriteIds = new[]
            {
                "npc-25-jacket",
                "npc-10",
                "npc-12",
                "npc-23-jacket"
            };
            foreach (var spriteId in ambientSpriteIds)
            {
                var castRoot = spriteId == "npc-23-jacket"
                    ? "Prototype/Art/Scene3Cast/"
                    : "Prototype/Art/Scene1Ambient/";
                foreach (var direction in new[] { "west", "east" })
                {
                    var loop = UnityEngine.Resources.LoadAll<
                        UnityEngine.Texture2D>(
                        $"{castRoot}{spriteId}/{direction}/Loop");
                    var idle = UnityEngine.Resources.LoadAll<
                        UnityEngine.Texture2D>(
                        $"{castRoot}{spriteId}/{direction}/Idle");
                    if (loop.Length != 10 || idle.Length != 1)
                    {
                        failure =
                            $"Scene 4 {spriteId} requires one {direction} " +
                            "idle and the approved ten-frame walk loop.";
                        return false;
                    }
                    foreach (var texture in loop)
                    {
                        if (texture.width == 160 && texture.height == 160)
                        {
                            continue;
                        }

                        failure =
                            $"Scene 4 {spriteId} {direction} runtime " +
                            "frames must remain 160 x 160 pixels.";
                        return false;
                    }
                }
                if (Scene3SpriteActor.WalkFramesPerSecondFor(spriteId) != 10f)
                {
                    failure =
                        $"Scene 4 {spriteId} must play its approved walk " +
                        "cycle at 10 FPS.";
                    return false;
                }
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-10",
                    "idle/south/Idle",
                    out var npc10Pocket) ||
                npc10Pocket.Length != 1 ||
                npc10Pocket[0].X < 94f || npc10Pocket[0].X > 96f ||
                npc10Pocket[0].Y < 78f || npc10Pocket[0].Y > 82f ||
                !npc10Pocket[0].Visible)
            {
                failure =
                    "Scene 4 npc-10 phone must stay at the lower jacket " +
                    "pocket instead of the character origin.";
                return false;
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-12",
                    "walking/east/Loop",
                    out var npc12Pocket) ||
                npc12Pocket.Length != 10)
            {
                failure =
                    "Scene 4 npc-12 requires ten East jacket-pocket sockets.";
                return false;
            }
            foreach (var socket in npc12Pocket)
            {
                if (socket.X >= 74f && socket.X <= 75f &&
                    socket.Y == 78f && socket.Visible)
                {
                    continue;
                }

                failure =
                    "Scene 4 npc-12 phone left the approved jacket pocket.";
                return false;
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-23-jacket",
                    "walking/east/Loop",
                    out var npc23Pocket) ||
                npc23Pocket.Length != 10)
            {
                failure =
                    "Scene 4 npc-23-jacket requires ten East pocket sockets.";
                return false;
            }
            foreach (var socket in npc23Pocket)
            {
                if (socket.X >= 74f && socket.X <= 75f &&
                    socket.Y >= 79f && socket.Y <= 81f &&
                    socket.Visible)
                {
                    continue;
                }

                failure =
                    "Scene 4 npc-23-jacket phone left the approved lower " +
                    "jacket pocket.";
                return false;
            }

            var targetOneSouthWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-32/south/Loop");
            var targetOneNorthWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-32/north/Loop");
            var targetOneWestWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-32/west/Loop");
            var targetOneEastWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-32/east/Loop");
            var targetOneDistressedWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-32/Actions/" +
                    "WalkingCryingWest/Loop");
            var targetOnePhonePose =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-32/Actions/" +
                    "PhoneUseSouth/Idle");
            var targetThreeWestWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/target-backpocket-05/west/Loop");
            var targetThreeEastWalk =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/target-backpocket-05/east/Loop");
            if (targetOneSouthWalk.Length != 10 ||
                targetOneNorthWalk.Length != 10 ||
                targetOneWestWalk.Length != 11 ||
                targetOneEastWalk.Length != 11 ||
                targetOneDistressedWalk.Length != 14 ||
                targetOnePhonePose.Length != 1 ||
                targetThreeWestWalk.Length != 11 ||
                targetThreeEastWalk.Length != 11)
            {
                failure =
                    "Scene 4 target 1 requires four complete normal walk loops " +
                    "plus separate phone-hold/post-theft poses, and target 3 " +
                    "requires its approved West/East walk runtime.";
                return false;
            }

            if (!Scene3SpriteActor.ShouldDeriveEastFromWest(
                    "target-backpocket-05"))
            {
                failure =
                    "Scene 4 target 3 must mirror its stable West walk for " +
                    "the missed-opportunity East departure; the authored East " +
                    "loop has inconsistent visible character heights.";
                return false;
            }

            var targetThreeRunnerSnatch =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Thief03Scene4/SnatchEast/Action");
            var targetThreeRunnerEscape =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Thief03Scene4/RunningWest/Loop");
            if (targetThreeRunnerSnatch.Length !=
                    Scene3SpriteActor.ThiefScene4SnatchFrameCount ||
                targetThreeRunnerEscape.Length !=
                    Scene3SpriteActor.ThiefScene4RunningFrameCount ||
                UnityEngine.Mathf.Abs(
                    Scene3SpriteActor.ThiefScene4SnatchDuration -
                    13f / 12f) > 0.0001f ||
                Scene3SpriteActor.ThiefScene4SnatchContactFrameNumber != 9 ||
                Scene3SpriteActor.ThiefScene4SnatchFrameForElapsed(
                    8f / 12f - 0.001f) != 7 ||
                Scene3SpriteActor.ThiefScene4SnatchFrameForElapsed(
                    8f / 12f) !=
                    Scene3SpriteActor.ThiefScene4SnatchContactFrameIndex ||
                !PhoneSnatchScene4Controller.
                    UsesTarget3SnatchRunSequence(
                        2,
                        PhoneSnatchScene4OperativeKind.Runner) ||
                PhoneSnatchScene4Controller.
                    UsesTarget3SnatchRunSequence(
                        1,
                        PhoneSnatchScene4OperativeKind.Runner) ||
                PhoneSnatchScene4Controller.
                    UsesTarget3SnatchRunSequence(
                        2,
                        PhoneSnatchScene4OperativeKind.Rider) ||
                PhoneSnatchScene4Controller.
                    ShouldUseLegacyRunnerStealPreview(true) ||
                !PhoneSnatchScene4Controller.
                    ShouldUseLegacyRunnerStealPreview(false) ||
                PhoneSnatchScene4Controller.
                    ShouldCommitTarget3Snatch(
                        Scene3SpriteActor.
                            ThiefScene4SnatchContactFrameIndex - 1,
                        false) ||
                !PhoneSnatchScene4Controller.
                    ShouldCommitTarget3Snatch(
                        Scene3SpriteActor.
                            ThiefScene4SnatchContactFrameIndex,
                        false) ||
                PhoneSnatchScene4Controller.
                    ShouldCommitTarget3Snatch(
                        Scene3SpriteActor.
                            ThiefScene4SnatchContactFrameIndex,
                        true))
            {
                failure =
                    "Scene 4 Target 3 must hold the approved 13-frame " +
                    "SnatchEast once, award only on human frame 9, then use " +
                    "the approved 10-frame RunningWest loop escaping left.";
                return false;
            }
            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "target-backpocket-05",
                    "walking/west/Loop",
                    out _) ||
                !PrototypePhoneSocketCatalog.TryGetPositions(
                    "target-backpocket-05",
                    "walking/east/Loop",
                    out _))
            {
                failure =
                    "Scene 4 target 3 requires hidden-phone socket profiles " +
                    "for both walking directions.";
                return false;
            }

            var blueMove = UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                "Prototype/Art/Scene4Vehicles/scene4-car-a-blue/MoveEast/Loop");
            var blueCrash = UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                "Prototype/Art/Scene4Vehicles/scene4-car-a-blue/CrashEast/Crash");
            var redMove = UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                "Prototype/Art/Scene4Vehicles/scene4-car-b-red/MoveWest/Loop");
            var redCrash = UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                "Prototype/Art/Scene4Vehicles/scene4-car-b-red/CrashWest/Crash");
            if (blueMove.Length != 24 ||
                blueCrash.Length != 72 ||
                redMove.Length != 24 ||
                redCrash.Length != 72 ||
                Scene4VehicleSpriteActor.FrameForTime(1f, 24f, 24, true) != 0 ||
                Scene4VehicleSpriteActor.FrameForTime(7f, 12f, 72, false) != 71 ||
                Scene4VehicleSpriteActor.CrashFrameForTime(
                    3f,
                    3f,
                    PhoneSnatchScene4Controller.BlueIncidentCrashContactFrame,
                    blueCrash.Length) != 33 ||
                Scene4VehicleSpriteActor.CrashFrameForTime(
                    3f,
                    3f,
                    PhoneSnatchScene4Controller.RedIncidentCrashContactFrame,
                    redCrash.Length) != 19 ||
                UnityEngine.Mathf.Abs(
                    Scene4VehicleSpriteActor.CrashStartTime(3f, 33) - 0.25f) >
                    0.001f ||
                UnityEngine.Mathf.Abs(
                    Scene4VehicleSpriteActor.CrashStartTime(3f, 19) -
                    1.4166666f) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.
                        BlueIncidentCrashPresentationScale - 1.375f) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.
                        RedIncidentCrashPresentationScale - 1.0357143f) >
                    0.001f ||
                PhoneSnatchScene4TrafficGeometry.RetreatProgress(
                    PhoneSnatchScene4Scenario.Segment3IncidentImpactTime) !=
                    0f ||
                PhoneSnatchScene4TrafficGeometry.RetreatProgress(
                    PhoneSnatchScene4Scenario.Segment3IncidentImpactTime +
                    PhoneSnatchScene4TrafficGeometry.
                        PostImpactRetreatDuration) != 1f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4TrafficGeometry.CarAPosition(
                        PhoneSnatchScene4Scenario.Segment3IncidentImpactTime +
                        PhoneSnatchScene4TrafficGeometry.
                            PostImpactRetreatDuration).x - 1.4f) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4TrafficGeometry.CarBPosition(
                        PhoneSnatchScene4Scenario.Segment3IncidentImpactTime +
                        PhoneSnatchScene4TrafficGeometry.
                            PostImpactRetreatDuration).x - 3.1f) > 0.001f)
            {
                failure =
                    "Scene 4 vehicle clips must preserve apparent scale and " +
                    "reach blue frame 33 / red frame 19 at physical contact.";
                return false;
            }

            if (UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.AmbientRouteTime(
                        12f,
                        1f,
                        2f,
                        28f) -
                    PhoneSnatchScene4Controller.AmbientRouteTime(
                        10f,
                        1f,
                        0f,
                        28f)) > 0.001f)
            {
                failure =
                    "Scene 4 ambient route clock must pause while a walker yields.";
                return false;
            }

            if (PhoneSnatchScene4Controller.Target2ChaseFrame(0f) != 0 ||
                PhoneSnatchScene4Controller.Target2ChaseMovementActive(
                    PhoneSnatchScene4Controller.
                        Target2SurpriseLeadInDuration - 0.001f) ||
                !PhoneSnatchScene4Controller.Target2ChaseMovementActive(
                    PhoneSnatchScene4Controller.
                        Target2SurpriseLeadInDuration) ||
                PhoneSnatchScene4Controller.Target2ChaseFrame(5f) ==
                    PhoneSnatchScene4Controller.Target2ChaseFrame(5.1f) ||
                PhoneSnatchScene4Controller.Target2FallFrame(0f) != 55 ||
                PhoneSnatchScene4Controller.Target2FallFrame(
                    PhoneSnatchScene4Controller.
                        Target2FallAnimationDuration) != 59 ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.Target2FallInertiaDistance -
                    0.1f) > 0.001f ||
                PhoneSnatchScene4Controller.Target2UpsetStartDuration <= 3f)
            {
                failure =
                    "Scene 4 target 2 authored surprise, fall, and upset timing failed.";
                return false;
            }

            var pursuitDestination =
                PhoneSnatchScene4Controller.Target2PursuitDestination(
                    new UnityEngine.Vector3(2f, -1.94f, 0f),
                    new UnityEngine.Vector3(-4f, -1.35f, 0f),
                    new UnityEngine.Vector3(-10.6f, -1.35f, 0f),
                    true);
            var blockerLaneEntry =
                PhoneSnatchScene4Controller.Target2BlockerDestination(
                    new UnityEngine.Vector3(-6f, -2.75f, 0f),
                    new UnityEngine.Vector3(2f, -1.94f, 0f),
                    -2.32f);
            var blockerApproach =
                PhoneSnatchScene4Controller.Target2BlockerDestination(
                    new UnityEngine.Vector3(-6f, -2.32f, 0f),
                    new UnityEngine.Vector3(2f, -1.94f, 0f),
                    -2.32f);
            if (pursuitDestination !=
                    new UnityEngine.Vector3(-4f, -1.94f, 0f) ||
                blockerLaneEntry !=
                    new UnityEngine.Vector3(-6f, -2.32f, 0f) ||
                blockerApproach !=
                    new UnityEngine.Vector3(2f, -2.32f, 0f) ||
                !PhoneSnatchScene4Controller.Target2TripContactReady(
                    PhoneSnatchScene4Controller.
                        Target2SurpriseLeadInDuration,
                    UnityEngine.Vector3.zero,
                    new UnityEngine.Vector3(1f, 0.38f, 0f)) ||
                PhoneSnatchScene4Controller.Target2TripContactReady(
                    PhoneSnatchScene4Controller.
                        Target2SurpriseLeadInDuration,
                    UnityEngine.Vector3.zero,
                    new UnityEngine.Vector3(1.06f, 0.38f, 0f)))
            {
                failure =
                    "Scene 4 target 2 must pursue the live rider while the " +
                    "accomplice converges on its live position and trips on contact.";
                return false;
            }

            if (!TrySimulateTarget2DynamicTrip(
                    new UnityEngine.Vector3(5f, -1.94f, 0f),
                    out var firstTripPoint) ||
                !TrySimulateTarget2DynamicTrip(
                    new UnityEngine.Vector3(-0.8f, -1.94f, 0f),
                    out var secondTripPoint) ||
                UnityEngine.Mathf.Abs(firstTripPoint.x) >=
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth ||
                UnityEngine.Mathf.Abs(secondTripPoint.x) >=
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth ||
                UnityEngine.Mathf.Abs(
                    firstTripPoint.x - secondTripPoint.x) < 1f)
            {
                failure =
                    "Scene 4 target 2 first and second theft windows must " +
                    "produce distinct, visible collision-driven trip points.";
                return false;
            }

            var runnerEntryStart =
                PhoneSnatchScene4Controller.RunnerPatrolPosition(0f, out _);
            var runnerEntryEnd =
                PhoneSnatchScene4Controller.RunnerPatrolPosition(
                    PhoneSnatchScene4Controller.RunnerEntryDuration - 0.05f,
                    out _);
            var runnerPaused =
                PhoneSnatchScene4Controller.RunnerPatrolPosition(
                    PhoneSnatchScene4Controller.RunnerEntryDuration + 0.05f,
                    out _);
            var runnerWalking =
                PhoneSnatchScene4Controller.RunnerPatrolPosition(
                    PhoneSnatchScene4Controller.RunnerEntryDuration +
                    PhoneSnatchScene4Controller.RunnerEndpointPauseDuration +
                    0.1f,
                    out _);
            var blockerEntry =
                PhoneSnatchScene4Controller.RoadBlockerEntryPosition(0f);
            var blockerEntered =
                PhoneSnatchScene4Controller.RoadBlockerEntryPosition(
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration);
            if (PhoneSnatchScene4Controller.RunnerPatrolIsPaused(0.05f) ||
                !PhoneSnatchScene4Controller.RunnerPatrolIsPaused(
                    PhoneSnatchScene4Controller.RunnerEntryDuration + 0.05f) ||
                PhoneSnatchScene4Controller.RunnerPatrolIsPaused(
                    PhoneSnatchScene4Controller.RunnerEntryDuration +
                    PhoneSnatchScene4Controller.RunnerEndpointPauseDuration +
                    0.1f) ||
                UnityEngine.Mathf.Abs(runnerEntryStart.x) <
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth ||
                runnerEntryEnd.x <= runnerEntryStart.x ||
                runnerPaused.y > 3f ||
                runnerPaused.y < 1.5f ||
                runnerWalking.x <= runnerPaused.x ||
                UnityEngine.Mathf.Abs(blockerEntry.x) <
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth ||
                blockerEntered.x <= blockerEntry.x ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.RiderInitialX) <
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth)
            {
                failure =
                    "Scene 4 rider, runner, and accomplice must enter from a " +
                    "horizontal screen edge before using their authored routes.";
                return false;
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-32",
                    "action/PhoneUseSouth/Loop",
                    out var targetOnePhoneSockets) ||
                targetOnePhoneSockets.Length != 17)
            {
                failure =
                    "Scene 4 npc-32 phone-use loop requires 17 approved sockets in the shared catalog.";
                return false;
            }
            for (var index = 0; index < targetOnePhoneSockets.Length; index++)
            {
                var socket = targetOnePhoneSockets[index];
                if (!socket.Visible ||
                    UnityEngine.Mathf.Abs(socket.X - 75f) > 0.001f ||
                    UnityEngine.Mathf.Abs(socket.Y - 61f) > 0.001f)
                {
                    failure =
                        $"Scene 4 npc-32 phone socket {index} left the approved hand position.";
                    return false;
                }
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-06",
                    "action/WalkingWithPhoneWest/Loop",
                    out var targetTwoPhoneSockets) ||
                targetTwoPhoneSockets.Length != 18)
            {
                failure =
                    "Scene 4 target 2 walking-phone clip requires 18 in-hand sockets.";
                return false;
            }
            for (var index = 0; index < targetTwoPhoneSockets.Length; index++)
            {
                var socket = targetTwoPhoneSockets[index];
                if (!socket.Visible ||
                    socket.X < 50f || socket.X > 60f ||
                    socket.Y < 50f || socket.Y > 62f)
                {
                    failure =
                        $"Scene 4 target 2 phone socket {index} left the authored hand region.";
                    return false;
                }
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "npc-06",
                    "action/WalkingWithPhoneWest/Start",
                    out var targetTwoPhoneRaiseSockets) ||
                targetTwoPhoneRaiseSockets.Length != 12)
            {
                failure =
                    "Scene 4 target 2 phone-raise clip requires 12 hand sockets.";
                return false;
            }
            for (var index = 0; index < targetTwoPhoneRaiseSockets.Length; index++)
            {
                var socket = targetTwoPhoneRaiseSockets[index];
                var shouldBeVisible =
                    index >= PhoneSnatchScene4Scenario.Target2PhoneRevealFrame;
                if (socket.Visible != shouldBeVisible ||
                    socket.X < 50f || socket.X > 60f ||
                    socket.Y < 50f || socket.Y > 62f)
                {
                    failure =
                        $"Scene 4 target 2 phone-raise socket {index} left the authored hand sequence.";
                    return false;
                }
            }

            var shockFrames = UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                "Prototype/Art/Scene3Cast/npc-26-jacket/Actions/" +
                "ShockFaceSouth/Action");
            if (shockFrames.Length != 42)
            {
                failure =
                    "Scene 4 npc-26-jacket shock-face action requires 42 runtime frames.";
                return false;
            }

            var npc11ShockFrames =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/npc-11/Actions/" +
                    "ShockFaceSouth/Loop");
            if (npc11ShockFrames.Length != 42)
            {
                failure =
                    "Scene 4 npc-11 shock-face loop requires 42 runtime frames.";
                return false;
            }

            var targetThreeUsePhone =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/target-backpocket-05/Actions/" +
                    "UsePhoneSouth/Action");
            var targetThreeShock =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/target-backpocket-05/Actions/" +
                    "ShockFaceSouth/Reaction");
            var targetThreeCry =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/target-backpocket-05/Actions/" +
                    "CryingSouth/Reaction");
            var targetThreeRunCry =
                UnityEngine.Resources.LoadAll<UnityEngine.Texture2D>(
                    "Prototype/Art/Scene3Cast/target-backpocket-05/Actions/" +
                    "RunningCryingWest/Loop");
            if (targetThreeUsePhone.Length != 24 ||
                targetThreeShock.Length != 19 ||
                targetThreeCry.Length != 25 ||
                targetThreeRunCry.Length != 14 ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Scenario.Segment3TargetShockDuration -
                    3.8f) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Scenario.Segment3TargetPhoneRaiseStart -
                    (PhoneSnatchScene4Scenario.
                        Segment3IncidentWitnessStopTime + 3.8f)) > 0.001f)
            {
                failure =
                    "Scene 4 target-backpocket-05 requires two complete " +
                    "shock loops before use-phone, plus its crying aftermath clips.";
                return false;
            }

            if (!PrototypePhoneSocketCatalog.TryGetPositions(
                    "target-backpocket-05",
                    "action/UsePhoneSouth/Action",
                    out var targetThreePhoneSockets) ||
                targetThreePhoneSockets.Length != 24)
            {
                failure =
                    "Scene 4 target-backpocket-05 use-phone action requires 24 phone sockets.";
                return false;
            }
            for (var index = 0; index < targetThreePhoneSockets.Length; index++)
            {
                var socket = targetThreePhoneSockets[index];
                if (socket.Visible != (index >= 5) ||
                    socket.X < 55f || socket.X > 72f ||
                    socket.Y < 70f || socket.Y > 104f)
                {
                    failure =
                        $"Scene 4 target-backpocket-05 phone socket {index} left the authored hand sequence.";
                    return false;
                }
            }

            var targetTwoTransitionEnd = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                0,
                0f,
                PhoneSnatchScene4FlowPhase.Transition,
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration);
            var targetTwoSegmentStart = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                0f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (UnityEngine.Vector3.Distance(
                    targetTwoTransitionEnd.Position,
                    targetTwoSegmentStart.Position) > 0.01f)
            {
                failure =
                    "Scene 4 target 2 entry must remain continuous across the segment transition.";
                return false;
            }

            if (!TransitionRemainsContinuous(
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                    0,
                    1) ||
                !TransitionRemainsContinuous(
                    PhoneSnatchScene4CandidateId.Target3,
                    1,
                    2) ||
                !TransitionRemainsContinuous(
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                    1,
                    2))
            {
                failure =
                    "Scene 4 incoming pedestrians must remain continuous across local-clock transitions.";
                return false;
            }

            var npc26Entry = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                0,
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                0f);
            if (!npc26Entry.Active || npc26Entry.Position.x < 6.5f)
            {
                failure =
                    "Scene 4 npc-26-jacket must enter naturally from the right edge instead of appearing in the middle of the pavement.";
                return false;
            }

            var npc11IncidentEntry = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                1,
                PhoneSnatchScene4Scenario.Segment(1).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                0f);
            if (!npc11IncidentEntry.Active ||
                npc11IncidentEntry.Position.x < 10.5f)
            {
                failure =
                    "Scene 4 npc-11 must re-enter naturally from the right " +
                    "edge for the crash instead of appearing mid-pavement.";
                return false;
            }

            var previousTargetTwoX = targetTwoSegmentStart.Position.x;
            for (var time = 0.25f;
                 time < PhoneSnatchScene4Scenario.Segment(1).TotalDuration;
                 time += 0.25f)
            {
                var frame = PhoneSnatchScene4Scenario.Evaluate(
                    PhoneSnatchScene4CandidateId.Target2,
                    1,
                    time,
                    PhoneSnatchScene4FlowPhase.Segment,
                    0f);
                if (!frame.Active)
                {
                    if (time < PhoneSnatchScene4Scenario.Target2RetireTime)
                    {
                        failure =
                            "Scene 4 target 2 retired before walking off-screen.";
                        return false;
                    }
                    break;
                }
                if (frame.Position.x > previousTargetTwoX + 0.001f)
                {
                    failure =
                        "Scene 4 target 2 must cross once from right to left without reversing.";
                    return false;
                }
                previousTargetTwoX = frame.Position.x;
            }

            var targetTwoEarlyOpen = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoFirstRecovery = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FirstRecoveryStart + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoBeforeFirstStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FirstStopTime - 0.01f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoAtFirstStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FirstStopTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoDuringFirstStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FirstStopTime + 1f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoSecondWalk = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FirstResumeTime + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoBeforeSecondReveal = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Segment(1).SecondWindowStart - 0.01f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoSecondOpen = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Segment(1).SecondWindowStart,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoFinalRecovery = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FinalRecoveryStart + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoAtFinalStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FinalStopTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetTwoDuringFinalStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target2,
                1,
                PhoneSnatchScene4Scenario.Target2FinalStopTime + 1f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (targetTwoEarlyOpen.Stage !=
                    PhoneSnatchScene4CandidateStage.Open ||
                !targetTwoEarlyOpen.PhoneInHand ||
                targetTwoFirstRecovery.Stage !=
                    PhoneSnatchScene4CandidateStage.Recovering ||
                !targetTwoFirstRecovery.PhoneInHand ||
                targetTwoFirstRecovery.Position.x >=
                    targetTwoEarlyOpen.Position.x ||
                !targetTwoBeforeFirstStop.PhoneInHand ||
                targetTwoAtFirstStop.PhoneInHand ||
                targetTwoAtFirstStop.Position !=
                    targetTwoDuringFirstStop.Position ||
                targetTwoSecondWalk.Stage !=
                    PhoneSnatchScene4CandidateStage.Narrowing ||
                targetTwoSecondWalk.PhoneInHand ||
                targetTwoSecondWalk.Position.x >=
                    targetTwoDuringFirstStop.Position.x ||
                targetTwoBeforeSecondReveal.PhoneInHand ||
                targetTwoSecondOpen.Stage !=
                    PhoneSnatchScene4CandidateStage.Open ||
                !targetTwoSecondOpen.PhoneInHand ||
                targetTwoFinalRecovery.Stage !=
                    PhoneSnatchScene4CandidateStage.Recovering ||
                !targetTwoFinalRecovery.PhoneInHand ||
                targetTwoAtFinalStop.PhoneInHand ||
                targetTwoAtFinalStop.Position !=
                    targetTwoDuringFinalStop.Position ||
                !PhoneSnatchScene4Scenario.Target2PhoneRaiseIsActive(-0.5f) ||
                !PhoneSnatchScene4Scenario.Target2PhoneRaiseIsActive(
                    PhoneSnatchScene4Scenario.Target2SecondRaiseStart + 0.5f) ||
                !PhoneSnatchScene4Scenario.Target2PhoneStowIsActive(
                    PhoneSnatchScene4Scenario.Target2FirstStopTime - 0.5f) ||
                PhoneSnatchScene4Scenario.Target2PhoneStowFrame(
                    PhoneSnatchScene4Scenario.Target2FirstStopTime - 0.99f) <=
                PhoneSnatchScene4Scenario.Target2PhoneStowFrame(
                    PhoneSnatchScene4Scenario.Target2FirstStopTime - 0.01f))
            {
                failure =
                    "Scene 4 target 2 must walk continuously through two phone cycles, stop only after each phone is fully stowed at 360 degrees, and reveal the phone exactly at 45 degrees.";
                return false;
            }
            var targetTwoStopRuns = 0;
            var targetTwoWasStopped = false;
            for (var time = 0.1f;
                 time < PhoneSnatchScene4Scenario.Target2RetireTime;
                 time += 0.1f)
            {
                var previous = PhoneSnatchScene4Scenario.Evaluate(
                    PhoneSnatchScene4CandidateId.Target2,
                    1,
                    time - 0.1f,
                    PhoneSnatchScene4FlowPhase.Segment,
                    0f);
                var current = PhoneSnatchScene4Scenario.Evaluate(
                    PhoneSnatchScene4CandidateId.Target2,
                    1,
                    time,
                    PhoneSnatchScene4FlowPhase.Segment,
                    0f);
                var stopped = previous.Active && current.Active &&
                    UnityEngine.Vector3.Distance(
                        previous.Position,
                        current.Position) < 0.002f;
                if (stopped && !targetTwoWasStopped)
                {
                    targetTwoStopRuns++;
                }
                targetTwoWasStopped = stopped;
            }
            if (targetTwoStopRuns != 2)
            {
                failure =
                    $"Scene 4 target 2 has {targetTwoStopRuns} visible stop runs instead of exactly two.";
                return false;
            }

            var targetOneEntry = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                0f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetOneArrived = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                PhoneSnatchScene4Scenario.Target1ArrivalTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetOneRaisesPhone = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                PhoneSnatchScene4Scenario.Target1PhoneRaiseStart,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (targetOneEntry.PhoneInHand ||
                targetOneArrived.PhoneInHand ||
                targetOneEntry.Position.x >= targetOneArrived.Position.x ||
                targetOneRaisesPhone.Stage !=
                    PhoneSnatchScene4CandidateStage.Narrowing ||
                !targetOneRaisesPhone.PhoneInHand ||
                targetOneRaisesPhone.Position != targetOneArrived.Position)
            {
                failure =
                    "Scene 4 target 1 must walk in phone-free, stop, then raise the phone at the kerb.";
                return false;
            }

            var targetOneRecovery = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                14f + PhoneSnatchScene4Scenario.AttentionTransitionDuration * 0.5f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetOneDeparture = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                14f + PhoneSnatchScene4Scenario.AttentionTransitionDuration + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (targetOneRecovery.Stage !=
                    PhoneSnatchScene4CandidateStage.Recovering ||
                targetOneRecovery.PhoneInHand ||
                targetOneDeparture.Stage !=
                    PhoneSnatchScene4CandidateStage.Departing ||
                targetOneDeparture.Position.x >= targetOneRecovery.Position.x)
            {
                failure =
                    "Scene 4 target 1 must stow the phone and recover attention before walking away.";
                return false;
            }

            var flow = new PhoneSnatchScene4FlowOrchestrator();
            flow.Reset();
            var authoredWindowClose = flow.Tick(
                PhoneSnatchScene4Scenario.Segment(0).FinalWindowEnd,
                true,
                false);
            if (authoredWindowClose.PassiveMissed ||
                !flow.CanAcceptAction ||
                flow.FinalResolution != PhoneSnatchScene4FinalResolution.None)
            {
                failure =
                    "Scene 4 must keep the shared theft action available " +
                    "after a safe window closes; the live phone and yellow " +
                    "area decide Caught or No Phone at contact.";
                return false;
            }
            var expiry = flow.Tick(
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration -
                PhoneSnatchScene4Scenario.Segment(0).FinalWindowEnd,
                true,
                false);
            if (!expiry.PassiveMissed ||
                flow.FinalResolution != PhoneSnatchScene4FinalResolution.Missed)
            {
                failure =
                    "Scene 4 passive expiry must wait until the target's " +
                    "authored presence has completely ended.";
                return false;
            }
            if (flow.TryRecordResolution(PhoneSnatchScene4FinalResolution.Success))
            {
                failure = "Scene 4 accepted a second final segment resolution.";
                return false;
            }

            var authoredTimingFlow = new PhoneSnatchScene4FlowOrchestrator();
            authoredTimingFlow.Reset();
            authoredTimingFlow.Tick(8f, true, false);
            authoredTimingFlow.TryRecordResolution(
                PhoneSnatchScene4FinalResolution.Success);
            authoredTimingFlow.Tick(0.1f, false, false);
            if (authoredTimingFlow.Phase !=
                    PhoneSnatchScene4FlowPhase.Segment ||
                authoredTimingFlow.SegmentIndex != 0)
            {
                failure =
                    "Scene 4 action resolution must not bring target 2 out " +
                    "before target 1's authored segment has ended.";
                return false;
            }
            if (!authoredTimingFlow.CanBeginAction ||
                !authoredTimingFlow.TryCompleteActionResolution(
                    PhoneSnatchScene4FinalResolution.NoPhone,
                    out var overwroteAuthoredResult) ||
                overwroteAuthoredResult ||
                authoredTimingFlow.FinalResolution !=
                    PhoneSnatchScene4FinalResolution.Success)
            {
                failure =
                    "Scene 4 must allow another snatch after the operative " +
                    "returns without overwriting the segment's final result.";
                return false;
            }

            var parallelReturnFlow = new PhoneSnatchScene4FlowOrchestrator();
            parallelReturnFlow.Reset();
            parallelReturnFlow.TryRecordResolution(
                PhoneSnatchScene4FinalResolution.Success);
            parallelReturnFlow.Tick(
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                false,
                false);
            if (parallelReturnFlow.Phase !=
                PhoneSnatchScene4FlowPhase.Transition)
            {
                failure =
                    "Scene 4 transition must run while the operative is " +
                    "returning, instead of starting only after the return.";
                return false;
            }
            parallelReturnFlow.Tick(
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration,
                false,
                false);
            if (parallelReturnFlow.Phase !=
                    PhoneSnatchScene4FlowPhase.Transition ||
                parallelReturnFlow.TransitionElapsed <
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration)
            {
                failure =
                    "Scene 4 must finish the transition clock during the " +
                    "operative return, then wait only for the operative.";
                return false;
            }
            var returnFinished = parallelReturnFlow.Tick(0f, true, false);
            if (!returnFinished.SegmentStarted ||
                !parallelReturnFlow.CanAcceptAction)
            {
                failure =
                    "Scene 4 must enable SNATCH PHONE immediately when the " +
                    "operative has returned.";
                return false;
            }

            var queuedActionFlow = new PhoneSnatchScene4FlowOrchestrator();
            queuedActionFlow.Reset();
            queuedActionFlow.TryRecordResolution(
                PhoneSnatchScene4FinalResolution.Success);
            queuedActionFlow.Tick(
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                true,
                false);
            if (!queuedActionFlow.CanBeginAction ||
                queuedActionFlow.CanAcceptAction)
            {
                failure =
                    "Scene 4 must allow the returned operative to begin the " +
                    "next action without resolving it against the old segment.";
                return false;
            }
            var queuedActionFinished = queuedActionFlow.Tick(
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration,
                false,
                true);
            if (!queuedActionFinished.SegmentStarted ||
                !queuedActionFlow.CanAcceptAction)
            {
                failure =
                    "Scene 4 transition must finish on authored time even " +
                    "when the returned operative has begun the next action.";
                return false;
            }

            if (!ValidateNaturalAbortBranch(1, out failure))
            {
                return false;
            }

            var actionAvailabilitySceneStart = 0f;
            for (var segmentIndex = 0;
                 segmentIndex < PhoneSnatchScene4Scenario.SegmentCount;
                 segmentIndex++)
            {
                var segment =
                    PhoneSnatchScene4Scenario.Segment(segmentIndex);
                var lateLocalTime = UnityEngine.Mathf.Min(
                    segment.FinalWindowEnd + 0.1f,
                    segment.TotalDuration - 0.1f);
                var lateFrame = PhoneSnatchScene4Scenario.Evaluate(
                    segment.Target,
                    segmentIndex,
                    lateLocalTime,
                    PhoneSnatchScene4FlowPhase.Segment,
                    0f);
                flow = new PhoneSnatchScene4FlowOrchestrator();
                flow.SeekAuthoredTime(
                    actionAvailabilitySceneStart + lateLocalTime);
                if (!lateFrame.Active ||
                    flow.SegmentIndex != segmentIndex ||
                    !flow.CanAcceptAction)
                {
                    failure =
                        $"Scene 4 target {segmentIndex + 1} became " +
                        "unclickable while still active after the safe cue " +
                        "window.";
                    return false;
                }

                actionAvailabilitySceneStart +=
                    segment.TotalDuration +
                    PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            }

            var target3Segment = PhoneSnatchScene4Scenario.Segment(2);
            var target3OpenLate = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                target3Segment.FirstWindowEnd - 0.01f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var target3Recovered = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                target3Segment.RecoveryEnd + 0.01f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var target3StowStartFrame =
                PhoneSnatchScene4Scenario.Target3PhonePresentationFrame(
                    target3Segment.FirstWindowEnd);
            var target3StowMidFrame =
                PhoneSnatchScene4Scenario.Target3PhonePresentationFrame(
                    (target3Segment.FirstWindowEnd +
                     target3Segment.RecoveryEnd) * 0.5f);
            var target3StowEndFrame =
                PhoneSnatchScene4Scenario.Target3PhonePresentationFrame(
                    target3Segment.RecoveryEnd - 0.01f);
            if (target3Segment.HasSecondWindow ||
                target3OpenLate.Stage !=
                    PhoneSnatchScene4CandidateStage.Open ||
                target3Recovered.Stage !=
                    PhoneSnatchScene4CandidateStage.Alert ||
                target3Recovered.PhoneInHand ||
                target3StowStartFrame !=
                    PhoneSnatchScene4Scenario.
                        Segment3TargetPhoneActionLastFrame ||
                target3StowMidFrame >= target3StowStartFrame ||
                target3StowMidFrame <= target3StowEndFrame ||
                target3StowEndFrame != 0)
            {
                failure =
                    "Scene 4 target 3 must present exactly one " +
                    "360-to-45-to-360 attention cycle and finish stowing " +
                    "the phone when the yellow area finishes reopening.";
                return false;
            }

            if (PhoneSnatchScene4AftermathTiming.TrippedHoldDuration != 5f ||
                PhoneSnatchScene4Scenario.Segment(1).Reaction !=
                    PhoneSnatchScene4ReactionKind.ChaseTripped ||
                PhoneSnatchScene4Scenario.Segment(2).Reaction !=
                    PhoneSnatchScene4ReactionKind.ShockCryRun ||
                PhoneSnatchScene4Controller.CanOperativeRespawn(12.19f, 12.2f) ||
                !PhoneSnatchScene4Controller.CanOperativeRespawn(12.2f, 12.2f))
            {
                failure =
                    "Scene 4 target 2 aftermath must continue independently " +
                    "while the rider returns after its short respawn delay.";
                return false;
            }

            if (PhoneSnatchScene4Scenario.AmbientIdentityCount != 4 ||
                PhoneSnatchScene4Scenario.AmbientDefinitionCount != 15 ||
                PhoneSnatchScene4Scenario.AmbientPeakConcurrentCount != 4 ||
                PhoneSnatchScene4Scenario.AmbientLateUpperWalkwayCap != 2 ||
                PhoneSnatchScene4Scenario.Segment(0).PopulationCap != 5 ||
                PhoneSnatchScene4Scenario.Segment(1).PopulationCap != 7 ||
                PhoneSnatchScene4Scenario.Segment(2).PopulationCap != 7)
            {
                failure =
                    "Scene 4 ambient route-event or identity contract changed.";
                return false;
            }

            var firstUpperOutwardTime =
                (PhoneSnatchScene4RiderGeometry.ExitX -
                 PhoneSnatchScene4Controller.RiderInitialX) /
                PhoneSnatchScene4Controller.RiderPatrolSpeed;
            var fullPatrolLegTime =
                PhoneSnatchScene4RiderGeometry.ExitX * 2f /
                PhoneSnatchScene4Controller.RiderPatrolSpeed;
            var upperReturn = PhoneSnatchScene4Controller.
                AlternatingRiderPatrolPosition(
                PhoneSnatchScene4Controller.RiderInitialX,
                firstUpperOutwardTime + 0.1f,
                out var upperReturningRight);
            var lowerOutward = PhoneSnatchScene4Controller.
                AlternatingRiderPatrolPosition(
                PhoneSnatchScene4Controller.RiderInitialX,
                firstUpperOutwardTime + fullPatrolLegTime + 0.1f,
                out var lowerMovingRight);
            var lowerReturn = PhoneSnatchScene4Controller.
                AlternatingRiderPatrolPosition(
                PhoneSnatchScene4Controller.RiderInitialX,
                firstUpperOutwardTime + fullPatrolLegTime * 2f + 0.1f,
                out var lowerReturningRight);
            var nextUpper = PhoneSnatchScene4Controller.
                AlternatingRiderPatrolPosition(
                PhoneSnatchScene4Controller.RiderInitialX,
                firstUpperOutwardTime + fullPatrolLegTime * 3f + 0.1f,
                out var nextUpperMovingRight);
            if (upperReturn.y != PhoneSnatchScene4Controller.RiderRoadY ||
                upperReturningRight ||
                lowerOutward.y !=
                    PhoneSnatchScene4Controller.RiderLowerRoadY ||
                !lowerMovingRight ||
                lowerReturn.y !=
                    PhoneSnatchScene4Controller.RiderLowerRoadY ||
                lowerReturningRight ||
                nextUpper.y != PhoneSnatchScene4Controller.RiderRoadY ||
                !nextUpperMovingRight ||
                PhoneSnatchScene4RiderGeometry.ExitX <=
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth)
            {
                failure =
                    "Scene 4 rider must alternate one upper return loop with one lower return loop.";
                return false;
            }

            var segmentTwoSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            var guardStart = segmentTwoSceneStart +
                PhoneSnatchScene4Scenario.Target2SecondNarrowingStart;
            var guardEnd = segmentTwoSceneStart +
                PhoneSnatchScene4Scenario.Segment(1).FinalWindowEnd;
            var guardStartPosition =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    guardStart,
                    out _);
            var beforeGuardPosition =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    guardStart - 0.001f,
                    out _);
            var guardEndPosition =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    guardEnd,
                    out _);
            var afterGuardPosition =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    guardEnd + 0.001f,
                    out _);
            var guardRelease = PhoneSnatchScene4Controller.
                Target2RiderGuardReleaseSceneTime();
            var guardReleasePosition =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    guardRelease,
                    out _);
            var afterGuardReleasePosition =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    guardRelease + 0.001f,
                    out _);
            var guardEntryStep = UnityEngine.Vector3.Distance(
                guardStartPosition,
                beforeGuardPosition);
            var guardWindowEndStep = UnityEngine.Vector3.Distance(
                guardEndPosition,
                afterGuardPosition);
            var guardReleaseStep = UnityEngine.Vector3.Distance(
                guardReleasePosition,
                afterGuardReleasePosition);
            if (guardEntryStep > 0.01f ||
                guardWindowEndStep > 0.01f ||
                guardReleaseStep > 0.01f)
            {
                failure =
                    "Scene 4 target 2 rider guard must enter and leave its " +
                    $"central fold-back without teleporting (entry " +
                    $"{guardEntryStep:0.000}, window end " +
                    $"{guardWindowEndStep:0.000}, release " +
                    $"{guardReleaseStep:0.000}).";
                return false;
            }
            for (var time = guardStart; time <= guardEnd; time += 0.05f)
            {
                var guardedRider =
                    PhoneSnatchScene4Controller.RiderPatrolPosition(
                        PhoneSnatchScene4Controller.RiderInitialX,
                        time,
                        out _);
                if (guardedRider.x <
                        PhoneSnatchScene4Controller.Target2RiderGuardLeftX -
                        0.01f ||
                    guardedRider.x >
                        PhoneSnatchScene4Controller.Target2RiderGuardRightX +
                        0.01f ||
                    guardedRider.y !=
                        PhoneSnatchScene4Controller.RiderLowerRoadY)
                {
                    failure =
                        "Scene 4 rider must remain visibly central throughout target 2's second narrowing/window loop.";
                    return false;
                }
            }

            if (PhoneSnatchScene4Controller.WorldSortingOrderForBottomY(-1.94f) <=
                PhoneSnatchScene4Controller.WorldSortingOrderForBottomY(
                    PhoneSnatchScene4Controller.RiderLowerRoadY))
            {
                failure =
                    "Scene 4 foot-depth sorting must draw lower-pavement npc-06 in front of the rider.";
                return false;
            }

            var expectedRiderMarkerHeight =
                (138f - 9f + 10f) / 160f *
                Scene4RiderSpriteActor.TargetCanvasHeight + 0.11f;
            if (Scene4RiderSpriteActor.TargetCanvasHeight >= 2.05f ||
                UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.RiderCrewMarkerHeight -
                    expectedRiderMarkerHeight) > 0.02f)
            {
                failure =
                    "Scene 4 rider size or ten-pixel head-to-marker clearance regressed.";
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

            if (!ValidateScenarioFootSpacing(out failure))
            {
                return false;
            }
            if (!ValidateOperativePatrolFootSpacing(out failure))
            {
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
                        $"Scene 4 segment {segmentIndex + 1} first cue window closes before its operative can reach contact. " +
                        _cueWindowDiagnostic;
                    return false;
                }
                if (segment.HasSecondWindow &&
                    !CueWindowIsPhysicallyReachable(
                        segmentIndex,
                        segment.SecondWindowStart,
                        segment.FinalWindowEnd))
                {
                    failure =
                        $"Scene 4 segment {segmentIndex + 1} second cue window closes before its operative can reach contact. " +
                        _cueWindowDiagnostic;
                    return false;
                }
            }

            var cardinalStep = PrototypeCardinalMovement.Step(
                UnityEngine.Vector3.zero,
                new UnityEngine.Vector3(2f, 3f, 0f),
                1f);
            if (cardinalStep != new UnityEngine.Vector3(1f, 0f, 0f))
            {
                failure =
                    "Scene 4 non-rider movement did not preserve a cardinal route leg.";
                return false;
            }

            if (!PhoneSnatchScene4Controller.HasNpcWalkingIntent(
                    UnityEngine.Vector3.zero,
                    UnityEngine.Vector3.left * 0.02f) ||
                PhoneSnatchScene4Controller.HasNpcWalkingIntent(
                    UnityEngine.Vector3.zero,
                    UnityEngine.Vector3.zero))
            {
                failure =
                    "Scene 4 blocked accomplice movement must keep the active " +
                    "walk clip instead of restarting idle and walk every frame.";
                return false;
            }

            var subEpsilonDestination =
                UnityEngine.Vector3.right * 0.0005f;
            var subEpsilonStep =
                PrototypeMovementModule.StepHorizontalFirst(
                    UnityEngine.Vector3.zero,
                    subEpsilonDestination,
                    0.0005f);
            if (subEpsilonStep != UnityEngine.Vector3.zero ||
                PhoneSnatchScene4Controller.ResolveNpcMotionSignal(false) !=
                    PhoneSnatchScene4NpcMotionSignal.SoftStop ||
                PhoneSnatchScene4Controller.ResolveNpcMotionFacing(
                    UnityEngine.Vector3.zero,
                    UnityEngine.Vector3.zero,
                    UnityEngine.Vector2.right) != UnityEngine.Vector2.right ||
                !Scene3SpriteActor.ShouldIgnoreTransientStop(
                    true,
                    0.0005f,
                    false))
            {
                failure =
                    "Scene 4 sub-epsilon movement samples must soft-stop " +
                    "without forcing an idle-anchor restart or changing the " +
                    "actor's last valid facing.";
                return false;
            }

            var blockerLookoutStart =
                PhoneSnatchScene4Controller.RoadBlockerLookoutPosition(0f);
            var blockerLookoutMoving =
                PhoneSnatchScene4Controller.RoadBlockerLookoutPosition(
                    PhoneSnatchScene4Controller.
                        RoadBlockerLookoutPauseDuration + 1f);
            var blockerLookoutEnd =
                PhoneSnatchScene4Controller.RoadBlockerLookoutPosition(30f);
            if (PhoneSnatchScene4Controller.RoadBlockerLookoutIsMoving(0f) ||
                !PhoneSnatchScene4Controller.RoadBlockerLookoutIsMoving(
                    PhoneSnatchScene4Controller.
                        RoadBlockerLookoutPauseDuration + 1f) ||
                PhoneSnatchScene4Controller.RoadBlockerLookoutIsMoving(30f) ||
                blockerLookoutMoving.x <= blockerLookoutStart.x ||
                blockerLookoutEnd.x <= blockerLookoutMoving.x ||
                PhoneSnatchScene4Controller.RoadBlockerLookoutPosition(60f) !=
                    blockerLookoutEnd)
            {
                failure =
                    "Scene 4 npc-15 must make one continuous walk to the " +
                    "lookout and hold there; a short reversing patrol reads " +
                    "as repeated stutter.";
                return false;
            }

            var blockerTripPosition =
                new UnityEngine.Vector3(1.4f, -2.32f, 0f);
            var blockerWestExit =
                PhoneSnatchScene4Controller.RoadBlockerDepartureWaypoint(
                    blockerTripPosition,
                    false);
            var blockerEastExit =
                PhoneSnatchScene4Controller.RoadBlockerDepartureWaypoint(
                    blockerTripPosition,
                    true);
            var blockerFirstWestStep =
                PrototypeMovementModule.StepHorizontalFirst(
                    blockerTripPosition,
                    blockerWestExit,
                    0.02f);
            if (blockerWestExit.x >= -10.6f ||
                blockerEastExit.x <= 10.6f ||
                UnityEngine.Mathf.Abs(
                    blockerWestExit.y - blockerTripPosition.y) > 0.001f ||
                UnityEngine.Mathf.Abs(
                    blockerEastExit.y - blockerTripPosition.y) > 0.001f ||
                blockerFirstWestStep.x >= blockerTripPosition.x ||
                UnityEngine.Mathf.Abs(
                    blockerFirstWestStep.y - blockerTripPosition.y) > 0.001f)
            {
                failure =
                    "Scene 4 accomplice must leave target 2 contact with one " +
                    "continuous horizontal walk clip; a tiny vertical leg " +
                    "restarts the animation and reads as intermittent stutter.";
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

            var incidentSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration +
                PhoneSnatchScene4Scenario.Segment(1).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            var delayedIncidentTrafficTime = PhoneSnatchScene4Controller.
                TrafficAvoidanceTimelineTime(
                    PhoneSnatchScene4FlowPhase.Segment,
                    2,
                    0f,
                    0f);
            var delayedIncidentRider = PhoneSnatchScene4Controller.
                RiderPatrolPositionAtTrafficTime(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    incidentSceneStart + 5f,
                    delayedIncidentTrafficTime,
                    out _);
            if (UnityEngine.Mathf.Abs(
                    delayedIncidentTrafficTime - incidentSceneStart) >
                    0.001f ||
                delayedIncidentRider.y !=
                    PhoneSnatchScene4Controller.RiderLowerRoadY)
            {
                failure =
                    "Scene 4 traffic avoidance must follow segment-local " +
                    "incident time even when aftermath delays the global " +
                    "clock before the blue car enters.";
                return false;
            }
            var riderBeforeLaneChange =
                PhoneSnatchScene4Controller.RiderPatrolPositionForPlayback(
                    incidentSceneStart - 1.05f,
                    out _);
            var riderAtLaneChange =
                PhoneSnatchScene4Controller.RiderPatrolPositionForPlayback(
                    incidentSceneStart - 1f,
                    out _);
            var authoredRiderAtLaneChange =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    incidentSceneStart - 1f,
                    out _);
            var postAttemptAnchor =
                new UnityEngine.Vector3(3.35f, -1.35f, 0f);
            var postAttemptAtLaneChange =
                PhoneSnatchScene4Controller.RebasedRiderPatrolPosition(
                    postAttemptAnchor,
                    true,
                    false,
                    0.05f,
                    incidentSceneStart - 1f,
                    out _);
            if (UnityEngine.Vector3.Distance(
                    riderBeforeLaneChange,
                    riderAtLaneChange) > 0.15f ||
                UnityEngine.Vector3.Distance(
                    riderAtLaneChange,
                    authoredRiderAtLaneChange) > 0.0001f ||
                UnityEngine.Vector3.Distance(
                    postAttemptAnchor,
                    postAttemptAtLaneChange) > 0.15f)
            {
                failure =
                    "Scene 4 normal playback and debug seek must share one " +
                    "continuous rider route at the pre-crash lane change, " +
                    "including a patrol rebased after a player attempt.";
                return false;
            }
            for (var time = incidentStart; time <= incidentImpact; time += 0.05f)
            {
                var carA = PhoneSnatchScene4TrafficGeometry.CarAPosition(time);
                var carB = PhoneSnatchScene4TrafficGeometry.CarBPosition(time);
                var rider = PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    incidentSceneStart + time,
                    out _);
                if (UnityEngine.Vector3.Distance(rider, carA) < 1.4f ||
                    UnityEngine.Vector3.Distance(rider, carB) < 1.4f)
                {
                    failure =
                        $"Scene 4 traffic route overlaps the alternating rider patrol at incident time {time:0.00}s: " +
                        $"rider {rider}, car A {carA}, car B {carB}.";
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
                UnityEngine.Mathf.Abs(transitionTarget.Position.x) >
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth +
                    PhoneSnatchScene4RiderGeometry.VisualHalfWidth ||
                UnityEngine.Mathf.Abs(transitionDecoy.Position.x) >
                    PhoneSnatchScene4RiderGeometry.CameraHalfWidth +
                    PhoneSnatchScene4RiderGeometry.VisualHalfWidth)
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

            var witnessStopTime =
                PhoneSnatchScene4Scenario.Segment3IncidentWitnessStopTime;
            var targetAtStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                witnessStopTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var jacketAtStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                witnessStopTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var npc11AtStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                2,
                witnessStopTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetAfterStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                witnessStopTime + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var jacketAfterStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                witnessStopTime + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var npc11AfterStop = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                2,
                witnessStopTime + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var npc11AtImpact = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone,
                2,
                incidentImpact,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetBeforePhoneRaise = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                PhoneSnatchScene4Scenario.Segment3TargetPhoneRaiseStart - 0.01f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetAtPhoneRaise = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                PhoneSnatchScene4Scenario.Segment3TargetPhoneRaiseStart,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            var targetAtPhoneReveal = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target3,
                2,
                PhoneSnatchScene4Scenario.Segment3TargetPhoneRevealTime,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (witnessStopTime - incidentImpact != 1f ||
                targetAtStop.Position != targetAfterStop.Position ||
                jacketAtStop.Position != jacketAfterStop.Position ||
                npc11AtStop.Position != npc11AfterStop.Position ||
                PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                    targetAtStop.Position,
                    jacketAtStop.Position) ||
                PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                    targetAtStop.Position,
                    npc11AtStop.Position) ||
                PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                    jacketAtStop.Position,
                    npc11AtStop.Position) ||
                Scene3DepthSorting.FromBottomY(npc11AtStop.Position.y) <=
                    Scene3DepthSorting.FromBottomY(targetAtStop.Position.y) ||
                npc11AtImpact.Position.y < 2.31f ||
                npc11AtStop.Position.y >= npc11AtImpact.Position.y ||
                targetBeforePhoneRaise.Stage !=
                    PhoneSnatchScene4CandidateStage.Alert ||
                targetBeforePhoneRaise.PhoneInHand ||
                targetAtPhoneRaise.Stage !=
                    PhoneSnatchScene4CandidateStage.Narrowing ||
                targetAtPhoneRaise.PhoneInHand ||
                !targetAtPhoneReveal.PhoneInHand ||
                PhoneSnatchScene4Controller.ScenarioDefaultFacing(
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                    jacketAtStop.DefaultAction) != UnityEngine.Vector2.down)
            {
                failure =
                    "Scene 4 crash crowd must stop together one second after " +
                    "impact; target 3 then completes two phone-free shock loops " +
                    "before raising its phone.";
                return false;
            }

            var filmingWitness = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                2,
                PhoneSnatchScene4Scenario.Segment(2).FirstWindowStart + 0.25f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (filmingWitness.Stage != PhoneSnatchScene4CandidateStage.Open ||
                filmingWitness.PhoneInHand ||
                PhoneSnatchScene4Controller.ScenarioDefaultFacing(
                    PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                    filmingWitness.DefaultAction) != UnityEngine.Vector2.down)
            {
                failure =
                    "Scene 4 npc-26-jacket crash witness must be distracted without a phone while facing south.";
                return false;
            }

            var jacketStroller = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                1,
                1f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            if (jacketStroller.PhoneInHand)
            {
                failure =
                    "Scene 4 npc-26-jacket must not display a phone while strolling.";
                return false;
            }

            var retiredTarget = PhoneSnatchScene4Scenario.Evaluate(
                PhoneSnatchScene4CandidateId.Target1,
                0,
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration);
            if (!retiredTarget.Active || retiredTarget.Position.x > -10.5f)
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

        private static bool ValidateSharedPhoneAndReportAssets(
            out string failure)
        {
            foreach (var context in new[]
                     {
                         PrototypePhoneContext.HandheldBackHighContrastV2,
                         PrototypePhoneContext.HandheldSideHighContrastV2
                     })
            {
                var sprites = PrototypePhoneAssetCatalog.Load(context);
                if (!sprites.IsValid ||
                    sprites.Highlight == null ||
                    sprites.Phone.texture.filterMode !=
                        UnityEngine.FilterMode.Point ||
                    sprites.Highlight.texture.filterMode !=
                        UnityEngine.FilterMode.Point)
                {
                    failure =
                        $"Scene 4 requires point-filtered shared {context} " +
                        "phone and highlight assets.";
                    return false;
                }
            }

            foreach (var snapshotName in new[]
                     {
                         "stationary-kerbside-annotated",
                         "moving-kerbside-annotated",
                         "stationary-inland-annotated"
                     })
            {
                var snapshot = UnityEngine.Resources.Load<
                    UnityEngine.Texture2D>(
                    $"Prototype/UI/JobReport/Scene4/{snapshotName}");
                if (snapshot == null ||
                    snapshot.width != 1920 ||
                    snapshot.height != 1080 ||
                    snapshot.filterMode != UnityEngine.FilterMode.Point)
                {
                    failure =
                        $"Scene 4 Job Report snapshot {snapshotName} must " +
                        "exist at 1920x1080 with Point filtering.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateCandidateRouteLifecycles(out string failure)
        {
            const float sampleStep = 0.05f;
            const float horizontalBoundary =
                PhoneSnatchScene4RiderGeometry.CameraHalfWidth;
            var violations = new System.Collections.Generic.List<string>();
            for (var index = 0;
                 index < PhoneSnatchScene4Scenario.CandidateCount;
                 index++)
            {
                var id = (PhoneSnatchScene4CandidateId)index;
                var flow = new PhoneSnatchScene4FlowOrchestrator();
                var previous = PhoneSnatchScene4CandidateFrame.Hidden();
                var hasPrevious = false;
                for (var sceneTime = 0f;
                     sceneTime <= PhoneSnatchScene4Scenario.AuthoredDuration;
                     sceneTime += sampleStep)
                {
                    flow.SeekAuthoredTime(sceneTime);
                    var current = PhoneSnatchScene4Scenario.Evaluate(
                        id,
                        flow.SegmentIndex,
                        flow.SegmentElapsed,
                        flow.Phase,
                        flow.TransitionElapsed);
                    if (current.Active &&
                        (!hasPrevious || !previous.Active) &&
                        UnityEngine.Mathf.Abs(current.Position.x) <
                            horizontalBoundary)
                    {
                        violations.Add(
                            $"{id} appears at x={current.Position.x:0.00} " +
                            $"around {sceneTime:0.00}s");
                    }
                    if (!current.Active &&
                        hasPrevious &&
                        previous.Active &&
                        UnityEngine.Mathf.Abs(previous.Position.x) <
                            horizontalBoundary)
                    {
                        violations.Add(
                            $"{id} disappears at x={previous.Position.x:0.00} " +
                            $"around {sceneTime:0.00}s");
                    }
                    if (current.Active && previous.Active)
                    {
                        var displacement = UnityEngine.Vector3.Distance(
                            previous.Position,
                            current.Position);
                        if (displacement >
                            PhoneSnatchScene4MovementTiming.PedestrianSpeed *
                            sampleStep + 0.08f)
                        {
                            violations.Add(
                                $"{id} jumps {displacement:0.00} units " +
                                $"around {sceneTime:0.00}s");
                        }
                    }

                    previous = current;
                    hasPrevious = true;
                }
            }

            var previousRunner =
                PhoneSnatchScene4Controller.RunnerPatrolPositionForScenario(
                    0f,
                    out _);
            var previousRider =
                PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    0f,
                    out _);
            for (var sceneTime = sampleStep;
                 sceneTime <= PhoneSnatchScene4Scenario.AuthoredDuration;
                 sceneTime += sampleStep)
            {
                var runner =
                    PhoneSnatchScene4Controller.RunnerPatrolPositionForScenario(
                        sceneTime,
                        out _);
                var runnerStep = UnityEngine.Vector3.Distance(
                    previousRunner,
                    runner);
                if (runnerStep >
                    PhoneSnatchScene4Controller.RunnerPatrolSpeed *
                    sampleStep + 0.08f)
                {
                    violations.Add(
                        $"runner jumps {runnerStep:0.00} units around " +
                        $"{sceneTime:0.00}s");
                }

                var rider = PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    sceneTime,
                    out _);
                var riderStep = UnityEngine.Vector3.Distance(
                    previousRider,
                    rider);
                var laneChangeOutsideView =
                    UnityEngine.Mathf.Abs(previousRider.x) >=
                        horizontalBoundary &&
                    UnityEngine.Mathf.Abs(rider.x) >= horizontalBoundary;
                if (riderStep >
                        PhoneSnatchScene4Controller.RiderPatrolSpeed *
                        sampleStep + 0.15f &&
                    !laneChangeOutsideView)
                {
                    violations.Add(
                        $"rider jumps {riderStep:0.00} units around " +
                        $"{sceneTime:0.00}s");
                }

                previousRunner = runner;
                previousRider = rider;
            }

            for (var ambientIndex = 0;
                 ambientIndex < PhoneSnatchScene4Scenario.AmbientDefinitionCount;
                 ambientIndex++)
            {
                var definition =
                    PhoneSnatchScene4Scenario.Ambient(ambientIndex);
                var previousAmbient =
                    PhoneSnatchScene4CandidateFrame.Hidden();
                var hasPreviousAmbient = false;
                for (var sceneTime = 0f;
                     sceneTime <= PhoneSnatchScene4Scenario.AuthoredDuration;
                     sceneTime += sampleStep)
                {
                    var ambient = PhoneSnatchScene4Scenario.EvaluateAmbient(
                        ambientIndex,
                        sceneTime);
                    if (ambient.Active &&
                        (!hasPreviousAmbient || !previousAmbient.Active) &&
                        definition.ActiveStart > 0f &&
                        UnityEngine.Mathf.Abs(ambient.Position.x) <
                            horizontalBoundary)
                    {
                        violations.Add(
                            $"ambient {definition.Id} appears at " +
                            $"x={ambient.Position.x:0.00}");
                    }
                    if (!ambient.Active &&
                        hasPreviousAmbient &&
                        previousAmbient.Active &&
                        UnityEngine.Mathf.Abs(previousAmbient.Position.x) <
                            horizontalBoundary)
                    {
                        violations.Add(
                            $"ambient {definition.Id} disappears before " +
                            "reaching an edge");
                    }
                    if (ambient.Active && previousAmbient.Active &&
                        UnityEngine.Vector3.Distance(
                            previousAmbient.Position,
                            ambient.Position) >
                        PhoneSnatchScene4MovementTiming.PedestrianSpeed *
                        sampleStep + 0.08f)
                    {
                        violations.Add(
                            $"ambient {definition.Id} jumps while visible");
                    }

                    previousAmbient = ambient;
                    hasPreviousAmbient = true;
                }
            }

            if (violations.Count > 0)
            {
                failure =
                    "Scene 4 candidate route lifecycle violations: " +
                    string.Join("; ", violations);
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool TrySimulateTarget2DynamicTrip(
            UnityEngine.Vector3 targetStart,
            out UnityEngine.Vector3 tripPoint)
        {
            const float step = 0.02f;
            var target = targetStart;
            var blocker =
                PhoneSnatchScene4Controller.RoadBlockerLookoutPosition(30f);
            var tripLaneY = target.y - 0.38f;
            for (var elapsed = 0f; elapsed <= 12f; elapsed += step)
            {
                target = PrototypeCardinalMovement.Step(
                    target,
                    new UnityEngine.Vector3(-10.6f, target.y, 0f),
                    PhoneSnatchScene4Controller.VictimChaseSpeed * step);
                var blockerDestination =
                    PhoneSnatchScene4Controller.Target2BlockerDestination(
                        blocker,
                        target,
                        tripLaneY);
                blocker = PrototypeCardinalMovement.Step(
                    blocker,
                    blockerDestination,
                    PhoneSnatchScene4Controller.BlockerSpeed * step);
                if (!PhoneSnatchScene4Controller.Target2TripContactReady(
                        elapsed,
                        target,
                        blocker))
                {
                    continue;
                }

                tripPoint = target;
                return true;
            }

            tripPoint = UnityEngine.Vector3.zero;
            return false;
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
            var recoveryCueMatches = recoveryFrame.PhoneInHand;
            if (!recoveryFrame.Active ||
                recoveryFrame.Stage != PhoneSnatchScene4CandidateStage.Recovering ||
                !recoveryCueMatches ||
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
                    PhoneSnatchScene4Controller.RiderInitialX,
                    firstContactSceneTime,
                    out _);
            }
            else
            {
                operativePosition = PhoneSnatchScene4Controller.RunnerPatrolPositionForScenario(
                    firstContactSceneTime,
                    out _);
            }

            var available = windowEnd - windowStart;
            var startingPosition = operativePosition;
            var lastContact = operativePosition;
            for (var elapsed = 0f; elapsed <= available; elapsed += step)
            {
                var target = PhoneSnatchScene4Scenario.Evaluate(
                    segment.Target,
                    segmentIndex,
                    windowStart + elapsed,
                    PhoneSnatchScene4FlowPhase.Segment,
                    0f);
                var contact = target.Position;
                lastContact = contact;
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
                    operativePosition = PrototypeCardinalMovement.Step(
                        operativePosition,
                        contact,
                        speed * step);
                }

                if (UnityEngine.Vector3.Distance(operativePosition, contact) <=
                    contactDistance)
                {
                    _cueWindowDiagnostic = string.Empty;
                    return true;
                }
            }

            _cueWindowDiagnostic =
                $"Operative {startingPosition} reached {operativePosition}; " +
                $"contact was {lastContact}.";
            return false;
        }

        private static bool ValidateAmbientCrowdSpacing(out string failure)
        {
            var flow = new PhoneSnatchScene4FlowOrchestrator();
            for (var sceneTime = 0f;
                 sceneTime <= PhoneSnatchScene4Scenario.AuthoredDuration;
                 sceneTime += 0.05f)
            {
                flow.SeekAuthoredTime(sceneTime);
                var ambientFrames =
                    new PhoneSnatchScene4CandidateFrame[
                        PhoneSnatchScene4Scenario.AmbientDefinitionCount];
                var activeCount = 0;
                for (var ambientIndex = 0;
                     ambientIndex < ambientFrames.Length;
                     ambientIndex++)
                {
                    ambientFrames[ambientIndex] =
                        PhoneSnatchScene4Scenario.EvaluateAmbient(
                            ambientIndex,
                            sceneTime);
                    if (ambientFrames[ambientIndex].Active)
                    {
                        activeCount++;
                    }
                }
                if (activeCount >
                    PhoneSnatchScene4Scenario.AmbientPeakConcurrentCount)
                {
                    failure =
                        $"Scene 4 has {activeCount} ambient civilians at " +
                        $"{sceneTime:0.0}s.";
                    return false;
                }

                for (var first = 0;
                     first < ambientFrames.Length;
                     first++)
                {
                    if (!ambientFrames[first].Active)
                    {
                        continue;
                    }
                    for (var second = first + 1;
                         second < ambientFrames.Length;
                         second++)
                    {
                        if (!ambientFrames[second].Active ||
                            !PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                                ambientFrames[first].Position,
                                ambientFrames[second].Position))
                        {
                            continue;
                        }

                        failure =
                            $"Scene 4 ambient " +
                            $"{PhoneSnatchScene4Scenario.Ambient(first).Id} " +
                            $"overlaps " +
                            $"{PhoneSnatchScene4Scenario.Ambient(second).Id} " +
                            $"at {sceneTime:0.0}s.";
                        return false;
                    }

                    for (var candidateIndex = 0;
                         candidateIndex <
                            PhoneSnatchScene4Scenario.CandidateCount;
                         candidateIndex++)
                    {
                        var candidateId =
                            (PhoneSnatchScene4CandidateId)candidateIndex;
                        var candidate = PhoneSnatchScene4Scenario.Evaluate(
                            candidateId,
                            flow.SegmentIndex,
                            flow.SegmentElapsed,
                            flow.Phase,
                            flow.TransitionElapsed);
                        if (!candidate.Active ||
                            !PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                                ambientFrames[first].Position,
                                candidate.Position))
                        {
                            continue;
                        }

                        failure =
                            $"Scene 4 ambient " +
                            $"{PhoneSnatchScene4Scenario.Ambient(first).Id} " +
                            $"overlaps {candidateId} at {sceneTime:0.0}s.";
                        return false;
                    }

                    var runner = PhoneSnatchScene4Controller.
                        RunnerPatrolPositionForScenario(sceneTime, out _);
                    var rider = PhoneSnatchScene4Controller.RiderPatrolPosition(
                        PhoneSnatchScene4Controller.RiderInitialX,
                        sceneTime,
                        out _);
                    if (PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                            ambientFrames[first].Position,
                            runner) ||
                        PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                            ambientFrames[first].Position,
                            rider))
                    {
                        failure =
                            $"Scene 4 ambient " +
                            $"{PhoneSnatchScene4Scenario.Ambient(first).Id} " +
                            $"overlaps an operative at {sceneTime:0.0}s.";
                        return false;
                    }
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateScenarioFootSpacing(out string failure)
        {
            var ids = new[]
            {
                PhoneSnatchScene4CandidateId.Target1,
                PhoneSnatchScene4CandidateId.Target2,
                PhoneSnatchScene4CandidateId.Target3,
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone
            };

            for (var segmentIndex = 0;
                 segmentIndex < PhoneSnatchScene4Scenario.SegmentCount;
                 segmentIndex++)
            {
                var duration = PhoneSnatchScene4Scenario
                    .Segment(segmentIndex)
                    .TotalDuration;
                for (var time = 0f; time <= duration; time += 0.1f)
                {
                    var frames = new PhoneSnatchScene4CandidateFrame[ids.Length];
                    for (var index = 0; index < ids.Length; index++)
                    {
                        frames[index] = PhoneSnatchScene4Scenario.Evaluate(
                            ids[index],
                            segmentIndex,
                            time,
                            PhoneSnatchScene4FlowPhase.Segment,
                            0f);
                    }

                    if (!FramesHaveFootSpacing(
                            ids,
                            frames,
                            $"segment {segmentIndex + 1} at {time:0.0}s",
                            out failure))
                    {
                        return false;
                    }
                }

                if (segmentIndex >=
                    PhoneSnatchScene4Scenario.SegmentCount - 1)
                {
                    continue;
                }

                for (var time = 0f;
                     time <= PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
                     time += 0.1f)
                {
                    var frames = new PhoneSnatchScene4CandidateFrame[ids.Length];
                    for (var index = 0; index < ids.Length; index++)
                    {
                        frames[index] = PhoneSnatchScene4Scenario.Evaluate(
                            ids[index],
                            segmentIndex,
                            duration,
                            PhoneSnatchScene4FlowPhase.Transition,
                            time);
                    }

                    if (!FramesHaveFootSpacing(
                            ids,
                            frames,
                            $"transition {segmentIndex + 1} at {time:0.0}s",
                            out failure))
                    {
                        return false;
                    }
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateOperativePatrolFootSpacing(
            out string failure)
        {
            var ids = new[]
            {
                PhoneSnatchScene4CandidateId.Target1,
                PhoneSnatchScene4CandidateId.Target2,
                PhoneSnatchScene4CandidateId.Target3,
                PhoneSnatchScene4CandidateId.RecurringPhoneAlert,
                PhoneSnatchScene4CandidateId.RecurringDistractedNoPhone
            };
            var flow = new PhoneSnatchScene4FlowOrchestrator();
            for (var sceneTime = 0f;
                 sceneTime < PhoneSnatchScene4Scenario.AuthoredDuration;
                 sceneTime += 0.1f)
            {
                flow.SeekAuthoredTime(sceneTime);
                var runner = PhoneSnatchScene4Controller.RunnerPatrolPositionForScenario(
                    sceneTime,
                    out _);
                var rider = PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    sceneTime,
                    out _);
                foreach (var id in ids)
                {
                    var frame = PhoneSnatchScene4Scenario.Evaluate(
                        id,
                        flow.SegmentIndex,
                        flow.SegmentElapsed,
                        flow.Phase,
                        flow.TransitionElapsed);
                    if (!frame.Active)
                    {
                        continue;
                    }

                    if (PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                            runner,
                            frame.Position))
                    {
                        failure =
                            $"Scene 4 runner patrol {runner} overlaps {id} " +
                            $"at {frame.Position} at authored time {sceneTime:0.0}s.";
                        return false;
                    }
                    if (PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                            rider,
                            frame.Position))
                    {
                        failure =
                            $"Scene 4 rider patrol {rider} overlaps {id} " +
                            $"at {frame.Position} at authored time {sceneTime:0.0}s.";
                        return false;
                    }
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateCurrentRegressionContracts(
            out string failure)
        {
            if (UnityEngine.Mathf.Abs(
                    PhoneSnatchScene4Controller.AmbientRouteTime(
                        12f,
                        1f,
                        2f,
                        28f) -
                    PhoneSnatchScene4Controller.AmbientRouteTime(
                        10f,
                        1f,
                        0f,
                        28f)) > 0.001f)
            {
                failure =
                    "Scene 4 ambient route clock advanced while yielding.";
                return false;
            }

            if (!Scene3SpriteActor.UsesHandheldPhonePresentation("npc-06") ||
                !Scene3SpriteActor.UsesHandheldPhonePresentation("npc-32") ||
                !Scene3SpriteActor.UsesHandheldPhonePresentation(
                    "target-backpocket-05") ||
                Scene3SpriteActor.UsesHandheldPhonePresentation("npc-11"))
            {
                failure =
                    "Scene 4 handheld targets must use the full phone prop, not a pocket-exposure asset.";
                return false;
            }

            if (!PhoneSnatchScene4Scenario.Segment(1).IsCorrectAbortMoment(
                    PhoneSnatchScene4Scenario.Target2FirstRecoveryStart +
                    0.25f) ||
                !PhoneSnatchScene4Scenario.Segment(1).IsCorrectAbortMoment(
                    PhoneSnatchScene4Scenario.Target2FinalRecoveryStart +
                    0.25f) ||
                PhoneSnatchScene4Scenario.Segment(1).IsCorrectAbortMoment(
                    0.25f) ||
                PhoneSnatchScene4Scenario.Segment(1).IsCorrectAbortMoment(
                    PhoneSnatchScene4Scenario.Target2FirstStopTime + 0.25f) ||
                !PhoneSnatchScene4Scenario.Target2IsWalking(
                    PhoneSnatchScene4Scenario.Target2FirstRecoveryStart +
                    0.25f) ||
                PhoneSnatchScene4Scenario.Target2IsWalking(
                    PhoneSnatchScene4Scenario.Target2FirstStopTime + 0.25f) ||
                !PhoneSnatchScene4Scenario.Target2IsWalking(
                    PhoneSnatchScene4Scenario.Target2FirstResumeTime + 0.25f) ||
                PhoneSnatchScene4Scenario.Target2IsWalking(
                    PhoneSnatchScene4Scenario.Target2FinalStopTime + 0.25f) ||
                PhoneSnatchScene4Scenario.Target2PhoneReadyFrame != 11)
            {
                failure =
                    "Scene 4 npc-06 must expose exactly two moving Abort intervals and stop only after each stow completes.";
                return false;
            }

            if (!CueWindowIsPhysicallyReachable(
                    1,
                    PhoneSnatchScene4Scenario.Segment(1).FirstWindowStart,
                    PhoneSnatchScene4Scenario.Segment(1).FirstWindowEnd) ||
                !CueWindowIsPhysicallyReachable(
                    1,
                    PhoneSnatchScene4Scenario.Segment(1).SecondWindowStart,
                    PhoneSnatchScene4Scenario.Segment(1).FinalWindowEnd))
            {
                failure =
                    "Scene 4 npc-06 true windows became unreachable after the natural Abort cues.";
                return false;
            }

            var segmentTwoSceneStart =
                PhoneSnatchScene4Scenario.Segment(0).TotalDuration +
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration;
            var guardStart = segmentTwoSceneStart +
                PhoneSnatchScene4Scenario.Target2SecondNarrowingStart;
            var guardEnd = segmentTwoSceneStart +
                PhoneSnatchScene4Scenario.Segment(1).FinalWindowEnd;
            for (var time = guardStart; time <= guardEnd; time += 0.05f)
            {
                var position = PhoneSnatchScene4Controller.RiderPatrolPosition(
                    PhoneSnatchScene4Controller.RiderInitialX,
                    time,
                    out _);
                if (position.x <
                        PhoneSnatchScene4Controller.Target2RiderGuardLeftX -
                        0.01f ||
                    position.x >
                        PhoneSnatchScene4Controller.Target2RiderGuardRightX +
                        0.01f)
                {
                    failure =
                        "Scene 4 rider left the central fold-back during npc-06's second window.";
                    return false;
                }
            }

            if (PhoneSnatchScene4Controller.WorldSortingOrderForBottomY(-1.94f) <=
                PhoneSnatchScene4Controller.WorldSortingOrderForBottomY(
                    PhoneSnatchScene4Controller.RiderLowerRoadY))
            {
                failure =
                    "Scene 4 rider depth order covers lower-pavement npc-06.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool TransitionRemainsContinuous(
            PhoneSnatchScene4CandidateId id,
            int outgoingSegment,
            int incomingSegment)
        {
            var transitionEnd = PhoneSnatchScene4Scenario.Evaluate(
                id,
                outgoingSegment,
                PhoneSnatchScene4Scenario.Segment(outgoingSegment).TotalDuration,
                PhoneSnatchScene4FlowPhase.Transition,
                PhoneSnatchScene4FlowOrchestrator.TransitionDuration);
            var segmentStart = PhoneSnatchScene4Scenario.Evaluate(
                id,
                incomingSegment,
                0f,
                PhoneSnatchScene4FlowPhase.Segment,
                0f);
            return transitionEnd.Active &&
                   segmentStart.Active &&
                   UnityEngine.Vector3.Distance(
                       transitionEnd.Position,
                       segmentStart.Position) <= 0.01f;
        }

        private static bool FramesHaveFootSpacing(
            PhoneSnatchScene4CandidateId[] ids,
            PhoneSnatchScene4CandidateFrame[] frames,
            string checkpoint,
            out string failure)
        {
            for (var first = 0; first < frames.Length; first++)
            {
                if (!frames[first].Active)
                {
                    continue;
                }

                for (var second = first + 1;
                     second < frames.Length;
                     second++)
                {
                    if (!frames[second].Active ||
                        !PhoneSnatchScene4Controller.NpcFootAreasOverlap(
                            frames[first].Position,
                            frames[second].Position))
                    {
                        continue;
                    }

                    failure =
                        $"Scene 4 NPC foot areas overlap during {checkpoint}: " +
                        $"{ids[first]} and {ids[second]}.";
                    return false;
                }
            }

            failure = string.Empty;
            return true;
        }
    }
}
