using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Scene 2-only lo-fi bridge for directional identity anchors. It removes
    /// native chroma at runtime and presents a stable, phone-free body sprite;
    /// phones remain separate TutorialGeometryPerson attachments.
    /// </summary>
    public sealed class Scene2SpriteActor : MonoBehaviour
    {
        private const string CastRoot = "Prototype/Art/Scene2Cast";
        private const string PerformerLoop =
            "Prototype/Art/StreetPerformer01/PlayingGuitarSouth/Loop";
        private const float VisibleHeight = 1.67f;
        private const float FramesPerSecond = 10f;
        private const byte ChromaGreenMinimum = 180;
        private const byte ChromaChannelSeparation = 100;

        private enum CardinalDirection
        {
            North,
            South,
            West,
            East
        }

        private static readonly Dictionary<string, Sprite> CastSpriteCache = new();
        private TutorialGeometryPerson _person;
        private string _spriteId = string.Empty;
        private CardinalDirection _currentDirection = CardinalDirection.South;
        private bool _mirrorEastFromWest;
        private bool _performer;

        public string SpriteId => _spriteId;

        public void Initialize(
            TutorialGeometryPerson person,
            string spriteId,
            bool mirrorEastFromWest = false,
            bool showWorldLabels = false)
        {
            _person = person;
            _spriteId = spriteId;
            _mirrorEastFromWest = mirrorEastFromWest;
            _person.SetWorldLabelsVisible(showWorldLabels);

            var initial = LoadCastSprite(CardinalDirection.South, out _);
            if (initial == null)
            {
                initial = LoadCastSprite(CardinalDirection.West, out _);
            }
            if (initial == null)
            {
                Debug.LogError($"[Scene2SpriteActor] No anchor for {spriteId}.");
                return;
            }

            _person.ConfigureSpriteVisual(
                new[] { initial },
                1f,
                VisibleHeight,
                Vector3.zero);
            SetMotion(Vector2.down, false, true);
        }

        public void InitializePerformer(
            TutorialGeometryPerson person,
            bool showWorldLabels = false)
        {
            _person = person;
            _spriteId = "street-performer-01";
            _performer = true;
            _person.SetWorldLabelsVisible(showWorldLabels);

            var frames = LoadTransparentFrames(PerformerLoop, _spriteId);
            if (frames.Length == 0)
            {
                Debug.LogError("[Scene2SpriteActor] Missing street performer loop.");
                return;
            }

            _person.ConfigureSpriteVisual(
                frames,
                FramesPerSecond,
                VisibleHeight,
                Vector3.zero);
            _person.SetFacing(Vector2.down, true);
            _person.SetSpriteAnimationPlaying(true);
        }

        public void SetMotion(
            Vector2 direction,
            bool walking,
            bool force = false)
        {
            if (_person == null || _performer)
            {
                return;
            }

            var resolved = direction.sqrMagnitude > 0.0001f
                ? ResolveCardinal(direction)
                : _currentDirection;
            if (!force && resolved == _currentDirection)
            {
                return;
            }

            var sprite = LoadCastSprite(resolved, out var flipX);
            if (sprite == null)
            {
                return;
            }

            _currentDirection = resolved;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(flipX);
            _person.SetSpriteClipAtHeight(
                new[] { sprite },
                1f,
                VisibleHeight,
                false,
                0,
                true);

            // This lo-fi pass intentionally slides accepted anchors. The bool
            // remains part of the API so Scene 2 can adopt approved walk loops
            // later without changing its controller state model.
            _ = walking;
        }

        public void SetPerformerPlaying(bool playing)
        {
            if (_performer && _person != null)
            {
                _person.SetSpriteAnimationPlaying(playing);
            }
        }

        private Sprite LoadCastSprite(
            CardinalDirection requested,
            out bool flipX)
        {
            flipX = false;
            var authored = requested;
            if (requested == CardinalDirection.East && _mirrorEastFromWest)
            {
                authored = CardinalDirection.West;
                flipX = true;
            }

            var sprite = LoadCastSpriteExact(authored);
            if (sprite != null)
            {
                return sprite;
            }

            foreach (var fallback in new[]
                     {
                         CardinalDirection.South,
                         CardinalDirection.West,
                         CardinalDirection.North,
                         CardinalDirection.East
                     })
            {
                sprite = LoadCastSpriteExact(fallback);
                if (sprite == null)
                {
                    continue;
                }

                flipX = requested == CardinalDirection.East &&
                        fallback == CardinalDirection.West;
                return sprite;
            }

            return null;
        }

        private Sprite LoadCastSpriteExact(CardinalDirection direction)
        {
            var directionName = direction.ToString().ToLowerInvariant();
            var resourcePath = $"{CastRoot}/{_spriteId}/{directionName}/Idle";
            if (CastSpriteCache.TryGetValue(resourcePath, out var cached))
            {
                return cached;
            }

            var textures = Resources.LoadAll<Texture2D>(resourcePath);
            Array.Sort(
                textures,
                (left, right) => string.CompareOrdinal(left.name, right.name));
            if (textures.Length == 0)
            {
                CastSpriteCache[resourcePath] = null;
                return null;
            }

            var sprite = CreateChromaKeyedSprite(
                textures[0],
                $"{_spriteId}-{directionName}-idle");
            CastSpriteCache[resourcePath] = sprite;
            return sprite;
        }

        private static Sprite CreateChromaKeyedSprite(
            Texture2D source,
            string spriteName)
        {
            Color32[] sourcePixels;
            try
            {
                sourcePixels = source.GetPixels32();
            }
            catch (UnityException exception)
            {
                Debug.LogError(
                    $"[Scene2SpriteActor] {source.name} must be readable. {exception.Message}");
                return null;
            }

            var minX = source.width;
            var minY = source.height;
            var maxX = -1;
            var maxY = -1;
            for (var y = 0; y < source.height; y++)
            {
                for (var x = 0; x < source.width; x++)
                {
                    var pixel = sourcePixels[y * source.width + x];
                    if (IsChroma(pixel))
                    {
                        continue;
                    }

                    minX = Mathf.Min(minX, x);
                    minY = Mathf.Min(minY, y);
                    maxX = Mathf.Max(maxX, x);
                    maxY = Mathf.Max(maxY, y);
                }
            }

            if (maxX < minX || maxY < minY)
            {
                return null;
            }

            var width = maxX - minX + 1;
            var height = maxY - minY + 1;
            var cleanedPixels = new Color32[width * height];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var pixel = sourcePixels[(minY + y) * source.width + minX + x];
                    cleanedPixels[y * width + x] = IsChroma(pixel)
                        ? new Color32(0, 0, 0, 0)
                        : new Color32(pixel.r, pixel.g, pixel.b, 255);
                }
            }

            var cleaned = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = $"{spriteName}-texture",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            cleaned.SetPixels32(cleanedPixels);
            cleaned.Apply(false, false);

            var sprite = Sprite.Create(
                cleaned,
                new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0f),
                100f);
            sprite.name = spriteName;
            return sprite;
        }

        private static bool IsChroma(Color32 pixel)
        {
            return pixel.g >= ChromaGreenMinimum &&
                   pixel.g - pixel.r >= ChromaChannelSeparation &&
                   pixel.g - pixel.b >= ChromaChannelSeparation;
        }

        private static Sprite[] LoadTransparentFrames(
            string resourcePath,
            string spriteId)
        {
            var textures = Resources.LoadAll<Texture2D>(resourcePath);
            Array.Sort(
                textures,
                (left, right) => string.CompareOrdinal(left.name, right.name));
            var frames = new Sprite[textures.Length];
            for (var index = 0; index < textures.Length; index++)
            {
                var texture = textures[index];
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                frames[index] = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0f),
                    100f);
                frames[index].name = $"{spriteId}-{texture.name}";
            }
            return frames;
        }

        private static CardinalDirection ResolveCardinal(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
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
