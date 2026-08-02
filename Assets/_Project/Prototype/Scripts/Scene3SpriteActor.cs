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
        private const float AccompliceVerticalWalkFramesPerSecond = 12f;
        private const float DirectionSqrEpsilon = 0.0000000001f;
        private const float ActionFramesPerSecond = 10f;
        private const float RuntimeFrameSize = 160f;
        private const float SceneCharacterVisibleHeight = 1.67f;
        private const float ThiefIdleSouthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 89f;
        private const float ThiefIdleNorthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 89f;
        private const float ThiefIdleWestCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 87f;
        private const float ThiefIdleEastCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 87f;
        private const float ThiefWalkingSouthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 92f;
        private const float ThiefWalkingNorthCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 90f;
        private const float ThiefWalkingWestCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 83f;
        private const float ThiefWalkingEastCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 83f;
        private const float ThiefStealingCanvasHeight =
            SceneCharacterVisibleHeight * RuntimeFrameSize / 86f;
        private const float ThiefStealingFramesPerSecond = 12f;
        private const float RuntimeFrameCentreX = 80f;
        private const float RuntimeAnchorYFromTop = 138f;
        private const float PocketPhoneHeight = 0.14f;
        private const float TotePhoneHeight = 0.16f;
        private const int PhoneSortingOrder = 36;
        private const string Scene1WalkingRoot =
            "Prototype/Art/Scene1Ambient";
        private const string Scene3CastRoot =
            "Prototype/Art/Scene3Cast";
        private const string Thief03Root = "Prototype/Art/Thief03";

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
        private bool _usesThief03;

        public string SpriteId => _spriteId;

        public void Initialize(
            TutorialGeometryPerson person,
            string spriteId,
            bool reuseScene1Walking,
            bool totePhone,
            bool showWorldLabels)
        {
            _person = person;
            _spriteId = spriteId;
            _walkingRoot = reuseScene1Walking
                ? $"{Scene1WalkingRoot}/{spriteId}"
                : $"{Scene3CastRoot}/{spriteId}";
            _actionRoot = $"{Scene3CastRoot}/{spriteId}/Actions";
            _totePhone = totePhone;
            _supportsPhone = CanCarryPhone(spriteId);

            _person.SetWorldLabelsVisible(showWorldLabels);
            _person.SetGeometryPhoneVisualsVisible(false);

            var initialFrames = LoadWalkingFrames(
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

            var resolved = direction.sqrMagnitude > DirectionSqrEpsilon
                ? ResolveCardinal(direction)
                : _currentDirection;
            var derivedEastFromWest =
                !_usesThief03 &&
                _spriteId == "target-totebag-06" &&
                resolved == CardinalDirection.East;
            var authoredDirection = derivedEastFromWest
                ? CardinalDirection.West
                : resolved;
            var clipKey = $"motion:{resolved}:{walking}";
            if (!force && clipKey == _currentClipKey)
            {
                return;
            }

            var frames = _usesThief03
                ? LoadThiefFrames(resolved, walking)
                : LoadWalkingFrames(authoredDirection, walking);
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
                UpdatePhoneSocket(resolved);
            }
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
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(
                ShouldMirrorAuthoredAction(actionFolder, resolved));
            _person.SetSpriteClipAtHeight(
                frames,
                ActionFramesPerSecondFor(actionFolder),
                CanvasHeight,
                true,
                0,
                loop);
            if (_supportsPhone)
            {
                UpdatePhoneSocket(resolved);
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
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(
                ShouldMirrorAuthoredAction(actionFolder, resolved));
            _person.SetSpriteClipAtHeight(
                frames,
                1f,
                CanvasHeight,
                false,
                frameIndex,
                false);
            if (_supportsPhone)
            {
                UpdatePhoneSocket(resolved);
            }
            return true;
        }

        public void SetPhoneSocketPixels(float x, float y)
        {
            if (!_supportsPhone)
            {
                return;
            }

            var height = _totePhone ? TotePhoneHeight : PocketPhoneHeight;
            _person.SetPhoneSpritePresentation(
                height,
                RuntimeSocketToLocal(x, y, height),
                PhoneSortingOrder);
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

        public bool SetThiefStealProgress(
            Vector2 targetDirection,
            float normalizedProgress)
        {
            if (_person == null || !_usesThief03)
            {
                return false;
            }

            var resolved = targetDirection.x >= 0f
                ? CardinalDirection.East
                : CardinalDirection.West;
            var frames = LoadFrames(
                $"{Thief03Root}/Stealing{resolved}/Action",
                true);
            if (frames.Length == 0)
            {
                return false;
            }

            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(
                    Mathf.Clamp01(normalizedProgress) * frames.Length),
                frames.Length - 1);
            _currentDirection = resolved;
            _currentClipKey = $"thief-steal:{resolved}:{frameIndex}";
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteClipAtHeight(
                frames,
                ThiefStealingFramesPerSecond,
                ThiefStealingCanvasHeight,
                false,
                frameIndex);
            return true;
        }

        private Sprite[] LoadWalkingFrames(
            CardinalDirection direction,
            bool walking)
        {
            var directionName = direction.ToString().ToLowerInvariant();
            var clipName = walking ? "Loop" : "Idle";
            return LoadFrames(
                $"{_walkingRoot}/{directionName}/{clipName}",
                true);
        }

        private Sprite[] LoadThiefFrames(
            CardinalDirection direction,
            bool walking)
        {
            var clip = walking
                ? $"Walking{direction}/Loop"
                : $"Idle{direction}";
            return LoadFrames($"{Thief03Root}/{clip}", true);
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

            var phoneRoot = _totePhone
                ? "Prototype/Art/Phone/phone-tote-b-half-exposed"
                : "Prototype/Art/Phone/phone-backpocket-half-exposed";
            var highlightRoot = _totePhone
                ? "Prototype/Art/Phone/phone-tote-b-half-exposed-highlight"
                : "Prototype/Art/Phone/phone-backpocket-half-exposed-highlight";
            var phone = LoadSingleSprite(phoneRoot, $"{_spriteId}-phone");
            var highlight = LoadSingleSprite(
                highlightRoot,
                $"{_spriteId}-phone-highlight");
            if (phone == null)
            {
                return;
            }

            var height = _totePhone ? TotePhoneHeight : PocketPhoneHeight;
            _person.ConfigurePhoneSprite(
                phone,
                highlight,
                height,
                PhoneSocket(_currentDirection, height),
                PhoneSortingOrder);
        }

        private void UpdatePhoneSocket(CardinalDirection direction)
        {
            if (!_supportsPhone)
            {
                return;
            }

            var height = _totePhone ? TotePhoneHeight : PocketPhoneHeight;
            _person.SetPhoneSpritePresentation(
                height,
                PhoneSocket(direction, height),
                PhoneSortingOrder);
        }

        private Vector3 PhoneSocket(
            CardinalDirection direction,
            float phoneHeight)
        {
            if (_totePhone)
            {
                if (_spriteId == "target-totebag-05")
                {
                    return direction switch
                    {
                        CardinalDirection.North =>
                            RuntimeSocketToLocal(66f, 82f, phoneHeight),
                        CardinalDirection.South =>
                            RuntimeSocketToLocal(108f, 92f, phoneHeight),
                        CardinalDirection.West =>
                            RuntimeSocketToLocal(96f, 82f, phoneHeight),
                        _ => RuntimeSocketToLocal(105f, 91f, phoneHeight)
                    };
                }

                if (_spriteId == "target-totebag-04")
                {
                    return direction switch
                    {
                        CardinalDirection.North =>
                            RuntimeSocketToLocal(100f, 80f, phoneHeight),
                        CardinalDirection.West =>
                            RuntimeSocketToLocal(103f, 82f, phoneHeight),
                        CardinalDirection.South =>
                            RuntimeSocketToLocal(103f, 82f, phoneHeight),
                        _ => RuntimeSocketToLocal(66f, 94f, phoneHeight)
                    };
                }

                if (_spriteId == "target-totebag-06")
                {
                    return direction switch
                    {
                        CardinalDirection.North =>
                            RuntimeSocketToLocal(103f, 91f, phoneHeight),
                        CardinalDirection.East =>
                            RuntimeSocketToLocal(63f, 83f, phoneHeight),
                        CardinalDirection.West =>
                            RuntimeSocketToLocal(105f, 91f, phoneHeight),
                        _ => RuntimeSocketToLocal(58f, 91f, phoneHeight)
                    };
                }

                if (_spriteId == "target-totebag-02")
                {
                    return direction switch
                    {
                        CardinalDirection.North =>
                            RuntimeSocketToLocal(96f, 78f, phoneHeight),
                        CardinalDirection.South =>
                            RuntimeSocketToLocal(58f, 92f, phoneHeight),
                        CardinalDirection.West =>
                            RuntimeSocketToLocal(95f, 92f, phoneHeight),
                        _ => RuntimeSocketToLocal(65f, 90f, phoneHeight)
                    };
                }

                return direction switch
                {
                    CardinalDirection.North => RuntimeSocketToLocal(63f, 82f, phoneHeight),
                    CardinalDirection.South => RuntimeSocketToLocal(103f, 82f, phoneHeight),
                    CardinalDirection.West => RuntimeSocketToLocal(103f, 82f, phoneHeight),
                    _ => RuntimeSocketToLocal(57f, 82f, phoneHeight)
                };
            }

            if (_spriteId == "npc-22")
            {
                return direction switch
                {
                    CardinalDirection.North => RuntimeSocketToLocal(69f, 79f, phoneHeight),
                    CardinalDirection.South => RuntimeSocketToLocal(91f, 79f, phoneHeight),
                    CardinalDirection.West => RuntimeSocketToLocal(84f, 78f, phoneHeight),
                    _ => RuntimeSocketToLocal(76f, 78f, phoneHeight)
                };
            }

            if (_spriteId == "npc-26-jacket" &&
                direction == CardinalDirection.West)
            {
                return RuntimeSocketToLocal(78f, 81f, phoneHeight);
            }

            return direction switch
            {
                CardinalDirection.North => RuntimeSocketToLocal(66f, 80f, phoneHeight),
                CardinalDirection.South => RuntimeSocketToLocal(96f, 80f, phoneHeight),
                CardinalDirection.West => RuntimeSocketToLocal(94f, 78f, phoneHeight),
                _ => RuntimeSocketToLocal(66f, 78f, phoneHeight)
            };
        }

        private static Vector3 RuntimeSocketToLocal(
            float x,
            float y,
            float phoneHeight)
        {
            var pixelToWorld = CanvasHeight / RuntimeFrameSize;
            return new Vector3(
                (x - RuntimeFrameCentreX) * pixelToWorld,
                (RuntimeAnchorYFromTop - y) * pixelToWorld +
                phoneHeight * 0.5f,
                0f);
        }

        private static Sprite LoadSingleSprite(
            string resourcePath,
            string spriteName)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError(
                    $"[Scene3SpriteActor] Missing Resources/{resourcePath}.png");
                return null;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = spriteName;
            return sprite;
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
            return _spriteId == "npc-15" &&
                   (direction == CardinalDirection.North ||
                    direction == CardinalDirection.South)
                ? AccompliceVerticalWalkFramesPerSecond
                : DefaultWalkFramesPerSecond;
        }

        private static float ActionFramesPerSecondFor(string actionFolder)
        {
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
                    CardinalDirection.North => 111f,
                    CardinalDirection.West => walking ? 107f : 109f,
                    _ => walking ? 107f : 109f
                },
                "npc-15" => direction switch
                {
                    CardinalDirection.South => 123.5f,
                    CardinalDirection.North => 127f,
                    CardinalDirection.West => walking ? 121f : 122f,
                    _ => walking ? 121f : 122f
                },
                "npc-22" => direction switch
                {
                    CardinalDirection.North => walking ? 131f : 129f,
                    CardinalDirection.South => 131f,
                    CardinalDirection.West => walking ? 131f : 130f,
                    _ => walking ? 131f : 130f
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
