using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeAmbientWalker : MonoBehaviour
    {
        private enum AnimationPhase
        {
            Starting,
            Looping,
            Stopping,
            Waiting
        }

        private TargetRiskController _target;
        private Sprite[] _forwardFrames;
        private Sprite[] _backwardFrames;
        private Sprite[] _startFrames;
        private Sprite[] _loopFrames;
        private Sprite[] _stopFrames;
        private Vector3 _pointA;
        private Vector3 _pointB;
        private Vector3 _destination;
        private float _speed;
        private float _phase;
        private float _framesPerSecond = 7f;
        private float _waitRemaining;
        private bool _flipForward;
        private bool _flipBackward;
        private bool _movingForward = true;
        private bool _wasPaused;
        private bool _usesPhasedAnimation;
        private AnimationPhase _animationPhase;
        private float _animationElapsed;

        public void Initialize(
            TargetRiskController target,
            Sprite idleForward,
            Sprite stepForward,
            Sprite idleBackward,
            Sprite stepBackward,
            Vector3 pointA,
            Vector3 pointB,
            float speed,
            float phase)
        {
            _target = target;
            _forwardFrames = new[] { idleForward, stepForward };
            _backwardFrames = new[] { idleBackward, stepBackward };
            _pointA = pointA;
            _pointB = pointB;
            _destination = pointB;
            _speed = speed;
            _phase = phase;
            transform.position = Vector3.Lerp(pointA, pointB, Mathf.Repeat(phase, 1f));
        }

        public void InitializePhasedSequence(
            TargetRiskController target,
            Sprite[] startFrames,
            Sprite[] loopFrames,
            Sprite[] stopFrames,
            bool flipForward,
            bool flipBackward,
            Vector3 pointA,
            Vector3 pointB,
            float speed,
            float phase,
            float framesPerSecond)
        {
            _target = target;
            _startFrames = startFrames;
            _loopFrames = loopFrames;
            _stopFrames = stopFrames;
            _flipForward = flipForward;
            _flipBackward = flipBackward;
            _pointA = pointA;
            _pointB = pointB;
            _destination = pointB;
            _speed = speed;
            _phase = phase;
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);
            _usesPhasedAnimation = true;
            _animationPhase = AnimationPhase.Looping;
            _animationElapsed = Mathf.Repeat(phase, 1f) * loopFrames.Length / _framesPerSecond;
            transform.position = Vector3.Lerp(pointA, pointB, Mathf.Repeat(phase, 1f));
            ShowCurrentAnimationFrame();
        }

        private void Update()
        {
            if (_target == null)
            {
                return;
            }

            if (_target.HintsVisible)
            {
                if (!_wasPaused)
                {
                    ShowRestFrame();
                    _wasPaused = true;
                }
                return;
            }

            if (_wasPaused && _usesPhasedAnimation)
            {
                BeginPhase(AnimationPhase.Starting);
            }

            _wasPaused = false;
            if (_usesPhasedAnimation)
            {
                UpdatePhasedAnimation();
                return;
            }

            if (_waitRemaining > 0f)
            {
                _waitRemaining -= Time.deltaTime;
                ShowIdleFrame();
                return;
            }

            var frames = CurrentFrames();
            var frameIndex = Mathf.FloorToInt((Time.time + _phase) * _framesPerSecond) % frames.Length;
            _target.SetPresentationSprite(frames[frameIndex], Rect.zero, CurrentFlipX());
            transform.position = Vector3.MoveTowards(
                transform.position,
                _destination,
                _speed * Time.deltaTime);

            if ((transform.position - _destination).sqrMagnitude > 0.0001f)
            {
                return;
            }

            _movingForward = !_movingForward;
            _destination = _movingForward ? _pointB : _pointA;
            _waitRemaining = 0.7f + Mathf.Repeat(_phase, 0.8f);
            ShowIdleFrame();
        }

        private void UpdatePhasedAnimation()
        {
            switch (_animationPhase)
            {
                case AnimationPhase.Waiting:
                    _waitRemaining -= Time.deltaTime;
                    ShowRestFrame();
                    if (_waitRemaining <= 0f)
                    {
                        BeginPhase(AnimationPhase.Starting);
                    }
                    return;

                case AnimationPhase.Starting:
                    MoveTowardsDestination();
                    AdvanceOneShot(_startFrames, AnimationPhase.Looping);
                    break;

                case AnimationPhase.Looping:
                    MoveTowardsDestination();
                    _animationElapsed += Time.deltaTime;
                    ShowCurrentAnimationFrame();
                    break;

                case AnimationPhase.Stopping:
                    AdvanceOneShot(_stopFrames, AnimationPhase.Waiting);
                    break;
            }

            if (_animationPhase != AnimationPhase.Stopping &&
                _animationPhase != AnimationPhase.Waiting &&
                (transform.position - _destination).sqrMagnitude <= 0.0001f)
            {
                BeginPhase(AnimationPhase.Stopping);
            }
        }

        private void MoveTowardsDestination()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _destination,
                _speed * Time.deltaTime);
        }

        private void AdvanceOneShot(Sprite[] frames, AnimationPhase nextPhase)
        {
            _animationElapsed += Time.deltaTime;
            ShowCurrentAnimationFrame();
            if (_animationElapsed < frames.Length / _framesPerSecond)
            {
                return;
            }

            if (nextPhase == AnimationPhase.Waiting)
            {
                _movingForward = !_movingForward;
                _destination = _movingForward ? _pointB : _pointA;
                _waitRemaining = 0.7f + Mathf.Repeat(_phase, 0.8f);
            }

            BeginPhase(nextPhase);
        }

        private void BeginPhase(AnimationPhase phase)
        {
            _animationPhase = phase;
            _animationElapsed = 0f;
            ShowCurrentAnimationFrame();
        }

        private void ShowCurrentAnimationFrame()
        {
            var frames = FramesForPhase();
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            var rawFrame = Mathf.FloorToInt(_animationElapsed * _framesPerSecond);
            var frameIndex = _animationPhase == AnimationPhase.Looping
                ? rawFrame % frames.Length
                : Mathf.Min(rawFrame, frames.Length - 1);
            _target.SetPresentationSprite(frames[frameIndex], Rect.zero, CurrentFlipX());
        }

        private Sprite[] FramesForPhase()
        {
            return _animationPhase switch
            {
                AnimationPhase.Starting => _startFrames,
                AnimationPhase.Looping => _loopFrames,
                AnimationPhase.Stopping => _stopFrames,
                AnimationPhase.Waiting => _stopFrames,
                _ => _loopFrames
            };
        }

        private Sprite[] CurrentFrames()
        {
            return _movingForward ? _forwardFrames : _backwardFrames;
        }

        private bool CurrentFlipX()
        {
            return _movingForward ? _flipForward : _flipBackward;
        }

        private void ShowIdleFrame()
        {
            var frames = CurrentFrames();
            _target.SetPresentationSprite(frames[0], Rect.zero, CurrentFlipX());
        }

        private void ShowRestFrame()
        {
            if (_usesPhasedAnimation && _stopFrames != null && _stopFrames.Length > 0)
            {
                _target.SetPresentationSprite(
                    _stopFrames[_stopFrames.Length - 1],
                    Rect.zero,
                    CurrentFlipX());
                return;
            }

            ShowIdleFrame();
        }
    }
}
