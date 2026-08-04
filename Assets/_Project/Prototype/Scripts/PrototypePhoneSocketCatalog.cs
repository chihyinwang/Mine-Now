using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Canonical phone attachment lookup shared by every prototype scene.
    /// Coordinates use the approved 160 x 160 runtime sprite canvas, with the
    /// character ground anchor at y = 138 (measured from the top of the frame).
    /// </summary>
    public static class PrototypePhoneSocketCatalog
    {
        [Serializable]
        private sealed class CatalogDocument
        {
            public CharacterEntry[] characters = Array.Empty<CharacterEntry>();
        }

        [Serializable]
        private sealed class CharacterEntry
        {
            public string characterId = string.Empty;
            public AnimationEntry[] phoneAnimations =
                Array.Empty<AnimationEntry>();
        }

        [Serializable]
        private sealed class AnimationEntry
        {
            public string animationName = string.Empty;
            public PhonePosition[] phonePositions =
                Array.Empty<PhonePosition>();
        }

        [Serializable]
        private sealed class PhonePosition
        {
            public float x = 0f;
            public float y = 0f;
            public bool visible = false;
        }

        public readonly struct RuntimePosition
        {
            public RuntimePosition(float x, float y, bool visible)
            {
                X = x;
                Y = y;
                Visible = visible;
            }

            public float X { get; }
            public float Y { get; }
            public bool Visible { get; }
        }

        private const string ResourcePath =
            "Prototype/Data/character-phone-sockets";
        public const float RuntimeFrameSize = 160f;
        public const float RuntimeFrameCentreX = 80f;
        public const float RuntimeAnchorYFromTop = 138f;

        private static Dictionary<string, Dictionary<string, RuntimePosition[]>>
            _entries;

        public static bool TryGetPositions(
            string characterId,
            string animationName,
            out RuntimePosition[] positions)
        {
            EnsureLoaded();
            positions = Array.Empty<RuntimePosition>();
            return !string.IsNullOrWhiteSpace(characterId) &&
                   !string.IsNullOrWhiteSpace(animationName) &&
                   _entries.TryGetValue(characterId, out var animations) &&
                   animations.TryGetValue(animationName, out positions) &&
                   positions != null &&
                   positions.Length > 0;
        }

        public static Vector3[] LocalPositions(
            string characterId,
            string animationName,
            int frameCount,
            float characterCanvasHeight,
            float phoneHeight,
            out bool anyVisible)
        {
            return LocalPositions(
                characterId,
                animationName,
                frameCount,
                characterCanvasHeight,
                phoneHeight,
                out anyVisible,
                out _);
        }

        public static Vector3[] LocalPositions(
            string characterId,
            string animationName,
            int frameCount,
            float characterCanvasHeight,
            float phoneHeight,
            out bool anyVisible,
            out bool[] frameVisibility)
        {
            anyVisible = false;
            frameVisibility = Array.Empty<bool>();
            if (frameCount <= 0 ||
                !TryGetPositions(characterId, animationName, out var source))
            {
                return Array.Empty<Vector3>();
            }

            var result = new Vector3[frameCount];
            frameVisibility = new bool[frameCount];
            for (var index = 0; index < result.Length; index++)
            {
                var position = source.Length == 1
                    ? source[0]
                    : source[index % source.Length];
                result[index] = RuntimeToLocal(
                    position.X,
                    position.Y,
                    characterCanvasHeight,
                    phoneHeight);
                frameVisibility[index] = position.Visible;
                anyVisible |= position.Visible;
            }

            return result;
        }

        public static Vector3 RuntimeToLocal(
            float x,
            float y,
            float characterCanvasHeight,
            float phoneHeight)
        {
            var pixelToWorld = characterCanvasHeight / RuntimeFrameSize;
            return new Vector3(
                (x - RuntimeFrameCentreX) * pixelToWorld,
                (RuntimeAnchorYFromTop - y) * pixelToWorld +
                phoneHeight * 0.5f,
                0f);
        }

        private static void EnsureLoaded()
        {
            if (_entries != null)
            {
                return;
            }

            _entries = new Dictionary<
                string,
                Dictionary<string, RuntimePosition[]>>(
                StringComparer.OrdinalIgnoreCase);
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogError(
                    $"[PhoneSocketCatalog] Missing Resources/{ResourcePath}.json");
                return;
            }

            var document = JsonUtility.FromJson<CatalogDocument>(asset.text);
            if (document?.characters == null)
            {
                Debug.LogError(
                    $"[PhoneSocketCatalog] Invalid Resources/{ResourcePath}.json");
                return;
            }

            foreach (var character in document.characters)
            {
                if (character == null ||
                    string.IsNullOrWhiteSpace(character.characterId))
                {
                    continue;
                }

                var animations = new Dictionary<string, RuntimePosition[]>(
                    StringComparer.OrdinalIgnoreCase);
                foreach (var animation in character.phoneAnimations ??
                         Array.Empty<AnimationEntry>())
                {
                    if (animation == null ||
                        string.IsNullOrWhiteSpace(animation.animationName) ||
                        animation.phonePositions == null ||
                        animation.phonePositions.Length == 0)
                    {
                        continue;
                    }

                    var positions = new RuntimePosition[
                        animation.phonePositions.Length];
                    for (var index = 0; index < positions.Length; index++)
                    {
                        var source = animation.phonePositions[index];
                        positions[index] = source == null
                            ? new RuntimePosition(0f, 0f, false)
                            : new RuntimePosition(
                                source.x,
                                source.y,
                                source.visible);
                    }

                    animations[animation.animationName] = positions;
                }

                _entries[character.characterId] = animations;
            }
        }
    }
}
