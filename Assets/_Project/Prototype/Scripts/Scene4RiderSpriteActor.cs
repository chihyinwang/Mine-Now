using System;
using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Presentation-only bridge for the approved thief-07-rider runtime art.
    /// Movement and timing remain owned by the Scene 4 flow/controller.
    /// </summary>
    public sealed class Scene4RiderSpriteActor : MonoBehaviour
    {
        private const string ResourceRoot =
            "Prototype/Art/Scene4Cast/thief-07-rider";
        private const float RuntimeAnchorYFromTop = 138f;
        internal const float TargetCanvasHeight = 1.82f;
        private const float FramesPerSecond = 10f;
        private const int InitialSortingOrder = 0;
        internal const int SnatchContactFrameIndex = 28;

        private readonly Dictionary<string, Sprite[]> _clips = new();
        private SpriteRenderer _renderer;
        private Sprite[] _frames = Array.Empty<Sprite>();
        private string _clipKey = string.Empty;
        private float _elapsed;
        private int _frameIndex;
        private bool _playing;
        private bool _loop;
        private Vector2 _facing = Vector2.right;

        public void Initialize()
        {
            var visual = new GameObject("thief-07-rider Sprite");
            visual.transform.SetParent(transform, false);
            _renderer = visual.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = InitialSortingOrder;

            SetMotion(Vector2.right, false, true);
        }

        public void SetWorldSortingOrder(int sortingOrder)
        {
            if (_renderer != null)
            {
                _renderer.sortingOrder = sortingOrder;
            }
        }

        public void SetMotion(
            Vector2 direction,
            bool moving,
            bool force = false)
        {
            if (_renderer == null)
            {
                return;
            }

            if (direction.sqrMagnitude > 0.0001f)
            {
                if (Mathf.Abs(direction.x) > 0.0001f)
                {
                    _facing = direction.x < 0f
                        ? Vector2.left
                        : Vector2.right;
                }
            }

            // The bike only travels horizontally. A vertical lane-change delta
            // must keep the last horizontal riding clip instead of selecting
            // the unapproved North sheet (which contains the reported green
            // frame).
            var resourcePath = $"{ResourceRoot}/RidingEast/Loop";
            var clipKey = $"motion:{resourcePath}:{moving}";
            if (!force && clipKey == _clipKey)
            {
                _renderer.flipX = _facing.x < 0f;
                return;
            }


            var frames = LoadFrames(resourcePath, true);
            ApplyClip(
                clipKey,
                frames,
                moving && frames.Length > 1,
                true,
                0);
            _renderer.flipX = _facing.x < 0f;
        }

        public void SetSnatchProgress(
            Vector2 targetDirection,
            float normalizedProgress)
        {
            if (_renderer == null)
            {
                return;
            }

            if (targetDirection.sqrMagnitude > 0.0001f)
            {
                _facing = targetDirection.normalized;
            }
            var frames = LoadFrames(
                $"{ResourceRoot}/RidingSnatchEast/Action",
                true);
            if (frames.Length == 0)
            {
                SetMotion(_facing, true);
                return;
            }

            var frameIndex = SnatchFrameForProgress(
                normalizedProgress,
                frames.Length);
            ApplyClip(
                $"snatch:{frameIndex}",
                frames,
                false,
                false,
                frameIndex);
            _renderer.flipX = _facing.x < 0f;
        }

        internal static int SnatchFrameForProgress(
            float normalizedProgress,
            int frameCount)
        {
            if (frameCount <= 0)
            {
                return 0;
            }

            var contactFrame = Mathf.Min(
                SnatchContactFrameIndex,
                frameCount - 1);
            return Mathf.Min(
                Mathf.FloorToInt(
                    Mathf.Clamp01(normalizedProgress) * contactFrame),
                contactFrame);
        }

        private void Update()
        {
            if (!_playing || _frames.Length <= 1 || _renderer == null)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            var frameDuration = 1f / FramesPerSecond;
            while (_elapsed >= frameDuration)
            {
                _elapsed -= frameDuration;
                _frameIndex++;
                if (_frameIndex >= _frames.Length)
                {
                    _frameIndex = _loop ? 0 : _frames.Length - 1;
                    _playing = _loop;
                }
                _renderer.sprite = _frames[_frameIndex];
            }
        }

        private void ApplyClip(
            string clipKey,
            Sprite[] frames,
            bool playing,
            bool loop,
            int frameIndex)
        {
            if (frames == null || frames.Length == 0 || frames[0] == null)
            {
                return;
            }

            _clipKey = clipKey;
            _frames = frames;
            _playing = playing;
            _loop = loop;
            _elapsed = 0f;
            _frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
            _renderer.sprite = frames[_frameIndex];

            var spriteHeight = Mathf.Max(0.01f, frames[0].bounds.size.y);
            _renderer.transform.localScale =
                Vector3.one * (TargetCanvasHeight / spriteHeight);
        }

        private Sprite[] LoadFrames(string resourcePath, bool reportMissing)
        {
            if (_clips.TryGetValue(resourcePath, out var cached))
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
                        $"[Scene4RiderSpriteActor] Missing Resources/{resourcePath}");
                }
                _clips[resourcePath] = Array.Empty<Sprite>();
                return _clips[resourcePath];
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
                    $"thief-07-rider-{resourcePath.Replace('/', '-')}-{texture.name}";
            }

            _clips[resourcePath] = frames;
            return frames;
        }
    }
}
