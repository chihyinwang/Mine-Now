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

    public enum PrototypePhoneContext
    {
        PocketHalfExposed,
        ToteHalfExposed,
        HandheldBack,
        HandheldBackHighContrast,
        PocketHalfExposedV2,
        BagHalfExposedV2,
        HalfExposedHighContrastV3,
        PocketSideHighContrastV4,
        HandheldBackHighContrastV2,
        HandheldSideHighContrastV2,
        Tabletop,
        TabletopWhiteBorderV2
    }

    public readonly struct PrototypePhoneSpriteSet
    {
        public PrototypePhoneSpriteSet(Sprite phone, Sprite highlight)
        {
            Phone = phone;
            Highlight = highlight;
        }

        public Sprite Phone { get; }
        public Sprite Highlight { get; }
        public bool IsValid => Phone != null;
    }

    public static class PrototypePhoneAssetCatalog
    {
        public const string WhiteBorderTabletopPhoneResource =
            "Prototype/Art/Phone/phone-handheld-back-case-v2";
        public const string WhiteBorderTabletopHighlightResource =
            "Prototype/Art/Phone/phone-handheld-back-case-v2-highlight";
        public const string WhiteBorderHandheldSidePhoneResource =
            "Prototype/Art/Phone/phone-handheld-side-case-v2";
        public const string WhiteBorderHandheldSideHighlightResource =
            "Prototype/Art/Phone/phone-handheld-side-case-v2-highlight";

        private readonly struct ResourcePair
        {
            public ResourcePair(string phone, string highlight)
            {
                Phone = phone;
                Highlight = highlight;
            }

            public string Phone { get; }
            public string Highlight { get; }
        }

        private static readonly Dictionary<PrototypePhoneContext, PrototypePhoneSpriteSet>
            Cache = new();

        public static PrototypePhoneSpriteSet Load(PrototypePhoneContext context)
        {
            if (Cache.TryGetValue(context, out var cached))
            {
                // Entering and leaving Play Mode can destroy the dynamically
                // created sprites while the static cache survives when domain
                // reload is disabled. Never return those stale Unity objects.
                if (cached.IsValid && cached.Highlight != null)
                {
                    return cached;
                }

                Cache.Remove(context);
            }

            var resources = ResourcesFor(context);
            var phone = LoadSprite(resources.Phone, $"{context}-phone");
            var highlight = LoadSprite(
                resources.Highlight,
                $"{context}-phone-highlight");
            if (phone == null)
            {
                Debug.LogError(
                    $"[PhoneAssetCatalog] Missing Resources/{resources.Phone}.png");
            }

            var loaded = new PrototypePhoneSpriteSet(
                phone,
                highlight != null ? highlight : phone);
            // Asset refreshes and script recompiles can briefly make a
            // Resources lookup unavailable in the Editor. Never make that
            // transient miss permanent for the rest of the session.
            if (loaded.IsValid)
            {
                Cache[context] = loaded;
            }
            return loaded;
        }

        public static bool UsesResourcePaths(
            PrototypePhoneContext context,
            string expectedPhone,
            string expectedHighlight)
        {
            var resources = ResourcesFor(context);
            return string.Equals(
                       resources.Phone,
                       expectedPhone,
                       StringComparison.Ordinal) &&
                   string.Equals(
                       resources.Highlight,
                       expectedHighlight,
                       StringComparison.Ordinal);
        }

        private static ResourcePair ResourcesFor(PrototypePhoneContext context)
        {
            return context switch
            {
                PrototypePhoneContext.PocketHalfExposed => new ResourcePair(
                    "Prototype/Art/Phone/phone-backpocket-half-exposed",
                    "Prototype/Art/Phone/phone-backpocket-half-exposed-highlight"),
                PrototypePhoneContext.ToteHalfExposed => new ResourcePair(
                    "Prototype/Art/Phone/phone-tote-b-half-exposed",
                    "Prototype/Art/Phone/phone-tote-b-half-exposed-highlight"),
                PrototypePhoneContext.HandheldBack => new ResourcePair(
                    "Prototype/Art/Phone/phone-handheld-back",
                    "Prototype/Art/Phone/phone-handheld-back-highlight"),
                PrototypePhoneContext.HandheldBackHighContrast => new ResourcePair(
                    "Prototype/Art/Phone/phone-handheld-back-contrast",
                    "Prototype/Art/Phone/phone-handheld-back-contrast-highlight"),
                PrototypePhoneContext.PocketHalfExposedV2 => new ResourcePair(
                    "Prototype/Art/Phone/phone-pocket-half-case-v2",
                    "Prototype/Art/Phone/phone-pocket-half-case-v2-highlight"),
                PrototypePhoneContext.BagHalfExposedV2 => new ResourcePair(
                    "Prototype/Art/Phone/phone-bag-half-case-v2",
                    "Prototype/Art/Phone/phone-bag-half-case-v2-highlight"),
                PrototypePhoneContext.HalfExposedHighContrastV3 => new ResourcePair(
                    "Prototype/Art/Phone/phone-half-case-v3",
                    "Prototype/Art/Phone/phone-half-case-v3-highlight"),
                PrototypePhoneContext.PocketSideHighContrastV4 => new ResourcePair(
                    "Prototype/Art/Phone/phone-pocket-side-case-v4",
                    "Prototype/Art/Phone/phone-pocket-side-case-v4-highlight"),
                PrototypePhoneContext.HandheldBackHighContrastV2 => new ResourcePair(
                    "Prototype/Art/Phone/phone-handheld-back-case-v2",
                    "Prototype/Art/Phone/phone-handheld-back-case-v2-highlight"),
                PrototypePhoneContext.HandheldSideHighContrastV2 => new ResourcePair(
                    WhiteBorderHandheldSidePhoneResource,
                    WhiteBorderHandheldSideHighlightResource),
                PrototypePhoneContext.Tabletop => new ResourcePair(
                    WhiteBorderTabletopPhoneResource,
                    WhiteBorderTabletopHighlightResource),
                PrototypePhoneContext.TabletopWhiteBorderV2 => new ResourcePair(
                    WhiteBorderTabletopPhoneResource,
                    WhiteBorderTabletopHighlightResource),
                _ => new ResourcePair(string.Empty, string.Empty)
            };
        }

        private static Sprite LoadSprite(string resourcePath, string spriteName)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                return null;
            }

            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                // Multi-sprite imports can expose only their Sprite sub-assets
                // through Resources in the Editor. Reuse the same imported
                // texture instead of treating a present phone asset as missing.
                var importedSprites = Resources.LoadAll<Sprite>(resourcePath);
                if (importedSprites.Length > 0 && importedSprites[0] != null)
                {
                    texture = importedSprites[0].texture;
                }
            }
            if (texture == null)
            {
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
    }
}
