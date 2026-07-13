using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeWalkThenDancePerformer : MonoBehaviour
    {
        private enum PerformancePhase
        {
            Starting,
            Walking,
            Stopping,
            Dancing
        }

        private SpriteRenderer _renderer;
        private Sprite[] _startFrames;
        private Sprite[] _walkFrames;
        private Sprite[] _stopFrames;
        private Sprite[] _danceFrames;
        private Vector3 _dancePosition;
        private float _moveSpeed;
        private float _framesPerSecond;
        private float _phaseElapsed;
        private int _currentFrame = -1;
        private PerformancePhase _phase;

        public bool IsDancing => _phase == PerformancePhase.Dancing;

        public void Initialize(
            SpriteRenderer spriteRenderer,
            Sprite[] startFrames,
            Sprite[] walkFrames,
            Sprite[] stopFrames,
            Sprite[] danceFrames,
            Vector3 startPosition,
            Vector3 dancePosition,
            float moveSpeed,
            float framesPerSecond)
        {
            _renderer = spriteRenderer;
            _startFrames = startFrames;
            _walkFrames = walkFrames;
            _stopFrames = stopFrames;
            _danceFrames = danceFrames;
            _dancePosition = dancePosition;
            _moveSpeed = Mathf.Max(0.01f, moveSpeed);
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);
            transform.position = startPosition;
            BeginPhase(PerformancePhase.Starting);
        }

        private void Update()
        {
            if (_renderer == null)
            {
                return;
            }

            switch (_phase)
            {
                case PerformancePhase.Starting:
                    if (MoveTowardsDancePosition())
                    {
                        BeginPhase(PerformancePhase.Stopping);
                        return;
                    }

                    if (AdvanceOneShot(_startFrames))
                    {
                        BeginPhase(PerformancePhase.Walking);
                    }
                    break;

                case PerformancePhase.Walking:
                    if (MoveTowardsDancePosition())
                    {
                        BeginPhase(PerformancePhase.Stopping);
                        return;
                    }

                    AdvanceLoop(_walkFrames);
                    break;

                case PerformancePhase.Stopping:
                    if (AdvanceOneShot(_stopFrames))
                    {
                        BeginPhase(PerformancePhase.Dancing);
                    }
                    break;

                case PerformancePhase.Dancing:
                    AdvanceLoop(_danceFrames);
                    break;
            }
        }

        private bool MoveTowardsDancePosition()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _dancePosition,
                _moveSpeed * Time.deltaTime);
            return (transform.position - _dancePosition).sqrMagnitude <= 0.0001f;
        }

        private bool AdvanceOneShot(Sprite[] frames)
        {
            if (!HasFrames(frames))
            {
                return true;
            }

            _phaseElapsed += Time.deltaTime;
            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(_phaseElapsed * _framesPerSecond),
                frames.Length - 1);
            ShowFrame(frames, frameIndex);
            return _phaseElapsed >= frames.Length / _framesPerSecond;
        }

        private void AdvanceLoop(Sprite[] frames)
        {
            if (!HasFrames(frames))
            {
                return;
            }

            _phaseElapsed += Time.deltaTime;
            var frameIndex = Mathf.FloorToInt(_phaseElapsed * _framesPerSecond) % frames.Length;
            ShowFrame(frames, frameIndex);
        }

        private void BeginPhase(PerformancePhase phase)
        {
            _phase = phase;
            _phaseElapsed = 0f;
            _currentFrame = -1;
            ShowFrame(FramesForPhase(phase), 0);
        }

        private Sprite[] FramesForPhase(PerformancePhase phase)
        {
            return phase switch
            {
                PerformancePhase.Starting => _startFrames,
                PerformancePhase.Walking => _walkFrames,
                PerformancePhase.Stopping => _stopFrames,
                PerformancePhase.Dancing => _danceFrames,
                _ => null
            };
        }

        private void ShowFrame(Sprite[] frames, int frameIndex)
        {
            if (!HasFrames(frames))
            {
                return;
            }

            frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
            if (_currentFrame == frameIndex && _renderer.sprite == frames[frameIndex])
            {
                return;
            }

            _renderer.sprite = frames[frameIndex];
            _currentFrame = frameIndex;
        }

        private static bool HasFrames(Sprite[] frames)
        {
            return frames != null && frames.Length > 0;
        }
    }
}
