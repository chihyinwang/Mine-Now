using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Runtime-only Scene 3 bridge from the approved 160 px sprite contract to
    /// TutorialGeometryPerson. Body frames stay phone-free; the phone remains
    /// a separate attachment owned by TutorialGeometryPerson.
    /// </summary>
    public sealed class Scene3SpriteActor : MonoBehaviour
    {
        private const float CanvasHeight = 2.05f;
        private const float DefaultWalkFramesPerSecond = 10f;
        private const float AccompliceWalkFramesPerSecond = 12f;
        private const float MotionStopGraceDuration = 0.12f;
        private const float DirectionSqrEpsilon = 0.0000000001f;
        private const float ActionFramesPerSecond = 10f;
        public const float AccompliceQueueRunFramesPerSecond = 12f;
        public const string AccompliceQueueRunActionFolder = "RunningWest";
        public const string QueueCutInAngerActionFolder =
            "UnhappyCutInLineNorth";
        private const float RuntimeFrameSize = 160f;
        private const float SceneCharacterVisibleHeight = 1.67f;
        internal const float Npc32VisiblePixelHeight = 131.4f;
        private const float ThiefIdleSouthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 89f;
        private const float ThiefIdleNorthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 89f;
        private const float ThiefIdleWestCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 87f;
        private const float ThiefIdleEastCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 87f;
        private const float ThiefWalkingSouthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 132f;
        private const float ThiefWalkingNorthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 132f;
        private const float ThiefWalkingWestCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 83f;
        private const float ThiefWalkingEastCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 83f;
        private const float ThiefStandingStealCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 86f;
        private const float ThiefWalkingStealCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 132f;
        internal const float ThiefCafeActionCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 117f;
        private const float ThiefStandingStealFramesPerSecond = 12f;
        private const float ThiefWalkingStealFramesPerSecond = 10f;
        internal const float ThiefCafeActionFramesPerSecond = 12f;
        internal const float ThiefScene4ActionFramesPerSecond = 12f;
        private const int ThiefStandingStealFrameCount = 41;
        private const int ThiefWalkingStealFrameCount = 50;
        internal const int ThiefCafeTalkingFrameCount = 8;
        internal const int ThiefCafeStealPaperFrameCount = 42;
        internal const int ThiefScene4SnatchFrameCount = 13;
        internal const int ThiefScene4RunningFrameCount = 10;
        internal const int ThiefScene4SnatchContactFrameNumber = 9;
        internal const int ThiefScene4SnatchContactFrameIndex =
            ThiefScene4SnatchContactFrameNumber - 1;
        internal const float ThiefScene4SnatchDuration =
            ThiefScene4SnatchFrameCount /
            ThiefScene4ActionFramesPerSecond;
        private const float ThiefScene4ActionCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 132f;
        private const int DefaultThiefCafeNewspaperSortingOrder = 34;
        private const float RuntimeAnchorYFromTop = 138f;
        private const float PocketPhoneHeight = 0.14f;
        private const float PocketSidePhoneHeight = 0.22f;
        private const float PocketSidePhoneOutwardOffset = 0.055f;
        private const float TotePhoneHeight = 0.16f;
        private const float HandheldPhoneHeight = 0.19f;
        private const int PhoneSortingOrder = 36;
        private const string Scene1WalkingRoot =
            "Prototype/Art/Scene1Ambient";
        private const string Scene3CastRoot =
            "Prototype/Art/Scene3Cast";
        private const string Thief03Root = "Prototype/Art/Thief03";
        private const string Thief03Scene134Root =
            "Prototype/Art/Thief03Scene134";
        private const string Thief03Scene2Root =
            "Prototype/Art/Thief03Scene2";
        private const string Thief03Scene4Root =
            "Prototype/Art/Thief03Scene4";

        private enum CardinalDirection
        {
            North,
            South,
            West,
            East
        }

        private readonly Dictionary<string, Sprite[]> _clipCache = new();
        private TutorialGeometryPerson _person;
        private string _spriteId = string.Empty;
        private string _walkingRoot = string.Empty;
        private string _actionRoot = string.Empty;
        private string _currentClipKey = string.Empty;
        private CardinalDirection _currentDirection = CardinalDirection.South;
        private bool _totePhone;
        private bool _supportsPhone;
        private bool _useWhiteBorderHandset;
        private bool _phoneUsesHandheldPresentation;
        private bool _phoneUsesSidePresentation;
        private bool _usesThief03;
        private bool _motionWalking;
        private float _lastWalkingSignalTime = float.NegativeInfinity;
        private Vector2 _phoneSocketPreviewPixelOffset;
        private SpriteRenderer _thiefCafeNewspaperRenderer;
        private int _thiefCafeNewspaperSortingOrder =
            DefaultThiefCafeNewspaperSortingOrder;

        public string SpriteId => _spriteId;
        public bool SupportsPhone => _supportsPhone;

        public void Initialize(
            TutorialGeometryPerson person,
            string spriteId,
            bool reuseScene1Walking,
            bool totePhone,
            bool showWorldLabels,
            bool forcePhoneSupport = false,
            bool disablePhoneSupport = false,
            Vector2 phoneSocketPreviewPixelOffset = default)
        {
            _person = person;
            _spriteId = spriteId;
            _walkingRoot = reuseScene1Walking
                ? $"{Scene1WalkingRoot}/{spriteId}"
                : $"{Scene3CastRoot}/{spriteId}";
            _actionRoot = $"{Scene3CastRoot}/{spriteId}/Actions";
            _totePhone = totePhone;
            _supportsPhone = !disablePhoneSupport &&
                (CanCarryPhone(spriteId) || forcePhoneSupport);
            _useWhiteBorderHandset =
                UsesScene3QueueWhiteBorderHandset(spriteId);
            _phoneSocketPreviewPixelOffset =
                phoneSocketPreviewPixelOffset;

            _person.SetWorldLabelsVisible(showWorldLabels);
            _person.SetGeometryPhoneVisualsVisible(false);

            var initialFrames = spriteId == "npc-06"
                ? LoadFrames(
                    $"{_actionRoot}/WalkingWithPhoneWest/Start",
                    false)
                : LoadWalkingFrames(
                    CardinalDirection.South,
                    false);
            if (initialFrames.Length == 0)
            {
                initialFrames = LoadWalkingFrames(
                    CardinalDirection.West,
                    false);
            }
            if (initialFrames.Length == 0 &&
                spriteId == "target-totebag-06")
            {
                initialFrames = LoadWalkingFrames(
                    CardinalDirection.West,
                    true);
            }
            if (initialFrames.Length == 0)
            {
                Debug.LogError(
                    $"[Scene3SpriteActor] No idle frames for {spriteId}.");
                return;
            }

            _person.ConfigureSpriteVisual(
                initialFrames,
                ActionFramesPerSecond,
                CanvasHeight,
                Vector3.zero);
            if (_supportsPhone)
            {
                ConfigurePhoneAttachment();
            }
            SetMotion(Vector2.down, false, true);
        }

        public void InitializeThief03(
            TutorialGeometryPerson person,
            bool showWorldLabels)
        {
            _person = person;
            _spriteId = "thief-03";
            _walkingRoot = string.Empty;
            _actionRoot = string.Empty;
            _usesThief03 = true;

            _person.SetWorldLabelsVisible(showWorldLabels);
            // Thief03 is sprite-authored. Never reveal the prototype geometry
            // phone when SetCarryingPhone(true) runs after a successful theft.
            _person.SetGeometryPhoneVisualsVisible(false);
            var initialFrames = LoadThiefFrames(
                CardinalDirection.East,
                false);
            if (initialFrames.Length == 0)
            {
                Debug.LogError("[Scene3SpriteActor] No Thief03 idle frames.");
                return;
            }

            _person.ConfigureSpriteVisual(
                initialFrames,
                1f,
                ThiefCanvasHeight(CardinalDirection.East, false),
                Vector3.zero);
            SetMotion(Vector2.right, false, true);
        }

        public void SetMotion(
            Vector2 direction,
            bool walking,
            bool force = false)
        {
            if (_person == null)
            {
                return;
            }

            if (_usesThief03)
            {
                HideThiefCafeNewspaperOverlay();
            }

            if (_supportsPhone)
            {
                _person.SetPhoneAttachmentVisible(true);
            }

            if (walking)
            {
                _lastWalkingSignalTime = Time.unscaledTime;
            }
            else if (ShouldIgnoreTransientStop(
                         _motionWalking,
                         Time.unscaledTime - _lastWalkingSignalTime,
                         force))
            {
                return;
            }

            var resolved = direction.sqrMagnitude > DirectionSqrEpsilon
                ? ResolveCardinal(direction)
                : _currentDirection;
            if (!walking && _spriteId == "target-totebag-06")
            {
                // This approved actor is west-only. Its idle anchor is the
                // first West Loop frame, never a missing South idle or a
                // continuously playing walk clip.
                resolved = CardinalDirection.West;
            }
            var derivedEastFromWest =
                !_usesThief03 &&
                ShouldDeriveEastFromWest(_spriteId) &&
                resolved == CardinalDirection.East;
            var authoredDirection = derivedEastFromWest
                ? CardinalDirection.West
                : resolved;
            var clipKey = $"motion:{resolved}:{walking}";
            if (!force && clipKey == _currentClipKey)
            {
                return;
            }

            var usesNpc06TransparentIdle =
                !_usesThief03 &&
                !walking &&
                _spriteId == "npc-06";
            var frames = _usesThief03
                ? LoadThiefFrames(resolved, walking)
                : usesNpc06TransparentIdle &&
                      authoredDirection == CardinalDirection.West
                        ? LoadFrames(
                            $"{_actionRoot}/WalkingWithPhoneWest/Start",
                            false)
                    : LoadWalkingFrames(
                        authoredDirection,
                        usesNpc06TransparentIdle || walking);
            if (frames.Length == 0 && !walking &&
                _spriteId == "target-totebag-06")
            {
                // totebag-06 currently has approved Loop clips only. Holding
                // the first approved walk frame gives it a stable idle pose.
                frames = LoadWalkingFrames(authoredDirection, true);
            }
            if (frames.Length == 0 && walking)
            {
                frames = _usesThief03
                    ? LoadThiefFrames(resolved, false)
                    : LoadWalkingFrames(resolved, false);
                walking = false;
                clipKey = $"motion:{resolved}:False";
            }
            if (frames.Length == 0)
            {
                return;
            }

            _currentDirection = resolved;
            _currentClipKey = clipKey;
            _motionWalking = walking;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(derivedEastFromWest);
            _person.SetSpriteClipAtHeight(
                frames,
                walking ? WalkFramesPerSecond(resolved) : 1f,
                _usesThief03
                    ? ThiefCanvasHeight(resolved, walking)
                    : MotionCanvasHeight(resolved, walking),
                walking,
                0,
                true);
            if (!_usesThief03 && _supportsPhone)
            {
                UpdatePhoneSockets(
                    walking
                        ? $"walking/{DirectionName(resolved)}/Loop"
                        : $"idle/{DirectionName(resolved)}/Idle",
                    frames.Length);
            }
        }

        /// <summary>
        /// Ends a completed movement on the matching single-frame anchor.
        /// This deliberately bypasses the transient-stop grace period because
        /// state transitions may report their terminal stop only once.
        /// </summary>
        public void SetIdleAnchor(Vector2 direction = default)
        {
            SetMotion(direction, false, true);
        }

        public bool PlayAction(
            string actionFolder,
            string clipFolder,
            Vector2 facing,
            bool loop,
            bool force = false,
            int repetitions = 1)
        {
            if (_person == null)
            {
                return false;
            }

            var resolved = ResolveCardinal(facing);
            repetitions = Mathf.Max(1, repetitions);
            if (_supportsPhone)
            {
                _person.SetPhoneAttachmentVisible(true);
            }
            var clipKey =
                $"action:{actionFolder}:{clipFolder}:{resolved}:{loop}:{repetitions}";
            if (!force && clipKey == _currentClipKey)
            {
                return true;
            }

            var resourcePath = $"{_actionRoot}/{actionFolder}/{clipFolder}";
            var frames = LoadFrames(resourcePath, false);
            if (frames.Length == 0)
            {
                return false;
            }
            if (!loop && repetitions > 1)
            {
                var repeatedFrames = new Sprite[frames.Length * repetitions];
                for (var repetition = 0; repetition < repetitions; repetition++)
                {
                    Array.Copy(
                        frames,
                        0,
                        repeatedFrames,
                        repetition * frames.Length,
                        frames.Length);
                }
                frames = repeatedFrames;
            }

            _currentDirection = resolved;
            _currentClipKey = clipKey;
            _motionWalking = false;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(
                ShouldMirrorAuthoredAction(actionFolder, resolved));
            _person.SetSpriteClipAtHeight(
                frames,
                ActionFramesPerSecondFor(actionFolder),
                ActionCanvasHeightFor(actionFolder),
                true,
                0,
                loop);
            if (_supportsPhone)
            {
                UpdatePhoneSockets(
                    $"action/{actionFolder}/{clipFolder}",
                    frames.Length);
            }
            return true;
        }

        public bool ShowActionFrame(
            string actionFolder,
            string clipFolder,
            Vector2 facing,
            int frameIndex)
        {
            if (_person == null)
            {
                return false;
            }

            var resourcePath = $"{_actionRoot}/{actionFolder}/{clipFolder}";
            var frames = LoadFrames(resourcePath, false);
            if (frames.Length == 0)
            {
                return false;
            }

            if (_supportsPhone)
            {
                _person.SetPhoneAttachmentVisible(true);
            }

            var resolved = ResolveCardinal(facing);
            frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
            var clipKey =
                $"action-frame:{actionFolder}:{clipFolder}:{resolved}:{frameIndex}";
            if (clipKey == _currentClipKey)
            {
                return true;
            }

            _currentDirection = resolved;
            _currentClipKey = clipKey;
            _motionWalking = false;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(
                ShouldMirrorAuthoredAction(actionFolder, resolved));
            _person.SetSpriteClipAtHeight(
                frames,
                1f,
                ActionCanvasHeightFor(actionFolder),
                false,
                frameIndex,
                false);
            if (_supportsPhone)
            {
                UpdatePhoneSockets(
                    $"action/{actionFolder}/{clipFolder}",
                    frames.Length);
            }
            return true;
        }

        public static bool CanCarryPhone(string spriteId)
        {
            if (string.IsNullOrWhiteSpace(spriteId))
            {
                return false;
            }

            return spriteId.StartsWith(
                       "target-",
                       StringComparison.OrdinalIgnoreCase) ||
                   spriteId.EndsWith(
                       "-jacket",
                       StringComparison.OrdinalIgnoreCase) ||
                   spriteId.EndsWith(
                       "-coat",
                       StringComparison.OrdinalIgnoreCase) ||
                   // The stable runtime key omits its source folder suffix:
                   // Sprites/npc/npc-22-jacket.
                   string.Equals(
                       spriteId,
                       "npc-22",
                       StringComparison.OrdinalIgnoreCase);
        }

        internal static bool ShouldIgnoreTransientStop(
            bool currentlyWalking,
            float secondsSinceWalking,
            bool force)
        {
            return !force &&
                   currentlyWalking &&
                   secondsSinceWalking >= 0f &&
                   secondsSinceWalking < MotionStopGraceDuration;
        }

        public bool SetThiefStealProgress(
            Vector2 targetDirection,
            float normalizedProgress)
        {
            return SetThiefStealProgress(
                targetDirection,
                normalizedProgress,
                false);
        }

        public bool SetThiefWalkingStealProgress(
            Vector2 targetDirection,
            float normalizedProgress)
        {
            return SetThiefStealProgress(
                targetDirection,
                normalizedProgress,
                true);
        }

        public bool SetThiefScene4SnatchEastProgress(
            float normalizedProgress)
        {
            if (_person == null || !_usesThief03)
            {
                return false;
            }

            const string resourcePath =
                Thief03Scene4Root + "/SnatchEast/Action";
            var frames = LoadFrames(resourcePath, true);
            if (!IsNamedClip(
                    frames,
                    ThiefScene4SnatchFrameCount,
                    "snatch_"))
            {
                Debug.LogError(
                    "[Scene3SpriteActor] Scene 4 SnatchEast must use the " +
                    $"approved {ThiefScene4SnatchFrameCount}-frame clip.");
                return false;
            }

            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(
                    Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _currentDirection = CardinalDirection.East;
            _currentClipKey = $"thief-scene4-snatch:east:{frameIndex}";
            _motionWalking = false;
            HideThiefCafeNewspaperOverlay();
            _person.SetFacing(Vector2.right, true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteClipAtHeight(
                frames,
                ThiefScene4ActionFramesPerSecond,
                ThiefScene4ActionCanvasHeight,
                false,
                frameIndex,
                false);
            return true;
        }

        internal static int ThiefScene4SnatchFrameForElapsed(
            float elapsed)
        {
            return Mathf.Clamp(
                Mathf.FloorToInt(
                    Mathf.Max(0f, elapsed) *
                    ThiefScene4ActionFramesPerSecond +
                    0.0001f),
                0,
                ThiefScene4SnatchFrameCount - 1);
        }

        public bool PlayThiefScene4RunningWest()
        {
            if (_person == null || !_usesThief03)
            {
                return false;
            }

            const string resourcePath =
                Thief03Scene4Root + "/RunningWest/Loop";
            var frames = LoadFrames(resourcePath, true);
            if (!IsNamedClip(
                    frames,
                    ThiefScene4RunningFrameCount,
                    "run_loop_"))
            {
                Debug.LogError(
                    "[Scene3SpriteActor] Scene 4 RunningWest must use the " +
                    $"approved {ThiefScene4RunningFrameCount}-frame clip.");
                return false;
            }

            const string clipKey = "thief-scene4-running:west";
            if (_currentClipKey == clipKey)
            {
                return true;
            }

            _currentDirection = CardinalDirection.West;
            _currentClipKey = clipKey;
            _motionWalking = true;
            _lastWalkingSignalTime = Time.unscaledTime;
            HideThiefCafeNewspaperOverlay();
            _person.SetFacing(Vector2.left, true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteClipAtHeight(
                frames,
                ThiefScene4ActionFramesPerSecond,
                ThiefScene4ActionCanvasHeight,
                true,
                0,
                true);
            return true;
        }

        public bool PlayThiefCafeTalkingSouth()
        {
            if (_person == null || !_usesThief03)
            {
                return false;
            }

            const string resourcePath =
                Thief03Scene2Root + "/TalkingSouth/Loop";
            var frames = LoadFrames(resourcePath, true);
            if (!IsNamedClip(
                    frames,
                    ThiefCafeTalkingFrameCount,
                    "talk_loop_"))
            {
                Debug.LogError(
                    "[Scene3SpriteActor] TalkingSouth must use the approved " +
                    $"{ThiefCafeTalkingFrameCount}-frame cafe clip.");
                return false;
            }

            _currentDirection = CardinalDirection.South;
            _currentClipKey = "thief-cafe-talking:south";
            _motionWalking = false;
            HideThiefCafeNewspaperOverlay();
            _person.SetFacing(Vector2.down, true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteClipAtHeight(
                frames,
                ThiefCafeActionFramesPerSecond,
                ThiefCafeActionCanvasHeight,
                true,
                0,
                true);
            return true;
        }

        public bool SetThiefCafeStealPaperSouthProgress(
            float normalizedProgress)
        {
            if (_person == null || !_usesThief03)
            {
                return false;
            }

            const string resourcePath =
                Thief03Scene2Root + "/StealPaperSouth/Action";
            var frames = LoadFrames(resourcePath, true);
            const string overlayResourcePath =
                Thief03Scene2Root + "/StealPaperSouthOverlay/Action";
            var overlayFrames = LoadFrames(overlayResourcePath, true);
            if (!IsNamedClip(
                    frames,
                    ThiefCafeStealPaperFrameCount,
                    "steal_paper_") ||
                !IsNamedClip(
                    overlayFrames,
                    ThiefCafeStealPaperFrameCount,
                    "newspaper_overlay_"))
            {
                Debug.LogError(
                    "[Scene3SpriteActor] StealPaperSouth and its foreground " +
                    "newspaper overlay must both use the approved " +
                    $"{ThiefCafeStealPaperFrameCount}-frame cafe clip.");
                return false;
            }

            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(
                    Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _currentDirection = CardinalDirection.South;
            _currentClipKey = $"thief-cafe-steal-paper:south:{frameIndex}";
            _motionWalking = false;
            _person.SetFacing(Vector2.down, true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteClipAtHeight(
                frames,
                ThiefCafeActionFramesPerSecond,
                ThiefCafeActionCanvasHeight,
                false,
                frameIndex,
                false);
            ShowThiefCafeNewspaperOverlay(overlayFrames[frameIndex]);
            return true;
        }

        public void SetThiefCafeNewspaperSortingOrder(int sortingOrder)
        {
            _thiefCafeNewspaperSortingOrder = sortingOrder;
            if (_thiefCafeNewspaperRenderer != null)
            {
                _thiefCafeNewspaperRenderer.sortingOrder = sortingOrder;
            }
        }

        private void ShowThiefCafeNewspaperOverlay(Sprite frame)
        {
            if (frame == null)
            {
                HideThiefCafeNewspaperOverlay();
                return;
            }

            if (_thiefCafeNewspaperRenderer == null)
            {
                var overlay = new GameObject(
                    "Cafe Newspaper Foreground Overlay");
                overlay.transform.SetParent(transform, false);
                _thiefCafeNewspaperRenderer =
                    overlay.AddComponent<SpriteRenderer>();
            }

            _thiefCafeNewspaperRenderer.sprite = frame;
            _thiefCafeNewspaperRenderer.sortingOrder =
                _thiefCafeNewspaperSortingOrder;
            var spriteHeight = Mathf.Max(0.01f, frame.bounds.size.y);
            _thiefCafeNewspaperRenderer.transform.localPosition = Vector3.zero;
            _thiefCafeNewspaperRenderer.transform.localScale = Vector3.one *
                (ThiefCafeActionCanvasHeight / spriteHeight);
            _thiefCafeNewspaperRenderer.enabled = true;
        }

        private void HideThiefCafeNewspaperOverlay()
        {
            if (_thiefCafeNewspaperRenderer != null)
            {
                _thiefCafeNewspaperRenderer.enabled = false;
            }
        }

        internal static Vector2 ThiefCafeFramePixelOffset(
            Vector2 pixelFromTopLeft)
        {
            var worldUnitsPerPixel =
                ThiefCafeActionCanvasHeight / RuntimeFrameSize;
            return new Vector2(
                (pixelFromTopLeft.x - RuntimeFrameSize * 0.5f) *
                    worldUnitsPerPixel,
                (RuntimeAnchorYFromTop - pixelFromTopLeft.y) *
                    worldUnitsPerPixel);
        }

        private static bool IsNamedClip(
            Sprite[] frames,
            int expectedCount,
            string framePrefix)
        {
            if (frames == null || frames.Length != expectedCount)
            {
                return false;
            }

            for (var index = 0; index < frames.Length; index++)
            {
                if (frames[index] == null ||
                    !frames[index].name.EndsWith(
                        $"{framePrefix}{index:00}"))
                {
                    return false;
                }
            }

            return true;
        }

        private bool SetThiefStealProgress(
            Vector2 targetDirection,
            float normalizedProgress,
            bool walkingSteal)
        {
            if (_person == null || !_usesThief03)
            {
                return false;
            }

            HideThiefCafeNewspaperOverlay();

            var resolved = targetDirection.x >= 0f
                ? CardinalDirection.East
                : CardinalDirection.West;
            var resourceRoot = walkingSteal
                ? Thief03Scene134Root
                : Thief03Root;
            var frames = LoadFrames(
                $"{resourceRoot}/Stealing{resolved}/Action",
                true);
            if (!IsThiefStealClip(frames, walkingSteal))
            {
                var expectedCount = walkingSteal
                    ? ThiefWalkingStealFrameCount
                    : ThiefStandingStealFrameCount;
                var actionName = walkingSteal
                    ? "stealing-walking"
                    : "standing-steal";
                Debug.LogError(
                    $"[Scene3SpriteActor] Stealing{resolved} must use the " +
                    $"{expectedCount}-frame {actionName} clip.");
                return false;
            }

            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(
                    Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _currentDirection = resolved;
            _currentClipKey = $"thief-steal:{resolved}:{frameIndex}";
            _motionWalking = false;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteClipAtHeight(
                frames,
                walkingSteal
                    ? ThiefWalkingStealFramesPerSecond
                    : ThiefStandingStealFramesPerSecond,
                walkingSteal
                    ? ThiefWalkingStealCanvasHeight
                    : ThiefStandingStealCanvasHeight,
                false,
                frameIndex);
            return true;
        }

        private static bool IsThiefStealClip(
            Sprite[] frames,
            bool walkingSteal)
        {
            var expectedCount = walkingSteal
                ? ThiefWalkingStealFrameCount
                : ThiefStandingStealFrameCount;
            if (frames == null || frames.Length != expectedCount)
            {
                return false;
            }

            for (var index = 0; index < frames.Length; index++)
            {
                if (frames[index] == null)
                {
                    return false;
                }

                var expectedSuffix = walkingSteal
                    ? $"steal_walk_{index:00}"
                    : $"{index + 1:0000}";
                if (!frames[index].name.EndsWith(expectedSuffix))
                {
                    return false;
                }
            }

            return true;
        }

        private Sprite[] LoadWalkingFrames(
            CardinalDirection direction,
            bool walking)
        {
            var directionName = direction.ToString().ToLowerInvariant();
            var clipName = walking ? "Loop" : "Idle";
            var westOnly = _spriteId == "target-totebag-06";
            var frames = LoadFrames(
                $"{_walkingRoot}/{directionName}/{clipName}",
                !westOnly);
            if (frames.Length == 0 && westOnly)
            {
                frames = LoadFrames(
                    $"{_walkingRoot}/west/Loop",
                    true);
            }
            return frames;
        }

        private Sprite[] LoadThiefFrames(
            CardinalDirection direction,
            bool walking)
        {
            var clip = walking
                ? $"Walking{direction}/Loop"
                : $"Idle{direction}";
            var root = walking &&
                (direction == CardinalDirection.North ||
                 direction == CardinalDirection.South)
                ? Thief03Scene134Root
                : Thief03Root;
            return LoadFrames($"{root}/{clip}", true);
        }

        private Sprite[] LoadFrames(string resourcePath, bool reportMissing)
        {
            if (_clipCache.TryGetValue(resourcePath, out var cached))
            {
                return cached;
            }

            var textures = Resources.LoadAll<Texture2D>(resourcePath);
            Array.Sort(
                textures,
                (left, right) => string.CompareOrdinal(left.name, right.name));
            if (textures.Length == 0)
            {
                if (reportMissing)
                {
                    Debug.LogError(
                        $"[Scene3SpriteActor] Missing {_spriteId} frames at " +
                        $"Resources/{resourcePath}");
                }
                _clipCache[resourcePath] = Array.Empty<Sprite>();
                return _clipCache[resourcePath];
            }

            var frames = new Sprite[textures.Length];
            for (var index = 0; index < textures.Length; index++)
            {
                var texture = textures[index];
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                frames[index] = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(
                        0.5f,
                        Mathf.Clamp01(
                            (texture.height - RuntimeAnchorYFromTop) /
                            texture.height)),
                    100f);
                frames[index].name =
                    $"{_spriteId}-{resourcePath.Replace('/', '-')}-{texture.name}";
            }

            _clipCache[resourcePath] = frames;
            return frames;
        }

        private void ConfigurePhoneAttachment()
        {
            if (!_supportsPhone)
            {
                return;
            }

            _phoneUsesHandheldPresentation =
                _useWhiteBorderHandset ||
                UsesHandheldPhonePresentation(_spriteId);
            _phoneUsesSidePresentation =
                !_totePhone && IsSideFacing(_currentDirection);
            var phoneContext = PhoneContextFor(
                _phoneUsesHandheldPresentation,
                _phoneUsesSidePresentation);
            var phoneAssets = PrototypePhoneAssetCatalog.Load(phoneContext);
            if (!phoneAssets.IsValid)
            {
                return;
            }

            var height = PhoneHeight();
            _person.ConfigurePhoneSprite(
                phoneAssets.Phone,
                phoneAssets.Highlight,
                height,
                Vector3.zero,
                PhoneSortingOrder);
        }

        private void UpdatePhoneSockets(
            string animationName,
            int frameCount)
        {
            if (!_supportsPhone)
            {
                return;
            }

            UpdatePhonePresentation(animationName);
            var height = PhoneHeight();
            var sockets = PrototypePhoneSocketCatalog.LocalPositions(
                _spriteId,
                animationName,
                frameCount,
                CanvasHeight,
                height,
                out _,
                out var visibility);
            if (sockets.Length == 0)
            {
                var alias = PhoneSocketAnimationAlias(
                    _spriteId,
                    animationName);
                if (!string.Equals(
                        alias,
                        animationName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    sockets = PrototypePhoneSocketCatalog.LocalPositions(
                        _spriteId,
                        alias,
                        frameCount,
                        CanvasHeight,
                        height,
                        out _,
                        out visibility);
                }
            }
            if (sockets.Length == 0 &&
                animationName.StartsWith("idle/", StringComparison.Ordinal))
            {
                var direction = animationName.Split('/')[1];
                sockets = PrototypePhoneSocketCatalog.LocalPositions(
                    _spriteId,
                    $"walking/{direction}/Loop",
                    frameCount,
                    CanvasHeight,
                    height,
                    out _,
                    out visibility);
            }
            if (sockets.Length == 0)
            {
                sockets = FallbackPhoneSockets(
                    animationName,
                    frameCount,
                    CanvasHeight,
                    height);
                visibility = new bool[sockets.Length];
                for (var index = 0; index < visibility.Length; index++)
                {
                    visibility[index] = true;
                }
            }
            if (sockets.Length == 0)
            {
                Debug.LogError(
                    $"[Scene3SpriteActor] Missing phone socket profile for " +
                    $"{_spriteId} / {animationName}.");
                return;
            }

            if (_phoneUsesSidePresentation &&
                !_phoneUsesHandheldPresentation)
            {
                var outwardDirection =
                    _currentDirection == CardinalDirection.East
                        ? Vector3.left
                        : Vector3.right;
                for (var index = 0; index < sockets.Length; index++)
                {
                    sockets[index] +=
                        outwardDirection * PocketSidePhoneOutwardOffset;
                }
            }

            if (_phoneSocketPreviewPixelOffset.sqrMagnitude >
                DirectionSqrEpsilon)
            {
                // Scene 4 approval preview only. Once the user approves the
                // placement, move this offset into the shared socket catalog
                // and stop supplying the preview value at the call site.
                var pixelToWorld = CanvasHeight / RuntimeFrameSize;
                var localOffset = new Vector3(
                    _phoneSocketPreviewPixelOffset.x * pixelToWorld,
                    -_phoneSocketPreviewPixelOffset.y * pixelToWorld,
                    0f);
                for (var index = 0; index < sockets.Length; index++)
                {
                    sockets[index] += localOffset;
                }
            }

            _person.SetPhoneSpritePresentation(
                height,
                sockets[0],
                PhoneSortingOrder);
            _person.SetPhoneSpriteFrameSockets(sockets, visibility);
        }

        public static string PhoneSocketAnimationAlias(
            string spriteId,
            string animationName)
        {
            return spriteId == "npc-26-jacket" &&
                   string.Equals(
                       animationName,
                       "action/LookingForBusEast/Loop",
                       StringComparison.OrdinalIgnoreCase)
                ? "idle/east/Idle"
                : animationName;
        }

        private float PhoneHeight()
        {
            return _phoneUsesHandheldPresentation
                ? HandheldPhoneHeight
                : _phoneUsesSidePresentation
                    ? PocketSidePhoneHeight
                : _totePhone
                    ? TotePhoneHeight
                    : PocketPhoneHeight;
        }

        private void UpdatePhonePresentation(string animationName)
        {
            var usesHandheldPhone =
                _useWhiteBorderHandset ||
                UsesHandheldPhonePresentation(_spriteId) ||
                (_spriteId == "npc-26-jacket" &&
                 animationName.StartsWith(
                     "action/UsingPhoneWest/",
                     StringComparison.OrdinalIgnoreCase));
            var usesSidePresentation =
                !_totePhone && IsSideFacing(_currentDirection);
            if (usesHandheldPhone == _phoneUsesHandheldPresentation &&
                usesSidePresentation == _phoneUsesSidePresentation)
            {
                return;
            }

            var phoneContext = PhoneContextFor(
                usesHandheldPhone,
                usesSidePresentation);
            var phoneAssets = PrototypePhoneAssetCatalog.Load(phoneContext);
            if (!phoneAssets.IsValid)
            {
                return;
            }

            _person.SetPhoneSpriteAssets(
                phoneAssets.Phone,
                phoneAssets.Highlight);
            _phoneUsesHandheldPresentation = usesHandheldPhone;
            _phoneUsesSidePresentation = usesSidePresentation;
        }

        private PrototypePhoneContext PhoneContextFor(
            bool usesHandheldPhone,
            bool usesSidePresentation) =>
            ResolvePhoneContext(
                _useWhiteBorderHandset,
                usesHandheldPhone,
                usesSidePresentation);

        internal static bool UsesScene3QueueWhiteBorderHandset(
            string spriteId) =>
            string.Equals(
                spriteId,
                "npc-25-jacket",
                StringComparison.OrdinalIgnoreCase) ||
            string.Equals(
                spriteId,
                "npc-28-coat",
                StringComparison.OrdinalIgnoreCase);

        internal static PrototypePhoneContext ResolvePhoneContext(
            bool useWhiteBorderHandset,
            bool usesHandheldPhone,
            bool usesSidePresentation)
        {
            if (useWhiteBorderHandset)
            {
                usesHandheldPhone = true;
            }

            if (usesHandheldPhone)
            {
                return usesSidePresentation
                    ? PrototypePhoneContext.HandheldSideHighContrastV2
                    : PrototypePhoneContext.HandheldBackHighContrastV2;
            }

            if (usesSidePresentation)
            {
                return PrototypePhoneContext.PocketSideHighContrastV4;
            }

            return PrototypePhoneContext.HalfExposedHighContrastV3;
        }

        private static bool IsSideFacing(CardinalDirection direction) =>
            direction == CardinalDirection.West ||
            direction == CardinalDirection.East;

        internal static bool UsesHandheldPhonePresentation(string spriteId) =>
            spriteId == "npc-06" ||
            spriteId == "npc-32" ||
            spriteId == "target-backpocket-05";

        internal static bool ShouldDeriveEastFromWest(string spriteId) =>
            spriteId == "target-totebag-06" ||
            spriteId == "npc-06" ||
            spriteId == "target-backpocket-05";

        private Vector3[] FallbackPhoneSockets(
            string animationName,
            int frameCount,
            float canvasHeight,
            float phoneHeight)
        {
            if ((_spriteId != "npc-06" && _spriteId != "npc-32") ||
                frameCount <= 0)
            {
                return Array.Empty<Vector3>();
            }

            // npc-06 is the explicitly approved Scene 4 target exception. Its
            // legacy 160 px clips predate the shared socket catalogue, so keep
            // the separate phone prop aligned to the visible forward hand.
            var direction = animationName.Contains(
                    "/north/",
                    StringComparison.OrdinalIgnoreCase) ||
                animationName.Contains(
                    "North",
                    StringComparison.OrdinalIgnoreCase)
                ? CardinalDirection.North
                : animationName.Contains(
                        "/south/",
                        StringComparison.OrdinalIgnoreCase) ||
                    animationName.Contains(
                        "South",
                        StringComparison.OrdinalIgnoreCase)
                    ? CardinalDirection.South
                    : animationName.Contains(
                            "/west/",
                            StringComparison.OrdinalIgnoreCase) ||
                        animationName.Contains(
                            "West",
                            StringComparison.OrdinalIgnoreCase)
                        ? CardinalDirection.West
                        : CardinalDirection.East;
            var runtimePosition = _spriteId == "npc-32"
                ? direction switch
                {
                    CardinalDirection.North => new Vector2(106f, 88f),
                    CardinalDirection.South => new Vector2(50f, 82f),
                    CardinalDirection.West => new Vector2(49f, 91f),
                    _ => new Vector2(111f, 91f)
                }
                : direction switch
                {
                    CardinalDirection.North => new Vector2(104f, 91f),
                    CardinalDirection.South => new Vector2(56f, 92f),
                    CardinalDirection.West => new Vector2(58f, 94f),
                    _ => new Vector2(102f, 94f)
                };
            var localPosition = PrototypePhoneSocketCatalog.RuntimeToLocal(
                runtimePosition.x,
                runtimePosition.y,
                canvasHeight,
                phoneHeight);
            var result = new Vector3[frameCount];
            for (var index = 0; index < result.Length; index++)
            {
                result[index] = localPosition;
            }
            return result;
        }

        private static string DirectionName(CardinalDirection direction)
        {
            return direction switch
            {
                CardinalDirection.North => "north",
                CardinalDirection.South => "south",
                CardinalDirection.West => "west",
                _ => "east"
            };
        }

        private static CardinalDirection ResolveCardinal(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            {
                return direction.x < 0f
                    ? CardinalDirection.West
                    : CardinalDirection.East;
            }

            return direction.y < 0f
                ? CardinalDirection.South
                : CardinalDirection.North;
        }

        private static float ThiefCanvasHeight(
            CardinalDirection direction,
            bool walking)
        {
            return (direction, walking) switch
            {
                (CardinalDirection.North, true) => ThiefWalkingNorthCanvasHeight,
                (CardinalDirection.North, false) => ThiefIdleNorthCanvasHeight,
                (CardinalDirection.South, true) => ThiefWalkingSouthCanvasHeight,
                (CardinalDirection.South, false) => ThiefIdleSouthCanvasHeight,
                (CardinalDirection.West, true) => ThiefWalkingWestCanvasHeight,
                (CardinalDirection.West, false) => ThiefIdleWestCanvasHeight,
                (CardinalDirection.East, true) => ThiefWalkingEastCanvasHeight,
                _ => ThiefIdleEastCanvasHeight
            };
        }

        private float WalkFramesPerSecond(CardinalDirection direction)
        {
            return WalkFramesPerSecondFor(_spriteId);
        }

        internal static float WalkFramesPerSecondFor(string spriteId)
        {
            if (spriteId == "npc-32")
            {
                return 12f;
            }

            return spriteId == "npc-15"
                ? AccompliceWalkFramesPerSecond
                : DefaultWalkFramesPerSecond;
        }

        internal static int UnhappyCutInLineFrameCount(string spriteId) =>
            spriteId switch
            {
                "npc-13" => 23,
                "npc-25-jacket" => 26,
                "npc-28-coat" => 22,
                _ => 0
            };

        internal static float UnhappyCutInLineDurationSeconds(
            string spriteId) =>
            UnhappyCutInLineFrameCount(spriteId) / ActionFramesPerSecond;

        private float ActionFramesPerSecondFor(string actionFolder)
        {
            if (actionFolder.StartsWith(
                    "UsingPhoneWest",
                    StringComparison.OrdinalIgnoreCase) ||
                actionFolder.StartsWith(
                    AccompliceQueueRunActionFolder,
                    StringComparison.OrdinalIgnoreCase) ||
                actionFolder.StartsWith(
                    "WalkingWithPhoneWest",
                    StringComparison.OrdinalIgnoreCase) ||
                actionFolder.StartsWith(
                    "WalkingUpsetWest",
                    StringComparison.OrdinalIgnoreCase) ||
                actionFolder.StartsWith(
                    "SurprisedRunAndFallWest",
                    StringComparison.OrdinalIgnoreCase) ||
                actionFolder.StartsWith(
                    "ShockFace",
                    StringComparison.OrdinalIgnoreCase) &&
                _spriteId != "target-backpocket-05")
            {
                return 12f;
            }

            if (actionFolder.StartsWith(
                    "PhoneStow",
                    StringComparison.OrdinalIgnoreCase))
            {
                return 8f;
            }

            return actionFolder.StartsWith(
                "FindThingsInPocket",
                StringComparison.OrdinalIgnoreCase)
                ? 12f
                : ActionFramesPerSecond;
        }

        private float ActionCanvasHeightFor(string actionFolder)
        {
            return _spriteId == "npc-15" &&
                   actionFolder.StartsWith(
                       AccompliceQueueRunActionFolder,
                       StringComparison.OrdinalIgnoreCase)
                ? MotionCanvasHeight(CardinalDirection.West, true)
                : CanvasHeight;
        }

        private float MotionCanvasHeight(
            CardinalDirection direction,
            bool walking)
        {
            // Median opaque head-to-foot heights from the approved 160 px
            // runtime clips. Compensating transparent padding keeps the
            // visible character size stable without resampling pixel art.
            var visibleHeight = _spriteId switch
            {
                "npc-07" => direction switch
                {
                    CardinalDirection.South => walking ? 122.5f : 123f,
                    CardinalDirection.North => 128f,
                    CardinalDirection.West => walking ? 121f : 125f,
                    _ => walking ? 121f : 125f
                },
                "npc-06" => 132f,
                "npc-09" => direction switch
                {
                    CardinalDirection.South => walking ? 128f : 127f,
                    CardinalDirection.North => walking ? 126.5f : 128f,
                    CardinalDirection.West => walking ? 131f : 132f,
                    _ => walking ? 131f : 132f
                },
                "npc-10" => direction switch
                {
                    CardinalDirection.South => 127f,
                    CardinalDirection.North => walking ? 129f : 127f,
                    CardinalDirection.West => walking ? 124f : 125f,
                    _ => walking ? 124f : 125f
                },
                "npc-11" => direction switch
                {
                    CardinalDirection.South => walking ? 127f : 128f,
                    CardinalDirection.North => walking ? 129.5f : 131f,
                    CardinalDirection.West => walking ? 120f : 121f,
                    _ => walking ? 120f : 121f
                },
                "npc-12" => direction switch
                {
                    CardinalDirection.South => walking ? 115f : 117f,
                    CardinalDirection.North => walking ? 117.5f : 118f,
                    CardinalDirection.West => walking ? 129f : 132f,
                    _ => walking ? 129f : 132f
                },
                "npc-13" => direction switch
                {
                    CardinalDirection.South => walking ? 125.5f : 126f,
                    CardinalDirection.North => walking ? 130f : 131f,
                    CardinalDirection.West => walking ? 110.5f : 113f,
                    _ => walking ? 115f : 117f
                },
                "npc-14" => direction switch
                {
                    CardinalDirection.South => 131f,
                    CardinalDirection.North => walking ? 111f : 110f,
                    CardinalDirection.West => walking ? 107f : 109f,
                    _ => walking ? 107f : 109f
                },
                "npc-15" => direction switch
                {
                    CardinalDirection.South => walking ? 123.5f : 125f,
                    CardinalDirection.North => walking ? 127f : 136f,
                    CardinalDirection.West => walking ? 128.5f : 132f,
                    _ => walking ? 128.5f : 132f
                },
                "npc-22" => direction switch
                {
                    CardinalDirection.North => walking ? 131f : 129f,
                    CardinalDirection.South => 131f,
                    CardinalDirection.West => walking ? 131f : 130f,
                    _ => walking ? 131f : 130f
                },
                "npc-23-jacket" => direction switch
                {
                    CardinalDirection.West => walking ? 129f : 132f,
                    CardinalDirection.East => walking ? 129f : 132f,
                    _ => walking ? 129f : 132f
                },
                "npc-25-jacket" => direction switch
                {
                    CardinalDirection.South => walking ? 130.5f : 132f,
                    CardinalDirection.North => 130f,
                    CardinalDirection.West => walking ? 130.5f : 132f,
                    _ => walking ? 130f : 132f
                },
                "npc-26-jacket" => direction switch
                {
                    CardinalDirection.North => walking ? 129f : 132f,
                    CardinalDirection.South => 131.5f,
                    CardinalDirection.West => walking ? 128.5f : 129f,
                    _ => walking ? 128.5f : 129f
                },
                "npc-28-coat" => direction switch
                {
                    CardinalDirection.North => 131f,
                    CardinalDirection.South => walking ? 130f : 131f,
                    CardinalDirection.West => walking ? 129f : 131f,
                    _ => walking ? 129f : 131f
                },
                // npc-32's imported Scene 4 clips have a median opaque
                // head-to-foot height of 131.4 px. The previous 110 px value
                // over-compensated transparent padding and enlarged the
                // character by roughly 19 percent.
                "npc-32" => Npc32VisiblePixelHeight,
                "target-totebag-02" => direction switch
                {
                    CardinalDirection.North => walking ? 117f : 116f,
                    CardinalDirection.South => 130f,
                    CardinalDirection.West => 117f,
                    _ => 114.5f
                },
                "target-totebag-05" => direction switch
                {
                    CardinalDirection.North => 120f,
                    CardinalDirection.South => walking ? 125f : 123.5f,
                    CardinalDirection.West => walking ? 129.5f : 130f,
                    _ => walking ? 114f : 115f
                },
                "target-totebag-06" => 130f,
                _ => 0f
            };
            return visibleHeight > 0f
                ? SceneCharacterVisibleHeight * RuntimeFrameSize /
                  visibleHeight
                : CanvasHeight;
        }

        private static bool ShouldMirrorAuthoredAction(
            string actionFolder,
            CardinalDirection facing)
        {
            if (actionFolder.EndsWith(
                    "West",
                    StringComparison.OrdinalIgnoreCase))
            {
                return facing == CardinalDirection.East;
            }

            if (actionFolder.EndsWith(
                    "East",
                    StringComparison.OrdinalIgnoreCase))
            {
                return facing == CardinalDirection.West;
            }

            return false;
        }

        private static Vector2 CardinalVector(CardinalDirection direction)
        {
            return direction switch
            {
                CardinalDirection.North => Vector2.up,
                CardinalDirection.South => Vector2.down,
                CardinalDirection.West => Vector2.left,
                _ => Vector2.right
            };
        }
    }
}
