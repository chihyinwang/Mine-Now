using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeLoopingSpritePerformer : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Sprite[] _frames;
        private float _framesPerSecond;
        private float _startedAt;
        private int _currentFrame = -1;

        public int FrameCount => _frames?.Length ?? 0;
        public float FramesPerSecond => _framesPerSecond;

        public void Initialize(SpriteRenderer spriteRenderer, Sprite[] frames, float framesPerSecond)
        {
            _renderer = spriteRenderer;
            _frames = frames;
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);
            _startedAt = Time.time;
            ShowFrame(0);
        }

        private void Update()
        {
            if (_renderer == null || _frames == null || _frames.Length == 0)
            {
                return;
            }

            var elapsed = Time.time - _startedAt;
            var frameIndex = Mathf.FloorToInt(elapsed * _framesPerSecond) % _frames.Length;
            ShowFrame(frameIndex);
        }

        private void ShowFrame(int frameIndex)
        {
            if (_renderer == null || _frames == null || _frames.Length == 0)
            {
                return;
            }

            frameIndex = Mathf.Clamp(frameIndex, 0, _frames.Length - 1);
            if (_currentFrame == frameIndex)
            {
                return;
            }

            _renderer.sprite = _frames[frameIndex];
            _currentFrame = frameIndex;
        }
    }
}
