using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeFriendPerformer : MonoBehaviour
    {
        private enum PerformancePhase
        {
            Waiting,
            StandingWest,
            EnterStarting,
            EnterWalking,
            EnterStopping,
            GreetingWest,
            GreetingEast,
            TalkingEast,
            WalkingEast,
            WalkingWest,
            StandingEast
        }

        private const float WestAnchorOffset = 16f / 80f;

        private SpriteRenderer _renderer;
        private Sprite[] _walkStartFrames;
        private Sprite[] _walkLoopFrames;
        private Sprite[] _walkStopFrames;
        private Sprite[] _greetingWestFrames;
        private Sprite[] _talkingEastFrames;
        private Transform _character;
        private Vector3 _baseLocalPosition;
        private Vector3 _entryStartPosition;
        private Vector3 _conversationPosition;
        private float _moveSpeed;
        private float _framesPerSecond;
        private float _phaseElapsed;
        private PerformancePhase _phase;

        public string PhaseLabel => _phase.ToString();
        public bool IsGreetingHandRaised =>
            (_phase == PerformancePhase.GreetingWest ||
             _phase == PerformancePhase.GreetingEast) &&
            _phaseElapsed * _framesPerSecond >= 8f;

        public void Initialize(
            SpriteRenderer renderer,
            Sprite[] walkStartFrames,
            Sprite[] walkLoopFrames,
            Sprite[] walkStopFrames,
            Sprite[] greetingWestFrames,
            Sprite[] talkingEastFrames,
            Vector3 entryStartPosition,
            Vector3 conversationPosition,
            float moveSpeed,
            float framesPerSecond)
        {
            _renderer = renderer;
            _walkStartFrames = walkStartFrames;
            _walkLoopFrames = walkLoopFrames;
            _walkStopFrames = walkStopFrames;
            _greetingWestFrames = greetingWestFrames;
            _talkingEastFrames = talkingEastFrames;
            _character = renderer.transform;
            _baseLocalPosition = _character.localPosition;
            _entryStartPosition = entryStartPosition;
            _conversationPosition = conversationPosition;
            _moveSpeed = Mathf.Max(0.01f, moveSpeed);
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);

            FinishAtDestination();
        }

        public void PrepareForTutorial()
        {
            transform.position = _entryStartPosition;
            BeginPhase(PerformancePhase.Waiting);
        }

        public void PlayTutorialEntrance()
        {
            if (_phase != PerformancePhase.Waiting)
            {
                PrepareForTutorial();
            }

            BeginPhase(PerformancePhase.EnterStarting);
        }

        public void FinishAtDestination()
        {
            transform.position = _conversationPosition;
            BeginPhase(PerformancePhase.StandingEast);
        }

        public void PlayGreetingWest()
        {
            BeginPhase(PerformancePhase.GreetingWest);
        }

        public void PlayGreetingEast()
        {
            BeginPhase(PerformancePhase.GreetingEast);
        }

        public void PlayConversation(bool faceRight)
        {
            BeginPhase(faceRight
                ? PerformancePhase.TalkingEast
                : PerformancePhase.StandingWest);
        }

        public void ShowGoodbyeGesture(bool faceRight)
        {
            BeginPhase(faceRight
                ? PerformancePhase.GreetingEast
                : PerformancePhase.GreetingWest);
        }

        public void PlayWalkingRight()
        {
            BeginPhase(PerformancePhase.WalkingEast);
        }

        public void PlayWalkingLeft()
        {
            BeginPhase(PerformancePhase.WalkingWest);
        }

        public void StandLeft()
        {
            BeginPhase(PerformancePhase.StandingWest);
        }

        public void StandRight()
        {
            BeginPhase(PerformancePhase.StandingEast);
        }

        public void PlayWalkingBack()
        {
            // Target 03 currently has one approved walking direction. Keep the
            // supplied east clip during the short diagonal departure segment.
            BeginPhase(PerformancePhase.WalkingEast);
        }

        public void StandBack()
        {
            BeginPhase(PerformancePhase.StandingEast);
        }

        private void Update()
        {
            if (_renderer == null)
            {
                return;
            }

            switch (_phase)
            {
                case PerformancePhase.Waiting:
                    ShowFrame(_walkStartFrames, 0, false);
                    break;

                case PerformancePhase.StandingWest:
                    ShowFrame(_greetingWestFrames, 0, true);
                    break;

                case PerformancePhase.EnterStarting:
                    if (MoveTowardsConversationPosition())
                    {
                        BeginPhase(PerformancePhase.EnterStopping);
                    }
                    else if (AdvanceOneShot(_walkStartFrames, false))
                    {
                        BeginPhase(PerformancePhase.EnterWalking);
                    }
                    break;

                case PerformancePhase.EnterWalking:
                    if (MoveTowardsConversationPosition())
                    {
                        BeginPhase(PerformancePhase.EnterStopping);
                    }
                    else
                    {
                        AdvanceLoop(_walkLoopFrames, false);
                    }
                    break;

                case PerformancePhase.EnterStopping:
                    transform.position = _conversationPosition;
                    if (AdvanceOneShot(_walkStopFrames, false))
                    {
                        BeginPhase(PerformancePhase.StandingEast);
                    }
                    break;

                case PerformancePhase.GreetingWest:
                    if (AdvanceOneShot(_greetingWestFrames, true))
                    {
                        BeginPhase(PerformancePhase.StandingWest);
                    }
                    break;

                case PerformancePhase.GreetingEast:
                    if (AdvanceOneShot(_greetingWestFrames, false, true))
                    {
                        BeginPhase(PerformancePhase.TalkingEast);
                    }
                    break;

                case PerformancePhase.TalkingEast:
                    AdvanceLoop(_talkingEastFrames, false);
                    break;

                case PerformancePhase.WalkingEast:
                    AdvanceLoop(_walkLoopFrames, false);
                    break;

                case PerformancePhase.WalkingWest:
                    AdvanceLoop(_walkLoopFrames, false, true);
                    break;

                case PerformancePhase.StandingEast:
                    ShowFrame(_talkingEastFrames, 0, false);
                    break;
            }
        }

        private bool MoveTowardsConversationPosition()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _conversationPosition,
                _moveSpeed * Time.deltaTime);
            return (transform.position - _conversationPosition).sqrMagnitude <= 0.0001f;
        }

        private bool AdvanceOneShot(
            Sprite[] frames,
            bool useWestAnchor,
            bool flipX = false)
        {
            if (!HasFrames(frames))
            {
                return true;
            }

            _phaseElapsed += Time.deltaTime;
            var frameIndex = Mathf.Min(
                Mathf.FloorToInt(_phaseElapsed * _framesPerSecond),
                frames.Length - 1);
            ShowFrame(frames, frameIndex, useWestAnchor, flipX);
            return _phaseElapsed >= frames.Length / _framesPerSecond;
        }

        private void AdvanceLoop(
            Sprite[] frames,
            bool useWestAnchor,
            bool flipX = false)
        {
            if (!HasFrames(frames))
            {
                return;
            }

            _phaseElapsed += Time.deltaTime;
            var frameIndex = Mathf.FloorToInt(_phaseElapsed * _framesPerSecond) % frames.Length;
            ShowFrame(frames, frameIndex, useWestAnchor, flipX);
        }

        private void BeginPhase(PerformancePhase phase)
        {
            _phase = phase;
            _phaseElapsed = 0f;
            ShowFrame(
                FramesForPhase(phase),
                0,
                UsesWestAnchor(phase),
                phase == PerformancePhase.GreetingEast ||
                phase == PerformancePhase.WalkingWest);
        }

        private Sprite[] FramesForPhase(PerformancePhase phase)
        {
            return phase switch
            {
                PerformancePhase.Waiting => _walkStartFrames,
                PerformancePhase.StandingWest => _greetingWestFrames,
                PerformancePhase.EnterStarting => _walkStartFrames,
                PerformancePhase.EnterWalking => _walkLoopFrames,
                PerformancePhase.EnterStopping => _walkStopFrames,
                PerformancePhase.GreetingWest => _greetingWestFrames,
                PerformancePhase.GreetingEast => _greetingWestFrames,
                PerformancePhase.TalkingEast => _talkingEastFrames,
                PerformancePhase.WalkingEast => _walkLoopFrames,
                PerformancePhase.WalkingWest => _walkLoopFrames,
                PerformancePhase.StandingEast => _talkingEastFrames,
                _ => null
            };
        }

        private static bool UsesWestAnchor(PerformancePhase phase)
        {
            return phase == PerformancePhase.StandingWest ||
                   phase == PerformancePhase.GreetingWest;
        }

        private void ShowFrame(
            Sprite[] frames,
            int frameIndex,
            bool useWestAnchor,
            bool flipX = false)
        {
            if (!HasFrames(frames))
            {
                return;
            }

            frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
            _renderer.sprite = frames[frameIndex];
            _renderer.flipX = flipX;
            var anchorOffset = useWestAnchor
                ? Vector3.right * WestAnchorOffset
                : flipX
                    ? Vector3.left * WestAnchorOffset
                    : Vector3.zero;
            _character.localPosition = _baseLocalPosition + anchorOffset;
        }

        private static bool HasFrames(Sprite[] frames)
        {
            return frames != null && frames.Length > 0;
        }
    }
}
