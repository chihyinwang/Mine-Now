using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeTarget02TutorialPerformer : MonoBehaviour
    {
        private enum PerformancePhase
        {
            Waiting,
            Starting,
            Walking,
            Stopping,
            Greeting,
            Talking
        }

        private TargetRiskController _target;
        private Sprite[] _walkStartFrames;
        private Sprite[] _walkLoopFrames;
        private Sprite[] _walkStopFrames;
        private Sprite[] _greetingFrames;
        private Sprite[] _talkingFrames;
        private Vector3 _startPosition;
        private Vector3 _destination;
        private float _moveSpeed;
        private float _framesPerSecond;
        private float _phaseElapsed;
        private PerformancePhase _phase;

        public bool IsGreeting => _phase == PerformancePhase.Greeting;
        public bool IsGreetingHandRaised =>
            _phase == PerformancePhase.Greeting &&
            _phaseElapsed * _framesPerSecond >= 8f;
        public bool IsTalking => _phase == PerformancePhase.Talking;
        public string PhaseLabel => _phase.ToString();

        public void Initialize(
            TargetRiskController target,
            Sprite[] walkStartFrames,
            Sprite[] walkLoopFrames,
            Sprite[] walkStopFrames,
            Sprite[] greetingFrames,
            Sprite[] talkingFrames,
            Vector3 startPosition,
            Vector3 destination,
            float moveSpeed,
            float framesPerSecond)
        {
            _target = target;
            _walkStartFrames = walkStartFrames;
            _walkLoopFrames = walkLoopFrames;
            _walkStopFrames = walkStopFrames;
            _greetingFrames = greetingFrames;
            _talkingFrames = talkingFrames;
            _startPosition = startPosition;
            _destination = destination;
            _moveSpeed = Mathf.Max(0.01f, moveSpeed);
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);

            PrepareForTutorial();
        }

        public void PrepareForTutorial()
        {
            transform.position = _startPosition;
            BeginPhase(PerformancePhase.Waiting);
        }

        public void PlayTutorialEntrance()
        {
            if (_phase != PerformancePhase.Waiting)
            {
                PrepareForTutorial();
            }

            BeginPhase(PerformancePhase.Starting);
        }

        public void FinishAtDestination()
        {
            transform.position = _destination;
            BeginPhase(PerformancePhase.Talking);
        }

        public void PlayGreeting()
        {
            BeginPhase(PerformancePhase.Greeting);
        }

        private void Update()
        {
            if (_target == null)
            {
                return;
            }

            switch (_phase)
            {
                case PerformancePhase.Waiting:
                    ShowFrame(_walkStartFrames, 0);
                    break;

                case PerformancePhase.Starting:
                    if (MoveTowardsDestination())
                    {
                        BeginPhase(PerformancePhase.Stopping);
                    }
                    else if (AdvanceOneShot(_walkStartFrames))
                    {
                        BeginPhase(PerformancePhase.Walking);
                    }
                    break;

                case PerformancePhase.Walking:
                    if (MoveTowardsDestination())
                    {
                        BeginPhase(PerformancePhase.Stopping);
                    }
                    else
                    {
                        AdvanceLoop(_walkLoopFrames);
                    }
                    break;

                case PerformancePhase.Stopping:
                    transform.position = _destination;
                    if (AdvanceOneShot(_walkStopFrames))
                    {
                        BeginPhase(PerformancePhase.Greeting);
                    }
                    break;

                case PerformancePhase.Greeting:
                    if (AdvanceOneShot(_greetingFrames))
                    {
                        BeginPhase(PerformancePhase.Talking);
                    }
                    break;

                case PerformancePhase.Talking:
                    AdvanceLoop(_talkingFrames);
                    break;
            }
        }

        private bool MoveTowardsDestination()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _destination,
                _moveSpeed * Time.deltaTime);
            return (transform.position - _destination).sqrMagnitude <= 0.0001f;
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
            ShowFrame(FramesForPhase(phase), 0);
        }

        private Sprite[] FramesForPhase(PerformancePhase phase)
        {
            return phase switch
            {
                PerformancePhase.Waiting => _walkStartFrames,
                PerformancePhase.Starting => _walkStartFrames,
                PerformancePhase.Walking => _walkLoopFrames,
                PerformancePhase.Stopping => _walkStopFrames,
                PerformancePhase.Greeting => _greetingFrames,
                PerformancePhase.Talking => _talkingFrames,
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
            _target.SetPresentationSprite(frames[frameIndex], Rect.zero);
        }

        private static bool HasFrames(Sprite[] frames)
        {
            return frames != null && frames.Length > 0;
        }
    }
}
