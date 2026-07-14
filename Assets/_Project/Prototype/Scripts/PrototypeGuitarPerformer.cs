using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeGuitarPerformer : MonoBehaviour
    {
        private enum PerformancePhase
        {
            Walking,
            TakingOutGuitar,
            Playing,
            PuttingAwayGuitar,
            Standing
        }

        private SpriteRenderer _renderer;
        private Sprite[] _walkFrames;
        private Sprite[] _startFrames;
        private Sprite[] _loopFrames;
        private Sprite[] _stopFrames;
        private Vector3 _performancePosition;
        private float _moveSpeed;
        private float _framesPerSecond;
        private float _phaseElapsed;
        private int _currentFrame = -1;
        private bool _reachedPerformancePosition;
        private bool _stopRequested;
        private PerformancePhase _phase;

        public string PhaseLabel => _phase.ToString();
        public bool IsPlaying => _phase == PerformancePhase.Playing;

        public void Initialize(
            SpriteRenderer renderer,
            Sprite[] walkFrames,
            Sprite[] startFrames,
            Sprite[] loopFrames,
            Sprite[] stopFrames,
            Vector3 entryPosition,
            Vector3 performancePosition,
            float moveSpeed,
            float framesPerSecond)
        {
            _renderer = renderer;
            _walkFrames = walkFrames;
            _startFrames = startFrames;
            _loopFrames = loopFrames;
            _stopFrames = stopFrames;
            _performancePosition = performancePosition;
            _moveSpeed = Mathf.Max(0.01f, moveSpeed);
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);
            transform.position = entryPosition;
            BeginPhase(PerformancePhase.Walking);
        }

        public void StartPerformance()
        {
            if (_phase != PerformancePhase.Standing)
            {
                return;
            }

            _stopRequested = false;
            BeginPhase(PerformancePhase.TakingOutGuitar);
        }

        public void StopPerformance()
        {
            if (_phase == PerformancePhase.Playing)
            {
                _stopRequested = true;
            }
        }

        private void Update()
        {
            if (_renderer == null)
            {
                return;
            }

            switch (_phase)
            {
                case PerformancePhase.Walking:
                    UpdateWalking();
                    break;

                case PerformancePhase.TakingOutGuitar:
                    if (AdvanceOneShot(_startFrames))
                    {
                        BeginPhase(PerformancePhase.Playing);
                    }
                    break;

                case PerformancePhase.Playing:
                    if (AdvanceLoop(_loopFrames) && _stopRequested)
                    {
                        BeginPhase(PerformancePhase.PuttingAwayGuitar);
                    }
                    break;

                case PerformancePhase.PuttingAwayGuitar:
                    if (AdvanceOneShot(_stopFrames))
                    {
                        BeginPhase(PerformancePhase.Standing);
                    }
                    break;

                case PerformancePhase.Standing:
                    ShowFrame(_stopFrames, _stopFrames == null ? 0 : _stopFrames.Length - 1);
                    break;
            }
        }

        private void UpdateWalking()
        {
            if (!_reachedPerformancePosition)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    _performancePosition,
                    _moveSpeed * Time.deltaTime);
                _reachedPerformancePosition =
                    (transform.position - _performancePosition).sqrMagnitude <= 0.0001f;
            }

            var loopWrapped = AdvanceLoop(_walkFrames);
            if (_reachedPerformancePosition && (loopWrapped || !HasFrames(_walkFrames)))
            {
                transform.position = _performancePosition;
                BeginPhase(PerformancePhase.TakingOutGuitar);
            }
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

        private bool AdvanceLoop(Sprite[] frames)
        {
            if (!HasFrames(frames))
            {
                return false;
            }

            _phaseElapsed += Time.deltaTime;
            var frameIndex = Mathf.FloorToInt(_phaseElapsed * _framesPerSecond) % frames.Length;
            var wrapped = _currentFrame >= 0 && frameIndex < _currentFrame;
            ShowFrame(frames, frameIndex);
            return wrapped;
        }

        private void BeginPhase(PerformancePhase phase)
        {
            _phase = phase;
            _phaseElapsed = 0f;
            _currentFrame = -1;
            var frames = FramesForPhase(phase);
            var initialFrame = phase == PerformancePhase.Standing && HasFrames(frames)
                ? frames.Length - 1
                : 0;
            ShowFrame(frames, initialFrame);
        }

        private Sprite[] FramesForPhase(PerformancePhase phase)
        {
            return phase switch
            {
                PerformancePhase.Walking => _walkFrames,
                PerformancePhase.TakingOutGuitar => _startFrames,
                PerformancePhase.Playing => _loopFrames,
                PerformancePhase.PuttingAwayGuitar => _stopFrames,
                PerformancePhase.Standing => _stopFrames,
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
