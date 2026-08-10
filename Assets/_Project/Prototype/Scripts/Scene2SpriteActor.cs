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
        private const string Scene1WalkingRoot =
            "Prototype/Art/Scene1Ambient";
        private const float VisibleHeight = 1.67f;
        private const float RuntimeCanvasHeight = 2.05f;
        private const float RuntimeFrameSize = 160f;
        private const float Npc14NorthWalkingVisiblePixels = 111f;
        private const float Npc14SouthWalkingVisiblePixels = 131f;
        private const float Npc14HorizontalWalkingVisiblePixels = 107f;
        private const float Target2NormalWestVisiblePixels = 124f;
        private const float Target2HappyWestVisiblePixels = 131f;
        internal const float PerformerScaleMultiplier = 1.4f * 0.85f * 0.9f;
        public const PrototypePhoneContext Npc24TablePhoneContext =
            PrototypePhoneContext.TabletopWhiteBorderV2;
        private const float PerformerCanvasHeight =
            RuntimeCanvasHeight * PerformerScaleMultiplier;
        private const float FramesPerSecond = 10f;
        private const float MotionStopGraceDuration = 0.12f;
        private const float Npc27SeatedVisualOffsetX = 0.145f;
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
        private static readonly Dictionary<string, Sprite[]> RuntimeClipCache = new();
        private TutorialGeometryPerson _person;
        private string _spriteId = string.Empty;
        private string _currentClipKey = string.Empty;
        private CardinalDirection _currentDirection = CardinalDirection.South;
        private bool _mirrorEastFromWest;
        private bool _performer;
        private bool _motionWalking;
        private float _lastWalkingSignalTime = float.NegativeInfinity;

        public string SpriteId => _spriteId;

        public static bool UsesAuthoredScene2WalkingRuntime(string spriteId) =>
            spriteId == "target-backpack-04" ||
            spriteId == "target-totebag-08" ||
            spriteId == "npc-24" ||
            spriteId == "npc-27" ||
            spriteId == "npc-34";

        public static bool ValidateVisualScalePolicy(out string failure)
        {
            foreach (var sample in new[]
                     {
                         (Vector2.up, Npc14NorthWalkingVisiblePixels),
                         (Vector2.down, Npc14SouthWalkingVisiblePixels),
                         (Vector2.left, Npc14HorizontalWalkingVisiblePixels),
                         (Vector2.right, Npc14HorizontalWalkingVisiblePixels)
                     })
            {
                var canvasHeight = ResolveMotionCanvasHeight(
                    "npc-14",
                    ResolveCardinal(sample.Item1));
                var projectedVisibleHeight =
                    canvasHeight * sample.Item2 / RuntimeFrameSize;
                if (Mathf.Abs(projectedVisibleHeight - VisibleHeight) > 0.01f)
                {
                    failure =
                        "NPC 14 walking clips must preserve the same visible " +
                        "character height in every direction.";
                    return false;
                }
            }

            var target2NormalHeight = ResolveMotionCanvasHeight(
                    "target-totebag-08",
                    CardinalDirection.West) *
                Target2NormalWestVisiblePixels / RuntimeFrameSize;
            var target2HappyHeight = RuntimeCanvasHeight *
                Target2HappyWestVisiblePixels / RuntimeFrameSize;
            if (Mathf.Abs(target2NormalHeight - target2HappyHeight) > 0.01f)
            {
                failure =
                    "Target 2 happy and normal west walking clips must keep " +
                    "the same visible character height at their transition.";
                return false;
            }

            failure = string.Empty;
            return true;
        }

        private static float ResolveMotionCanvasHeight(
            string spriteId,
            CardinalDirection direction)
        {
            // The clips all use a 160 px transparent canvas, but their opaque
            // head-to-foot heights are not normalized. Scale the canvas by the
            // measured median instead of resizing or filtering the pixel art.
            if (spriteId == "npc-14")
            {
                var visiblePixels = direction switch
                {
                    CardinalDirection.North =>
                        Npc14NorthWalkingVisiblePixels,
                    CardinalDirection.South =>
                        Npc14SouthWalkingVisiblePixels,
                    _ => Npc14HorizontalWalkingVisiblePixels
                };
                return VisibleHeight * RuntimeFrameSize / visiblePixels;
            }

            if (spriteId == "target-totebag-08" &&
                direction == CardinalDirection.West)
            {
                return RuntimeCanvasHeight *
                    Target2HappyWestVisiblePixels /
                    Target2NormalWestVisiblePixels;
            }

            return RuntimeCanvasHeight;
        }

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

            var initial = LoadCastSprite(
                CardinalDirection.South,
                out _,
                out _);
            if (initial == null)
            {
                initial = LoadCastSprite(
                    CardinalDirection.West,
                    out _,
                    out _);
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

            var walkingPath =
                $"{CastRoot}/{_spriteId}/runtime/walking/north/frames/Loop";
            var frames = LoadRuntimeFrames(walkingPath);
            if (frames.Length == 0)
            {
                Debug.LogError(
                    "[Scene2SpriteActor] Missing street performer walking clip.");
                return;
            }

            _person.ConfigureSpriteVisual(
                frames,
                FramesPerSecond,
                PerformerCanvasHeight,
                Vector3.zero);
            _currentClipKey = "performer:walking:North:Loop:True:False";
            _currentDirection = CardinalDirection.North;
            _motionWalking = true;
            _person.SetFacing(Vector2.up, true);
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

            if (walking)
            {
                _lastWalkingSignalTime = Time.unscaledTime;
            }
            else if (!force && _motionWalking &&
                     Time.unscaledTime - _lastWalkingSignalTime >= 0f &&
                     Time.unscaledTime - _lastWalkingSignalTime <
                     MotionStopGraceDuration)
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

            var flipX = false;
            var usesRuntimeCanvas = walking;
            Sprite[] frames;
            if (walking)
            {
                frames = LoadWalkingFrames(resolved, out flipX);
                if (frames.Length == 0)
                {
                    walking = false;
                    clipKey = $"motion:{resolved}:False";
                }
            }
            else
            {
                frames = Array.Empty<Sprite>();
            }

            if (!walking)
            {
                var sprite = LoadCastSprite(
                    resolved,
                    out flipX,
                    out usesRuntimeCanvas);
                if (sprite == null)
                {
                    return;
                }
                frames = new[] { sprite };
            }

            _currentDirection = resolved;
            _currentClipKey = clipKey;
            _motionWalking = walking;
            _person.SetFacing(CardinalVector(resolved), true);
            _person.SetSpriteFlipX(flipX);
            _person.SetSpriteVisualLocalPosition(Vector3.zero);
            var targetCanvasHeight = usesRuntimeCanvas
                ? walking
                    ? ResolveMotionCanvasHeight(_spriteId, resolved)
                    : RuntimeCanvasHeight
                : VisibleHeight;
            _person.SetSpriteClipAtHeight(
                frames,
                walking ? FramesPerSecond : 1f,
                targetCanvasHeight,
                walking,
                0,
                true);
            UpdatePhoneSockets(
                resolved,
                frames.Length,
                walking,
                walking ? "walking" : "idle",
                targetCanvasHeight);
        }

        public bool PlayRuntimeAction(
            string actionFolder,
            Vector2 facing,
            string clipFolder,
            bool loop,
            bool force = false,
            bool reverse = false,
            bool preservePersonFacing = false,
            Vector2 authoredFacing = default,
            float targetCanvasHeight = RuntimeCanvasHeight,
            float framesPerSecond = FramesPerSecond)
        {
            if (_person == null || _performer)
            {
                return false;
            }

            var resolved = ResolveCardinal(facing);
            var authored = authoredFacing.sqrMagnitude > 0.0001f
                ? ResolveCardinal(authoredFacing)
                : resolved;
            var flipX = false;
            if (_spriteId == "target-backpack-04" &&
                resolved == CardinalDirection.East)
            {
                authored = CardinalDirection.West;
                flipX = true;
            }

            var directionName = authored.ToString().ToLowerInvariant();
            var resourcePath =
                $"{CastRoot}/{_spriteId}/runtime/{actionFolder}/" +
                $"{directionName}/frames/{clipFolder}";
            var clipKey =
                $"action:{actionFolder}:{resolved}:{authored}:" +
                $"{clipFolder}:{loop}:{reverse}:{preservePersonFacing}:" +
                $"{targetCanvasHeight:F3}:{framesPerSecond:F3}";
            if (!force && clipKey == _currentClipKey)
            {
                return true;
            }

            var frames = LoadRuntimeFrames(resourcePath);
            if (frames.Length == 0)
            {
                return false;
            }
            if (reverse)
            {
                frames = (Sprite[])frames.Clone();
                Array.Reverse(frames);
            }

            _currentDirection = resolved;
            _currentClipKey = clipKey;
            _motionWalking = actionFolder.StartsWith(
                "walking",
                StringComparison.Ordinal);
            if (!preservePersonFacing)
            {
                _person.SetFacing(CardinalVector(resolved), true);
            }
            _person.SetSpriteFlipX(flipX);
            _person.SetSpriteVisualLocalPosition(
                _spriteId == "npc-27" &&
                (actionFolder == "seated-wait" ||
                 actionFolder == "seated-talk" ||
                 actionFolder == "seated-look-at-thief")
                    ? new Vector3(Npc27SeatedVisualOffsetX, 0f, 0f)
                    : Vector3.zero);
            _person.SetSpriteClipAtHeight(
                frames,
                framesPerSecond,
                targetCanvasHeight,
                true,
                0,
                loop);
            UpdatePhoneSockets(
                resolved,
                frames.Length,
                true,
                actionFolder,
                targetCanvasHeight);
            return true;
        }

        public bool SetPerformerWalking(bool force = false) =>
            PlayPerformerClip(
                "walking",
                CardinalDirection.North,
                "Loop",
                true,
                force,
                false);

        public bool SetPerformerPuttingDown(bool force = false) =>
            PlayPerformerClip(
                "put-down-guitar",
                CardinalDirection.South,
                "Action",
                false,
                force,
                true);

        public bool SetPerformerPlaying(bool force = false) =>
            PlayPerformerClip(
                "playing-guitar",
                CardinalDirection.South,
                "Loop",
                true,
                force,
                false);

        private bool PlayPerformerClip(
            string actionFolder,
            CardinalDirection direction,
            string clipFolder,
            bool loop,
            bool force,
            bool reverse)
        {
            if (!_performer || _person == null)
            {
                return false;
            }

            var directionName = direction.ToString().ToLowerInvariant();
            var resourcePath =
                $"{CastRoot}/{_spriteId}/runtime/{actionFolder}/" +
                $"{directionName}/frames/{clipFolder}";
            var clipKey =
                $"performer:{actionFolder}:{direction}:{clipFolder}:" +
                $"{loop}:{reverse}";
            if (!force && clipKey == _currentClipKey)
            {
                return true;
            }

            var frames = LoadRuntimeFrames(resourcePath);
            if (frames.Length == 0)
            {
                Debug.LogError(
                    $"[Scene2SpriteActor] Missing performer clip {resourcePath}.");
                return false;
            }
            if (reverse)
            {
                frames = (Sprite[])frames.Clone();
                Array.Reverse(frames);
            }

            _currentClipKey = clipKey;
            _currentDirection = direction;
            _motionWalking = actionFolder == "walking";
            _person.SetFacing(CardinalVector(direction), true);
            _person.SetSpriteFlipX(false);
            _person.SetSpriteVisualLocalPosition(Vector3.zero);
            // Runtime normalization compensates for the guitar/case bounds.
            // Keep the successive 0.85 and 0.9 reductions uniform across
            // walking, playing, and putting-down clips.
            _person.SetSpriteClipAtHeight(
                frames,
                FramesPerSecond,
                PerformerCanvasHeight,
                true,
                0,
                loop);
            return true;
        }

        private Sprite[] LoadWalkingFrames(
            CardinalDirection requested,
            out bool flipX)
        {
            flipX = false;
            var authored = requested;
            switch (_spriteId)
            {
                case "target-backpack-04":
                    if (requested == CardinalDirection.South)
                    {
                        return Array.Empty<Sprite>();
                    }
                    if (requested == CardinalDirection.East)
                    {
                        authored = CardinalDirection.West;
                        flipX = true;
                    }
                    break;
                case "target-totebag-08":
                    if (requested != CardinalDirection.West)
                    {
                        return Array.Empty<Sprite>();
                    }
                    break;
                default:
                    if (UsesAuthoredScene2WalkingRuntime(_spriteId))
                    {
                        break;
                    }
                    var fallbackDirection = requested.ToString().ToLowerInvariant();
                    var fallback = LoadRuntimeFrames(
                        $"{Scene1WalkingRoot}/{_spriteId}/" +
                        $"{fallbackDirection}/Loop");
                    return fallback;
            }

            var directionName = authored.ToString().ToLowerInvariant();
            return LoadRuntimeFrames(
                $"{CastRoot}/{_spriteId}/runtime/walking/" +
                $"{directionName}/frames/Loop");
        }

        private Sprite LoadCastSprite(
            CardinalDirection requested,
            out bool flipX,
            out bool usesRuntimeCanvas)
        {
            flipX = false;
            usesRuntimeCanvas = false;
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

            foreach (var fallback in new[]
                     {
                         requested,
                         CardinalDirection.South,
                         CardinalDirection.West,
                         CardinalDirection.North,
                         CardinalDirection.East
                     })
            {
                var directionName = fallback.ToString().ToLowerInvariant();
                var frames = LoadRuntimeFrames(
                    $"{Scene1WalkingRoot}/{_spriteId}/{directionName}/Idle");
                if (frames.Length == 0)
                {
                    continue;
                }

                usesRuntimeCanvas = true;
                flipX = requested == CardinalDirection.East &&
                        fallback == CardinalDirection.West;
                return frames[0];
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

        private static Sprite[] LoadRuntimeFrames(string resourcePath)
        {
            if (RuntimeClipCache.TryGetValue(resourcePath, out var cached))
            {
                return cached;
            }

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
                    new Vector2(0.5f, 22f / 160f),
                    100f);
                frames[index].name = $"scene2-runtime-{texture.name}";
            }

            if (frames.Length > 0)
            {
                RuntimeClipCache[resourcePath] = frames;
            }
            else
            {
                RuntimeClipCache.Remove(resourcePath);
            }
            return frames;
        }

        private void UpdatePhoneSockets(
            CardinalDirection direction,
            int frameCount,
            bool animated,
            string animationName,
            float targetCanvasHeight)
        {
            if (_person == null || frameCount <= 0 ||
                (_spriteId != "target-backpack-04" &&
                 _spriteId != "target-totebag-08" &&
                 _spriteId != "npc-24"))
            {
                return;
            }

            if (_spriteId == "npc-24")
            {
                ConfigureNpc24TablePhone(
                    frameCount,
                    animationName,
                    targetCanvasHeight);
                return;
            }

            Vector3 baseSocket;
            if (_spriteId == "target-backpack-04")
            {
                var context = direction == CardinalDirection.North
                    ? PrototypePhoneContext.HalfExposedHighContrastV3
                    : PrototypePhoneContext.PocketSideHighContrastV4;
                var assets = PrototypePhoneAssetCatalog.Load(context);
                if (assets.IsValid)
                {
                    _person.SetPhoneSpriteAssets(
                        assets.Phone,
                        assets.Highlight);
                }
                baseSocket = direction switch
                {
                    CardinalDirection.North => new Vector3(0.28f, 0.73f, 0f),
                    CardinalDirection.West => new Vector3(0.38f, 0.72f, 0f),
                    CardinalDirection.East when animationName == "walking-looking" =>
                        new Vector3(-0.08f, 0.83f, 0f),
                    CardinalDirection.East => new Vector3(-0.19f, 0.79f, 0f),
                    _ => new Vector3(-0.3f, 0.58f, 0f)
                };
            }
            else
            {
                baseSocket = direction switch
                {
                    // The first correction moved the handset ten pixels left;
                    // the follow-up moves it another five pixels left while
                    // retaining the approved three-pixel upward adjustment.
                    CardinalDirection.West => new Vector3(
                        0.43f - 15f * RuntimeCanvasHeight / 160f,
                        0.72f + 3f * RuntimeCanvasHeight / 160f,
                        0f),
                    CardinalDirection.East => new Vector3(-0.34f, 0.67f, 0f),
                    CardinalDirection.North => new Vector3(0.24f, 0.67f, 0f),
                    _ => new Vector3(-0.24f, 0.67f, 0f)
                };
            }

            var sockets = new Vector3[frameCount];
            var bobPixels = new[] { 0f, 1f, 2f, 1f, 0f, -1f, 0f, 1f, 2f, 1f };
            for (var index = 0; index < sockets.Length; index++)
            {
                var bob = animated
                    ? bobPixels[index % bobPixels.Length] *
                      RuntimeCanvasHeight / 160f
                    : 0f;
                sockets[index] = baseSocket + Vector3.up * bob;
            }

            _person.SetPhoneSpriteFrameSockets(sockets);
        }

        private void ConfigureNpc24TablePhone(
            int frameCount,
            string animationName,
            float targetCanvasHeight)
        {
            var assets = PrototypePhoneAssetCatalog.Load(
                Npc24TablePhoneContext);
            if (assets.IsValid)
            {
                _person.SetPhoneSpriteAssets(assets.Phone, assets.Highlight);
            }

            var sockets = new Vector3[frameCount];
            var visibility = new bool[frameCount];
            // NPC 24 moves 20 px right and 20 px down in world space. Moving
            // this child socket another 20 px right makes the final phone
            // position exactly 40 px right and 20 px down from its old world
            // position, while retaining its existing authored vertical offset.
            var finalPixel = new Vector2(159f, 84f);
            if (animationName == "seated-place-on-table")
            {
                var authoredPixels = new[]
                {
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(94f, 88f),
                    new Vector2(96f, 83f),
                    new Vector2(104f, 80f),
                    new Vector2(112f, 78f),
                    new Vector2(121f, 78f),
                    new Vector2(131f, 77f),
                    new Vector2(139f, 77f),
                    new Vector2(139f, 79f),
                    new Vector2(139f, 81f),
                    new Vector2(139f, 83f)
                };
                for (var index = 0; index < frameCount; index++)
                {
                    var pixel = index < authoredPixels.Length
                        ? authoredPixels[index]
                        : finalPixel;
                    if (index >= 9 && index < authoredPixels.Length)
                    {
                        var placementProgress = Mathf.InverseLerp(
                            9f,
                            authoredPixels.Length - 1f,
                            index);
                        pixel.x += 20f * placementProgress;
                    }
                    sockets[index] = RuntimePixelToLocal(
                        pixel,
                        targetCanvasHeight);
                    visibility[index] = index >= 9;
                }
            }
            else
            {
                var finalSocket = RuntimePixelToLocal(
                    finalPixel,
                    targetCanvasHeight);
                for (var index = 0; index < frameCount; index++)
                {
                    sockets[index] = finalSocket;
                    visibility[index] = true;
                }
            }

            _person.SetPhoneSpriteFrameSockets(sockets, visibility);
        }

        private static Vector3 RuntimePixelToLocal(
            Vector2 pixel,
            float targetCanvasHeight)
        {
            var unitsPerPixel = targetCanvasHeight / 160f;
            return new Vector3(
                (pixel.x - 80f) * unitsPerPixel,
                (138f - pixel.y) * unitsPerPixel,
                0f);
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
