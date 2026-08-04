using System;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Presentation-only player for the two approved Scene 4 vehicle props.
    /// Scenario time and trajectories remain owned by the Scene 4 controller.
    /// </summary>
    public sealed class Scene4VehicleSpriteActor : MonoBehaviour
    {
        private const float RuntimeAnchorYFromTop = 138f;
        private const float TargetCanvasHeight = 2f;
        private const float MoveFramesPerSecond = 24f;
        private const float CrashFramesPerSecond = 12f;
        private const int SortingOrder = 32;

        private SpriteRenderer _renderer;
        private Transform _visual;
        private Sprite[] _moveFrames = Array.Empty<Sprite>();
        private Sprite[] _crashFrames = Array.Empty<Sprite>();
        private int _crashContactFrame;
        private float _crashPresentationScale = 1f;

        public void Initialize(
            string moveResourcePath,
            string crashResourcePath,
            int crashContactFrame,
            float crashPresentationScale)
        {
            var visual = new GameObject("Vehicle Sprite");
            visual.transform.SetParent(transform, false);
            _visual = visual.transform;
            _renderer = visual.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = SortingOrder;
            _moveFrames = LoadFrames(moveResourcePath);
            _crashFrames = LoadFrames(crashResourcePath);
            _crashContactFrame = Mathf.Max(0, crashContactFrame);
            _crashPresentationScale = Mathf.Max(0.01f, crashPresentationScale);

            if (_moveFrames.Length > 0)
            {
                _renderer.sprite = _moveFrames[0];
            }
        }

        public void SetPresentation(float localTime, float impactTime)
        {
            if (_renderer == null)
            {
                return;
            }

            var crashStartTime = CrashStartTime(
                impactTime,
                _crashContactFrame);
            if (localTime < crashStartTime || _crashFrames.Length == 0)
            {
                _visual.localScale = Vector3.one;
                if (_moveFrames.Length > 0)
                {
                    _renderer.sprite = _moveFrames[FrameForTime(
                        localTime,
                        MoveFramesPerSecond,
                        _moveFrames.Length,
                        true)];
                }
                return;
            }

            _visual.localScale = Vector3.one * _crashPresentationScale;
            _renderer.sprite = _crashFrames[CrashFrameForTime(
                localTime,
                impactTime,
                _crashContactFrame,
                _crashFrames.Length)];
        }

        internal static float CrashStartTime(
            float impactTime,
            int contactFrame) =>
            impactTime - Mathf.Max(0, contactFrame) / CrashFramesPerSecond;

        internal static int CrashFrameForTime(
            float localTime,
            float impactTime,
            int contactFrame,
            int frameCount)
        {
            if (frameCount <= 0)
            {
                return 0;
            }

            var framePosition =
                (localTime - impactTime) * CrashFramesPerSecond +
                Mathf.Max(0, contactFrame);
            return Mathf.Clamp(
                Mathf.FloorToInt(framePosition + 0.0001f),
                0,
                frameCount - 1);
        }

        internal static int FrameForTime(
            float elapsed,
            float framesPerSecond,
            int frameCount,
            bool loop)
        {
            if (frameCount <= 0)
            {
                return 0;
            }

            var index = Mathf.Max(
                0,
                Mathf.FloorToInt(Mathf.Max(0f, elapsed) * framesPerSecond));
            return loop
                ? index % frameCount
                : Mathf.Min(index, frameCount - 1);
        }

        private static Sprite[] LoadFrames(string resourcePath)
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
                var pivot = new Vector2(
                    0.5f,
                    1f - RuntimeAnchorYFromTop / texture.height);
                frames[index] = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    pivot,
                    texture.height / TargetCanvasHeight,
                    0,
                    SpriteMeshType.FullRect);
                frames[index].name = texture.name;
            }
            return frames;
        }
    }
}
