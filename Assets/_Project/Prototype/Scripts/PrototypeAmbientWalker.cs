using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeAmbientWalker : MonoBehaviour
    {
        private TargetRiskController _target;
        private Sprite _idleForward;
        private Sprite _stepForward;
        private Sprite _idleBackward;
        private Sprite _stepBackward;
        private Vector3 _pointA;
        private Vector3 _pointB;
        private Vector3 _destination;
        private float _speed;
        private float _phase;
        private float _waitRemaining;
        private bool _movingForward = true;
        private bool _wasPaused;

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
            _idleForward = idleForward;
            _stepForward = stepForward;
            _idleBackward = idleBackward;
            _stepBackward = stepBackward;
            _pointA = pointA;
            _pointB = pointB;
            _destination = pointB;
            _speed = speed;
            _phase = phase;
            transform.position = Vector3.Lerp(pointA, pointB, Mathf.Repeat(phase, 1f));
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
                    _target.SetPresentationSprite(CurrentIdleSprite(), Rect.zero);
                    _wasPaused = true;
                }
                return;
            }

            _wasPaused = false;
            if (_waitRemaining > 0f)
            {
                _waitRemaining -= Time.deltaTime;
                _target.SetPresentationSprite(CurrentIdleSprite(), Rect.zero);
                return;
            }

            var stepFrame = Mathf.FloorToInt((Time.time + _phase) * 7f) % 2 == 0;
            _target.SetPresentationSprite(
                stepFrame ? CurrentIdleSprite() : CurrentStepSprite(),
                Rect.zero);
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
            _target.SetPresentationSprite(CurrentIdleSprite(), Rect.zero);
        }

        private Sprite CurrentIdleSprite()
        {
            return _movingForward ? _idleForward : _idleBackward;
        }

        private Sprite CurrentStepSprite()
        {
            return _movingForward ? _stepForward : _stepBackward;
        }
    }
}
