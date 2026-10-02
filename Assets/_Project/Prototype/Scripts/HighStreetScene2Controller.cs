using System;
using System.Collections.Generic;
using MineNow.Navigation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public sealed class HighStreetScene2Controller : MonoBehaviour
    {
        private const float SceneDuration = 120f;
        private const float PersonScale = 0.52f;
        private const float AmbientWalkSpeed = 0.42f;
        private const float AmbientBriefPhoneDuration = 2f;
        private const float AmbientPhoneStowDuration = 26f / 8f;
        private const float AmbientRouteExitMargin = 0.25f;
        private const float AmbientNoGoClearance = 0.04f;
        private const float Target1NormalWalkSpeed = AmbientWalkSpeed;
        private const float Target2NormalWalkSpeed = AmbientWalkSpeed;
        private const float Target3ExitSpeed = 0.58f;
        private const float TargetSlowWalkSpeed = 0.24f;
        private const float ApproachSpeed = 1.4f;
        private const float RetreatSpeed = 2.15f;
        private const float CafeSuccessRunSpeed = 2.8f;
        private const float CafeSuccessWalkDistance = 1.4f;
        private const float StandardSuccessRetreatDistance = 1.4f;
        private const float StandardSuccessRetreatPathFraction = 0.7f;
        // Stop inside the visible left edge (x = -8.36) so the complete thief
        // remains beside the left flower bed after the westbound cafe escape.
        private const float CafeSuccessRunDestinationX = -7f;
        private const float ArrivalPause = 0.3f;
        private const int ThiefWalkingStealFrameCount = 50;
        private const float ThiefWalkingStealFramesPerSecond = 10f;
        private const float StealDuration =
            ThiefWalkingStealFrameCount / ThiefWalkingStealFramesPerSecond;
        private const float CafeTalkingDuration = 2f;
        private const float CafeStealPaperDuration =
            Scene3SpriteActor.ThiefCafeStealPaperFrameCount /
            Scene3SpriteActor.ThiefCafeActionFramesPerSecond;
        private const float CafeStealDuration =
            CafeTalkingDuration + CafeStealPaperDuration;
        private const float Target3SpawnTime = 64f;
        private const float Target3SitTime = 82f;
        private const float Target3SitEndTime = 84.7f;
        private const float Target3OpenTime = 86f;
        private const float Target3CloseTime = 106f;
        private const float Target3StandAnimationTime = 108f;
        private const float Target3AlertTime = 108f;
        private const float Target3StandTime = 111f;
        private const float Target3ExitTime = 119.70679f;
        private const float CafeFriendSpawnTime = 25f;
        private const float CafeFriendSitTime = 40f;
        private const float CafeFriendSitEndTime = 43.1f;
        private const float CafeFriendStandTime = 108f;
        private const float CafeFriendDepartureTime = 111f;
        private const float CafeFriendExitTime = 128.47574f;
        private const float PocketPhoneHeight = 0.18f;
        // The new white-border handset is authored upright at 34 x 64 px.
        // Scale it to 31 px high before rotating it flat on the table; its
        // resulting tabletop footprint closely matches the old 60 x 31 asset.
        private const float TabletopPhoneSourceHeight = 0.31f;
        private const float TabletopPhoneTextureWidth = 34f;
        private const float TabletopPhoneTextureHeight = 64f;
        private static readonly Vector2 CafePhoneFocusWorldSize =
            new(0.56f, 0.42f);
        private const float Npc24SeatedCanvasHeight = 1.8f;
        private const float Npc27SeatedCanvasHeight = 1.78f;
        private const float Target1AppearTime = 0f;
        private const float Target1TurnUpTime = 4.28571f;
        private const float Target1WindowArrivalTime = 7.38095f;
        private const float Target1OpenTime = 9.48095f;
        private const float Target1FirstWindowEndTime = 20.71429f;
        private const float Target1NormalWalkEndTime = 27.85714f;
        private const float Target1SecondOpenTime = 29.95714f;
        private const float Target1CloseTime = 67.85714f;
        private const float Target1AlertTime = 69.35714f;
        private const float Target1ExitTime = 72.14286f;
        private const float Target2SpawnTime = 30f;
        private const float Target2NoticeTime = 52f;
        private const float Target2NoticeEndTime = 53.3f;
        private const float Target2DanceArrivalTime = 60.8f;
        private const float Target2DanceEndTime = 66.8f;
        private const float Target2NormalWalkTime = 74.3f;
        private const float Target2AlertTime = 76.3f;
        private const float Target2ExitTime = 94.2f;
        private const float PerformerSpawnTime = 14.09048f;
        private const float PerformerArrivalTime = 25.4f;
        private const float PerformerPutDownDuration = 7.2f;
        private const float PerformerCompletionHold = 0.5f;
        private const float PerformerPutDownTime =
            SceneDuration - PerformerPutDownDuration - PerformerCompletionHold;
        private const float CardinalTurnTolerance = 0.035f;
        private const float NpcNameLabelY = 2.2f;
        private const int CafeThiefBodySortingOrder = 30;
        private const int CafeTableSortingOrder = 31;
        private const int CafePhoneSortingOrder = 32;
        private const int CafePaperSortingOrder = 34;
        private const int CafeCarriedPhoneSortingOrder = 35;
        private const int CafePaperCoverFrameIndex = 28;
        // Authored cue timing is one-based: the phone disappears only when the
        // final steal-paper frame (array index 41) is reached.
        private const int CafePhoneDisappearFrame = 42;
        private const float CafePaperPhoneCoverPixelX = 87f;
        private const float CafeOriginalPaperCoverPixelY = 143f;
        private const float CafeRequestedDownShiftPixels = 10f;
        private const float CafeRequestedLeftShiftPixels = 20f;
        private const float CafeRequestedUpShiftPixels = 15f;

        private static readonly Color OpenColor = new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color WaitingColor = new(0.78f, 0.84f, 0.86f, 1f);
        private static readonly Color StarColor = new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color MissedColor = new(1f, 0.42f, 0.34f, 1f);
        private static readonly Color PhoneWarningColor = new(1f, 0.54f, 0.2f, 1f);

        private static readonly Vector3 ThiefStart = new(0f, -2.15f, 0f);
        private static readonly Vector3 Target1Entry = new(-8.8f, 0.05f, 0f);
        private static readonly Vector3 Target1Turn = new(
            -7.4f + 40f * MapPixelWorld,
            0.05f,
            0f);
        private static readonly Vector3 Target1Window = new(
            Target1Turn.x,
            1.75f - 40f * MapPixelWorld,
            0f);
        private static readonly Vector3 Target1FirstWindowEnd = new(
            -3.8f,
            Target1Window.y,
            0f);
        private static readonly Vector3 Target1SecondWindowStart = new(
            -0.8f,
            Target1Window.y,
            0f);
        private static readonly Vector3 Target1SecondWindowEnd = new(
            8.8f,
            Target1Window.y,
            0f);
        private static readonly Vector3 Target1Exit = new(
            10.6f,
            Target1Window.y,
            0f);
        private static readonly Vector3 Target2Entry = new(10.6f, -0.5f, 0f);
        private static readonly Vector3 Target2NoticeStart = new(1.5f, -0.5f, 0f);
        private static readonly Vector3 Target2NoticeEnd = new(1.27f, -0.5f, 0f);
        private static readonly Vector3 Target2DanceAnchor = new(-0.53f, -0.5f, 0f);
        private static readonly Vector3 Target2HappyEnd = new(-2.33f, -0.5f, 0f);
        private static readonly Vector3 Target2Exit = new(-10.6f, -0.5f, 0f);
        private static readonly Vector3 PerformerPosition = new(-1.5f, -1.45f, 0f);
        private static readonly Vector3 PerformerEntry = new(-1.5f, -6.2f, 0f);
        private static readonly Vector3 CafeTargetEntry = new(1.2f, -5.5f, 0f);
        private static readonly Vector3 CafeFriendEntry = new(10.6f, -0.65f, 0f);
        private const float RuntimePixelWorld =
            PersonScale * 2.05f / 160f;
        private const float MapPixelWorld = 1f / 100f;
        private const float CafeChairOffset = 0.78f;
        private const float CafeSeatShiftPixels = 20f;
        private const float CafeLeftColumnOriginalX = 4.45f;
        private const float CafeLeftColumnShiftPixels = 120f;
        // Four settings form the four corners of a dice-four arrangement.
        // Table 1 remains the Target 3 table at the upper-left corner. The
        // complete left column is shifted 120 authored map pixels to the left.
        private static readonly Vector3 CafeTableCenter = new(
            CafeLeftColumnOriginalX - CafeLeftColumnShiftPixels * MapPixelWorld,
            -0.95f,
            0f);
        private static readonly Vector3 CafeTableTwoCenter = new(6.1f, -0.95f, 0f);
        private static readonly Vector3 CafeTableThreeCenter = new(
            CafeLeftColumnOriginalX - CafeLeftColumnShiftPixels * MapPixelWorld,
            -1.85f,
            0f);
        private static readonly Vector3 CafeTableFourCenter = new(6.1f, -1.85f, 0f);
        private static readonly Vector3[] CafeTableCenters =
        {
            CafeTableCenter,
            CafeTableTwoCenter,
            CafeTableThreeCenter,
            CafeTableFourCenter
        };
        private static readonly Vector3 CafeTargetSeat = new(
            CafeTableCenter.x - CafeChairOffset +
            (10f + CafeSeatShiftPixels) * RuntimePixelWorld,
            CafeTableCenter.y - 0.17f +
            (5f - CafeSeatShiftPixels) * RuntimePixelWorld,
            0f);
        private static readonly Vector3 CafeFriendSeat = new(
            CafeTableCenter.x + CafeChairOffset -
            (10f + CafeSeatShiftPixels) * RuntimePixelWorld,
            CafeTableCenter.y - 0.17f +
            (5f - CafeSeatShiftPixels) * RuntimePixelWorld,
            0f);
        // Reverse-calculate the thief from the fixed phone position. X=87 is
        // the furthest safe point toward the newspaper's right edge that still
        // covers the full phone, putting the thief close to the table centre.
        // Moving Y ten runtime pixels upward within the sprite moves the entire
        // thief ten runtime pixels downward in the scene.
        private static readonly Vector2 CafePaperPhoneCoverPixel =
            new(
                CafePaperPhoneCoverPixelX,
                CafeOriginalPaperCoverPixelY -
                CafeRequestedDownShiftPixels);
        // Measured paper-centre sockets on the newspaper overlay for authored
        // frames 28–40. Keeping the phone at the opaque centre makes the phone
        // and pink highlight read as travelling on the retracting paper rather
        // than floating beside it. Frame 41 hides the phone after the paper has
        // returned to the thief.
        private static readonly Vector2[] CafePaperPhoneCarryPixels =
        {
            new(73f, 122f),
            new(73f, 122f),
            new(72f, 122f),
            new(69f, 121f),
            new(56f, 118f),
            new(41f, 110f),
            new(30f, 102f),
            new(27f, 95f),
            new(26f, 95f),
            new(32f, 101f),
            new(44f, 109f),
            new(54f, 112f),
            new(57f, 113f)
        };
        private static readonly Rect[] CafePaperPhoneCarryBounds =
        {
            new(40f, 94f, 66f, 57f),
            new(39f, 94f, 67f, 55f),
            new(39f, 93f, 65f, 56f),
            new(37f, 95f, 63f, 54f),
            new(32f, 94f, 52f, 47f),
            new(23f, 88f, 35f, 42f),
            new(9f, 77f, 42f, 47f),
            new(6f, 71f, 41f, 48f),
            new(6f, 71f, 42f, 47f),
            new(13f, 79f, 39f, 44f),
            new(26f, 89f, 35f, 39f),
            new(37f, 94f, 34f, 35f),
            new(41f, 95f, 33f, 35f)
        };
        private static readonly Vector3 CafeThiefStageOffset = new(
            -CafeRequestedLeftShiftPixels * MapPixelWorld,
            CafeRequestedUpShiftPixels * MapPixelWorld,
            0f);
        private static readonly Vector3 CafeTablePhoneLocal =
            new(1.45f, 0.2f, 0f);
        private static readonly Vector3 CafeTableContact =
            CafeThiefContactFromPhone(
                CafeTargetSeat + CafeTablePhoneLocal * PersonScale);
        private static readonly Vector3 CafeTableApproachNorth = new(
            CafeTableContact.x,
            CafeTableContact.y + 0.35f,
            0f);
        private static readonly float CafeTableBypassX =
            CafeTableCenter.x - 1.45f;
        private static readonly float CafeTableRightBypassX =
            CafeTableCenter.x + 1.45f;
        private static readonly Vector3 CafeTableLeftEntry = new(
            CafeTableBypassX,
            CafeTableApproachNorth.y,
            0f);
        private static readonly Vector3 CafeTableRightEntry = new(
            CafeTableRightBypassX,
            CafeTableApproachNorth.y,
            0f);
        private static readonly Rect CafeTargetTableNoGoBounds =
            Rect.MinMaxRect(
                CafeTableCenter.x - 0.58f,
                CafeTableCenter.y - 0.42f,
                CafeTableCenter.x + 0.58f,
                CafeTableCenter.y + 0.18f);
        private static readonly Rect CafeTableTwoNoGoBounds =
            Rect.MinMaxRect(
                CafeTableTwoCenter.x - 0.58f,
                CafeTableTwoCenter.y - 0.42f,
                CafeTableTwoCenter.x + 0.58f,
                CafeTableTwoCenter.y + 0.18f);
        private static readonly Rect CafeTableThreeNoGoBounds =
            Rect.MinMaxRect(
                CafeTableThreeCenter.x - 0.58f,
                CafeTableThreeCenter.y - 0.42f,
                CafeTableThreeCenter.x + 0.58f,
                CafeTableThreeCenter.y + 0.18f);
        private static readonly Rect CafeTableFourNoGoBounds =
            Rect.MinMaxRect(
                CafeTableFourCenter.x - 0.58f,
                CafeTableFourCenter.y - 0.42f,
                CafeTableFourCenter.x + 0.58f,
                CafeTableFourCenter.y + 0.18f);
        private static readonly NoGoMap CafeTargetTableNoGoMap = new(
            new NoGoZone(
                "TARGET 3 CAFE TABLE",
                CafeTargetTableNoGoBounds));
        private static readonly Vector3 PocketPhoneLocal = new(0.39f, 0.46f, 0f);
        private static readonly float CafeTargetSouthExitX =
            CafeTableCenter.x - 1.35f;
        private static readonly float CafeFriendDepartureY = -0.65f;
        private static readonly Vector3 CafeTargetExit = new(
            CafeTargetSouthExitX,
            -5.5f,
            0f);
        private static readonly Vector3 CafeFriendExit = new(
            10.6f,
            CafeFriendDepartureY,
            0f);
        private static readonly Rect ShopBuildingNoGoBounds =
            Rect.MinMaxRect(-8.36f, 1.72f, 8.36f, 4.705f);
        private static readonly Rect BackgroundCafeNoGoBounds =
            Rect.MinMaxRect(-7.95f, 1.52f, -4.05f, 2.42f);
        private static readonly Rect LowerLeftBuildingNoGoBounds =
            Rect.MinMaxRect(-8.36f, -4.705f, -2.25f, -2.55f);
        private static readonly Rect LowerRightBuildingNoGoBounds =
            Rect.MinMaxRect(2.2f, -4.705f, 8.36f, -2.55f);
        private static readonly Vector2 AmbientNpcFootprint =
            new(0.46f, 0.24f);
        private static readonly NoGoMap AmbientSceneNoGoMap = new(
            new NoGoZone("SHOP BUILDING", ShopBuildingNoGoBounds),
            new NoGoZone("BACKGROUND CAFE FURNITURE", BackgroundCafeNoGoBounds),
            new NoGoZone("LOWER LEFT BUILDING", LowerLeftBuildingNoGoBounds),
            new NoGoZone("LOWER RIGHT BUILDING", LowerRightBuildingNoGoBounds),
            new NoGoZone("TARGET 3 CAFE TABLE", CafeTargetTableNoGoBounds),
            new NoGoZone("CAFE TABLE 2", CafeTableTwoNoGoBounds),
            new NoGoZone("CAFE TABLE 3", CafeTableThreeNoGoBounds),
            new NoGoZone("CAFE TABLE 4", CafeTableFourNoGoBounds));
        private static readonly Vector3[] Target3EntryRoute =
        {
            CafeTargetEntry,
            new(CafeTargetEntry.x, CafeTargetSeat.y, 0f),
            CafeTargetSeat
        };
        private static readonly Vector3[] Target3ExitRoute =
        {
            CafeTargetSeat,
            new(CafeTargetSouthExitX, CafeTargetSeat.y, 0f),
            CafeTargetExit
        };
        private static readonly Vector3[] CafeFriendEntryRoute =
        {
            CafeFriendEntry,
            new(CafeFriendSeat.x, CafeFriendEntry.y, 0f),
            CafeFriendSeat
        };
        private static readonly Vector3[] CafeFriendExitRoute =
        {
            CafeFriendSeat,
            new(CafeFriendSeat.x, CafeFriendDepartureY, 0f),
            CafeFriendExit
        };
        private static readonly float Target3EntrySpeed =
            PrototypeCardinalMovement.PathLength(Target3EntryRoute) /
            (Target3SitTime - Target3SpawnTime);
        private static readonly float CafeFriendEntrySpeed =
            PrototypeCardinalMovement.PathLength(CafeFriendEntryRoute) /
            (CafeFriendSitTime - CafeFriendSpawnTime);
        private static readonly AmbientNpcDefinition[] AmbientNpcDefinitions =
        {
            new()
            {
                RouteName = "ambient.commuter-to-south-alley",
                DisplayName = "Alert Commuter — Exposed Phone",
                SpriteId = "npc-25-jacket",
                Cue = AmbientNpcCue.AlertPhone,
                SpawnTime = 0f,
                Speed = 0.48f,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(1.9f, -2.05f, 0f),
                    new Vector3(1.55f, -2.05f, 0f),
                    new Vector3(1.55f, -5.5f, 0f)
                },
                PhoneState = "露出／保持警覺",
                SpecialRules = "Opening cast; begins left of the dice-four cafe furniture and commutes one-way into the south alley"
            },
            new()
            {
                RouteName = "ambient.performer-viewer",
                DisplayName = "Temporary Performer Viewer — No Phone",
                SpriteId = "npc-11",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 0f,
                Speed = 0.25f,
                PausePointIndex = 2,
                PauseDuration = 8f,
                PauseFacing = Vector2.right,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(-8f, -0.2f, 0f),
                    new Vector3(-8f, -1.85f, 0f),
                    new Vector3(-3.55f, -1.85f, 0f),
                    new Vector3(-3.55f, -0.9f, 0f),
                    new Vector3(-10.6f, -0.9f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Stops once at the performer's lower-left, watches for 8 seconds, then exits south"
            },
            new()
            {
                RouteName = "ambient.brief-phone-check",
                DisplayName = "Brief Phone Checker",
                SpriteId = "npc-23-jacket",
                Cue = AmbientNpcCue.BriefPhone,
                SpawnTime = 18f,
                Speed = 0.46f,
                PausePointIndex = 2,
                PauseDuration = AmbientBriefPhoneDuration +
                    AmbientPhoneStowDuration,
                PauseFacing = Vector2.right,
                UseScene3SpriteActor = true,
                Route = new[]
                {
                    new Vector3(10.6f, 0.05f, 0f),
                    new Vector3(7.1f, 0.05f, 0f),
                    new Vector3(7.1f, 0.35f, 0f),
                    new Vector3(7.1f, 0.05f, 0f),
                    new Vector3(10.6f, 0.05f, 0f)
                },
                PhoneState = "拿出 2 秒後收起",
                SpecialRules = "Enters from the right, checks a notification, realises the direction is wrong, and leaves"
            },
            new()
            {
                RouteName = "ambient.central-north-wait",
                DisplayName = "Central Plaza Waiter — No Phone",
                SpriteId = "npc-14",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 34f,
                Speed = 0.48f,
                PausePointIndex = 1,
                PauseDuration = 20f,
                PauseFacing = Vector2.up,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(0.75f, -5.5f, 0f),
                    new Vector3(0.75f, 0.75f, 0f),
                    new Vector3(10.6f, 0.75f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Enters from the south, waits at map centre on the approved North idle anchor for 20 seconds, then leaves east"
            },
            new()
            {
                RouteName = "ambient.south-alley-to-west",
                DisplayName = "Alert Walker — Exposed Phone",
                SpriteId = "npc-25-jacket",
                Cue = AmbientNpcCue.AlertPhone,
                SpawnTime = 58f,
                Speed = 0.42f,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(0f, -5.5f, 0f),
                    new Vector3(0f, 0f, 0f),
                    new Vector3(-10.6f, 0f, 0f)
                },
                PhoneState = "露出／保持警覺",
                SpecialRules = "Enters from the south alley and turns west above the performer without crossing the performance space"
            },
            new()
            {
                RouteName = "ambient.upper-plaza-crossing",
                DisplayName = "Upper Plaza Walker — No Phone",
                SpriteId = "npc-12",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 8f,
                Speed = 0.45f,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(-10.6f, 0.25f, 0f),
                    new Vector3(10.6f, 0.25f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "One eastbound crossing using only the existing walk cycle"
            },
            new()
            {
                RouteName = "ambient.right-side-pause",
                DisplayName = "Right-side Visitor — NPC 34",
                SpriteId = "npc-34",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 0.05f,
                Speed = 0.48f,
                Route = new[]
                {
                    new Vector3(8.7f, 0.95f, 0f),
                    new Vector3(7.1f, 0.95f, 0f),
                    new Vector3(7.1f, 0.8f, 0f),
                    new Vector3(0.3f, 0.8f, 0f),
                    new Vector3(0.3f, -5.5f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Begins just outside the right edge as gameplay starts, crosses the upper plaza on its approved walk cycle, then exits through the south alley"
            },
            new()
            {
                RouteName = "ambient.lower-plaza-pause",
                DisplayName = "Lower Plaza Walker — Brief Stop",
                SpriteId = "npc-07",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 48f,
                Speed = 0.4f,
                PausePointIndex = 1,
                PauseDuration = 5f,
                PauseFacing = Vector2.right,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(-10.6f, -2.1f, 0f),
                    new Vector3(-5.6f, -2.1f, 0f),
                    new Vector3(-2.4f, -2.1f, 0f),
                    new Vector3(-0.6f, -2.1f, 0f),
                    new Vector3(-0.6f, -5.5f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Uses only the existing walk and idle states before exiting south"
            },
            new()
            {
                RouteName = "ambient.late-alert-crossing",
                DisplayName = "Late Alert Walker — Exposed Phone",
                SpriteId = "npc-23-jacket",
                Cue = AmbientNpcCue.AlertPhone,
                SpawnTime = 75f,
                Speed = 0.54f,
                UseScene3SpriteActor = true,
                Route = new[]
                {
                    new Vector3(8.7f, 0.1f, 0f),
                    new Vector3(-8.7f, 0.1f, 0f)
                },
                PhoneState = "露出／保持警覺",
                SpecialRules = "Enters from the right at 75 seconds on the lower plaza lane, crosses west without meeting NPC 14, and uses no new action"
            },
            new()
            {
                RouteName = "ambient.late-left-rendezvous",
                DisplayName = "Late Left-side Rendezvous — No Phone",
                SpriteId = "npc-11",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 85f,
                Speed = 0.3f,
                PausePointIndex = 1,
                PauseDuration = 9f,
                PauseFacing = Vector2.right,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(-8.7f, -2.34f, 0f),
                    new Vector3(-5.2f, -2.34f, 0f),
                    new Vector3(-5.2f, -2.2f, 0f),
                    new Vector3(-8.7f, -2.2f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Returns from the left, waits once as if meeting someone, changes lane north, then exits left without patrolling"
            },
            new()
            {
                RouteName = "ambient.late-south-rendezvous",
                DisplayName = "Late South-side Rendezvous — NPC 34",
                SpriteId = "npc-34",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 78f,
                Speed = 0.48f,
                PausePointIndex = 1,
                PauseDuration = 20f,
                PauseFacing = Vector2.up,
                Route = new[]
                {
                    new Vector3(-1.25f, -5.5f, 0f),
                    new Vector3(-1.25f, -2.28f, 0f),
                    new Vector3(-1.25f, -5.5f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Walks fully on-screen from the south at 78 seconds on the west-shifted centre lane, waits once, then returns south"
            },
            new()
            {
                RouteName = "ambient.late-right-cafe-check",
                DisplayName = "Late Right-side Cafe Checker — No Phone",
                SpriteId = "npc-12",
                Cue = AmbientNpcCue.DistractedNoPhone,
                SpawnTime = 96f,
                Speed = 0.4f,
                PausePointIndex = 1,
                PauseDuration = 15f,
                PauseFacing = Vector2.left,
                UseScene3SpriteActor = true,
                ReuseScene1Walking = true,
                Route = new[]
                {
                    new Vector3(8.7f, -1.15f, 0f),
                    new Vector3(7.2f, -1.15f, 0f),
                    new Vector3(7.2f, -0.35f, 0f),
                    new Vector3(8.7f, -0.35f, 0f)
                },
                PhoneState = "無手機",
                SpecialRules = "Checks the right cafe edge, waits once, changes to a north exit lane, then leaves right without repeating an AB patrol"
            }
        };
        private static readonly PrototypeSceneRouteMap SceneRouteMap =
            CreateRouteMap();
        private static readonly InterventionOpportunityId[] Scene2Opportunities =
        {
            InterventionOpportunityId.Scene2LookingAtShopWindow,
            InterventionOpportunityId.Scene2WatchingPerformer,
            InterventionOpportunityId.Scene2TalkingAtCafe
        };

        private enum TargetStage
        {
            Hidden,
            Alert,
            Narrowing,
            Open,
            Recovering,
            Departing
        }

        private enum PhoneStage
        {
            Hidden,
            InHand,
            Exposed,
            Stolen
        }

        private enum FlowState
        {
            Observe,
            Focus,
            Approaching,
            ArrivalPause,
            Stealing,
            Retreating,
            Ended
        }

        private enum AmbientNpcCue
        {
            AlertPhone,
            DistractedNoPhone,
            BriefPhone
        }

        private sealed class AmbientNpcDefinition
        {
            public string RouteName = string.Empty;
            public string DisplayName = string.Empty;
            public string SpriteId = string.Empty;
            public AmbientNpcCue Cue;
            public float SpawnTime;
            public float Speed;
            public Vector3[] Route = Array.Empty<Vector3>();
            public int PausePointIndex = -1;
            public float PauseDuration;
            public Vector2 PauseFacing = Vector2.down;
            public bool UseScene3SpriteActor;
            public bool ReuseScene1Walking;
            public string PhoneState = string.Empty;
            public string SpecialRules = string.Empty;
        }

        private sealed class AmbientNpcSlot
        {
            public AmbientNpcDefinition Definition;
            public TutorialGeometryPerson Person;
            public Scene2SpriteActor Scene2SpriteActor;
            public Scene3SpriteActor Scene3SpriteActor;
        }

        private sealed class TargetSlot
        {
            public int Index;
            public TutorialGeometryPerson Person;
            public Scene2SpriteActor SpriteActor;
            public TargetStage Stage;
            public PhoneStage Phone;
            public Vector2 AttentionDirection;
            public Vector2 TravelDirection;
            public bool Secured;
            public bool Missed;
            public bool IsActive;
        }

        private TutorialGeometryPerson _thief;
        private Scene3SpriteActor _thiefSpriteActor;
        private TutorialGeometryPerson _performer;
        private Scene2SpriteActor _performerSpriteActor;
        private TutorialGeometryPerson _target3CafeFriend;
        private Scene2SpriteActor _target3CafeFriendSpriteActor;
        private readonly List<TutorialGeometryPerson> _civilianDecoys = new();
        private readonly List<AmbientNpcSlot> _ambientNpcs = new();
        private readonly Dictionary<TutorialGeometryPerson, GameObject>
            _npcNameLabels = new();
        private TargetSlot[] _targets;
        private HighStreetScene2HUD _hud;
        private HighStreetScene2Audio _audio;
        private PrototypeTimelineDebugModule _timelineDebug;
        private TargetSlot _selectedTarget;
        private TutorialGeometryPerson _selectedCivilian;
        private TargetSlot _activeTarget;
        private TutorialGeometryPerson _activePerson;
        private FlowState _flow;
        private float _sceneElapsed;
        private float _arrivalElapsed;
        private float _stealElapsed;
        private float _feedbackUntil;
        private int _stars;
        private bool _introActive;
        private bool _debugVisible;
        private bool _endAfterRetreat;
        private bool _cafeSuccessRunLeft;
        private bool _cafeSuccessRunPhaseStarted;
        private bool _npcNamesVisible;
        private bool _cafeFriendSitAudioPlayed;
        private bool _target3SitAudioPlayed;
        private bool _target3PhonePlacedAudioPlayed;
        private bool _cafeStandAudioPlayed;
        private PrototypeMovementAxis _thiefMoveAxis =
            PrototypeMovementAxis.Horizontal;
        private Vector3 _returnAnchor = ThiefStart;
        private Vector3[] _thiefRoute = Array.Empty<Vector3>();
        private int _thiefRouteIndex;
        private Vector3 _attemptApproachStart;
        private Vector3[] _attemptApproachRoute = Array.Empty<Vector3>();
        private Vector3 _cafeSuccessWalkAnchor;
        private Vector3 _cafePhoneAnchorWorld;
        private bool _cafePhoneAnchorValid;
        private Vector3 _cafeAttemptContact;
        private bool _cafeAttemptContactValid;
        private Vector3 _cafeApproachStart;
        private Vector3 _cafeAttemptEntry;
        private Vector3[] _cafeApproachRoute = Array.Empty<Vector3>();
        private int _cafeLastReachedApproachIndex = -1;

        public void Initialize(Transform root, HighStreetScene2Audio audio)
        {
            _audio = audio;
            BuildPeople(root);

            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root, false);
            _hud = canvas.gameObject.AddComponent<HighStreetScene2HUD>();
            _hud.Initialize(
                canvas,
                Send,
                CancelSelection,
                Abort,
                RestartWithAudio,
                NextJob,
                StartScene);
            _timelineDebug =
                canvas.gameObject.AddComponent<PrototypeTimelineDebugModule>();
            _timelineDebug.Initialize(
                canvas,
                SceneDuration,
                SeekToTime,
                SetDebugPlaybackSpeed);

            Restart();
        }

        private void BuildPeople(Transform root)
        {
            var target1 = CreatePerson(
                root,
                "Target 1 — Shop Window",
                "TARGET 1",
                Target1Entry,
                new Color(0.2f, 0.72f, 0.9f, 1f),
                true,
                true);
            var target2 = CreatePerson(
                root,
                "Target 2 — Street Performer",
                "TARGET 2",
                Target2Entry,
                new Color(0.72f, 0.42f, 0.94f, 1f),
                true,
                true);
            ConfigurePhoneSprite(
                target1,
                PrototypePhoneContext.PocketSideHighContrastV4,
                PocketPhoneHeight,
                PocketPhoneLocal,
                36);
            ConfigurePhoneSprite(
                target2,
                PrototypePhoneContext.HalfExposedHighContrastV3,
                PocketPhoneHeight,
                PocketPhoneLocal,
                36);
            var target3 = CreatePerson(
                root,
                "Target 3 — Cafe Table",
                "TARGET 3",
                CafeTargetEntry,
                new Color(0.96f, 0.55f, 0.2f, 1f),
                true,
                true);
            ConfigurePhoneSprite(
                target3,
                Scene2SpriteActor.Npc24TablePhoneContext,
                TabletopPhoneSourceHeight,
                CafeTablePhoneLocal,
                CafePhoneSortingOrder);
            target3.SetPhoneSpriteLocalRotation(-90f);
            ConfigureCafeTablePhoneFocusProxy(target3, 2);
            target1.SetFocusCardSide(PrototypeFocusCardSide.North);
            target3.SetFocusCardSide(PrototypeFocusCardSide.West);

            var target1SpriteActor = ConfigureScene2Sprite(
                target1,
                "target-backpack-04",
                true);
            var target2SpriteActor = ConfigureScene2Sprite(
                target2,
                "target-totebag-08");
            var target3SpriteActor = ConfigureScene2Sprite(
                target3,
                "npc-24");

            _targets = new[]
            {
                new TargetSlot
                {
                    Index = 0,
                    Person = target1,
                    SpriteActor = target1SpriteActor,
                    TravelDirection = Vector2.right,
                    AttentionDirection = Vector2.up
                },
                new TargetSlot
                {
                    Index = 1,
                    Person = target2,
                    SpriteActor = target2SpriteActor,
                    TravelDirection = Vector2.left,
                    AttentionDirection = Vector2.down
                },
                new TargetSlot
                {
                    Index = 2,
                    Person = target3,
                    SpriteActor = target3SpriteActor,
                    TravelDirection = Vector2.right,
                    AttentionDirection = Vector2.down
                }
            };

            _thief = CreatePerson(
                root,
                "Crew Thief",
                string.Empty,
                ThiefStart,
                new Color(0.94f, 0.25f, 0.27f, 1f),
                false,
                false);
            _thiefSpriteActor =
                _thief.gameObject.AddComponent<Scene3SpriteActor>();
            _thiefSpriteActor.InitializeThief03(_thief, false);
            _thief.SetCrewRoleAboveVisibleSprite(
                PrototypeCrewRole.Operative);
            _thief.EnsureClickCollider();
            _thief.SetGeometryPhoneVisualsVisible(false);
            CreateNpcNameLabel(_thief, "thief-03");

            _performer = CreatePerson(
                root,
                "Street Performer",
                string.Empty,
                PerformerPosition,
                new Color(0.18f, 0.62f, 0.48f, 1f),
                false,
                true);
            _performerSpriteActor =
                _performer.gameObject.AddComponent<Scene2SpriteActor>();
            _performerSpriteActor.InitializePerformer(_performer, false);
            CreateNpcNameLabel(_performer, "street-performer-01");
            _civilianDecoys.Add(_performer);
            _performer.SetFacing(Vector2.down, true);
            _performer.SetGreeting(true);
            _performer.SetActionLabel("PLAYING MUSIC  ♪");

            CreateCafeTables(root);
            _target3CafeFriend = CreatePerson(
                root,
                "Target 3 Cafe Conversation Partner",
                string.Empty,
                CafeFriendEntry,
                new Color(0.38f, 0.66f, 0.86f, 1f),
                false,
                true);
            _target3CafeFriend.ClearActionLabel();
            _target3CafeFriendSpriteActor = ConfigureScene2Sprite(
                _target3CafeFriend,
                "npc-27");
            _target3CafeFriend.gameObject.SetActive(false);
            _civilianDecoys.Add(_target3CafeFriend);

            BuildAmbientNpcs(root);
        }

        private void BuildAmbientNpcs(Transform root)
        {
            var colors = new[]
            {
                new Color(0.28f, 0.66f, 0.84f, 1f),
                new Color(0.42f, 0.72f, 0.48f, 1f),
                new Color(0.9f, 0.58f, 0.24f, 1f),
                new Color(0.58f, 0.48f, 0.82f, 1f),
                new Color(0.82f, 0.45f, 0.56f, 1f)
            };

            for (var index = 0; index < AmbientNpcDefinitions.Length; index++)
            {
                var definition = AmbientNpcDefinitions[index];
                var person = CreatePerson(
                    root,
                    definition.DisplayName,
                    string.Empty,
                    definition.Route[0],
                    colors[index % colors.Length],
                    false,
                    true);
                var slot = new AmbientNpcSlot
                {
                    Definition = definition,
                    Person = person
                };

                if (definition.UseScene3SpriteActor)
                {
                    person.gameObject.name += $"  [{definition.SpriteId}]";
                    slot.Scene3SpriteActor =
                        person.gameObject.AddComponent<Scene3SpriteActor>();
                    slot.Scene3SpriteActor.Initialize(
                        person,
                        definition.SpriteId,
                        definition.ReuseScene1Walking,
                        false,
                        false,
                        false);
                    CreateNpcNameLabel(person, definition.SpriteId);
                }
                else
                {
                    slot.Scene2SpriteActor = ConfigureScene2Sprite(
                        person,
                        definition.SpriteId);
                }

                person.ClearActionLabel();
                person.gameObject.SetActive(false);
                _ambientNpcs.Add(slot);
                _civilianDecoys.Add(person);
            }
        }

        private static void CreateCafeTables(Transform root)
        {
            for (var index = 0; index < CafeTableCenters.Length; index++)
            {
                CreateCafeTableSetting(
                    root,
                    index == 0
                        ? "Target 3 Outdoor Cafe Table 1"
                        : $"Empty Outdoor Cafe Table {index + 1}",
                    CafeTableCenters[index],
                    index == 0);
            }
        }

        private static void CreateCafeTableSetting(
            Transform root,
            string name,
            Vector3 center,
            bool alignWithCafeActors)
        {
            var setting = new GameObject(name);
            setting.transform.SetParent(root, false);
            setting.transform.position = center;

            const float alignedBottom = -0.32f;
            var targetChairX = -CafeChairOffset +
                (alignWithCafeActors ? CafeSeatShiftPixels * RuntimePixelWorld : 0f);
            var friendChairX = CafeChairOffset -
                (alignWithCafeActors ? CafeSeatShiftPixels * RuntimePixelWorld : 0f);
            CreateCafeProp(
                setting.transform,
                "Target Chair",
                "Prototype/Art/Scene2Props/cafe-chair-east-v2",
                new Vector3(targetChairX, alignedBottom, 0f),
                0.95f,
                19f / 109f,
                -10);
            CreateCafeProp(
                setting.transform,
                "Friend Chair",
                "Prototype/Art/Scene2Props/cafe-chair-west-v2",
                new Vector3(friendChairX, alignedBottom, 0f),
                0.95f,
                19f / 109f,
                -10);
            CreateCafeProp(
                setting.transform,
                "Cafe Square Table",
                "Prototype/Art/Scene2Props/cafe-square-table-v2",
                new Vector3(0f, alignedBottom, 0f),
                1.04f,
                32f / 126f,
                CafeTableSortingOrder);
        }

        private static void CreateCafeProp(
            Transform parent,
            string name,
            string resourcePath,
            Vector3 localPosition,
            float targetCanvasHeight,
            float pivotY,
            int sortingOrder)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[HighStreetScene2] Missing cafe prop {resourcePath}.");
                return;
            }

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, pivotY),
                100f);
            sprite.name = name;
            var prop = new GameObject(name);
            prop.transform.SetParent(parent, false);
            prop.transform.localPosition = localPosition;
            var renderer = prop.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            var canvasHeight = Mathf.Max(0.01f, sprite.bounds.size.y);
            prop.transform.localScale = Vector3.one *
                (targetCanvasHeight / canvasHeight);
        }

        private static TutorialGeometryPerson CreatePerson(
            Transform root,
            string name,
            string role,
            Vector3 position,
            Color color,
            bool showAwareness,
            bool selectable)
        {
            var personObject = new GameObject(name);
            personObject.transform.SetParent(root, false);
            personObject.transform.position = position;
            personObject.transform.localScale = Vector3.one * PersonScale;
            var person = personObject.AddComponent<TutorialGeometryPerson>();
            person.Initialize(role, color, showAwareness, selectable);
            person.SetWorldLabelsVisible(false);
            return person;
        }

        private Scene2SpriteActor ConfigureScene2Sprite(
            TutorialGeometryPerson person,
            string spriteId,
            bool mirrorEastFromWest = false)
        {
            person.gameObject.name += $"  [{spriteId}]";
            var actor = person.gameObject.AddComponent<Scene2SpriteActor>();
            actor.Initialize(person, spriteId, mirrorEastFromWest, false);
            CreateNpcNameLabel(person, spriteId);
            return actor;
        }

        private void CreateNpcNameLabel(
            TutorialGeometryPerson person,
            string spriteId)
        {
            var label = TutorialGeometryFactory.Label(
                "NPC Sprite Name",
                person.transform,
                new Vector3(0f, NpcNameLabelY, 0f),
                spriteId,
                new Color(0.22f, 0.95f, 1f, 1f),
                0.115f,
                90);
            TutorialGeometryFactory.Quad(
                "NPC Sprite Name Background",
                label.transform,
                Vector3.zero,
                new Vector2(1.65f, 0.38f),
                new Color(0.015f, 0.035f, 0.045f, 0.86f),
                89);
            label.gameObject.SetActive(_npcNamesVisible);
            _npcNameLabels[person] = label.gameObject;
        }

        private void SetNpcNamesVisible(bool visible)
        {
            _npcNamesVisible = visible;
            foreach (var label in _npcNameLabels.Values)
            {
                if (label != null)
                {
                    label.SetActive(visible);
                }
            }
        }

        private static void ConfigurePhoneSprite(
            TutorialGeometryPerson person,
            PrototypePhoneContext context,
            float height,
            Vector3 localPosition,
            int sortingOrder)
        {
            var assets = PrototypePhoneAssetCatalog.Load(context);
            if (!assets.IsValid)
            {
                return;
            }

            person.ConfigurePhoneSprite(
                assets.Phone,
                assets.Highlight,
                height,
                localPosition,
                sortingOrder);
        }

        internal static bool ShouldInstallCafePhoneFocusProxy(int targetIndex) =>
            targetIndex == 2;

        private static void ConfigureCafeTablePhoneFocusProxy(
            TutorialGeometryPerson person,
            int targetIndex)
        {
            if (!ShouldInstallCafePhoneFocusProxy(targetIndex))
            {
                return;
            }

            var phone = FindDescendant(
                person.transform,
                "Accessible Phone Sprite");
            if (phone == null)
            {
                return;
            }

            var collider = phone.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = phone.gameObject.AddComponent<BoxCollider2D>();
            }
            collider.isTrigger = true;

            // The handset is rotated flat by 90 degrees, so its local axes
            // are swapped relative to the desired screen-aligned hit area.
            var scale = phone.lossyScale;
            collider.size = new Vector2(
                CafePhoneFocusWorldSize.y /
                Mathf.Max(0.001f, Mathf.Abs(scale.x)),
                CafePhoneFocusWorldSize.x /
                Mathf.Max(0.001f, Mathf.Abs(scale.y)));
        }

        private void Restart()
        {
            _timelineDebug?.SetPlaybackSpeed(1f);
            ResetState(true);
        }

        private void RestartWithAudio()
        {
            _audio?.PlayRestart();
            Restart();
        }

        private void ResetState(bool showIntro)
        {
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.ResetForGameplay();
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene2HighStreet);
            _sceneElapsed = 0f;
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _feedbackUntil = 0f;
            _stars = 0;
            _endAfterRetreat = false;
            _cafeSuccessRunLeft = false;
            _cafeSuccessRunPhaseStarted = false;
            _cafeFriendSitAudioPlayed = false;
            _target3SitAudioPlayed = false;
            _target3PhonePlacedAudioPlayed = false;
            _cafeStandAudioPlayed = false;
            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _hud.SetActionTarget(null);
            _returnAnchor = ThiefStart;
            _thiefMoveAxis = PrototypeMovementAxis.Horizontal;
            ClearThiefRoute();
            ClearAttemptApproachRoute();
            ClearCafeAttemptRoute();

            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.up, true);
            _thiefSpriteActor?.SetMotion(Vector2.up, false, true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetAngry(false);
            _thief.SetActionLabel("SAFE POSITION");

            foreach (var target in _targets)
            {
                target.Stage = TargetStage.Hidden;
                target.Phone = PhoneStage.Hidden;
                target.Secured = false;
                target.Missed = false;
                target.IsActive = false;
                target.Person.gameObject.SetActive(false);
                target.Person.SetSelected(false);
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAttention(false, target.AttentionDirection, true);
                target.Person.SetAwarenessVisible(false);
                target.Person.transform.localScale = Vector3.one * PersonScale;
                SeedTargetPosition(target, 0f);
            }
            ResetCafePhoneToTable();

            foreach (var civilian in _civilianDecoys)
            {
                civilian.SetSelected(false);
                civilian.SetPhoneExposed(false);
                civilian.SetCarryingPhone(false);
                civilian.SetAttention(false, Vector2.up, true);
                civilian.SetAwarenessVisible(false);
            }

            _performer.gameObject.SetActive(false);
            _performer.transform.position = PerformerEntry;
            _performerSpriteActor?.SetPerformerWalking(true);
            _performer.SetGreeting(false);
            _performer.SetActionLabel("WALKING TO PERFORMANCE SPOT / NO PHONE");
            _target3CafeFriend.gameObject.SetActive(false);
            _target3CafeFriend.transform.position = CafeFriendEntry;
            _target3CafeFriend.transform.localScale = Vector3.one * PersonScale;
            _target3CafeFriend.SetTalking(false, Vector2.left);
            ResetAmbientNpcs();
            SetNpcNamesVisible(false);

            SetFlow(FlowState.Observe);
            _hud.SetClock(SceneDuration);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            _timelineDebug.SetTime(0f);
            _hud.HideSummary();
            _hud.HideJobReport();
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateSceneAudioTimeline(false);
            ApplyWorldDepthSorting();
            UpdateTracker();

            _introActive = showIntro;
            _hud.SetIntroVisible(showIntro);
            Time.timeScale = showIntro
                ? 0f
                : _timelineDebug?.PlaybackSpeed ?? 1f;
        }

        private void StartScene()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.PlayStart();
            _thief.PulseCrewMarker();
            SetFlow(FlowState.Observe);
        }

        private void NextJob()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Scene3BusStop");
        }

        private void SeekToTime(float seconds)
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene2HighStreet);
            Time.timeScale = _timelineDebug?.PlaybackSpeed ?? 1f;
            _audio?.ResetForGameplay();
            _sceneElapsed = Mathf.Clamp(seconds, 0f, SceneDuration);
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _feedbackUntil = 0f;
            _stars = 0;
            _endAfterRetreat = false;
            _cafeSuccessRunLeft = false;
            _cafeSuccessRunPhaseStarted = false;

            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }

            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _hud.SetActionTarget(null);
            _returnAnchor = ThiefStart;
            _thiefMoveAxis = PrototypeMovementAxis.Horizontal;
            ClearThiefRoute();
            ClearAttemptApproachRoute();
            _thief.gameObject.SetActive(true);
            _thief.transform.position = ThiefStart;
            _thief.SetFacing(Vector2.up, true);
            _thiefSpriteActor?.SetMotion(Vector2.up, false, true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _thief.SetAngry(false);
            _thief.SetActionLabel("DEBUG HOLD POSITION");

            foreach (var target in _targets)
            {
                target.Stage = TargetStage.Hidden;
                target.Phone = PhoneStage.Hidden;
                target.Secured = false;
                target.Missed = false;
                target.IsActive = false;
                target.Person.gameObject.SetActive(false);
                target.Person.SetSelected(false);
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetReaching(false);
                target.Person.SetAngry(false);
                target.Person.SetAwarenessVisible(false);
                target.Person.transform.localScale = Vector3.one * PersonScale;
                SeedTargetPosition(target, _sceneElapsed);
            }
            ResetCafePhoneToTable();

            _target3CafeFriend.gameObject.SetActive(false);
            _target3CafeFriend.transform.position = CafeFriendEntry;
            _target3CafeFriend.transform.localScale = Vector3.one * PersonScale;
            _target3CafeFriend.SetTalking(false, Vector2.left);

            _performer.transform.position = PerformerEntry;
            _performerSpriteActor?.SetPerformerWalking(true);
            ResetAmbientNpcs();

            SetFlow(FlowState.Observe);
            _hud.SetStars(0);
            _hud.SetStealProgress(0f);
            _hud.HideSummary();
            _hud.HideJobReport();
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateSceneAudioTimeline(false);
            ApplyWorldDepthSorting();
            UpdateTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);
            ShowFeedback(
                $"DEBUG SEEK  {Mathf.FloorToInt(_sceneElapsed) / 60:00}:" +
                $"{Mathf.FloorToInt(_sceneElapsed) % 60:00}",
                new Color(0.45f, 0.9f, 0.84f, 1f),
                2f);
        }

        private void ResetAmbientNpcs()
        {
            foreach (var slot in _ambientNpcs)
            {
                var definition = slot.Definition;
                slot.Person.gameObject.SetActive(false);
                slot.Person.transform.position = definition.Route[0];
                slot.Person.transform.localScale = Vector3.one * PersonScale;
                slot.Person.SetSelected(false);
                slot.Person.SetPhoneExposed(false);
                slot.Person.SetCarryingPhone(false);
                slot.Person.SetAttention(false, Vector2.down, true);
                slot.Person.SetAwarenessVisible(false);
                slot.Person.ClearActionLabel();

                var initialDirection = PrototypeCardinalMovement.DirectionAlongPath(
                    definition.Route,
                    0f,
                    Vector2.down);
                slot.Scene2SpriteActor?.SetMotion(
                    initialDirection,
                    false,
                    true);
                slot.Scene3SpriteActor?.SetMotion(
                    initialDirection,
                    false,
                    true);
            }
        }

        private static void SeedTargetPosition(TargetSlot target, float time)
        {
            var previousTime = Mathf.Max(0f, time - 1f / 60f);
            target.Person.transform.position = target.Index switch
            {
                0 => EvaluateTarget1Position(
                    Mathf.Max(Target1AppearTime, previousTime)),
                1 => EvaluateTarget2Position(
                    Mathf.Max(Target2SpawnTime, previousTime)),
                _ => EvaluateTarget3Position(
                    Mathf.Max(Target3SpawnTime, previousTime))
            };
            target.TravelDirection = target.Index switch
            {
                0 => Vector2.right,
                1 => Vector2.left,
                _ => Vector2.left
            };
        }

        private void Update()
        {
            UpdateKeyboardShortcuts();
            if (_introActive || _flow == FlowState.Ended)
            {
                return;
            }

            _sceneElapsed = Mathf.Min(SceneDuration, _sceneElapsed + Time.deltaTime);
            UpdateTimeline();
            UpdateBackgroundLife();
            UpdateSceneAudioTimeline(true);
            ApplyWorldDepthSorting();
            if (_selectedCivilian != null && !_selectedCivilian.gameObject.activeInHierarchy &&
                (_flow == FlowState.Observe || _flow == FlowState.Focus))
            {
                CancelSelection();
            }
            UpdateAttempt();
            UpdateTracker();
            _hud.SetClock(SceneDuration - _sceneElapsed);
            _timelineDebug.SetTime(_sceneElapsed);

            if (_feedbackUntil > 0f && _sceneElapsed >= _feedbackUntil)
            {
                _feedbackUntil = 0f;
                _hud.SetFeedback(string.Empty, Color.white);
            }

            if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                Mouse.current != null)
            {
                UpdateSelectionInput();
            }

            if (_sceneElapsed >= SceneDuration)
            {
                if (_flow == FlowState.Approaching ||
                    _flow == FlowState.ArrivalPause ||
                    _flow == FlowState.Stealing)
                {
                    _endAfterRetreat = true;
                    Abort();
                }
                else if (_flow != FlowState.Retreating)
                {
                    EndScene();
                }
            }
        }

        private void UpdateKeyboardShortcuts()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                _debugVisible = !_debugVisible;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartWithAudio();
            }

            if (Keyboard.current.oKey.wasPressedThisFrame)
            {
                SetNpcNamesVisible(!_npcNamesVisible);
            }

            var shiftHeld = Keyboard.current.leftShiftKey.isPressed ||
                            Keyboard.current.rightShiftKey.isPressed;
            if (shiftHeld && Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SeekToTime(15f);
                return;
            }
            if (shiftHeld && Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SeekToTime(52f);
                return;
            }
            if (shiftHeld && Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                SeekToTime(Target3OpenTime);
                return;
            }
            if (Keyboard.current.f5Key.wasPressedThisFrame)
            {
                SeekToTime(15f);
                return;
            }
            if (Keyboard.current.f6Key.wasPressedThisFrame)
            {
                SeekToTime(52f);
                return;
            }
            if (Keyboard.current.f7Key.wasPressedThisFrame ||
                Keyboard.current.f8Key.wasPressedThisFrame)
            {
                SeekToTime(Target3OpenTime);
                return;
            }

            if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                SelectTargetByIndex(0);
            }
            else if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                     Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                SelectTargetByIndex(1);
            }
            else if ((_flow == FlowState.Observe || _flow == FlowState.Focus) &&
                     Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                SelectTargetByIndex(2);
            }

            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Send();
            }

            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                Abort();
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (IsAttemptInProgress())
                {
                    Abort();
                }
                else
                {
                    CancelSelection();
                }
            }
        }

        private void SetDebugPlaybackSpeed(float speed)
        {
            Time.timeScale = speed;
        }

        private void SelectTargetByIndex(int index)
        {
            if (index < 0 || index >= _targets.Length)
            {
                return;
            }

            var target = _targets[index];
            if (target.IsActive && !target.Secured && !target.Missed)
            {
                SelectTarget(target);
            }
        }

        private void UpdateTimeline()
        {
            UpdateTarget1();
            UpdateTarget2();
            UpdateTarget3();

            foreach (var target in _targets)
            {
                ApplyTargetVisuals(target);
            }

            if (_selectedTarget != null &&
                (!_selectedTarget.IsActive || _selectedTarget.Secured || _selectedTarget.Missed) &&
                !IsAttemptInProgress())
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
                _selectedTarget = null;
                SetFlow(FlowState.Observe);
            }
        }

        private void UpdateTarget1()
        {
            var target = _targets[0];
            target.IsActive = _sceneElapsed >= Target1AppearTime &&
                              _sceneElapsed < Target1ExitTime;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= Target1ExitTime && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            target.Person.transform.position = EvaluateTarget1Position(_sceneElapsed);
            target.TravelDirection = EvaluateTarget1TravelDirection(_sceneElapsed);
            target.Phone = target.Secured ? PhoneStage.Stolen : PhoneStage.Exposed;

            var firstWindowShopping =
                _sceneElapsed >= Target1WindowArrivalTime &&
                _sceneElapsed < Target1FirstWindowEndTime;
            var secondWindowShopping =
                _sceneElapsed >= Target1NormalWalkEndTime &&
                _sceneElapsed < Target1CloseTime;

            if (_sceneElapsed < Target1WindowArrivalTime)
            {
                target.Stage = TargetStage.Alert;
                target.AttentionDirection = target.TravelDirection;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("PHONE EXPOSED / WALKING");
            }
            else if (_sceneElapsed < Target1OpenTime)
            {
                target.Stage = TargetStage.Narrowing;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("SLOWS TO STUDY SHOP WINDOWS");
            }
            else if (_sceneElapsed < Target1FirstWindowEndTime)
            {
                target.Stage = TargetStage.Open;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel(
                    "SLOW WALK / DISTRACTED BY SHOP WINDOWS");
            }
            else if (_sceneElapsed < Target1NormalWalkEndTime)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("NORMAL WALK / CHECKING THE STREET");
            }
            else if (_sceneElapsed < Target1SecondOpenTime)
            {
                target.Stage = TargetStage.Narrowing;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("WINDOW SHOPPING AGAIN");
            }
            else if (_sceneElapsed < Target1CloseTime)
            {
                target.Stage = TargetStage.Open;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel(
                    "SLOW WALK / DISTRACTED BY SHOP WINDOWS");
            }
            else if (_sceneElapsed < Target1AlertTime)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("LOOKING FORWARD AGAIN");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }

            if (firstWindowShopping || secondWindowShopping)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "walking-looking",
                    Vector2.right,
                    "Loop",
                    true);
            }
            else
            {
                target.SpriteActor?.SetMotion(target.TravelDirection, true);
            }
        }

        private static Vector3 EvaluateTarget1Position(float time)
        {
            if (time < Target1TurnUpTime)
            {
                return Vector3.Lerp(
                    Target1Entry,
                    Target1Turn,
                    Mathf.InverseLerp(
                        Target1AppearTime,
                        Target1TurnUpTime,
                        time));
            }

            if (time < Target1WindowArrivalTime)
            {
                return Vector3.Lerp(
                    Target1Turn,
                    Target1Window,
                    Mathf.InverseLerp(
                        Target1TurnUpTime,
                        Target1WindowArrivalTime,
                        time));
            }

            if (time < Target1FirstWindowEndTime)
            {
                return Vector3.Lerp(
                    Target1Window,
                    Target1FirstWindowEnd,
                    Mathf.InverseLerp(
                        Target1WindowArrivalTime,
                        Target1FirstWindowEndTime,
                        time));
            }

            if (time < Target1NormalWalkEndTime)
            {
                return Vector3.Lerp(
                    Target1FirstWindowEnd,
                    Target1SecondWindowStart,
                    Mathf.InverseLerp(
                        Target1FirstWindowEndTime,
                        Target1NormalWalkEndTime,
                        time));
            }

            if (time < Target1CloseTime)
            {
                return Vector3.Lerp(
                    Target1SecondWindowStart,
                    Target1SecondWindowEnd,
                    Mathf.InverseLerp(
                        Target1NormalWalkEndTime,
                        Target1CloseTime,
                        time));
            }

            return Vector3.Lerp(
                Target1SecondWindowEnd,
                Target1Exit,
                Mathf.InverseLerp(
                    Target1CloseTime,
                    Target1ExitTime,
                    time));
        }

        private static Vector2 EvaluateTarget1TravelDirection(float time)
        {
            if (time >= Target1TurnUpTime &&
                time < Target1WindowArrivalTime)
            {
                return Vector2.up;
            }

            return Vector2.right;
        }

        private void UpdateTarget2()
        {
            var target = _targets[1];
            target.IsActive = _sceneElapsed >= Target2SpawnTime &&
                              _sceneElapsed < Target2ExitTime;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= Target2ExitTime && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            var previousPosition = target.Person.transform.position;
            target.Person.transform.position = EvaluateTarget2Position(_sceneElapsed);
            UpdateTravelDirection(target, previousPosition);

            var performerDirection = (Vector2)(PerformerPosition - target.Person.transform.position);
            if (performerDirection.sqrMagnitude <= 0.001f)
            {
                performerDirection = Vector2.down;
            }
            target.AttentionDirection = performerDirection.normalized;

            target.Phone = target.Secured
                ? PhoneStage.Stolen
                : PhoneStage.Exposed;

            if (_sceneElapsed < Target2NoticeTime)
            {
                target.Stage = TargetStage.Alert;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("PHONE EXPOSED / WALKING");
            }
            else if (_sceneElapsed < Target2NoticeEndTime)
            {
                target.Stage = TargetStage.Narrowing;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("SLOWS AS THEY NOTICE THE PERFORMER");
            }
            else if (_sceneElapsed < Target2DanceArrivalTime)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel(
                    "HAPPY SLOW WALK / PHONE EXPOSED / WATCHING");
            }
            else if (_sceneElapsed < Target2DanceEndTime)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("DANCING / WATCHING THE PERFORMER");
            }
            else if (_sceneElapsed < Target2NormalWalkTime)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel(
                    "HAPPY SLOW WALK / PHONE EXPOSED / STILL WATCHING");
            }
            else if (_sceneElapsed < Target2AlertTime)
            {
                target.Stage = TargetStage.Recovering;
                target.AttentionDirection = Vector2.left;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("LOOKING FORWARD AGAIN");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.AttentionDirection = Vector2.left;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("ALERT / LEAVING");
            }

            if (_sceneElapsed < Target2NoticeTime ||
                _sceneElapsed >= Target2NormalWalkTime)
            {
                target.SpriteActor?.SetMotion(Vector2.left, true);
            }
            else if (_sceneElapsed < Target2NoticeEndTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "walking-notice",
                    Vector2.left,
                    "Turn",
                    false,
                    false,
                    false,
                    true);
            }
            else if (_sceneElapsed < Target2DanceArrivalTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "walking-happy",
                    Vector2.left,
                    "Loop",
                    true,
                    false,
                    false,
                    true);
            }
            else if (_sceneElapsed < Target2DanceEndTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "dance",
                    target.Person.Facing,
                    "Loop",
                    true,
                    false,
                    false,
                    true,
                    Vector2.down);
            }
            else
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "walking-happy",
                    Vector2.left,
                    "Loop",
                    true,
                    false,
                    false,
                    true);
            }
        }

        private static void UpdateTravelDirection(
            TargetSlot target,
            Vector3 previousPosition)
        {
            var travel = target.Person.transform.position - previousPosition;
            if (travel.sqrMagnitude > 0.0001f)
            {
                target.TravelDirection = travel.normalized;
            }
        }

        private static void ApplyTargetFacing(
            TargetSlot target,
            DistractionMovementPolicy movementPolicy)
        {
            target.Person.SetFacing(NpcOrientationPolicy.ResolveFacing(
                movementPolicy,
                target.TravelDirection,
                target.AttentionDirection,
                target.Person.Facing));
        }

        private static Vector3 EvaluateTarget2Position(float time)
        {
            if (time < Target2NoticeTime)
            {
                return Vector3.Lerp(
                    Target2Entry,
                    Target2NoticeStart,
                    Mathf.InverseLerp(
                        Target2SpawnTime,
                        Target2NoticeTime,
                        time));
            }

            if (time < Target2NoticeEndTime)
            {
                return Vector3.Lerp(
                    Target2NoticeStart,
                    Target2NoticeEnd,
                    Mathf.InverseLerp(
                        Target2NoticeTime,
                        Target2NoticeEndTime,
                        time));
            }

            if (time < Target2DanceArrivalTime)
            {
                return Vector3.Lerp(
                    Target2NoticeEnd,
                    Target2DanceAnchor,
                    Mathf.InverseLerp(
                        Target2NoticeEndTime,
                        Target2DanceArrivalTime,
                        time));
            }

            if (time < Target2DanceEndTime)
            {
                return Target2DanceAnchor;
            }

            if (time < Target2NormalWalkTime)
            {
                return Vector3.Lerp(
                    Target2DanceAnchor,
                    Target2HappyEnd,
                    Mathf.InverseLerp(
                        Target2DanceEndTime,
                        Target2NormalWalkTime,
                        time));
            }

            return Vector3.Lerp(
                Target2HappyEnd,
                Target2Exit,
                Mathf.InverseLerp(
                    Target2NormalWalkTime,
                    Target2ExitTime,
                    time));
        }

        private void UpdateTarget3()
        {
            var target = _targets[2];
            target.IsActive = _sceneElapsed >= Target3SpawnTime &&
                              _sceneElapsed < Target3ExitTime;
            target.Person.gameObject.SetActive(target.IsActive);
            if (!target.IsActive)
            {
                if (_sceneElapsed >= Target3ExitTime && !target.Secured)
                {
                    target.Missed = true;
                }
                return;
            }

            target.Person.transform.position = EvaluateTarget3Position(_sceneElapsed);
            target.TravelDirection = EvaluateTarget3TravelDirection(_sceneElapsed);
            // Runtime frames share the same 160 px canvas and foot anchor.
            // Keeping one world scale avoids the old stand/sit size jump.
            target.Person.transform.localScale = Vector3.one * PersonScale;
            target.AttentionDirection = (CafeFriendSeat - CafeTargetSeat).normalized;
            target.Phone = target.Secured
                ? PhoneStage.Stolen
                : (_sceneElapsed >= Target3SitEndTime &&
                   _sceneElapsed < Target3AlertTime
                    ? PhoneStage.Exposed
                    : PhoneStage.Hidden);
            target.Person.SetAngry(false);

            if (_sceneElapsed < Target3SitTime)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetTalking(false, Vector2.left);
                target.AttentionDirection = target.TravelDirection;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("WALKING TO CAFE TABLE");
            }
            else if (_sceneElapsed < Target3SitEndTime)
            {
                target.Stage = TargetStage.Narrowing;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetActionLabel("TAKING A SEAT");
            }
            else if (_sceneElapsed < Target3OpenTime)
            {
                target.Stage = TargetStage.Narrowing;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetTalking(true, target.AttentionDirection);
                target.Person.SetActionLabel("PLACING PHONE ON TABLE / CHATTING");
            }
            else if (IsCafeConversationReactionActive())
            {
                target.Stage = TargetStage.Open;
                target.AttentionDirection =
                    (_thief.transform.position - target.Person.transform.position)
                    .normalized;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetTalking(false, target.AttentionDirection);
                target.Person.SetActionLabel(
                    "LISTENING TO THIEF / PHONE ON TABLE");
            }
            else if (target.Secured &&
                     _sceneElapsed < Target3StandAnimationTime)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetTalking(true, target.AttentionDirection);
                target.Person.SetActionLabel(
                    "CHATTING / CONTINUING AUTHORED BEHAVIOUR");
            }
            else if (_sceneElapsed < Target3CloseTime)
            {
                target.Stage = TargetStage.Open;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetTalking(true, target.AttentionDirection);
                target.Person.SetActionLabel("DISTRACTED BY CONVERSATION / PHONE ON TABLE");
            }
            else if (_sceneElapsed < Target3StandAnimationTime)
            {
                target.Stage = TargetStage.Recovering;
                target.Person.SetTalking(false, target.AttentionDirection);
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("CONVERSATION PAUSES / PHONE STILL ON TABLE");
            }
            else if (_sceneElapsed < Target3StandTime)
            {
                target.Stage = TargetStage.Alert;
                target.Person.SetTalking(false, target.AttentionDirection);
                target.AttentionDirection = Vector2.right;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.StopAndFaceFocus);
                target.Person.SetActionLabel("PICKED UP PHONE / STANDING");
            }
            else
            {
                target.Stage = TargetStage.Departing;
                target.Person.SetTalking(false, Vector2.right);
                target.AttentionDirection = target.TravelDirection;
                ApplyTargetFacing(
                    target,
                    DistractionMovementPolicy.ContinueAndFaceTravel);
                target.Person.SetActionLabel("LEAVING CAFE");
            }

            if (_sceneElapsed < Target3SitTime)
            {
                target.SpriteActor?.SetMotion(target.TravelDirection, true);
            }
            else if (_sceneElapsed < Target3SitEndTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "take-a-seat",
                    Vector2.right,
                    "Action",
                    false);
            }
            else if (_sceneElapsed < Target3OpenTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "seated-place-on-table",
                    Vector2.right,
                    "Action",
                    false,
                    targetCanvasHeight: Npc24SeatedCanvasHeight);
            }
            else if (IsCafeConversationReactionActive())
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "seated-turn-to-thief",
                    Vector2.right,
                    "Action",
                    false,
                    preservePersonFacing: true,
                    authoredFacing: Vector2.right,
                    targetCanvasHeight: Npc24SeatedCanvasHeight,
                    framesPerSecond: 8f);
            }
            else if (target.Secured &&
                     _sceneElapsed < Target3StandAnimationTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "seated-talk",
                    Vector2.right,
                    "Loop",
                    true,
                    targetCanvasHeight: Npc24SeatedCanvasHeight);
            }
            else if (_sceneElapsed < Target3CloseTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "seated-talk",
                    Vector2.right,
                    "Loop",
                    true,
                    targetCanvasHeight: Npc24SeatedCanvasHeight);
            }
            else if (_sceneElapsed < Target3StandAnimationTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "wait-and-block",
                    Vector2.right,
                    "Loop",
                    true,
                    targetCanvasHeight: Npc24SeatedCanvasHeight);
            }
            else if (_sceneElapsed < Target3StandTime)
            {
                target.SpriteActor?.PlayRuntimeAction(
                    "take-a-seat",
                    Vector2.right,
                    "Action",
                    false,
                    false,
                    true);
            }
            else
            {
                target.SpriteActor?.SetMotion(target.TravelDirection, true);
            }
        }

        private static Vector3 EvaluateTarget3Position(float time)
        {
            if (time < Target3SitTime)
            {
                return PrototypeCardinalMovement.PositionAlongPath(
                    Target3EntryRoute,
                    Mathf.Max(0f, time - Target3SpawnTime) *
                    Target3EntrySpeed);
            }

            if (time < Target3StandTime)
            {
                return CafeTargetSeat;
            }

            return PrototypeCardinalMovement.PositionAlongPath(
                Target3ExitRoute,
                Mathf.Max(0f, time - Target3StandTime) *
                Target3ExitSpeed);
        }

        private static Vector2 EvaluateTarget3TravelDirection(float time)
        {
            if (time < Target3SitTime)
            {
                return PrototypeCardinalMovement.DirectionAlongPath(
                    Target3EntryRoute,
                    Mathf.Max(0f, time - Target3SpawnTime) * Target3EntrySpeed,
                    Vector2.up);
            }

            if (time >= Target3StandTime)
            {
                return PrototypeCardinalMovement.DirectionAlongPath(
                    Target3ExitRoute,
                    Mathf.Max(0f, time - Target3StandTime) * Target3ExitSpeed,
                    Vector2.down);
            }

            return Vector2.right;
        }

        private void ApplyTargetVisuals(TargetSlot target)
        {
            if (!target.IsActive)
            {
                return;
            }

            if (target.Index != 1 || target.Phone != PhoneStage.InHand)
            {
                target.Person.SetReaching(false);
            }

            var phoneExposed = target.Phone == PhoneStage.Exposed;
            if (target.Index == 2 &&
                target == _activeTarget &&
                _flow == FlowState.Stealing)
            {
                phoneExposed &= CafePhoneVisibleDuringSteal(_stealElapsed);
            }
            target.Person.SetPhoneExposed(phoneExposed);
            target.Person.SetCarryingPhone(target.Phone == PhoneStage.InHand);

            switch (target.Stage)
            {
                case TargetStage.Narrowing:
                    target.Person.SetAttention(true, target.AttentionDirection, false);
                    break;
                case TargetStage.Open:
                    target.Person.SetAttention(true, target.AttentionDirection, false);
                    break;
                case TargetStage.Recovering:
                    target.Person.SetAttention(false, target.AttentionDirection, false);
                    break;
                default:
                    target.Person.SetAttention(false, target.AttentionDirection, false);
                    break;
            }

            var showAwareness = target == _selectedTarget ||
                                (target == _activeTarget && IsAttemptInProgress());
            target.Person.SetAwarenessVisible(showAwareness);

            if (target.Secured)
            {
                target.Person.SetPhoneExposed(false);
                target.Person.SetCarryingPhone(false);
                if (target.Index == 2)
                {
                    target.Person.SetAngry(false);
                    target.Person.SetActionLabel("CHATTING / PHONE GONE  ★");
                }
                else
                {
                    target.Person.SetActionLabel("PHONE SECURED  ★");
                }
            }
        }

        private void UpdateBackgroundLife()
        {
            UpdateAmbientNpcs();
            UpdateTarget3CafeFriend();

            var performerActive = _sceneElapsed >= PerformerSpawnTime;
            _performer.gameObject.SetActive(performerActive);
            if (!performerActive)
            {
                return;
            }

            _performer.transform.position = Vector3.Lerp(
                PerformerEntry,
                PerformerPosition,
                Mathf.InverseLerp(
                    PerformerSpawnTime,
                    PerformerArrivalTime,
                    _sceneElapsed));

            string actionLabel;
            Vector2 facing;
            if (_sceneElapsed < PerformerArrivalTime)
            {
                _performerSpriteActor?.SetPerformerWalking();
                actionLabel = "WALKING TO PERFORMANCE SPOT / NO PHONE";
                facing = Vector2.up;
                _performer.SetGreeting(false);
            }
            else if (_sceneElapsed < PerformerPutDownTime)
            {
                _performerSpriteActor?.SetPerformerPlaying();
                actionLabel = "PLAYING MUSIC  ♪ / NO PHONE";
                facing = Vector2.down;
                _performer.SetGreeting(true);
            }
            else
            {
                _performerSpriteActor?.SetPerformerPuttingDown();
                actionLabel = "PUTTING DOWN GUITAR / NO PHONE";
                facing = Vector2.down;
                _performer.SetGreeting(false);
            }

            _performer.SetActionLabel(actionLabel);
            ApplyDecoyCue(
                _performer,
                false,
                false,
                facing);
        }

        private void UpdateAmbientNpcs()
        {
            foreach (var slot in _ambientNpcs)
            {
                if (!TryEvaluateAmbientNpc(
                        slot.Definition,
                        _sceneElapsed,
                        out var position,
                        out var facing,
                        out var walking,
                        out var paused,
                        out var pauseElapsed))
                {
                    slot.Person.gameObject.SetActive(false);
                    continue;
                }

                var person = slot.Person;
                person.gameObject.SetActive(true);
                person.transform.position = position;
                person.transform.localScale = Vector3.one * PersonScale;
                person.SetCarryingPhone(false);

                var phoneExposed = false;
                var distracted = false;
                var actionLabel = "PASSING THROUGH";
                if (slot.Definition.Cue == AmbientNpcCue.AlertPhone)
                {
                    phoneExposed = true;
                    actionLabel = "PHONE EXPOSED / ALERT / PASSING THROUGH";
                }
                else if (slot.Definition.Cue == AmbientNpcCue.DistractedNoPhone)
                {
                    distracted = paused;
                    if (!paused)
                    {
                        actionLabel = "WALKING / NO PHONE";
                    }
                    else if (slot.Definition.RouteName ==
                             "ambient.performer-viewer")
                    {
                        actionLabel = "WATCHING STREET PERFORMER / NO PHONE";
                    }
                    else if (slot.Definition.RouteName ==
                             "ambient.central-north-wait")
                    {
                        actionLabel = "WAITING / FACING NORTH / NO PHONE";
                    }
                    else
                    {
                        actionLabel = "PAUSED BRIEFLY / NO PHONE";
                    }
                }
                else if (paused)
                {
                    var usingPhone =
                        pauseElapsed < AmbientBriefPhoneDuration;
                    phoneExposed = usingPhone;
                    distracted = usingPhone;
                    if (usingPhone)
                    {
                        slot.Scene3SpriteActor?.PlayAction(
                            "PhoneUseEast",
                            "Loop",
                            Vector2.right,
                            true);
                        actionLabel = "CHECKING PHONE / 2 SECOND WINDOW";
                    }
                    else
                    {
                        var stowProgress = Mathf.InverseLerp(
                            AmbientBriefPhoneDuration,
                            AmbientBriefPhoneDuration +
                            AmbientPhoneStowDuration,
                            pauseElapsed);
                        slot.Scene3SpriteActor?.ShowActionFrame(
                            "PhoneStowSoutheast",
                            "Action",
                            Vector2.right,
                            Mathf.RoundToInt(stowProgress * 25f));
                        actionLabel = "PHONE ALREADY BEING PUT AWAY";
                    }
                }
                else
                {
                    actionLabel = "PHONE STOWED / WALKING";
                }

                if (!paused || slot.Definition.Cue != AmbientNpcCue.BriefPhone)
                {
                    slot.Scene2SpriteActor?.SetMotion(
                        facing,
                        walking,
                        paused);
                    slot.Scene3SpriteActor?.SetMotion(
                        facing,
                        walking,
                        paused);
                }

                person.SetPhoneExposed(phoneExposed);
                person.SetAttention(
                    distracted,
                    facing,
                    !distracted);
                var inspected =
                    person == _selectedCivilian ||
                    (person == _activePerson && IsAttemptInProgress());
                person.SetAwarenessVisible(inspected);
                person.SetActionLabel(actionLabel);
            }
        }

        private static bool TryEvaluateAmbientNpc(
            AmbientNpcDefinition definition,
            float sceneTime,
            out Vector3 position,
            out Vector2 facing,
            out bool walking,
            out bool paused,
            out float pauseElapsed)
        {
            position = definition.Route.Length > 0
                ? definition.Route[0]
                : Vector3.zero;
            facing = Vector2.down;
            walking = false;
            paused = false;
            pauseElapsed = 0f;
            if (definition.Route.Length < 2 || definition.Speed <= 0f)
            {
                return false;
            }

            var localTime = sceneTime - definition.SpawnTime;
            var totalDistance =
                PrototypeCardinalMovement.PathLength(definition.Route);
            var hasPause = definition.PausePointIndex > 0 &&
                           definition.PausePointIndex < definition.Route.Length &&
                           definition.PauseDuration > 0f;
            var pauseDistance = hasPause
                ? AmbientDistanceToPoint(
                    definition.Route,
                    definition.PausePointIndex)
                : totalDistance;
            var pauseArrivalTime = pauseDistance / definition.Speed;
            var activeDuration = totalDistance / definition.Speed +
                                 (hasPause ? definition.PauseDuration : 0f);
            if (localTime < 0f || localTime >= activeDuration)
            {
                return false;
            }

            var distance = Mathf.Max(0f, localTime) * definition.Speed;
            if (hasPause && localTime >= pauseArrivalTime)
            {
                pauseElapsed = localTime - pauseArrivalTime;
                if (pauseElapsed < definition.PauseDuration)
                {
                    paused = true;
                    distance = pauseDistance;
                }
                else
                {
                    distance = (localTime - definition.PauseDuration) *
                               definition.Speed;
                }
            }

            distance = Mathf.Clamp(distance, 0f, totalDistance);
            position = PrototypeCardinalMovement.PositionAlongPath(
                definition.Route,
                distance);
            facing = paused
                ? definition.PauseFacing
                : PrototypeCardinalMovement.DirectionAlongPath(
                    definition.Route,
                    distance,
                    definition.PauseFacing);
            walking = !paused &&
                      distance < totalDistance - AmbientRouteExitMargin;
            return true;
        }

        private static float AmbientDistanceToPoint(
            IReadOnlyList<Vector3> route,
            int pointIndex)
        {
            var distance = 0f;
            var lastIndex = Mathf.Min(pointIndex, route.Count - 1);
            for (var index = 0; index < lastIndex; index++)
            {
                distance += PrototypeCardinalMovement.CardinalDistance(
                    route[index],
                    route[index + 1]);
            }
            return distance;
        }

        private void UpdateSceneAudioTimeline(bool playOneShots)
        {
            var performerPlaying =
                _sceneElapsed >= PerformerArrivalTime &&
                _sceneElapsed < PerformerPutDownTime;
            _audio?.SetBuskerPlaying(
                performerPlaying,
                Mathf.Max(0f, _sceneElapsed - PerformerArrivalTime),
                !playOneShots);

            if (!playOneShots)
            {
                _cafeFriendSitAudioPlayed =
                    _sceneElapsed >= CafeFriendSitTime;
                _target3SitAudioPlayed =
                    _sceneElapsed >= Target3SitTime;
                _target3PhonePlacedAudioPlayed =
                    _sceneElapsed >= Target3OpenTime;
                _cafeStandAudioPlayed =
                    _sceneElapsed >= Target3StandAnimationTime;
                return;
            }

            PlayTimelineAudioOnce(
                ref _cafeFriendSitAudioPlayed,
                CafeFriendSitTime,
                () => _audio?.PlayChairMovement());
            PlayTimelineAudioOnce(
                ref _target3SitAudioPlayed,
                Target3SitTime,
                () => _audio?.PlayChairMovement());
            PlayTimelineAudioOnce(
                ref _target3PhonePlacedAudioPlayed,
                Target3OpenTime,
                () => _audio?.PlayPhonePlacedOnTable());
            PlayTimelineAudioOnce(
                ref _cafeStandAudioPlayed,
                Target3StandAnimationTime,
                () => _audio?.PlayChairMovement());
        }

        private void PlayTimelineAudioOnce(
            ref bool played,
            float triggerTime,
            Action play)
        {
            if (played || _sceneElapsed < triggerTime)
            {
                return;
            }

            played = true;
            play?.Invoke();
        }

        private void UpdateTarget3CafeFriend()
        {
            var active = _sceneElapsed >= CafeFriendSpawnTime &&
                         _sceneElapsed < CafeFriendExitTime;
            _target3CafeFriend.gameObject.SetActive(active);
            if (!active)
            {
                return;
            }

            Vector3 position;
            Vector2 travelDirection;
            if (_sceneElapsed < CafeFriendSitTime)
            {
                var distance =
                    Mathf.Max(0f, _sceneElapsed - CafeFriendSpawnTime) *
                    CafeFriendEntrySpeed;
                position = PrototypeCardinalMovement.PositionAlongPath(
                    CafeFriendEntryRoute,
                    distance);
                travelDirection = PrototypeCardinalMovement.DirectionAlongPath(
                    CafeFriendEntryRoute,
                    distance,
                    Vector2.left);
            }
            else if (_sceneElapsed < CafeFriendDepartureTime)
            {
                position = CafeFriendSeat;
                travelDirection = Vector2.left;
            }
            else
            {
                var distance =
                    Mathf.Max(0f, _sceneElapsed - CafeFriendDepartureTime) *
                    AmbientWalkSpeed;
                position = PrototypeCardinalMovement.PositionAlongPath(
                    CafeFriendExitRoute,
                    distance);
                travelDirection = PrototypeCardinalMovement.DirectionAlongPath(
                    CafeFriendExitRoute,
                    distance,
                    Vector2.up);
            }

            _target3CafeFriend.transform.position = position;
            _target3CafeFriend.transform.localScale = Vector3.one * PersonScale;
            var partnerDirection = (Vector2)(CafeTargetSeat - CafeFriendSeat);

            if (_sceneElapsed < CafeFriendSitTime)
            {
                var facing = travelDirection;
                _target3CafeFriend.SetTalking(false, facing);
                _target3CafeFriend.SetFacing(facing, true);
                _target3CafeFriendSpriteActor?.SetMotion(facing, true);
                ApplyDecoyCue(_target3CafeFriend, false, false, facing);
                _target3CafeFriend.SetActionLabel("WALKING TO CAFE TABLE");
            }
            else if (_sceneElapsed < CafeFriendSitEndTime)
            {
                _target3CafeFriend.SetTalking(false, partnerDirection);
                _target3CafeFriend.SetFacing(partnerDirection);
                _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                    "take-a-seat",
                    Vector2.left,
                    "Action",
                    false);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    false,
                    partnerDirection);
                _target3CafeFriend.SetActionLabel("TAKING A SEAT");
            }
            else if (_sceneElapsed < Target3OpenTime)
            {
                _target3CafeFriend.SetTalking(false, partnerDirection);
                _target3CafeFriend.SetFacing(partnerDirection);
                _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                    "seated-wait",
                    Vector2.left,
                    "Loop",
                    true,
                    targetCanvasHeight: Npc27SeatedCanvasHeight);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    false,
                    partnerDirection);
                _target3CafeFriend.SetActionLabel("WAITING AT CAFE TABLE");
            }
            else if (IsCafeConversationReactionActive())
            {
                var thiefDirection =
                    (Vector2)(_thief.transform.position -
                              _target3CafeFriend.transform.position);
                _target3CafeFriend.SetTalking(false, thiefDirection);
                _target3CafeFriend.SetFacing(thiefDirection);
                _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                    "seated-look-at-thief",
                    Vector2.left,
                    "Hold",
                    false,
                    preservePersonFacing: true,
                    authoredFacing: Vector2.left,
                    targetCanvasHeight: Npc27SeatedCanvasHeight);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    true,
                    thiefDirection);
                _target3CafeFriend.SetActionLabel(
                    "LISTENING TO THIEF / NO PHONE");
            }
            else if (_sceneElapsed < Target3CloseTime)
            {
                _target3CafeFriend.SetTalking(true, partnerDirection);
                _target3CafeFriend.SetFacing(partnerDirection);
                _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                    "seated-talk",
                    Vector2.left,
                    "Loop",
                    true,
                    targetCanvasHeight: Npc27SeatedCanvasHeight);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    true,
                    partnerDirection);
                _target3CafeFriend.SetActionLabel(
                    "CHATTING AT CAFE TABLE / NO PHONE");
            }
            else if (_sceneElapsed < CafeFriendStandTime)
            {
                _target3CafeFriend.SetTalking(false, partnerDirection);
                _target3CafeFriend.SetFacing(partnerDirection);
                _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                    "seated-wait",
                    Vector2.left,
                    "Loop",
                    true,
                    targetCanvasHeight: Npc27SeatedCanvasHeight);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    false,
                    partnerDirection);
                _target3CafeFriend.SetActionLabel("CONVERSATION PAUSES");
            }
            else if (_sceneElapsed < CafeFriendDepartureTime)
            {
                _target3CafeFriend.SetTalking(false, partnerDirection);
                _target3CafeFriend.SetFacing(partnerDirection);
                _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                    "take-a-seat",
                    Vector2.left,
                    "Action",
                    false,
                    false,
                    true);
                ApplyDecoyCue(
                    _target3CafeFriend,
                    false,
                    false,
                    partnerDirection);
                _target3CafeFriend.SetActionLabel("STANDING UP");
            }
            else
            {
                var facing = travelDirection;
                _target3CafeFriend.SetTalking(false, facing);
                _target3CafeFriend.SetFacing(facing, true);
                _target3CafeFriendSpriteActor?.SetMotion(facing, true);
                ApplyDecoyCue(_target3CafeFriend, false, false, facing);
                _target3CafeFriend.SetActionLabel("LEAVING CAFE");
            }
        }

        private void ApplyDecoyCue(
            TutorialGeometryPerson person,
            bool phoneExposed,
            bool distracted,
            Vector2 attention)
        {
            if (person == null || !person.gameObject.activeInHierarchy)
            {
                return;
            }

            person.SetPhoneExposed(phoneExposed);
            person.SetCarryingPhone(false);
            person.SetAttention(distracted, attention, false);
            person.SetAwarenessVisible(person == _selectedCivilian);
        }

        private void ApplyWorldDepthSorting()
        {
            ApplyWorldDepthSorting(_thief);
            ApplyWorldDepthSorting(_performer);
            ApplyWorldDepthSorting(_target3CafeFriend);
            foreach (var ambient in _ambientNpcs)
            {
                ApplyWorldDepthSorting(ambient.Person);
            }
            foreach (var target in _targets)
            {
                ApplyWorldDepthSorting(target.Person);
            }

            if (_targets.Length > 2 &&
                _targets[2].Person.gameObject.activeInHierarchy)
            {
                // The tabletop phone must sit over the table, while the table
                // itself stays in front of a thief approaching from the north.
                _targets[2].Person.SetPhoneSpriteSortingOrder(
                    CafePhoneSortingOrder);
            }

            if (IsCafeStealSequence() &&
                (_flow == FlowState.ArrivalPause ||
                 _flow == FlowState.Stealing))
            {
                // Keep the body behind the tabletop so the feet are occluded.
                // The newspaper first covers the tabletop phone; once the
                // carry begins, UpdateCafePhoneDuringSteal raises the moving
                // phone and pink highlight over this paper order.
                _thief.SetWorldSortingOrder(CafeThiefBodySortingOrder);
                _thiefSpriteActor?.SetThiefCafeNewspaperSortingOrder(
                    CafePaperSortingOrder);
            }
        }

        private static void ApplyWorldDepthSorting(
            TutorialGeometryPerson person)
        {
            if (person == null || !person.gameObject.activeInHierarchy)
            {
                return;
            }

            person.SetWorldSortingOrder(
                Scene3DepthSorting.FromBottomY(person.transform.position.y));
        }

        private void UpdateSelectionInput()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame ||
                (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
            {
                return;
            }

            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            var screen = Mouse.current.position.ReadValue();
            var world = camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f));
            var hit = Physics2D.OverlapPoint(world);
            if (hit == null)
            {
                CancelSelection();
                return;
            }

            var person = hit.GetComponentInParent<TutorialGeometryPerson>();
            if (person == _thief)
            {
                _hud.SetContextFeedback(
                    "Your thief — select a pedestrian to inspect.",
                    screen);
                return;
            }
            var target = FindTarget(person);
            if (target != null && target.IsActive && !target.Secured && !target.Missed)
            {
                SelectTarget(target);
                return;
            }

            if (person != null && _civilianDecoys.Contains(person) &&
                person.gameObject.activeInHierarchy)
            {
                SelectCivilian(person);
                return;
            }

            CancelSelection();
        }

        private void SelectTarget(TargetSlot target)
        {
            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
                _selectedCivilian = null;
            }

            _selectedTarget = target;
            target.Person.SetSelected(true);
            target.Person.SetAwarenessVisible(true);
            _hud.SetActionTarget(target.Person);
            SetFlow(FlowState.Focus);
            _audio?.PlaySelection();
            if (target.Phone == PhoneStage.InHand)
            {
                ShowFeedback(
                    "PHONE IN HAND — this is a snatch cue, not a pickpocket opportunity.",
                    PhoneWarningColor,
                    2.8f);
            }
        }

        private void SelectCivilian(TutorialGeometryPerson person)
        {
            if (_flow != FlowState.Observe && _flow != FlowState.Focus)
            {
                return;
            }

            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
                _selectedTarget = null;
            }
            if (_selectedCivilian != null && _selectedCivilian != person)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }

            _selectedCivilian = person;
            person.SetSelected(true);
            person.SetAwarenessVisible(true);
            _hud.SetActionTarget(person);
            SetFlow(FlowState.Focus);
            _audio?.PlaySelection();
        }

        private void CancelSelection()
        {
            if (_flow != FlowState.Focus && _flow != FlowState.Observe)
            {
                return;
            }

            var hadSelection =
                _selectedTarget != null || _selectedCivilian != null;
            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }
            _selectedTarget = null;
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            SetFlow(FlowState.Observe);
            if (hadSelection)
            {
                _audio?.PlayCancel();
            }
        }

        private void Send()
        {
            if (_flow != FlowState.Focus)
            {
                return;
            }

            _activeTarget = _selectedTarget;
            _activePerson = _selectedTarget != null
                ? _selectedTarget.Person
                : _selectedCivilian;
            if (_activePerson == null)
            {
                ShowFeedback("Select a pedestrian before choosing STEAL PHONE.", WaitingColor, 2.2f);
                return;
            }

            if (IsCafeStealSequence())
            {
                ResetCafePhoneToTable();
                CaptureCafePhoneAnchor();
                _cafeAttemptContact = ResolveCafeAttemptContact(
                    ContactPoint(_activeTarget, _activePerson));
                _cafeAttemptContactValid = true;
            }
            else
            {
                ClearCafeAttemptRoute();
            }

            _audio?.PlayConfirm();
            _audio?.StartFootsteps();
            _returnAnchor = _thief.transform.position;
            _thiefMoveAxis = PrototypeMovementAxis.Horizontal;
            ConfigureThiefApproachRoute(ActiveAttemptContactPoint());
            _arrivalElapsed = 0f;
            _stealElapsed = 0f;
            _hud.SetStealProgress(0f);
            _thief.SetCarryingPhone(false);
            _thief.SetActionLabel(
                _activeTarget != null && _activeTarget.Index == 2
                    ? "APPROACHING CAFE TABLE"
                    : "APPROACHING TARGET");
            _thief.PulseCrewMarker();
            SetFlow(FlowState.Approaching);
            ShowFeedback(
                "Attempt in progress — keep watching the target.",
                WaitingColor,
                2f);
        }

        private void Abort()
        {
            if (_flow != FlowState.Approaching &&
                _flow != FlowState.ArrivalPause &&
                _flow != FlowState.Stealing)
            {
                return;
            }

            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _audio?.StopInteraction();
            _audio?.PlayCancel();
            _returnAnchor = IsCafeStealSequence()
                ? CafeAbortHoldPosition(
                    _thief.transform.position,
                    _cafeApproachStart,
                    _cafeApproachRoute,
                    _cafeLastReachedApproachIndex)
                : TheftAttemptPositioning.ShortAbortDestination(
                    _thief.transform.position,
                    _activePerson != null
                        ? _activePerson.transform.position
                        : _thief.transform.position + Vector3.up);
            BeginRetreat(
                "ABORTED — stepped back and holding position.",
                WaitingColor,
                true);
        }

        private void UpdateAttempt()
        {
            if (_flow == FlowState.Retreating)
            {
                UpdateRetreat();
                return;
            }

            if (!IsAttemptInProgress() || _activePerson == null)
            {
                return;
            }

            if (!_activePerson.gameObject.activeInHierarchy)
            {
                _thief.SetReaching(false);
                _thief.SetCarryingPhone(false);
                _audio?.StopInteraction();
                _audio?.PlayCancel();
                BeginRetreat(
                    TheftAttemptFeedback.TooLateToSteal,
                    MissedColor);
                return;
            }

            var contact = ActiveAttemptContactPoint();
            switch (_flow)
            {
                case FlowState.Approaching:
                    if (MoveThiefAlongRoute(contact, ApproachSpeed, 0.08f))
                    {
                        _arrivalElapsed = 0f;
                        _thief.SetActionLabel(
                            _activeTarget != null && _activeTarget.Index == 2
                                ? "AT CAFE TABLE / HOLD"
                                : "NEAR TARGET / HOLD");
                        _audio?.StopFootsteps();
                        SetFlow(FlowState.ArrivalPause);
                    }
                    break;

                case FlowState.ArrivalPause:
                    MoveThiefToward(contact, ApproachSpeed);
                    _arrivalElapsed += Time.deltaTime;
                    if (_arrivalElapsed >= ArrivalPause)
                    {
                        _stealElapsed = 0f;
                        _thief.SetFacing(ActiveStealFacing(), true);
                        if (IsCafeStealSequence())
                        {
                            _thief.SetReaching(false);
                            _thief.SetActionLabel("TALKING / DISTRACTING");
                            _thiefSpriteActor?.PlayThiefCafeTalkingSouth();
                            _thief.SetWorldSortingOrder(
                                CafeThiefBodySortingOrder);
                            _thiefSpriteActor?.
                                SetThiefCafeNewspaperSortingOrder(
                                    CafePaperSortingOrder);
                        }
                        else
                        {
                            _thief.SetReaching(true);
                            _thief.SetActionLabel("REACHING");
                            _thiefSpriteActor?.SetThiefWalkingStealProgress(
                                ActiveStealFacing(),
                                0f);
                        }
                        _audio?.StartTheft();
                        SetFlow(FlowState.Stealing);
                        if (IsCafeStealSequence())
                        {
                            BeginCafeConversationReaction();
                        }
                        ResolveActiveTheft(false);
                    }
                    break;

                case FlowState.Stealing:
                    if (ResolveActiveTheft(false))
                    {
                        break;
                    }

                    MoveThiefToward(contact, ApproachSpeed);
                    var previousStealElapsed = _stealElapsed;
                    var activeStealDuration = IsCafeStealSequence()
                        ? CafeStealDuration
                        : StealDuration;
                    _stealElapsed = Mathf.Min(
                        activeStealDuration,
                        _stealElapsed + Time.deltaTime);
                    _hud.SetStealProgress(
                        _stealElapsed / activeStealDuration);
                    if (IsCafeStealSequence())
                    {
                        if (_stealElapsed >= CafeTalkingDuration)
                        {
                            if (previousStealElapsed < CafeTalkingDuration)
                            {
                                _thief.SetReaching(true);
                                _thief.SetActionLabel(
                                    "COVERING PHONE WITH NEWSPAPER");
                            }

                            var paperProgress =
                                (_stealElapsed - CafeTalkingDuration) /
                                CafeStealPaperDuration;
                            _thiefSpriteActor?.
                                SetThiefCafeStealPaperSouthProgress(
                                    paperProgress);
                            UpdateCafePhoneDuringSteal(_stealElapsed);
                        }
                    }
                    else
                    {
                        _thiefSpriteActor?.SetThiefWalkingStealProgress(
                            ActiveStealFacing(),
                            _stealElapsed / StealDuration);
                    }

                    if (_stealElapsed >= activeStealDuration)
                    {
                        ResolveActiveTheft(true);
                    }
                    break;
            }
        }

        private bool IsAttemptInProgress()
        {
            return _flow == FlowState.Approaching ||
                   _flow == FlowState.ArrivalPause ||
                   _flow == FlowState.Stealing;
        }

        private bool IsCafeStealSequence()
        {
            return _activeTarget != null && _activeTarget.Index == 2;
        }

        private bool IsCafeConversationReactionActive() =>
            _flow == FlowState.Stealing && IsCafeStealSequence();

        private void BeginCafeConversationReaction()
        {
            var target = _targets[2];
            target.SpriteActor?.PlayRuntimeAction(
                "seated-turn-to-thief",
                Vector2.right,
                "Action",
                false,
                force: true,
                preservePersonFacing: true,
                authoredFacing: Vector2.right,
                targetCanvasHeight: Npc24SeatedCanvasHeight,
                framesPerSecond: 8f);
            _target3CafeFriendSpriteActor?.PlayRuntimeAction(
                "seated-look-at-thief",
                Vector2.left,
                "Hold",
                false,
                force: true,
                preservePersonFacing: true,
                authoredFacing: Vector2.left,
                targetCanvasHeight: Npc27SeatedCanvasHeight);
        }

        private Vector2 ActiveStealFacing()
        {
            if (_activeTarget != null && _activeTarget.Index == 2)
            {
                return Vector2.down;
            }

            var direction = _activePerson != null
                ? (Vector2)(_activePerson.transform.position -
                            _thief.transform.position)
                : Vector2.up;
            return direction.sqrMagnitude > 0.001f
                ? direction.normalized
                : Vector2.up;
        }

        private void MoveThiefToward(Vector3 destination, float speed)
        {
            var current = _thief.transform.position;
            var delta = destination - current;
            if (Mathf.Abs(delta.x) <= CardinalTurnTolerance &&
                Mathf.Abs(delta.y) <= CardinalTurnTolerance)
            {
                if (_flow != FlowState.Stealing)
                {
                    _thiefSpriteActor?.SetIdleAnchor(_thief.Facing);
                }
                _thief.transform.position = destination;
                return;
            }

            var next = PrototypeMovementModule.StepLockedAxis(
                current,
                destination,
                speed * Time.deltaTime,
                CardinalTurnTolerance,
                ref _thiefMoveAxis,
                out var axisDelta);
            _thief.SetFacing(axisDelta);
            _thiefSpriteActor?.SetMotion(axisDelta, true);
            _thief.transform.position = next;
        }

        private void ConfigureThiefApproachRoute(Vector3 contact)
        {
            ClearThiefRoute();
            _attemptApproachStart = _thief.transform.position;
            if (IsCafeStealSequence())
            {
                _cafeApproachStart = _thief.transform.position;
                _cafeAttemptEntry = CafeTableEntryFor(
                    _cafeApproachStart,
                    _activeTarget.Person.transform.position.x);
                _thiefRoute = BuildCafeThiefApproachRoute(
                    _thief.transform.position,
                    _activeTarget.Person.transform.position.x,
                    contact);
                _cafeApproachRoute =
                    (Vector3[])_thiefRoute.Clone();
                _cafeLastReachedApproachIndex = -1;
            }
            else
            {
                _thiefRoute = BuildDirectCardinalRoute(
                    _thief.transform.position,
                    contact);
            }
            _attemptApproachRoute = (Vector3[])_thiefRoute.Clone();

            if (_thiefRoute.Length > 0)
            {
                SetThiefMoveAxisToward(_thiefRoute[0]);
            }
        }

        private static Vector3[] BuildDirectCardinalRoute(
            Vector3 start,
            Vector3 destination)
        {
            var delta = destination - start;
            if (Mathf.Abs(delta.x) <= CardinalTurnTolerance ||
                Mathf.Abs(delta.y) <= CardinalTurnTolerance)
            {
                return new[] { destination };
            }

            return new[]
            {
                new Vector3(destination.x, start.y, 0f),
                destination
            };
        }

        private static bool CafePhoneVisibleDuringSteal(float stealElapsed)
        {
            if (stealElapsed < CafeTalkingDuration)
            {
                return true;
            }

            var frameIndex = CafeStealPaperFrameIndex(stealElapsed);
            return frameIndex < CafePhoneDisappearFrame - 1;
        }

        private static int CafeStealPaperFrameIndex(float stealElapsed)
        {
            var paperElapsed = Mathf.Max(
                0f,
                stealElapsed - CafeTalkingDuration);
            var paperProgress = Mathf.Clamp01(
                paperElapsed / CafeStealPaperDuration);
            return Mathf.Min(
                Mathf.FloorToInt(
                    paperProgress *
                    Scene3SpriteActor.ThiefCafeStealPaperFrameCount),
                Scene3SpriteActor.ThiefCafeStealPaperFrameCount - 1);
        }

        private static Vector2 CafePhoneCarryPixel(int frameIndex)
        {
            var carryIndex = Mathf.Clamp(
                frameIndex - CafePaperCoverFrameIndex,
                0,
                CafePaperPhoneCarryPixels.Length - 1);
            return CafePaperPhoneCarryPixels[carryIndex];
        }

        private static Vector3 CafePhoneCarryWorldPosition(
            Vector3 thiefWorld,
            int frameIndex)
        {
            var carryOffset =
                Scene3SpriteActor.ThiefCafeFramePixelOffset(
                    CafePhoneCarryPixel(frameIndex));
            var carriedPhoneOffset = carryOffset * PersonScale;
            return thiefWorld + new Vector3(
                carriedPhoneOffset.x,
                carriedPhoneOffset.y,
                0f);
        }

        private static Vector3[] BuildCafeThiefApproachRoute(
            Vector3 start,
            float targetX,
            Vector3 requestedContact)
        {
            var entry = CafeTableEntryFor(start, targetX);
            var contact = ResolveCafeAttemptContact(requestedContact);
            var route = new List<Vector3>();
            var entryLane = new Vector3(entry.x, start.y, 0f);
            AppendCafeRoutePoint(route, start, entryLane);
            AppendCafeRoutePoint(
                route,
                route.Count > 0 ? route[^1] : start,
                entry);
            AppendCafeRoutePoint(
                route,
                route.Count > 0 ? route[^1] : start,
                CafeTableApproachNorth);
            AppendCafeRoutePoint(
                route,
                route.Count > 0 ? route[^1] : start,
                contact);
            return route.ToArray();
        }

        private static Vector3 CafeTableEntryFor(
            Vector3 start,
            float targetX) =>
            start.x < targetX
                ? CafeTableLeftEntry
                : CafeTableRightEntry;

        private static Vector3 ResolveCafeAttemptContact(
            Vector3 _) => CafeTableContact;

        private Vector3 ActiveAttemptContactPoint()
        {
            if (IsCafeStealSequence() && _cafeAttemptContactValid)
            {
                return _cafeAttemptContact;
            }

            return ContactPoint(_activeTarget, _activePerson);
        }

        private static Vector3 CafeAbortHoldPosition(
            Vector3 current,
            Vector3 approachStart,
            IReadOnlyList<Vector3> approachRoute,
            int lastReachedIndex)
        {
            var index = Mathf.Min(
                lastReachedIndex,
                approachRoute.Count - 1);
            while (index >= 0 &&
                   Vector3.Distance(current, approachRoute[index]) <= 0.02f)
            {
                index--;
            }

            return index >= 0
                ? approachRoute[index]
                : approachStart;
        }

        private static void AppendCafeRoutePoint(
            List<Vector3> route,
            Vector3 current,
            Vector3 point)
        {
            if (Vector3.Distance(current, point) > 0.02f)
            {
                route.Add(point);
            }
        }

        private static bool CafeApproachRouteMatchesPolicy(
            Vector3 start,
            IReadOnlyList<Vector3> route,
            Vector3 expectedEntry)
        {
            var expected = new[]
            {
                expectedEntry,
                CafeTableApproachNorth,
                CafeTableContact
            };
            var expectedIndex = 0;
            var current = start;
            for (var index = 0; index < route.Count; index++)
            {
                var point = route[index];
                if (expectedIndex < expected.Length &&
                    Vector3.Distance(point, expected[expectedIndex]) < 0.02f)
                {
                    expectedIndex++;
                }

                if (Vector3.Distance(point, CafeTableContact) >= 0.02f &&
                    !CafeTargetTableNoGoMap.IsSegmentClear(
                        current,
                        point,
                        Vector2.zero,
                        0f))
                {
                    return false;
                }
                current = point;
            }

            return expectedIndex == expected.Length;
        }

        private static bool CafeAbortRouteMatchesPolicy(
            Vector3 approachStart,
            IReadOnlyList<Vector3> approachRoute)
        {
            var segmentStart = approachStart;
            for (var index = 0; index < approachRoute.Count; index++)
            {
                var segmentEnd = approachRoute[index];
                if (Mathf.Abs(segmentEnd.x - segmentStart.x) > 0.02f &&
                    Mathf.Abs(segmentEnd.y - segmentStart.y) > 0.02f)
                {
                    return false;
                }

                var midway = Vector3.Lerp(
                    segmentStart,
                    segmentEnd,
                    0.5f);
                var midwayHold = CafeAbortHoldPosition(
                    midway,
                    approachStart,
                    approachRoute,
                    index - 1);
                var waypointHold = CafeAbortHoldPosition(
                    segmentEnd,
                    approachStart,
                    approachRoute,
                    index);
                if (Vector3.Distance(midwayHold, segmentStart) > 0.02f ||
                    Vector3.Distance(waypointHold, segmentStart) > 0.02f)
                {
                    return false;
                }

                segmentStart = segmentEnd;
            }

            return true;
        }

        private void ConfigureThiefRetreatRoute(bool directShortRetreat)
        {
            ClearThiefRoute();
            if (directShortRetreat)
            {
                _thiefRoute = Vector3.Distance(
                        _thief.transform.position,
                        _returnAnchor) > 0.02f
                    ? new[] { _returnAnchor }
                    : Array.Empty<Vector3>();
            }
            else if (_activeTarget != null &&
                     _activeTarget.Index == 2)
            {
                _thiefRoute = BuildCafeThiefReturnRoute(
                    _thief.transform.position,
                    _returnAnchor,
                    _cafeAttemptEntry);
            }
            else if (_activeTarget != null && _activeTarget.Index < 2)
            {
                _thiefRoute = BuildShortApproachBacktrackRoute(
                    _thief.transform.position,
                    _attemptApproachStart,
                    _attemptApproachRoute,
                    StandardSuccessRetreatDistance,
                    out var safeAnchor);
                _returnAnchor = safeAnchor;
            }
            else
            {
                _thiefRoute = new[] { _returnAnchor };
            }

            if (_thiefRoute.Length > 0)
            {
                SetThiefMoveAxisToward(_thiefRoute[0]);
            }
        }

        private static Vector3[] BuildCafeThiefReturnRoute(
            Vector3 start,
            Vector3 returnAnchor,
            Vector3 entry)
        {
            var route = new List<Vector3>();
            AppendCafeRoutePoint(
                route,
                start,
                CafeTableApproachNorth);
            AppendCafeRoutePoint(
                route,
                route.Count > 0 ? route[^1] : start,
                entry);
            var entryLane = new Vector3(
                entry.x,
                returnAnchor.y,
                0f);
            AppendCafeRoutePoint(
                route,
                route.Count > 0 ? route[^1] : start,
                entryLane);
            AppendCafeRoutePoint(
                route,
                route.Count > 0 ? route[^1] : start,
                returnAnchor);
            return route.ToArray();
        }

        private static Vector3[] BuildShortApproachBacktrackRoute(
            Vector3 current,
            Vector3 approachStart,
            IReadOnlyList<Vector3> approachRoute,
            float maximumDistance,
            out Vector3 safeAnchor)
        {
            var reverseCandidates = new List<Vector3>();
            for (var index = approachRoute.Count - 1; index >= 0; index--)
            {
                if (reverseCandidates.Count == 0 ||
                    Vector3.Distance(reverseCandidates[^1], approachRoute[index]) >
                    0.02f)
                {
                    reverseCandidates.Add(approachRoute[index]);
                }
            }
            if (reverseCandidates.Count == 0 ||
                Vector3.Distance(reverseCandidates[^1], approachStart) > 0.02f)
            {
                reverseCandidates.Add(approachStart);
            }

            var totalDistance = 0f;
            var measureCursor = current;
            foreach (var candidate in reverseCandidates)
            {
                totalDistance += Vector3.Distance(measureCursor, candidate);
                measureCursor = candidate;
            }

            // Scene 1 retreats to a nearby named safe anchor instead of the
            // SEND origin. Scene 2 targets move, so derive that same concept
            // from the just-completed approach: backtrack no more than 1.4
            // units and never consume the complete return path.
            var retreatDistance = Mathf.Min(
                maximumDistance,
                totalDistance * StandardSuccessRetreatPathFraction);
            var route = new List<Vector3>();
            var cursor = current;
            var remaining = retreatDistance;
            foreach (var candidate in reverseCandidates)
            {
                var segmentDistance = Vector3.Distance(cursor, candidate);
                if (segmentDistance <= 0.02f)
                {
                    cursor = candidate;
                    continue;
                }

                if (remaining >= segmentDistance - 0.0001f)
                {
                    route.Add(candidate);
                    cursor = candidate;
                    remaining -= segmentDistance;
                    if (remaining <= 0.0001f)
                    {
                        break;
                    }
                    continue;
                }

                var partial = Vector3.MoveTowards(
                    cursor,
                    candidate,
                    remaining);
                if (Vector3.Distance(cursor, partial) > 0.02f)
                {
                    route.Add(partial);
                    cursor = partial;
                }
                break;
            }

            safeAnchor = route.Count > 0 ? route[^1] : current;
            return route.ToArray();
        }

        private static Vector3 CafeSuccessWalkDestination(Vector3 start) =>
            start + Vector3.left * CafeSuccessWalkDistance;

        private static Vector3 CafeSuccessRunDestination(Vector3 start) =>
            new(CafeSuccessRunDestinationX, start.y, start.z);

        private bool MoveThiefAlongRoute(
            Vector3 fallbackDestination,
            float speed,
            float arrivalTolerance)
        {
            var destination = _thiefRouteIndex < _thiefRoute.Length
                ? _thiefRoute[_thiefRouteIndex]
                : fallbackDestination;
            MoveThiefToward(destination, speed);
            if (Vector3.Distance(_thief.transform.position, destination) >
                arrivalTolerance)
            {
                return false;
            }

            _thief.transform.position = destination;
            if (_flow == FlowState.Approaching &&
                IsCafeStealSequence())
            {
                _cafeLastReachedApproachIndex = _thiefRouteIndex;
            }
            if (_thiefRouteIndex < _thiefRoute.Length - 1)
            {
                _thiefRouteIndex++;
                SetThiefMoveAxisToward(_thiefRoute[_thiefRouteIndex]);
                return false;
            }

            ClearThiefRoute();
            return Vector3.Distance(
                       _thief.transform.position,
                       fallbackDestination) <= arrivalTolerance;
        }

        private void SetThiefMoveAxisToward(Vector3 destination)
        {
            var delta = destination - _thief.transform.position;
            _thiefMoveAxis = Mathf.Abs(delta.x) > CardinalTurnTolerance
                ? PrototypeMovementAxis.Horizontal
                : PrototypeMovementAxis.Vertical;
        }

        private void ClearThiefRoute()
        {
            _thiefRoute = Array.Empty<Vector3>();
            _thiefRouteIndex = 0;
        }

        private void ClearAttemptApproachRoute()
        {
            _attemptApproachStart = Vector3.zero;
            _attemptApproachRoute = Array.Empty<Vector3>();
            _cafeSuccessWalkAnchor = Vector3.zero;
            _cafeSuccessRunPhaseStarted = false;
        }

        private void ClearCafeAttemptRoute()
        {
            _cafeAttemptContact = Vector3.zero;
            _cafeAttemptContactValid = false;
            _cafeApproachStart = Vector3.zero;
            _cafeAttemptEntry = Vector3.zero;
            _cafeApproachRoute = Array.Empty<Vector3>();
            _cafeLastReachedApproachIndex = -1;
        }

        private Vector3 ContactPoint(
            TargetSlot target,
            TutorialGeometryPerson person)
        {
            if (target == null)
            {
                return person.transform.position + new Vector3(-0.53f, 0f, 0f);
            }

            if (target.Index == 1)
            {
                return target.Person.transform.position + new Vector3(0.36f, 0.5f, 0f);
            }

            if (target.Index == 2 && target.Phone == PhoneStage.Exposed)
            {
                var phoneWorld = target == _activeTarget &&
                                 _cafePhoneAnchorValid
                    ? _cafePhoneAnchorWorld
                    : CafePhoneWorldPosition(person);
                return CafeThiefContactFromPhone(phoneWorld);
            }

            var travel = target.TravelDirection.sqrMagnitude > 0.001f
                ? target.TravelDirection.normalized
                : Vector2.right;
            return target.Person.transform.position - (Vector3)(travel * 0.53f);
        }

        private static Vector3 CafeThiefContactFromPhone(Vector3 phoneWorld)
        {
            var paperOffset =
                Scene3SpriteActor.ThiefCafeFramePixelOffset(
                    CafePaperPhoneCoverPixel) * PersonScale;
            return phoneWorld - new Vector3(
                paperOffset.x,
                paperOffset.y,
                0f) + CafeThiefStageOffset;
        }

        private static Vector3 CafePhoneWorldPosition(
            TutorialGeometryPerson person)
        {
            var phone = FindDescendant(
                person.transform,
                "Accessible Phone Sprite");
            return phone != null
                ? phone.position
                : person.transform.position +
                  CafeTablePhoneLocal * PersonScale;
        }

        private void CaptureCafePhoneAnchor()
        {
            if (_targets == null || _targets.Length <= 2)
            {
                _cafePhoneAnchorValid = false;
                return;
            }

            _cafePhoneAnchorWorld =
                CafePhoneWorldPosition(_targets[2].Person);
            _cafePhoneAnchorValid = true;
        }

        private void ResetCafePhoneToTable()
        {
            if (_targets == null || _targets.Length <= 2)
            {
                _cafePhoneAnchorValid = false;
                return;
            }

            var phone = FindDescendant(
                _targets[2].Person.transform,
                "Accessible Phone Sprite");
            if (phone != null)
            {
                phone.localPosition = CafeTablePhoneLocal;
            }
            _targets[2].Person.SetPhoneSpriteSortingOrder(
                CafePhoneSortingOrder);

            _cafePhoneAnchorValid = false;
        }

        private void UpdateCafePhoneDuringSteal(float stealElapsed)
        {
            if (_activePerson == null)
            {
                return;
            }

            var visible = CafePhoneVisibleDuringSteal(stealElapsed);
            _activePerson.SetPhoneExposed(visible);
            if (!visible)
            {
                _activePerson.SetPhoneHighlight(false);
                return;
            }

            _activePerson.SetPhoneHighlight(true);
            var frameIndex = CafeStealPaperFrameIndex(stealElapsed);
            if (frameIndex < CafePaperCoverFrameIndex)
            {
                _activePerson.SetPhoneSpriteSortingOrder(
                    CafePhoneSortingOrder);
                return;
            }

            if (!_cafePhoneAnchorValid)
            {
                CaptureCafePhoneAnchor();
            }

            var phone = FindDescendant(
                _activePerson.transform,
                "Accessible Phone Sprite");
            if (phone != null && _cafePhoneAnchorValid)
            {
                phone.position = CafePhoneCarryWorldPosition(
                    _thief.transform.position,
                    frameIndex);
            }

            // Once covered, keep the carried phone and pink highlight above
            // the newspaper while their shared socket follows every frame.
            _activePerson.SetPhoneSpriteSortingOrder(
                CafeCarriedPhoneSortingOrder);
        }

        private bool HasPickpocketablePhone()
        {
            if (_activeTarget != null)
            {
                return _activeTarget.Phone == PhoneStage.Exposed;
            }

            return _activePerson != null && _activePerson.HasExposedPhone;
        }

        private bool ResolveActiveTheft(bool progressComplete)
        {
            if (_activePerson == null)
            {
                return false;
            }

            switch (TheftWindowEvaluator.Evaluate(
                        HasPickpocketablePhone(),
                        _activePerson.CurrentAttentionPhase,
                        true,
                        progressComplete))
            {
                case TheftWindowResult.Success:
                    ResolveSuccess();
                    return true;
                case TheftWindowResult.NoPhone:
                    ResolveNoPhone(
                        "NO PHONE — the person was distracted, but no phone was exposed.");
                    return true;
                case TheftWindowResult.Caught:
                    ResolveCaught();
                    return true;
                default:
                    return false;
            }
        }

        private void ResolveNoPhone(string message)
        {
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _audio?.PlayNoPhone();
            BeginRetreat(message, WaitingColor);
        }

        private void ResolveSuccess()
        {
            if (_activePerson == null ||
                (_activeTarget != null && _activeTarget.Secured))
            {
                return;
            }

            var cafeSuccessRunLeft = IsCafeStealSequence();
            if (_activeTarget != null)
            {
                _activeTarget.Secured = true;
                _activeTarget.Phone = PhoneStage.Stolen;
                if (_activeTarget.Index >= 0 &&
                    _activeTarget.Index < Scene2Opportunities.Length)
                {
                    InterventionSession.Current.RecordSecured(
                        Scene2Opportunities[_activeTarget.Index]);
                }
            }

            _activePerson.SetPhoneExposed(false);
            _activePerson.SetCarryingPhone(false);
            _activePerson.SetSelected(false);
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene2HighStreet);
            _hud.SetStars(_stars);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(true);
            _audio?.PlayPhoneSecured();
            _endAfterRetreat = ShouldCompleteAfterRetreat(_stars);
            BeginRetreat(
                _activeTarget != null
                    ? $"TARGET {_activeTarget.Index + 1} SECURED  ★"
                    : "PHONE SECURED  ★",
                StarColor,
                cafeSuccessRunLeft: cafeSuccessRunLeft);
        }

        private void ResolveCaught()
        {
            if (_activePerson == null)
            {
                return;
            }

            var phoneExposed = HasPickpocketablePhone();
            if (IsCafeStealSequence())
            {
                ResetCafePhoneToTable();
            }
            _activePerson.SetAngry(true);
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            _audio?.PlayCaught();
            _selectedTarget?.Person.SetSelected(false);
            _selectedTarget?.Person.SetAwarenessVisible(false);
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedTarget = null;
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            _hud.SetStealProgress(0f);
            _hud.SetFeedback(string.Empty, Color.white);
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene2HighStreet);
            _stars = 0;
            _hud.SetStars(0);
            SetFlow(FlowState.Ended);
            _hud.ShowCaught(phoneExposed);
            Time.timeScale = 0f;
        }

        private void BeginRetreat(
            string feedback,
            Color color,
            bool directShortRetreat = false,
            bool cafeSuccessRunLeft = false)
        {
            if (IsCafeStealSequence())
            {
                ResetCafePhoneToTable();
            }

            if (_selectedTarget != null)
            {
                _selectedTarget.Person.SetSelected(false);
                _selectedTarget.Person.SetAwarenessVisible(false);
            }
            if (_selectedCivilian != null)
            {
                _selectedCivilian.SetSelected(false);
                _selectedCivilian.SetAwarenessVisible(false);
            }
            _selectedTarget = null;
            _selectedCivilian = null;
            _hud.SetActionTarget(null);
            _cafeSuccessRunLeft = cafeSuccessRunLeft;
            _audio?.StartFootsteps();
            if (_cafeSuccessRunLeft)
            {
                _cafeSuccessRunPhaseStarted = false;
                _cafeSuccessWalkAnchor = CafeSuccessWalkDestination(
                    _thief.transform.position);
                _returnAnchor = CafeSuccessRunDestination(
                    _thief.transform.position);
                ClearThiefRoute();
                _thiefMoveAxis = PrototypeMovementAxis.Horizontal;
                _thief.SetFacing(Vector2.left, true);
                _thiefSpriteActor?.SetMotion(Vector2.left, true, true);
                _thief.SetActionLabel("PHONE SECURED / WALKING LEFT");
            }
            else
            {
                _thief.SetActionLabel("RETREATING TO SAFETY");
                ConfigureThiefRetreatRoute(directShortRetreat);
            }
            SetFlow(FlowState.Retreating);
            ShowFeedback(feedback, color, 3f);
        }

        private void UpdateRetreat()
        {
            if (_cafeSuccessRunLeft)
            {
                if (!_cafeSuccessRunPhaseStarted &&
                    Vector3.Distance(
                        _thief.transform.position,
                        _cafeSuccessWalkAnchor) > 0.03f)
                {
                    _thief.SetFacing(Vector2.left, true);
                    _thiefSpriteActor?.SetMotion(Vector2.left, true);
                    _thief.transform.position = Vector3.MoveTowards(
                        _thief.transform.position,
                        _cafeSuccessWalkAnchor,
                        ApproachSpeed * Time.deltaTime);
                    return;
                }

                if (!_cafeSuccessRunPhaseStarted)
                {
                    _thief.transform.position = _cafeSuccessWalkAnchor;
                    _cafeSuccessRunPhaseStarted = true;
                }
                _thief.SetFacing(Vector2.left, true);
                _thiefSpriteActor?.PlayThiefScene4RunningWest();
                _thief.SetActionLabel("RUNNING TO LEFT FLOWER BED");
                _thief.transform.position = Vector3.MoveTowards(
                    _thief.transform.position,
                    _returnAnchor,
                    CafeSuccessRunSpeed * Time.deltaTime);
                if (Vector3.Distance(
                        _thief.transform.position,
                        _returnAnchor) > 0.03f)
                {
                    return;
                }
            }
            else if (!MoveThiefAlongRoute(
                         _returnAnchor,
                         RetreatSpeed,
                         0.03f))
            {
                return;
            }

            var stoppedAfterCafeRun = _cafeSuccessRunLeft;
            _thief.transform.position = _returnAnchor;
            _thief.SetReaching(false);
            _thief.SetCarryingPhone(false);
            var stoppedFacing = stoppedAfterCafeRun
                ? Vector2.left
                : Vector2.down;
            _thief.SetFacing(stoppedFacing, true);
            _thiefSpriteActor?.SetIdleAnchor(stoppedFacing);
            _thief.SetActionLabel(
                stoppedAfterCafeRun
                    ? "STOPPED AT MAP LEFT"
                    : "SAFE POSITION");
            _cafeSuccessRunLeft = false;
            _audio?.StopFootsteps();
            if (_activePerson != null)
            {
                _activePerson.SetAwarenessVisible(false);
            }
            _activeTarget = null;
            _activePerson = null;
            ClearAttemptApproachRoute();
            ClearCafeAttemptRoute();

            if (_endAfterRetreat || _sceneElapsed >= SceneDuration)
            {
                EndScene();
            }
            else
            {
                SetFlow(FlowState.Observe);
            }
        }

        private void SetFlow(FlowState flow)
        {
            _flow = flow;
            var phase = flow switch
            {
                FlowState.Focus => AttemptPhase.Focus,
                FlowState.Approaching => AttemptPhase.Approaching,
                FlowState.ArrivalPause => AttemptPhase.Approaching,
                FlowState.Stealing => AttemptPhase.Stealing,
                FlowState.Retreating => AttemptPhase.Resolved,
                _ => AttemptPhase.Observe
            };
            _hud?.SetPhase(phase);
        }

        private void EndScene()
        {
            if (_flow == FlowState.Ended)
            {
                return;
            }

            _flow = FlowState.Ended;
            _selectedTarget = null;
            _selectedCivilian?.SetSelected(false);
            _selectedCivilian?.SetAwarenessVisible(false);
            _selectedCivilian = null;
            _activeTarget = null;
            _activePerson = null;
            _hud.SetActionTarget(null);
            _thief.SetReaching(false);
            foreach (var target in _targets)
            {
                target.Person.SetSelected(false);
                target.Person.SetAwarenessVisible(false);
            }
            _hud.SetFeedback(string.Empty, Color.white);
            InterventionSession.Current.CloseScene(
                InterventionSceneId.Scene2HighStreet);
            _stars = InterventionSession.Current.SecuredCount(
                InterventionSceneId.Scene2HighStreet);
            _hud.SetClock(Mathf.Max(0f, SceneDuration - _sceneElapsed));
            _hud.ShowJobReport(InterventionSession.Current);
            _audio?.EnterSummary(_stars);
            Time.timeScale = 0f;
        }

        private TargetSlot FindTarget(TutorialGeometryPerson person)
        {
            foreach (var target in _targets)
            {
                if (target.Person == person)
                {
                    return target;
                }
            }
            return null;
        }

        private void UpdateTracker()
        {
            UpdateTrackerRow(
                _targets[0],
                Target1AppearTime,
                Target1OpenTime,
                Target1CloseTime,
                Target1AlertTime,
                Target1ExitTime,
                "SHOP WINDOW");
            UpdateTrackerRow(
                _targets[1],
                Target2SpawnTime,
                Target2NoticeEndTime,
                Target2NormalWalkTime,
                Target2AlertTime,
                Target2ExitTime,
                "PERFORMER");
            UpdateTrackerRow(
                _targets[2],
                Target3SpawnTime,
                Target3OpenTime,
                Target3CloseTime,
                Target3AlertTime,
                Target3ExitTime,
                "CAFE TABLE");
        }

        private void UpdateTrackerRow(
            TargetSlot target,
            float spawnTime,
            float openTime,
            float closeTime,
            float alertTime,
            float exitTime,
            string label)
        {
            if (target.Secured)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  ★ SECURED",
                    StarColor);
                return;
            }

            if (target.Missed || _sceneElapsed >= exitTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  MISSED",
                    MissedColor);
                return;
            }

            if (_sceneElapsed < spawnTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  ARRIVES IN {Seconds(spawnTime - _sceneElapsed)}s",
                    WaitingColor);
                return;
            }

            if (target.Index == 1 && target.Phone == PhoneStage.InHand)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    "T2 • PERFORMER  •  PHONE IN HAND / SNATCH",
                    PhoneWarningColor);
                return;
            }

            if (target.Index == 2 && _sceneElapsed < Target3SitTime)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    "T3 • CAFE TABLE  •  ARRIVING / PHONE NOT YET ON TABLE",
                    WaitingColor);
                return;
            }

            if (target.Stage == TargetStage.Narrowing)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  NARROWING TO 45°",
                    WaitingColor);
                return;
            }

            if (target.Stage == TargetStage.Open)
            {
                var closesAt = target.Index == 0 &&
                               _sceneElapsed < Target1FirstWindowEndTime
                    ? Target1FirstWindowEndTime
                    : closeTime;
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  OPEN {Seconds(closesAt - _sceneElapsed)}s",
                    OpenColor);
                return;
            }

            if (target.Stage == TargetStage.Recovering)
            {
                _hud.SetTargetStatus(
                    target.Index,
                    $"T{target.Index + 1} • {label}  •  ATTENTION RETURNING / ABORT",
                    MissedColor);
                return;
            }

            _hud.SetTargetStatus(
                target.Index,
                $"T{target.Index + 1} • {label}  •  " +
                (target.Phone == PhoneStage.Exposed
                    ? "PHONE EXPOSED / STILL ALERT"
                    : "OBSERVE / PHONE NOT EXPOSED"),
                WaitingColor);
        }

        private static int Seconds(float value)
        {
            return Mathf.Max(0, Mathf.CeilToInt(value));
        }

        private static bool CanOfferTheftAction(
            bool personActive,
            bool selectionPhase) =>
            personActive && selectionPhase;

        private static bool ShouldCompleteAfterRetreat(int securedCount) =>
            securedCount >= 3;

        public static PrototypeSceneRouteMap DescribeRouteMap() =>
            SceneRouteMap;

        private static PrototypeSceneRouteMap CreateRouteMap()
        {
            PrototypeRoutePoint[] Points(
                string prefix,
                IReadOnlyList<Vector3> positions)
            {
                var points = new PrototypeRoutePoint[positions.Count];
                for (var index = 0; index < positions.Count; index++)
                {
                    points[index] = new PrototypeRoutePoint(
                        $"{prefix}.{index + 1}",
                        positions[index]);
                }
                return points;
            }

            PrototypeRoutePoint[] AmbientPoints(
                AmbientNpcDefinition definition)
            {
                var points = new PrototypeRoutePoint[definition.Route.Length];
                for (var index = 0; index < definition.Route.Length; index++)
                {
                    var pause = index == definition.PausePointIndex;
                    points[index] = new PrototypeRoutePoint(
                        $"{definition.RouteName}.{index + 1}",
                        definition.Route[index],
                        pause ? definition.PauseDuration : 0f,
                        pause ? definition.PauseFacing : Vector2.zero,
                        pause ? definition.SpecialRules : string.Empty);
                }
                return points;
            }

            var target1Route = new[]
            {
                Target1Entry,
                Target1Turn,
                Target1Window,
                Target1FirstWindowEnd,
                Target1SecondWindowStart,
                Target1SecondWindowEnd,
                Target1Exit
            };
            var target2Route = new[]
            {
                Target2Entry,
                Target2NoticeStart,
                Target2NoticeEnd,
                Target2DanceAnchor,
                Target2HappyEnd,
                Target2Exit
            };
            var cafeLeftStart = ThiefStart;
            var cafeRightStart = new Vector3(
                CafeTargetSeat.x + 2f,
                ThiefStart.y,
                0f);
            var cafeLeftRoute = BuildCafeThiefApproachRoute(
                cafeLeftStart,
                CafeTargetSeat.x,
                CafeTableContact);
            var cafeRightRoute = BuildCafeThiefApproachRoute(
                cafeRightStart,
                CafeTargetSeat.x,
                CafeTableContact);
            var cafeSuccessWalkEnd = CafeSuccessWalkDestination(
                CafeTableContact);
            var cafeSuccessWalkRoute = new[]
            {
                CafeTableContact,
                cafeSuccessWalkEnd
            };
            var cafeSuccessRunRoute = new[]
            {
                cafeSuccessWalkEnd,
                CafeSuccessRunDestination(CafeTableContact)
            };

            var routes = new List<PrototypeNamedRoute>
            {
                    new PrototypeNamedRoute(
                        "target-1.shop-window",
                        "target-backpack-04",
                        PrototypeRouteRole.Target,
                        Target1AppearTime,
                        Target1NormalWalkSpeed,
                        "露出／依 window stage",
                        "Timeline-authored speed changes remain in the Scene controller",
                        Points("ShopWindow", target1Route)),
                    new PrototypeNamedRoute(
                        "target-2.performer",
                        "target-totebag-08",
                        PrototypeRouteRole.Target,
                        Target2SpawnTime,
                        Target2NormalWalkSpeed,
                        "露出",
                        "Dance stop and slow-walk timing remain timeline-authored",
                        Points("PerformerTarget", target2Route)),
                    new PrototypeNamedRoute(
                        "target-3.cafe-entry",
                        "npc-24",
                        PrototypeRouteRole.Target,
                        Target3SpawnTime,
                        Target3EntrySpeed,
                        "到桌邊後放桌上",
                        "Sit/action timing remains timeline-authored",
                        Points("CafeTargetEntry", Target3EntryRoute)),
                    new PrototypeNamedRoute(
                        "target-3.cafe-exit",
                        "npc-24",
                        PrototypeRouteRole.Target,
                        Target3StandTime,
                        Target3ExitSpeed,
                        "依 theft 結果",
                        "Exit after authored stand sequence",
                        Points("CafeTargetExit", Target3ExitRoute)),
                    new PrototypeNamedRoute(
                        "ambient.cafe-friend-entry",
                        "npc-27",
                        PrototypeRouteRole.Ambient,
                        CafeFriendSpawnTime,
                        CafeFriendEntrySpeed,
                        "收起",
                        "Sit/action timing remains timeline-authored",
                        Points("CafeFriendEntry", CafeFriendEntryRoute)),
                    new PrototypeNamedRoute(
                        "ambient.cafe-friend-exit",
                        "npc-27",
                        PrototypeRouteRole.Ambient,
                        CafeFriendDepartureTime,
                        AmbientWalkSpeed,
                        "收起",
                        "Exit after authored stand sequence",
                        Points("CafeFriendExit", CafeFriendExitRoute)),
                    new PrototypeNamedRoute(
                        "special.street-performer-entry",
                        "street-performer-01",
                        PrototypeRouteRole.Special,
                        PerformerSpawnTime,
                        AmbientWalkSpeed,
                        "收起",
                        "Stops at performance anchor",
                        new("Performer.Entry", PerformerEntry),
                        new("Performer.Anchor", PerformerPosition)),
                    new PrototypeNamedRoute(
                        "thief.cafe-table-approach-left",
                        "thief-03",
                        PrototypeRouteRole.Thief,
                        0f,
                        ApproachSpeed,
                        "steal 時取得手機",
                        "Left of Target 3: point 1 -> point 3 -> point 4; do not cross the table",
                        Points("CafeThiefLeft", cafeLeftRoute)),
                    new PrototypeNamedRoute(
                        "thief.cafe-table-approach-right",
                        "thief-03",
                        PrototypeRouteRole.Thief,
                        0f,
                        ApproachSpeed,
                        "steal 時取得手機",
                        "Right of Target 3: point 2 -> point 3 -> point 4; do not cross the table",
                        Points("CafeThiefRight", cafeRightRoute)),
                    new PrototypeNamedRoute(
                        "thief.cafe-success-walk-left",
                        "thief-03",
                        PrototypeRouteRole.Thief,
                        0f,
                        ApproachSpeed,
                        "成功後攜帶手機",
                        "Walk the first 1.4 units due west before accelerating",
                        Points("CafeThiefSuccessWalk", cafeSuccessWalkRoute)),
                    new PrototypeNamedRoute(
                        "thief.cafe-success-run-left",
                        "thief-03",
                        PrototypeRouteRole.Thief,
                        0f,
                        CafeSuccessRunSpeed,
                        "成功後攜帶手機",
                        "Run from the walk handoff to the right side of the left flower bed",
                        Points("CafeThiefSuccessRun", cafeSuccessRunRoute))
            };

            foreach (var definition in AmbientNpcDefinitions)
            {
                routes.Add(new PrototypeNamedRoute(
                    definition.RouteName,
                    definition.SpriteId,
                    PrototypeRouteRole.Decoy,
                    definition.SpawnTime,
                    definition.Speed,
                    definition.PhoneState,
                    definition.SpecialRules,
                    AmbientPoints(definition)));
            }

            return new PrototypeSceneRouteMap(
                "scene-2",
                "Scene 2 — High Street",
                "Timeline targets retain their authored segments; ambient " +
                "decoys make one deterministic trip with at most one " +
                "story-motivated stop; the thief uses an axis-locked " +
                "cardinal route and the cafe uses its named table bypass.",
                routes.ToArray(),
                new[]
                {
                    new PrototypeRouteZone(
                        "Building.Shops",
                        ShopBuildingNoGoBounds),
                    new PrototypeRouteZone(
                        "Furniture.BackgroundCafe",
                        BackgroundCafeNoGoBounds),
                    new PrototypeRouteZone(
                        "Building.LowerLeft",
                        LowerLeftBuildingNoGoBounds),
                    new PrototypeRouteZone(
                        "Building.LowerRight",
                        LowerRightBuildingNoGoBounds),
                    new PrototypeRouteZone(
                        "Cafe.Target3Table",
                        CafeTargetTableNoGoBounds),
                    new PrototypeRouteZone(
                        "Cafe.Table2",
                        CafeTableTwoNoGoBounds),
                    new PrototypeRouteZone(
                        "Cafe.Table3",
                        CafeTableThreeNoGoBounds),
                    new PrototypeRouteZone(
                        "Cafe.Table4",
                        CafeTableFourNoGoBounds)
                });
        }

        public static bool ValidateSharedRules(out string failure)
        {
            if (Scene2Opportunities.Length != 3)
            {
                failure = "Scene 2 must map exactly three authored opportunities.";
                return false;
            }

            for (var index = 0; index < Scene2Opportunities.Length; index++)
            {
                if (!InterventionOpportunityCatalog.TryGet(
                        Scene2Opportunities[index],
                        out var identity) ||
                    identity.Scene != InterventionSceneId.Scene2HighStreet ||
                    identity.Ordinal != index + 1)
                {
                    failure =
                        $"Scene 2 opportunity {index + 1} is not mapped to its " +
                        "authored session identity.";
                    return false;
                }
            }

            if (!CanOfferTheftAction(true, true) ||
                CanOfferTheftAction(false, true) ||
                CanOfferTheftAction(true, false))
            {
                failure =
                    "Every active civilian must offer the same theft action " +
                    "during selection; cue correctness cannot change the button.";
                return false;
            }

            if (!ShouldInstallCafePhoneFocusProxy(2) ||
                ShouldInstallCafePhoneFocusProxy(0) ||
                ShouldInstallCafePhoneFocusProxy(1))
            {
                failure =
                    "Only Scene 2 Target 3's tabletop phone may act as a " +
                    "focus-card target proxy.";
                return false;
            }

            if (ShouldCompleteAfterRetreat(2) ||
                !ShouldCompleteAfterRetreat(3))
            {
                failure =
                    "Only three secured opportunities may end Scene 2 early " +
                    "after the thief retreats.";
                return false;
            }

            if (!ValidateAuthoredPresentation(out failure))
            {
                return false;
            }

            if (!Scene2SpriteActor.ValidateVisualScalePolicy(out failure))
            {
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateAuthoredPresentation(out string failure)
        {
            var target1Times = new[]
            {
                Target1AppearTime,
                Target1TurnUpTime,
                Target1WindowArrivalTime,
                Target1OpenTime,
                Target1FirstWindowEndTime,
                Target1NormalWalkEndTime,
                Target1SecondOpenTime,
                Target1CloseTime,
                Target1AlertTime,
                Target1ExitTime
            };
            if (!StrictlyIncreasing(target1Times))
            {
                failure = "Target 1 route and attention stages are out of order.";
                return false;
            }

            if (Vector3.Distance(
                    EvaluateTarget1Position(Target1AppearTime),
                    Target1Entry) > 0.001f ||
                Vector3.Distance(
                    EvaluateTarget1Position(Target1TurnUpTime),
                    Target1Turn) > 0.001f ||
                Vector3.Distance(
                    EvaluateTarget1Position(Target1WindowArrivalTime),
                    Target1Window) > 0.001f ||
                Vector3.Distance(
                    EvaluateTarget1Position(Target1FirstWindowEndTime),
                    Target1FirstWindowEnd) > 0.001f ||
                Vector3.Distance(
                    EvaluateTarget1Position(Target1NormalWalkEndTime),
                    Target1SecondWindowStart) > 0.001f ||
                Vector3.Distance(
                    EvaluateTarget1Position(Target1ExitTime),
                    Target1Exit) > 0.001f)
            {
                failure =
                    "Target 1 must begin on the left side at the opening, turn " +
                    "north, then cross the shopfront.";
                return false;
            }

            var requestedFortyPixelShift = 40f * MapPixelWorld;
            if (Mathf.Abs((Target1Turn.x + 7.4f) - requestedFortyPixelShift) >
                    0.0001f ||
                Mathf.Abs((1.75f - Target1Window.y) -
                          requestedFortyPixelShift) > 0.0001f)
            {
                failure =
                    "Target 1's northbound x and eastbound y must retain the " +
                    "authored 40 px corrections.";
                return false;
            }

            var target1FirstSlowSpeed = Vector3.Distance(
                                            Target1Window,
                                            Target1FirstWindowEnd) /
                                        (Target1FirstWindowEndTime -
                                         Target1WindowArrivalTime);
            var target1SecondSlowSpeed = Vector3.Distance(
                                             Target1SecondWindowStart,
                                             Target1SecondWindowEnd) /
                                         (Target1CloseTime -
                                          Target1NormalWalkEndTime);
            var target2NoticeSpeed = Vector3.Distance(
                                         Target2NoticeStart,
                                         Target2NoticeEnd) /
                                     (Target2NoticeEndTime - Target2NoticeTime);
            var target2HappyApproachSpeed = Vector3.Distance(
                                                Target2NoticeEnd,
                                                Target2DanceAnchor) /
                                            (Target2DanceArrivalTime -
                                             Target2NoticeEndTime);
            var target2HappyDepartureSpeed = Vector3.Distance(
                                                 Target2DanceAnchor,
                                                 Target2HappyEnd) /
                                             (Target2NormalWalkTime -
                                              Target2DanceEndTime);
            if (Mathf.Abs(target1FirstSlowSpeed - TargetSlowWalkSpeed) > 0.01f ||
                Mathf.Abs(target1SecondSlowSpeed - TargetSlowWalkSpeed) > 0.01f ||
                Mathf.Abs(target2HappyApproachSpeed - TargetSlowWalkSpeed) > 0.01f ||
                Mathf.Abs(target2HappyDepartureSpeed - TargetSlowWalkSpeed) > 0.01f ||
                target2NoticeSpeed >= TargetSlowWalkSpeed)
            {
                failure = "Target 1 and Target 2 authored slow walks must use the same speed.";
                return false;
            }

            var target2Times = new[]
            {
                Target2SpawnTime,
                Target2NoticeTime,
                Target2NoticeEndTime,
                Target2DanceArrivalTime,
                Target2DanceEndTime,
                Target2NormalWalkTime,
                Target2AlertTime,
                Target2ExitTime
            };
            if (!StrictlyIncreasing(target2Times) ||
                Mathf.Abs(Target2Entry.y - Target2Exit.y) > 0.001f ||
                Mathf.Abs(Target2NoticeStart.y - Target2Exit.y) > 0.001f ||
                Mathf.Abs(Target2NoticeEnd.y - Target2Exit.y) > 0.001f ||
                Mathf.Abs(Target2DanceAnchor.y - Target2Exit.y) > 0.001f ||
                Mathf.Abs(Target2HappyEnd.y - Target2Exit.y) > 0.001f ||
                Target2Entry.x <= Target2NoticeStart.x ||
                Target2NoticeStart.x <= Target2NoticeEnd.x ||
                Target2NoticeEnd.x <= Target2DanceAnchor.x ||
                Target2DanceAnchor.x <= Target2HappyEnd.x ||
                Target2HappyEnd.x <= Target2Exit.x)
            {
                failure = "Target 2 must play notice, dance, happy walk, then normal walk on one westbound line.";
                return false;
            }

            var target1ApproachSpeed = Vector3.Distance(
                                           Target1Entry,
                                           Target1Turn) /
                                       (Target1TurnUpTime - Target1AppearTime);
            var target2ApproachSpeed = Vector3.Distance(
                                           Target2Entry,
                                           Target2NoticeStart) /
                                       (Target2NoticeTime - Target2SpawnTime);
            var target1DepartureSpeed = Vector3.Distance(
                                            Target1SecondWindowEnd,
                                            Target1Exit) /
                                        (Target1ExitTime - Target1CloseTime);
            var target1MiddleSpeed = Vector3.Distance(
                                         Target1FirstWindowEnd,
                                         Target1SecondWindowStart) /
                                     (Target1NormalWalkEndTime -
                                      Target1FirstWindowEndTime);
            var target2DepartureSpeed = Vector3.Distance(
                                            Target2HappyEnd,
                                            Target2Exit) /
                                        (Target2ExitTime - Target2NormalWalkTime);
            var target1NorthSpeed = Vector3.Distance(
                                        Target1Turn,
                                        Target1Window) /
                                    (Target1WindowArrivalTime -
                                     Target1TurnUpTime);
            if (Mathf.Abs(target1ApproachSpeed - Target1NormalWalkSpeed) > 0.01f ||
                Mathf.Abs(target1NorthSpeed - Target1NormalWalkSpeed) > 0.01f ||
                Mathf.Abs(target1MiddleSpeed - Target1NormalWalkSpeed) > 0.01f ||
                Mathf.Abs(target1DepartureSpeed - Target1NormalWalkSpeed) > 0.01f ||
                Mathf.Abs(target2ApproachSpeed - Target2NormalWalkSpeed) > 0.01f ||
                Mathf.Abs(target2DepartureSpeed - Target2NormalWalkSpeed) > 0.01f)
            {
                failure = "Target 1 must match ambient walking speed outside window shopping, and Target 2 must retain its authored normal speed.";
                return false;
            }

            var target1NorthSample = Mathf.Lerp(
                Target1TurnUpTime,
                Target1WindowArrivalTime,
                0.5f);
            if (EvaluateTarget1TravelDirection(Target1AppearTime) !=
                    Vector2.right ||
                EvaluateTarget1TravelDirection(target1NorthSample) !=
                    Vector2.up ||
                EvaluateTarget1TravelDirection(Target1WindowArrivalTime) !=
                    Vector2.right)
            {
                failure =
                    "Target 1 must select East, North, then East walking " +
                    "clips directly from its authored route phases.";
                return false;
            }

            var performerWalkSpeed = Vector3.Distance(
                                         PerformerEntry,
                                         PerformerPosition) /
                                     (PerformerArrivalTime -
                                      PerformerSpawnTime);
            var performerTopAtSpawn = PerformerEntry.y +
                PersonScale * 2.05f *
                Scene2SpriteActor.PerformerScaleMultiplier *
                (138f / 160f);
            if (Mathf.Abs(performerWalkSpeed - AmbientWalkSpeed) > 0.001f ||
                performerTopAtSpawn >= -4.705f ||
                Mathf.Abs(
                    PerformerPutDownTime + PerformerPutDownDuration -
                    (SceneDuration - PerformerCompletionHold)) > 0.001f)
            {
                failure =
                    "The performer must begin fully below the camera, enter " +
                    "at normal walking speed, and finish the full put-down " +
                    "clip before the report opens.";
                return false;
            }

            var cafeTimes = new[]
            {
                CafeFriendSpawnTime,
                CafeFriendSitTime,
                CafeFriendSitEndTime,
                Target3SitTime,
                Target3SitEndTime,
                Target3OpenTime,
                Target3CloseTime,
                CafeFriendStandTime,
                CafeFriendDepartureTime,
                CafeFriendExitTime
            };
            var cafeTablesFormDiceFour =
                CafeTableCenters.Length == 4 &&
                Mathf.Abs(CafeTableCenter.y - CafeTableTwoCenter.y) <= 0.001f &&
                Mathf.Abs(CafeTableThreeCenter.y - CafeTableFourCenter.y) <= 0.001f &&
                Mathf.Abs(CafeTableCenter.x - CafeTableThreeCenter.x) <= 0.001f &&
                Mathf.Abs(CafeTableTwoCenter.x - CafeTableFourCenter.x) <= 0.001f &&
                CafeTableTwoCenter.x > CafeTableCenter.x &&
                CafeTableCenter.y > CafeTableThreeCenter.y &&
                Mathf.Abs(
                    CafeTableCenter.x -
                    (CafeLeftColumnOriginalX -
                     CafeLeftColumnShiftPixels * MapPixelWorld)) <= 0.001f;
            var authoredPhoneWorld = CafeTargetSeat +
                CafeTablePhoneLocal * PersonScale;
            if (!PrototypePhoneAssetCatalog.UsesResourcePaths(
                    PrototypePhoneContext.Tabletop,
                    PrototypePhoneAssetCatalog.WhiteBorderTabletopPhoneResource,
                    PrototypePhoneAssetCatalog.WhiteBorderTabletopHighlightResource) ||
                !PrototypePhoneAssetCatalog.UsesResourcePaths(
                    PrototypePhoneContext.TabletopWhiteBorderV2,
                    PrototypePhoneAssetCatalog.WhiteBorderTabletopPhoneResource,
                    PrototypePhoneAssetCatalog.WhiteBorderTabletopHighlightResource))
            {
                failure =
                    "Target 3's tabletop phone must always resolve to the " +
                    "white-border case-v2 phone, including the legacy " +
                    "Tabletop fallback context.";
                return false;
            }

            if (!StrictlyIncreasing(cafeTimes) ||
                !cafeTablesFormDiceFour ||
                TabletopPhoneSourceHeight *
                    (TabletopPhoneTextureWidth / TabletopPhoneTextureHeight) >
                    0.2f ||
                Mathf.Abs(CafeTargetSeat.y - CafeFriendSeat.y) > 0.001f ||
                CafeTableApproachNorth.y <= CafeTableCenter.y ||
                CafeTableCenter.x - CafeTargetSeat.x >= CafeChairOffset ||
                CafeFriendSeat.x - CafeTableCenter.x >= CafeChairOffset)
            {
                failure = "Four cafe table sets must form a two-by-two " +
                    "dice-four arrangement; Target 3 seating must remain " +
                    "tableward of the chairs, and the thief must approach " +
                    "north of the upper-left table.";
                return false;
            }

            var reconstructedPhoneWorld =
                CafeTableContact - CafeThiefStageOffset +
                (Vector3)Scene3SpriteActor.ThiefCafeFramePixelOffset(
                    CafePaperPhoneCoverPixel) * PersonScale;
            var paperSocketAtFullCoverWorld = CafeTableContact +
                (Vector3)Scene3SpriteActor.ThiefCafeFramePixelOffset(
                    CafePhoneCarryPixel(CafePaperCoverFrameIndex)) *
                PersonScale;
            var carriedPhoneAtFullCoverWorld =
                CafePhoneCarryWorldPosition(
                    CafeTableContact,
                    CafePaperCoverFrameIndex);
            if (Vector3.Distance(
                    carriedPhoneAtFullCoverWorld,
                    paperSocketAtFullCoverWorld) > 0.0001f ||
                CafeCarriedPhoneSortingOrder <= CafePaperSortingOrder)
            {
                failure =
                    "The Target 3 phone must remain centred on the newspaper " +
                    "socket and above the newspaper layer throughout the " +
                    "carry animation.";
                return false;
            }
            if (Vector3.Distance(
                    authoredPhoneWorld,
                    reconstructedPhoneWorld) > 0.0001f ||
                Vector3.Distance(
                    CafeThiefStageOffset,
                    new Vector3(
                        -CafeRequestedLeftShiftPixels * MapPixelWorld,
                        CafeRequestedUpShiftPixels * MapPixelWorld,
                        0f)) > 0.0001f ||
                Mathf.Abs(
                    CafePaperPhoneCoverPixel.x -
                    CafePaperPhoneCoverPixelX) > 0.0001f ||
                Mathf.Abs(
                    CafePaperPhoneCoverPixel.y -
                    (CafeOriginalPaperCoverPixelY -
                     CafeRequestedDownShiftPixels)) > 0.0001f ||
                Mathf.Abs(CafeTalkingDuration - 2f) > 0.0001f ||
                Mathf.Abs(
                    CafeStealPaperDuration -
                    Scene3SpriteActor.ThiefCafeStealPaperFrameCount /
                    Scene3SpriteActor.ThiefCafeActionFramesPerSecond) > 0.0001f)
            {
                failure =
                    "The cafe thief position must be reverse-calculated from " +
                    "the fixed phone, then receive the approved left/up " +
                    "staging offset, with a two-second talking lead-in.";
                return false;
            }

            var expectedCarrySocketCount =
                CafePhoneDisappearFrame - 1 - CafePaperCoverFrameIndex;
            if (CafePaperPhoneCarryPixels.Length !=
                    expectedCarrySocketCount ||
                CafePaperPhoneCarryBounds.Length !=
                    CafePaperPhoneCarryPixels.Length ||
                Vector2.Distance(
                    CafePaperPhoneCarryPixels[0],
                    CafePaperPhoneCarryPixels[^1]) < 1f)
            {
                failure =
                    "The Target 3 phone must begin at the full-cover paper " +
                    "socket and follow one authored socket per visible " +
                    "retraction frame.";
                return false;
            }

            var paperUnitsPerPixel =
                Scene3SpriteActor.ThiefCafeActionCanvasHeight / 160f;
            var phoneHalfWidthPixels =
                TabletopPhoneSourceHeight / paperUnitsPerPixel * 0.5f;
            var phoneHalfHeightPixels =
                TabletopPhoneSourceHeight *
                (TabletopPhoneTextureWidth / TabletopPhoneTextureHeight) /
                paperUnitsPerPixel * 0.5f;
            for (var frame = 0;
                 frame < CafePaperPhoneCarryPixels.Length;
                 frame++)
            {
                var socket = CafePaperPhoneCarryPixels[frame];
                var bounds = CafePaperPhoneCarryBounds[frame];
                if (socket.x - phoneHalfWidthPixels < bounds.xMin ||
                    socket.x + phoneHalfWidthPixels > bounds.xMax ||
                    socket.y - phoneHalfHeightPixels < bounds.yMin ||
                    socket.y + phoneHalfHeightPixels > bounds.yMax)
                {
                    failure =
                        $"Target 3 phone leaves the newspaper bounds on " +
                        $"carry frame {CafePaperCoverFrameIndex + frame}.";
                    return false;
                }
            }

            var frameBeforeDisappearElapsed = CafeTalkingDuration +
                (CafePhoneDisappearFrame - 1.5f) /
                Scene3SpriteActor.ThiefCafeActionFramesPerSecond;
            var disappearFrameElapsed = CafeTalkingDuration +
                (CafePhoneDisappearFrame - 0.5f) /
                Scene3SpriteActor.ThiefCafeActionFramesPerSecond;
            if (!CafePhoneVisibleDuringSteal(
                    frameBeforeDisappearElapsed) ||
                CafePhoneVisibleDuringSteal(disappearFrameElapsed) ||
                CafePhoneDisappearFrame !=
                    Scene3SpriteActor.ThiefCafeStealPaperFrameCount)
            {
                failure =
                    "The Target 3 phone must remain visible through the " +
                    "newspaper retraction and disappear only on the final " +
                    "steal-paper frame.";
                return false;
            }

            var cafeWalkStart = CafeTableContact;
            var cafeWalkEnd = CafeSuccessWalkDestination(cafeWalkStart);
            var cafeRunEnd = CafeSuccessRunDestination(cafeWalkStart);
            if (cafeWalkEnd.x >= cafeWalkStart.x ||
                Mathf.Abs(cafeWalkEnd.y - cafeWalkStart.y) > 0.0001f ||
                Mathf.Abs(
                    Vector3.Distance(cafeWalkStart, cafeWalkEnd) -
                    CafeSuccessWalkDistance) > 0.0001f ||
                cafeRunEnd.x >= cafeWalkEnd.x ||
                Mathf.Abs(cafeRunEnd.y - cafeWalkEnd.y) > 0.0001f ||
                Mathf.Abs(cafeRunEnd.x - CafeSuccessRunDestinationX) > 0.0001f ||
                cafeRunEnd.x <= -8.36f ||
                cafeRunEnd.x < -7.01f ||
                cafeRunEnd.x > -6.8f ||
                CafeSuccessRunSpeed <= RetreatSpeed)
            {
                failure =
                    "After securing Target 3, the thief must first walk 1.4 " +
                    "units west, then run to the right side of the left " +
                    "flower bed and stop there.";
                return false;
            }

            var standardApproachStart = Vector3.zero;
            var standardApproachRoute = new[]
            {
                new Vector3(3f, 0f, 0f),
                new Vector3(3f, 2f, 0f)
            };
            var standardRetreatRoute = BuildShortApproachBacktrackRoute(
                standardApproachRoute[^1],
                standardApproachStart,
                standardApproachRoute,
                StandardSuccessRetreatDistance,
                out var standardSafeAnchor);
            if (standardRetreatRoute.Length == 0 ||
                Vector3.Distance(
                    standardApproachRoute[^1],
                    standardSafeAnchor) >
                    StandardSuccessRetreatDistance + 0.0001f ||
                Vector3.Distance(standardSafeAnchor, standardApproachStart) <
                    0.02f ||
                Vector3.Distance(
                    standardSafeAnchor,
                    new Vector3(3f, 0.6f, 0f)) > 0.0001f)
            {
                failure =
                    "Target 1 and 2 success retreats must backtrack no more " +
                    "than 1.4 units along the approach route and stop before " +
                    "the original SEND position.";
                return false;
            }

            var cafeLeftStart = new Vector3(
                CafeTargetSeat.x - 2f,
                ThiefStart.y,
                0f);
            var cafeRightStart = new Vector3(
                CafeTargetSeat.x + 2f,
                ThiefStart.y,
                0f);
            var cafeLeftRoute = BuildCafeThiefApproachRoute(
                cafeLeftStart,
                CafeTargetSeat.x,
                CafeTableContact);
            var cafeRightRoute = BuildCafeThiefApproachRoute(
                cafeRightStart,
                CafeTargetSeat.x,
                CafeTableContact);
            if (!CafeApproachRouteMatchesPolicy(
                    cafeLeftStart,
                    cafeLeftRoute,
                    CafeTableLeftEntry) ||
                !CafeApproachRouteMatchesPolicy(
                    cafeRightStart,
                    cafeRightRoute,
                    CafeTableRightEntry))
            {
                failure =
                    "Target 3 cafe theft must choose point 1 from the left " +
                    "or point 2 from the right, then use points 3 -> 4 " +
                    "without crossing the table.";
                return false;
            }

            var cafeHiddenPhoneContact = CafeTargetSeat -
                (Vector3)(Vector2.right * 0.53f);
            var cafeEarlyStealRoute = BuildCafeThiefApproachRoute(
                cafeLeftStart,
                CafeTargetSeat.x,
                cafeHiddenPhoneContact);
            if (cafeEarlyStealRoute.Length == 0 ||
                Vector3.Distance(
                    cafeEarlyStealRoute[^1],
                    CafeTableContact) > 0.0001f)
            {
                failure =
                    "Target 3 cafe theft must lock point 4 when STEAL is " +
                    "pressed; exposing the phone during approach must not " +
                    "replace the endpoint and create a second left/right leg.";
                return false;
            }

            var cafeRightReturnRoute = BuildCafeThiefReturnRoute(
                CafeTableContact,
                cafeRightStart,
                CafeTableRightEntry);
            var returnPoint3Index = Array.FindIndex(
                cafeRightReturnRoute,
                point => Vector3.Distance(
                    point,
                    CafeTableApproachNorth) < 0.02f);
            var returnPoint2Index = Array.FindIndex(
                cafeRightReturnRoute,
                point => Vector3.Distance(
                    point,
                    CafeTableRightEntry) < 0.02f);
            if (returnPoint3Index < 0 ||
                returnPoint2Index <= returnPoint3Index ||
                cafeRightReturnRoute.Length == 0 ||
                Vector3.Distance(
                    cafeRightReturnRoute[^1],
                    cafeRightStart) > 0.02f)
            {
                failure =
                    "Target 3 cafe return must reverse the same selected " +
                    "side: point 4 -> point 3 -> point 1/2 -> start.";
                return false;
            }

            if (!CafeAbortRouteMatchesPolicy(
                    cafeLeftStart,
                    cafeLeftRoute) ||
                !CafeAbortRouteMatchesPolicy(
                    cafeRightStart,
                    cafeRightRoute))
            {
                failure =
                    "Aborting Target 3 must step back to the previous " +
                    "approach waypoint, not start a second cafe-table loop.";
                return false;
            }

            var directCafeRoute = BuildDirectCardinalRoute(
                ThiefStart,
                CafeTableContact);
            var routeCursor = ThiefStart;
            var routeDistance = 0f;
            var routeStaysWithinBounds = true;
            foreach (var waypoint in directCafeRoute)
            {
                var segment = waypoint - routeCursor;
                if (Mathf.Abs(segment.x) > CardinalTurnTolerance &&
                    Mathf.Abs(segment.y) > CardinalTurnTolerance)
                {
                    routeStaysWithinBounds = false;
                }

                routeStaysWithinBounds &=
                    waypoint.x >= Mathf.Min(ThiefStart.x, CafeTableContact.x) -
                        CardinalTurnTolerance &&
                    waypoint.x <= Mathf.Max(ThiefStart.x, CafeTableContact.x) +
                        CardinalTurnTolerance &&
                    waypoint.y >= Mathf.Min(ThiefStart.y, CafeTableContact.y) -
                        CardinalTurnTolerance &&
                    waypoint.y <= Mathf.Max(ThiefStart.y, CafeTableContact.y) +
                        CardinalTurnTolerance;
                routeDistance +=
                    Mathf.Abs(segment.x) + Mathf.Abs(segment.y);
                routeCursor = waypoint;
            }

            var directDistance =
                Mathf.Abs(CafeTableContact.x - ThiefStart.x) +
                Mathf.Abs(CafeTableContact.y - ThiefStart.y);
            if (directCafeRoute.Length > 2 ||
                directCafeRoute.Length == 0 ||
                Vector3.Distance(
                    directCafeRoute[directCafeRoute.Length - 1],
                    CafeTableContact) > 0.0001f ||
                Mathf.Abs(routeDistance - directDistance) > 0.0001f ||
                !routeStaysWithinBounds)
            {
                failure =
                    "The cafe approach must be a shortest cardinal route " +
                    "with no detour and at most one turn.";
                return false;
            }

            var cafeCoverLayerOrders = new float[]
            {
                CafeThiefBodySortingOrder,
                CafeTableSortingOrder,
                CafePhoneSortingOrder,
                CafePhoneSortingOrder + 1,
                CafePaperSortingOrder
            };
            var cafeCarryLayerOrders = new float[]
            {
                CafeThiefBodySortingOrder,
                CafeTableSortingOrder,
                CafePaperSortingOrder,
                CafeCarriedPhoneSortingOrder,
                CafeCarriedPhoneSortingOrder + 1
            };
            if (!StrictlyIncreasing(cafeCoverLayerOrders) ||
                !StrictlyIncreasing(cafeCarryLayerOrders))
            {
                failure =
                    "Cafe layers must place the newspaper over the tabletop " +
                    "phone at first cover, then place the carried phone and " +
                    "pink highlight above the newspaper.";
                return false;
            }

            if (CafeTableBypassX >= CafeTargetSeat.x - 0.5f ||
                CafeTableRightBypassX <= CafeTargetSeat.x + 0.5f ||
                CafeTableApproachNorth.y <= CafeTableContact.y)
            {
                failure =
                    "The thief's cafe route must retain a left and right " +
                    "table entry plus point 3 north of point 4.";
                return false;
            }

            var target3EntrySpeed =
                PrototypeCardinalMovement.PathLength(Target3EntryRoute) /
                (Target3SitTime - Target3SpawnTime);
            var target3ExitSpeed =
                PrototypeCardinalMovement.PathLength(Target3ExitRoute) /
                (Target3ExitTime - Target3StandTime);
            var friendEntrySpeed =
                PrototypeCardinalMovement.PathLength(CafeFriendEntryRoute) /
                (CafeFriendSitTime - CafeFriendSpawnTime);
            var friendExitSpeed =
                PrototypeCardinalMovement.PathLength(CafeFriendExitRoute) /
                (CafeFriendExitTime - CafeFriendDepartureTime);
            if (target3EntrySpeed < 0.2f ||
                target3EntrySpeed > AmbientWalkSpeed + 0.001f ||
                friendEntrySpeed < 0.35f ||
                friendEntrySpeed > 0.65f ||
                Mathf.Abs(target3ExitSpeed - Target3ExitSpeed) > 0.001f ||
                Mathf.Abs(friendExitSpeed - AmbientWalkSpeed) > 0.001f ||
                Target3ExitTime > SceneDuration + 0.001f)
            {
                failure =
                    "NPC24 must make a natural slower south-entry approach, " +
                    "then complete its brisk bottom exit before the report; " +
                    "NPC27 must arrive early enough to wait and leave at the " +
                    "normal Scene 2 walking speed.";
                return false;
            }

            var exitHalfWidth = AmbientNpcFootprint.x * 0.5f +
                AmbientNoGoClearance;
            if (CafeTargetSouthExitX + exitHalfWidth >=
                    CafeTableThreeNoGoBounds.xMin ||
                CafeTargetSouthExitX + exitHalfWidth >=
                    LowerRightBuildingNoGoBounds.xMin ||
                CafeTargetSouthExitX - exitHalfWidth <=
                    LowerLeftBuildingNoGoBounds.xMax)
            {
                failure =
                    "NPC24's south exit lane must remain between the lower " +
                    "left cafe table and both lower buildings.";
                return false;
            }

            foreach (var route in new[]
                     {
                         Target3EntryRoute,
                         Target3ExitRoute,
                         CafeFriendEntryRoute,
                         CafeFriendExitRoute
                     })
            {
                if (!IsCardinalRoute(route))
                {
                    failure =
                        "Every retained Scene 2 cafe route must contain " +
                        "cardinal-only segments.";
                    return false;
                }
            }

            var targetEntryTurnDistance =
                PrototypeCardinalMovement.CardinalDistance(
                    Target3EntryRoute[0],
                    Target3EntryRoute[1]);
            var friendEntryTurnDistance =
                PrototypeCardinalMovement.CardinalDistance(
                    CafeFriendEntryRoute[0],
                    CafeFriendEntryRoute[1]);
            var targetExitTurnDistance =
                PrototypeCardinalMovement.CardinalDistance(
                    Target3ExitRoute[0],
                    Target3ExitRoute[1]);
            var friendExitTurnDistance =
                PrototypeCardinalMovement.CardinalDistance(
                    CafeFriendExitRoute[0],
                    CafeFriendExitRoute[1]);
            if (PrototypeCardinalMovement.DirectionAlongPath(
                    Target3EntryRoute,
                    targetEntryTurnDistance,
                    Vector2.up) != Vector2.right ||
                PrototypeCardinalMovement.DirectionAlongPath(
                    CafeFriendEntryRoute,
                    friendEntryTurnDistance,
                    Vector2.left) != Vector2.down ||
                PrototypeCardinalMovement.DirectionAlongPath(
                    Target3ExitRoute,
                    0f,
                    Vector2.right) != Vector2.left ||
                PrototypeCardinalMovement.DirectionAlongPath(
                    Target3ExitRoute,
                    targetExitTurnDistance,
                    Vector2.left) != Vector2.down ||
                PrototypeCardinalMovement.DirectionAlongPath(
                    CafeFriendExitRoute,
                    0f,
                    Vector2.left) != Vector2.up ||
                PrototypeCardinalMovement.DirectionAlongPath(
                    CafeFriendExitRoute,
                    friendExitTurnDistance,
                    Vector2.up) != Vector2.right)
            {
                failure =
                    "Cafe routes must play NPC24 North then East on entry " +
                    "then West and South toward the bottom exit; NPC27 " +
                    "approaches West then South and leaves North then East.";
                return false;
            }

            if (Target1AppearTime != 0f ||
                Mathf.Abs(Target1Entry.x) >= 10.5f)
            {
                failure =
                    "The opening cast exception must keep Target 1 already " +
                    "visible on the left side when Scene 2 begins.";
                return false;
            }

            if (Mathf.Abs(Target2Entry.x) < 10.5f ||
                Mathf.Abs(CafeTargetEntry.y) < 4.7f ||
                Mathf.Abs(CafeFriendEntry.x) < 10.5f ||
                CafeTargetExit.y > -4.7f ||
                CafeFriendExit.x < 10.5f)
            {
                failure =
                    "Later Scene 2 arrivals and departures must remain on map " +
                    "edges; actors already present at the opening are allowed.";
                return false;
            }

            if (!ValidateAmbientRoutes(out failure))
            {
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static bool ValidateAmbientRoutes(out string failure)
        {
            if (AmbientNpcDefinitions.Length != 12)
            {
                failure =
                    "Scene 2 must retain all twelve approved ambient decoys, " +
                    "including the three late crowd returns.";
                return false;
            }

            var forbiddenTargetSprites = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase)
            {
                "target-backpocket-03",
                "target-backpack-01",
                "npc-28-coat",
                "target-backpack-04",
                "target-totebag-08",
                "npc-24",
                "npc-22",
                "npc-26-jacket",
                "target-totebag-02",
                "npc-32",
                "npc-06",
                "target-backpocket-05"
            };
            var protectedTargetRoutes = new[]
            {
                new[]
                {
                    Target1Entry,
                    Target1Turn,
                    Target1Window,
                    Target1FirstWindowEnd,
                    Target1SecondWindowStart,
                    Target1SecondWindowEnd,
                    Target1Exit
                },
                new[]
                {
                    Target2Entry,
                    Target2NoticeStart,
                    Target2NoticeEnd,
                    Target2DanceAnchor,
                    Target2HappyEnd,
                    Target2Exit
                },
                Target3EntryRoute,
                Target3ExitRoute
            };
            var openingActors = 0;
            foreach (var definition in AmbientNpcDefinitions)
            {
                if (forbiddenTargetSprites.Contains(definition.SpriteId))
                {
                    failure =
                        $"Ambient route {definition.RouteName} reuses a " +
                        $"Scene 1–4 target sprite: {definition.SpriteId}.";
                    return false;
                }
                if (definition.Route.Length < 2 ||
                    !IsCardinalRoute(definition.Route) ||
                    definition.Speed <= 0f)
                {
                    failure =
                        $"Ambient route {definition.RouteName} must be a " +
                        "positive-speed cardinal route with at least two points.";
                    return false;
                }

                if (definition.SpawnTime <= 0f)
                {
                    openingActors++;
                    if (IsOutsideSceneCamera(definition.Route[0]))
                    {
                        failure =
                            $"Opening ambient route {definition.RouteName} " +
                            "must already be visible on the map.";
                        return false;
                    }
                }
                else if (!IsOutsideSceneCamera(definition.Route[0]))
                {
                    failure =
                        $"Later ambient route {definition.RouteName} must " +
                        "enter from outside the map boundary.";
                    return false;
                }

                if (!IsOutsideSceneCamera(definition.Route[^1]))
                {
                    failure =
                        $"Ambient route {definition.RouteName} must finish " +
                        "outside the map boundary.";
                    return false;
                }

                for (var index = 0; index < definition.Route.Length - 1; index++)
                {
                    if (!AmbientSceneNoGoMap.IsSegmentClear(
                            definition.Route[index],
                            definition.Route[index + 1],
                            AmbientNpcFootprint,
                            AmbientNoGoClearance))
                    {
                        failure =
                            $"Ambient route {definition.RouteName} crosses " +
                            $"a Scene 2 no-go zone at segment {index + 1}.";
                        return false;
                    }
                }

                foreach (var targetRoute in protectedTargetRoutes)
                {
                    if (!RoutesShareSegment(definition.Route, targetRoute))
                    {
                        continue;
                    }

                    failure =
                        $"Ambient route {definition.RouteName} overlaps an " +
                        "authored target route segment.";
                    return false;
                }

                if (definition.RouteName != "ambient.performer-viewer" &&
                    MinimumDistanceToRoute(
                        PerformerPosition,
                        definition.Route) < 0.58f)
                {
                    failure =
                        $"Ambient route {definition.RouteName} passes too " +
                        "close to the street performer.";
                    return false;
                }
            }

            if (openingActors != 2)
            {
                failure =
                    "Exactly two ambient decoys must be visible when Scene 2 starts.";
                return false;
            }

            var npc34 = Array.Find(
                AmbientNpcDefinitions,
                item => string.Equals(
                    item.SpriteId,
                    "npc-34",
                    StringComparison.OrdinalIgnoreCase));
            if (npc34 == null ||
                npc34.SpawnTime > 0.1f ||
                npc34.Route.Length < 2 ||
                npc34.Route[0].x <= 8.36f ||
                IsOutsideSceneCamera(npc34.Route[1]) ||
                npc34.Route[^1].y >= -4.705f ||
                !Scene2SpriteActor.UsesAuthoredScene2WalkingRuntime("npc-34"))
            {
                failure =
                    "NPC 34 must spawn as gameplay begins just outside the " +
                    "right edge, immediately walk into the visible map, and " +
                    "finish below the south edge.";
                return false;
            }

            var npc14 = Array.Find(
                AmbientNpcDefinitions,
                item => string.Equals(
                    item.SpriteId,
                    "npc-14",
                    StringComparison.OrdinalIgnoreCase));
            if (npc14 == null ||
                npc14.UseScene3SpriteActor ||
                npc14.Route.Length < 3 ||
                npc14.Route[0].y >= -4.705f ||
                npc14.PausePointIndex <= 0 ||
                npc14.PausePointIndex >= npc14.Route.Length ||
                Mathf.Abs(npc14.PauseDuration - 20f) > 0.001f ||
                npc14.PauseFacing != Vector2.up ||
                Mathf.Abs(npc14.Route[npc14.PausePointIndex].x) > 1f ||
                Mathf.Abs(npc14.Route[npc14.PausePointIndex].y) > 1f ||
                npc14.Route[^1].x <= 8.36f)
            {
                failure =
                    "NPC 14 must enter from the south, stop near map centre " +
                    "on the Scene 2 North idle anchor for 20 seconds, then " +
                    "continue east along a one-way route and leave right.";
                return false;
            }

            var lateAlert = Array.Find(
                AmbientNpcDefinitions,
                item => item.RouteName == "ambient.late-alert-crossing");
            var lateLeft = Array.Find(
                AmbientNpcDefinitions,
                item => item.RouteName == "ambient.late-left-rendezvous");
            var lateSouth = Array.Find(
                AmbientNpcDefinitions,
                item => item.RouteName == "ambient.late-south-rendezvous");
            var lateRight = Array.Find(
                AmbientNpcDefinitions,
                item => item.RouteName == "ambient.late-right-cafe-check");
            if (lateAlert == null ||
                lateAlert.SpriteId != "npc-23-jacket" ||
                lateAlert.Cue != AmbientNpcCue.AlertPhone ||
                !lateAlert.UseScene3SpriteActor ||
                Mathf.Abs(lateAlert.SpawnTime - 75f) > 0.001f ||
                lateAlert.Route[0].x <= 8.36f ||
                lateAlert.Route[^1].x >= -8.36f ||
                Mathf.Abs(lateAlert.Route[0].y - 0.1f) > 0.001f ||
                Mathf.Abs(lateAlert.Route[^1].y - 0.1f) > 0.001f)
            {
                failure =
                    "The late alert-phone decoy must enter from the right at " +
                    "75 seconds on the lower plaza lane and complete one " +
                    "westbound crossing without meeting NPC 14.";
                return false;
            }
            if (lateLeft == null ||
                lateLeft.SpriteId != "npc-11" ||
                !lateLeft.UseScene3SpriteActor ||
                !lateLeft.ReuseScene1Walking ||
                Mathf.Abs(lateLeft.SpawnTime - 85f) > 0.001f ||
                Mathf.Abs(lateLeft.PauseDuration - 9f) > 0.001f ||
                lateLeft.PauseFacing != Vector2.right ||
                lateLeft.Route[0].x >= -8.36f ||
                lateLeft.Route[^1].x >= -8.36f)
            {
                failure =
                    "The late left-side no-phone decoy must reuse NPC 11, " +
                    "enter and leave through the left edge, and wait once.";
                return false;
            }
            if (lateSouth == null ||
                lateSouth.SpriteId != "npc-34" ||
                lateSouth.UseScene3SpriteActor ||
                !Scene2SpriteActor.UsesAuthoredScene2WalkingRuntime("npc-34") ||
                Mathf.Abs(lateSouth.SpawnTime - 78f) > 0.001f ||
                Mathf.Abs(lateSouth.PauseDuration - 20f) > 0.001f ||
                lateSouth.PauseFacing != Vector2.up ||
                Mathf.Abs(lateSouth.Route[0].x + 1.25f) > 0.001f ||
                Mathf.Abs(lateSouth.Route[^1].x + 1.25f) > 0.001f ||
                lateSouth.Route[0].y > -5.4f ||
                lateSouth.Route[^1].y > -5.4f)
            {
                failure =
                    "The late south-side decoy must reuse NPC 34, begin fully " +
                    "below the map at 78 seconds on the west-shifted centre " +
                    "lane, wait once, and return through the south edge.";
                return false;
            }
            if (lateRight == null ||
                lateRight.SpriteId != "npc-12" ||
                !lateRight.UseScene3SpriteActor ||
                !lateRight.ReuseScene1Walking ||
                Mathf.Abs(lateRight.SpawnTime - 96f) > 0.001f ||
                Mathf.Abs(lateRight.PauseDuration - 15f) > 0.001f ||
                lateRight.PauseFacing != Vector2.left ||
                lateRight.Route[0].x <= 8.36f ||
                lateRight.Route[^1].x <= 8.36f)
            {
                failure =
                    "The late right-side no-phone decoy must reuse NPC 12, " +
                    "enter and leave through the right edge, and change lanes.";
                return false;
            }

            var viewer = Array.Find(
                AmbientNpcDefinitions,
                item => item.RouteName == "ambient.performer-viewer");
            if (viewer == null || viewer.PausePointIndex < 0 ||
                viewer.Route[viewer.PausePointIndex].x >= PerformerPosition.x ||
                viewer.Route[viewer.PausePointIndex].y >= PerformerPosition.y)
            {
                failure =
                    "The temporary viewer must stop at the performer's lower-left.";
                return false;
            }

            var briefPhone = Array.Find(
                AmbientNpcDefinitions,
                item => item.Cue == AmbientNpcCue.BriefPhone);
            if (briefPhone == null ||
                Mathf.Abs(
                    briefPhone.PauseDuration -
                    AmbientBriefPhoneDuration -
                    AmbientPhoneStowDuration) > 0.001f)
            {
                failure =
                    "The brief phone checker must expose the phone for two " +
                    "seconds, then play the complete stow action.";
                return false;
            }

            for (var firstIndex = 0;
                 firstIndex < AmbientNpcDefinitions.Length;
                 firstIndex++)
            {
                for (var secondIndex = firstIndex + 1;
                     secondIndex < AmbientNpcDefinitions.Length;
                     secondIndex++)
                {
                    if (RoutesShareSegment(
                            AmbientNpcDefinitions[firstIndex].Route,
                            AmbientNpcDefinitions[secondIndex].Route))
                    {
                        failure =
                            $"Ambient routes " +
                            $"{AmbientNpcDefinitions[firstIndex].RouteName} and " +
                            $"{AmbientNpcDefinitions[secondIndex].RouteName} " +
                            "must not overlap.";
                        return false;
                    }
                }
            }

            for (var time = 0f; time < SceneDuration; time += 0.25f)
            {
                for (var firstIndex = 0;
                     firstIndex < AmbientNpcDefinitions.Length;
                     firstIndex++)
                {
                    if (!TryEvaluateAmbientNpc(
                            AmbientNpcDefinitions[firstIndex],
                            time,
                            out var firstPosition,
                            out _,
                            out _,
                            out _,
                            out _))
                    {
                        continue;
                    }

                    for (var secondIndex = firstIndex + 1;
                         secondIndex < AmbientNpcDefinitions.Length;
                         secondIndex++)
                    {
                        if (TryEvaluateAmbientNpc(
                                AmbientNpcDefinitions[secondIndex],
                                time,
                                out var secondPosition,
                                out _,
                                out _,
                                out _,
                                out _) &&
                            PrototypeMovementModule.PersonalSpaceOverlaps(
                                firstPosition,
                                secondPosition,
                                0.58f))
                        {
                            failure =
                                $"Ambient actors {firstIndex + 1} and " +
                                $"{secondIndex + 1} overlap at {time:0.00}s.";
                            return false;
                        }
                    }
                }
            }

            failure = string.Empty;
            return true;
        }

        private static bool IsOutsideSceneCamera(Vector3 point) =>
            Mathf.Abs(point.x) > 8.36f ||
            Mathf.Abs(point.y) > 4.705f;

        private static bool RoutesShareSegment(
            IReadOnlyList<Vector3> first,
            IReadOnlyList<Vector3> second)
        {
            for (var firstIndex = 0; firstIndex < first.Count - 1; firstIndex++)
            {
                var firstA = first[firstIndex];
                var firstB = first[firstIndex + 1];
                for (var secondIndex = 0;
                     secondIndex < second.Count - 1;
                     secondIndex++)
                {
                    var secondA = second[secondIndex];
                    var secondB = second[secondIndex + 1];
                    var firstHorizontal =
                        Mathf.Abs(firstA.y - firstB.y) <= 0.001f;
                    var secondHorizontal =
                        Mathf.Abs(secondA.y - secondB.y) <= 0.001f;
                    if (firstHorizontal != secondHorizontal)
                    {
                        continue;
                    }

                    if (firstHorizontal)
                    {
                        if (Mathf.Abs(firstA.y - secondA.y) > 0.001f)
                        {
                            continue;
                        }
                        if (IntervalsOverlap(
                                firstA.x,
                                firstB.x,
                                secondA.x,
                                secondB.x))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (Mathf.Abs(firstA.x - secondA.x) > 0.001f)
                        {
                            continue;
                        }
                        if (IntervalsOverlap(
                                firstA.y,
                                firstB.y,
                                secondA.y,
                                secondB.y))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static float MinimumDistanceToRoute(
            Vector3 point,
            IReadOnlyList<Vector3> route)
        {
            var minimum = float.PositiveInfinity;
            for (var index = 0; index < route.Count - 1; index++)
            {
                var start = (Vector2)route[index];
                var end = (Vector2)route[index + 1];
                var segment = end - start;
                var denominator = segment.sqrMagnitude;
                var progress = denominator <= 0.000001f
                    ? 0f
                    : Mathf.Clamp01(
                        Vector2.Dot((Vector2)point - start, segment) /
                        denominator);
                var closest = start + segment * progress;
                minimum = Mathf.Min(
                    minimum,
                    Vector2.Distance(point, closest));
            }

            return minimum;
        }

        private static bool IntervalsOverlap(
            float firstA,
            float firstB,
            float secondA,
            float secondB)
        {
            var minimum = Mathf.Max(
                Mathf.Min(firstA, firstB),
                Mathf.Min(secondA, secondB));
            var maximum = Mathf.Min(
                Mathf.Max(firstA, firstB),
                Mathf.Max(secondA, secondB));
            return maximum - minimum > 0.02f;
        }

        private static bool IsCardinalRoute(IReadOnlyList<Vector3> route)
        {
            for (var index = 0; index < route.Count - 1; index++)
            {
                var delta = route[index + 1] - route[index];
                if (Mathf.Abs(delta.x) > 0.001f &&
                    Mathf.Abs(delta.y) > 0.001f)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool StrictlyIncreasing(IReadOnlyList<float> values)
        {
            for (var index = 1; index < values.Count; index++)
            {
                if (values[index] <= values[index - 1])
                {
                    return false;
                }
            }

            return true;
        }

#if UNITY_EDITOR
        public void PreviewJobReport()
        {
            _introActive = false;
            _hud.SetIntroVisible(false);
            InterventionSession.Current.BeginSceneAttempt(
                InterventionSceneId.Scene2HighStreet);
            InterventionSession.Current.RecordSecured(Scene2Opportunities[0]);
            InterventionSession.Current.RecordSecured(Scene2Opportunities[2]);
            _stars = 2;
            _hud.SetStars(_stars);
            _sceneElapsed = SceneDuration;
            _flow = FlowState.Observe;
            EndScene();
        }

        public GameObject PrepareJobReportSnapshot(int opportunityIndex)
        {
            if (opportunityIndex < 0 ||
                opportunityIndex >= _targets.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(opportunityIndex));
            }

            var moment = opportunityIndex switch
            {
                0 => 22f,
                1 => 54f,
                _ => 92f
            };
            SeekToTime(moment);
            _introActive = false;
            _hud.SetIntroVisible(false);

            var target = _targets[opportunityIndex];
            _selectedTarget = null;
            _selectedCivilian = null;
            _activeTarget = target;
            _activePerson = target.Person;
            if (opportunityIndex == 2)
            {
                // Match the real Send path before taking the report image.
                // The phone anchor changes with the seated sprite, so deriving
                // a screenshot-only contact point before resetting/capturing
                // it is what placed thief-03 in the wrong position.
                ResetCafePhoneToTable();
                CaptureCafePhoneAnchor();
                _cafeAttemptContact = ResolveCafeAttemptContact(
                    ContactPoint(target, target.Person));
                _cafeAttemptContactValid = true;
            }
            target.Person.SetSelected(false);
            target.Person.SetAwarenessVisible(false);
            switch (opportunityIndex)
            {
                case 0:
                    target.Person.SetFacing(Vector2.right, true);
                    target.SpriteActor?.PlayRuntimeAction(
                        "walking-looking",
                        Vector2.right,
                        "Loop",
                        true,
                        true);
                    break;
                case 1:
                    target.Person.SetFacing(Vector2.left, true);
                    target.SpriteActor?.PlayRuntimeAction(
                        "walking-happy",
                        Vector2.left,
                        "Loop",
                        true,
                        true);
                    break;
                default:
                    target.Person.SetFacing(Vector2.right, true);
                    target.SpriteActor?.PlayRuntimeAction(
                        "seated-talk",
                        Vector2.right,
                        "Loop",
                        true,
                        true);
                    break;
            }
            ApplyTargetVisuals(target);

            _thief.transform.position = opportunityIndex == 2
                ? ActiveAttemptContactPoint()
                : ContactPoint(target, target.Person);
            _thief.SetFacing(
                opportunityIndex == 2
                    ? Vector2.down
                    : target.Person.transform.position -
                      _thief.transform.position,
                true);
            _thief.SetReaching(true);
            _thief.SetActionLabel("REACHING");
            if (opportunityIndex == 2)
            {
                _stealElapsed = CafeTalkingDuration +
                    (CafePaperCoverFrameIndex + 0.5f) /
                    Scene3SpriteActor.ThiefCafeStealPaperFrameCount *
                    CafeStealPaperDuration;
                _thiefSpriteActor?.SetThiefCafeStealPaperSouthProgress(
                    (CafePaperCoverFrameIndex + 0.5f) /
                    Scene3SpriteActor.ThiefCafeStealPaperFrameCount);
                target.Person.SetPhoneExposed(
                    CafePhoneVisibleDuringSteal(_stealElapsed));
                _thief.SetWorldSortingOrder(CafeThiefBodySortingOrder);
                _thiefSpriteActor?.SetThiefCafeNewspaperSortingOrder(
                    CafePaperSortingOrder);
            }
            else
            {
                _thiefSpriteActor?.SetThiefWalkingStealProgress(
                    target.Person.transform.position -
                    _thief.transform.position,
                    0.32f);
            }

            var phone = FindDescendant(
                target.Person.transform,
                "Accessible Phone Sprite");
            var phonePosition = phone != null
                ? phone.position
                : target.Person.transform.position + Vector3.up * 0.55f;
            var focusPosition = opportunityIndex switch
            {
                0 => Target1Window + new Vector3(0f, 0.7f, 0f),
                1 => PerformerPosition,
                _ => target.Person.transform.position + Vector3.left * 0.12f
            };
            var focusLabel = opportunityIndex switch
            {
                0 => "ATTENTION: SHOP WINDOW",
                1 => "ATTENTION: PERFORMER",
                _ => "TARGET / PHONE OWNER"
            };

            Time.timeScale = 0f;
            return CreateSnapshotAnnotations(
                opportunityIndex,
                phonePosition,
                target.Person.transform.position,
                focusPosition,
                focusLabel);
        }

        private GameObject CreateSnapshotAnnotations(
            int opportunityIndex,
            Vector3 phonePosition,
            Vector3 targetPosition,
            Vector3 focusPosition,
            string focusLabel)
        {
            var root = new GameObject("Scene 2 Job Report Snapshot Annotations");
            root.transform.SetParent(transform, false);
            var phoneColor = MineNowUITheme.Orange;
            var attentionColor = MineNowUITheme.Orange;
            var focusAnnotationPosition = focusPosition + Vector3.up * 0.4f;
            CreateAnnotationCircle(root.transform, phonePosition, 0.24f, phoneColor);
            CreateAnnotationCircle(
                root.transform,
                focusAnnotationPosition,
                opportunityIndex switch
                {
                    0 => 0.38f,
                    2 => 0.36f,
                    _ => 0.68f
                },
                attentionColor);
            if (opportunityIndex != 2)
            {
                PrototypeJobReportAnnotationStyle.Line(
                    "Attention Sightline",
                    root.transform,
                    new[]
                    {
                        targetPosition + Vector3.up * 0.62f,
                        focusAnnotationPosition
                    },
                    attentionColor,
                    0.027f,
                    246,
                    false);
            }

            var phoneLabelOffset = opportunityIndex switch
            {
                1 => new Vector3(0.75f, -0.7f, 0f),
                2 => new Vector3(1.35f, -0.95f, 0f),
                _ => new Vector3(0f, -0.9f, 0f)
            };
            var focusLabelOffset = opportunityIndex switch
            {
                0 => new Vector3(0f, 1.04f, 0f),
                1 => new Vector3(-0.75f, 1.55f, 0f),
                _ => new Vector3(-0.85f, 1.35f, 0f)
            };
            CreateAnnotationLabel(
                root.transform,
                phonePosition + phoneLabelOffset,
                opportunityIndex == 2
                    ? "PHONE UNDER NEWSPAPER"
                    : "EXPOSED PHONE",
                phoneColor,
                opportunityIndex == 2 ? 3.2f : 1.95f);
            CreateAnnotationLabel(
                root.transform,
                focusAnnotationPosition + focusLabelOffset,
                focusLabel,
                attentionColor,
                opportunityIndex == 2 ? 3.2f : 2.75f);
            return root;
        }

        private static void CreateAnnotationCircle(
            Transform parent,
            Vector3 centre,
            float radius,
            Color color)
        {
            const int segments = 48;
            var points = new Vector3[segments];
            for (var index = 0; index < segments; index++)
            {
                var angle = index / (float)segments * Mathf.PI * 2f;
                points[index] = centre + new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f);
            }

            PrototypeJobReportAnnotationStyle.Line(
                "Annotation Circle",
                parent,
                points,
                color,
                0.06f,
                248,
                true);
        }

        private static void CreateAnnotationLabel(
            Transform parent,
            Vector3 position,
            string value,
            Color color,
            float width)
        {
            var isPhoneLabel = value == "EXPOSED PHONE" ||
                               value == "PHONE UNDER NEWSPAPER";
            var background = isPhoneLabel ? MineNowUITheme.Orange : MineNowUITheme.Ink;
            var foreground = isPhoneLabel ? MineNowUITheme.Ink : MineNowUITheme.Paper;
            TutorialGeometryFactory.Quad(
                $"{value} Background",
                parent,
                position,
                new Vector2(width, 0.36f),
                background,
                249);
            var label = TutorialGeometryFactory.Label(
                value,
                parent,
                position,
                value,
                foreground,
                0.043f,
                250);
            // Snapshot labels are UI: use the same bundled Barlow weight as
            // the report, while keeping every authored world anchor and crop.
            var font = MineNowUITheme.GetLegacyBodyFont(700);
            label.font = font;
            label.fontStyle = FontStyle.Normal;
            if (font != null)
            {
                font.RequestCharactersInTexture(value, label.fontSize, FontStyle.Normal);
                label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }
            // TextMesh vertex colour uses the legacy font shader; supply
            // linear colour in a Linear project so captured text matches the
            // Canvas palette rather than receiving a second gamma transform.
            label.color = QualitySettings.activeColorSpace == ColorSpace.Linear
                ? foreground.linear
                : foreground;
            _ = color;
        }

#endif

        private static Transform FindDescendant(Transform root, string name)
        {
            foreach (Transform child in root)
            {
                if (child.name == name)
                {
                    return child;
                }

                var nested = FindDescendant(child, name);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }

        private void ShowFeedback(string message, Color color, float duration)
        {
            _hud.SetFeedback(message, color);
            _feedbackUntil = _sceneElapsed + duration;
        }

        private void OnGUI()
        {
            if (!_debugVisible)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(18f, 118f, 520f, 370f), GUI.skin.box);
            GUILayout.Label("SCENE 2 STATE INSPECTOR  [F1]");
            GUILayout.Label(
                "Cast: T1 backpack-04 | T2 totebag-08 | T3 npc-24 | friend npc-27");
            GUILayout.Label(
                "Ambient decoys: npc-25-jacket, npc-11, npc-23-jacket, " +
                "npc-14, npc-25-jacket, npc-12, npc-34, npc-07, " +
                "npc-23-jacket, npc-11, npc-34, npc-12 (late reuses)");
            GUILayout.Label($"Clock: {_sceneElapsed:0.00} / {SceneDuration:0}s");
            GUILayout.Label($"Flow: {_flow}   Stars: {_stars}");
            GUILayout.Label(
                $"Visible civilians: {CountVisibleCivilians()}  " +
                "(authored per encounter, no random cue cycles)");
            foreach (var target in _targets)
            {
                GUILayout.Label(
                    $"T{target.Index + 1}: {target.Stage} | {target.Phone} | " +
                    $"active={target.IsActive} secured={target.Secured} missed={target.Missed} | " +
                    $"alert={target.Person.AlertProgress:0.00}");
            }
            GUILayout.Label("R = restart   P = fast-forward panel   O = sprite names");
            GUILayout.Label("F5 = T1 open   F6 = T2 open   F8 = T3 open");
            GUILayout.EndArea();
        }

        private int CountVisibleCivilians()
        {
            var count = 0;
            foreach (var target in _targets)
            {
                if (target.Person.gameObject.activeInHierarchy)
                {
                    count++;
                }
            }
            foreach (var civilian in _civilianDecoys)
            {
                if (civilian.gameObject.activeInHierarchy)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
