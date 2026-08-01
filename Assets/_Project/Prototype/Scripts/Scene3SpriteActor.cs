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
        private const float FramesPerSecond = 10f;
        private const float RuntimeFrameSize = 160f;
        private const float RuntimeFrameCentreX = 80f;
        private const float RuntimeAnchorYFromTop = 138f;
        private const float PocketPhoneHeight = 0.14f;
        private const float TotePhoneHeight = 0.16f;
        private const int PhoneSortingOrder = 36;
        private const string Scene1WalkingRoot =
            "Prototype/Art/Scene1Ambient";
        private const string Scene3CastRoot =
            "Prototype/Art/Scene3Cast";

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
            if (initialFrames.Length == 0)
            {
                Debug.LogError(
                    $"[Scene3SpriteActor] No idle frames for {spriteId}.");
                return;
            }

            _person.ConfigureSpriteVisual(
                initialFrames,
                FramesPerSecond,
                CanvasHeight,
                Vector3.zero);
            ConfigurePhoneAttachment();
            SetMotion(Vector2.down, false, true);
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

            var resolved = direction.sqrMagnitude > 0.0001f
                ? ResolveCardinal(direction)
                : _currentDirection;
            var clipKey = $"motion:{resolved}:{walking}";
            if (!force && clipKey == _currentClipKey)
            {
                return;
            }

            var frames = LoadWalkingFrames(resolved, walking);
            if (frames.Length == 0 && walking)
            {
                frames = LoadWalkingFrames(resolved, false);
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
            _person.SetSpriteClipAtHeight(
                frames,
                FramesPerSecond,
                CanvasHeight,
                walking,
                0,
                true);
            UpdatePhoneSocket(resolved);
        }

        public bool PlayAction(
            string actionFolder,
            string clipFolder,
            Vector2 facing,
            bool loop,
            bool force = false)
        {
            if (_person == null)
            {
                return false;
            }

            var clipKey = $"action:{actionFolder}:{clipFolder}";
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

            var resolved = ResolveCardinal(facing);
            _currentDirection = resolved;
            _currentClipKey = clipKey;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteClipAtHeight(
                frames,
                FramesPerSecond,
                CanvasHeight,
                true,
                0,
                loop);
            UpdatePhoneSocket(resolved);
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
