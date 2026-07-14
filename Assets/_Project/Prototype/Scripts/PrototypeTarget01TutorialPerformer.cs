using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeTarget01TutorialPerformer : MonoBehaviour
    {
        private enum PhonePhase
        {
            PhoneDown,
            Raising,
            Watching,
            Lowering,
            DownWaiting
        }

        private TargetRiskController _target;
        private Sprite[] _phoneStartFrames;
        private Sprite[] _phoneLoopFrames;
        private Sprite[] _phoneStopFrames;
        private float _framesPerSecond;
        private float _downWaitDuration;
        private float _watchDuration;
        private float _phaseElapsed;
        private int _currentFrame = -1;
        private bool _automatic;
        private PhonePhase _phase;

        public bool IsWatchingPhone => _phase == PhonePhase.Watching;
        public bool IsPhoneDown => _phase == PhonePhase.PhoneDown || _phase == PhonePhase.DownWaiting;
        public string PhaseLabel => _phase.ToString();

        public void Initialize(
            TargetRiskController target,
            Sprite[] phoneStartFrames,
            Sprite[] phoneLoopFrames,
            Sprite[] phoneStopFrames,
            float framesPerSecond,
            float downWaitDuration = 2.2f,
            float watchDuration = 2.4f)
        {
            _target = target;
            _phoneStartFrames = phoneStartFrames;
            _phoneLoopFrames = phoneLoopFrames;
            _phoneStopFrames = phoneStopFrames;
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);
            _downWaitDuration = Mathf.Max(0.1f, downWaitDuration);
            _watchDuration = Mathf.Max(0.1f, watchDuration);
            ShowPhoneDownAlert();
        }

        public void ShowPhoneDownAlert()
        {
            _automatic = false;
            _target.SetRiskState(false, false, Vector2.down, true);
            BeginPhase(PhonePhase.PhoneDown);
        }

        public void RaisePhone()
        {
            _automatic = false;
            _target.SetRiskState(true, false, Vector2.down, true);
            BeginPhase(PhonePhase.Raising);
        }

        public void LowerPhone()
        {
            _automatic = false;
            BeginPhase(PhonePhase.Lowering);
        }

        public void StartAutomaticRoutine()
        {
            _automatic = true;
            _target.SetRiskState(false, false, Vector2.down, true);
            BeginPhase(PhonePhase.DownWaiting);
        }

        private void Update()
        {
            if (_target == null)
            {
                return;
            }

            switch (_phase)
            {
                case PhonePhase.PhoneDown:
                    EnsureRiskState(false, false);
                    ShowFrame(_phoneStopFrames, LastFrame(_phoneStopFrames));
                    break;

                case PhonePhase.Raising:
                    EnsureRiskState(true, false);
                    if (AdvanceOneShot(_phoneStartFrames))
                    {
                        _target.SetRiskState(true, true, Vector2.down);
                        BeginPhase(PhonePhase.Watching);
                    }
                    break;

                case PhonePhase.Watching:
                    EnsureRiskState(true, true);
                    AdvanceLoop(_phoneLoopFrames);
                    if (_automatic && _phaseElapsed >= _watchDuration)
                    {
                        BeginPhase(PhonePhase.Lowering);
                    }
                    break;

                case PhonePhase.Lowering:
                    EnsureRiskState(true, true);
                    if (AdvanceOneShot(_phoneStopFrames))
                    {
                        _target.SetRiskState(false, false, Vector2.down);
                        BeginPhase(_automatic ? PhonePhase.DownWaiting : PhonePhase.PhoneDown);
                    }
                    break;

                case PhonePhase.DownWaiting:
                    EnsureRiskState(false, false);
                    ShowFrame(_phoneStopFrames, LastFrame(_phoneStopFrames));
                    _phaseElapsed += Time.deltaTime;
                    if (_automatic && _phaseElapsed >= _downWaitDuration)
                    {
                        _target.SetRiskState(true, false, Vector2.down, true);
                        BeginPhase(PhonePhase.Raising);
                    }
                    break;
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

        private void BeginPhase(PhonePhase phase)
        {
            _phase = phase;
            _phaseElapsed = 0f;
            _currentFrame = -1;
            var frames = phase switch
            {
                PhonePhase.Raising => _phoneStartFrames,
                PhonePhase.Watching => _phoneLoopFrames,
                PhonePhase.Lowering => _phoneStopFrames,
                _ => _phoneStopFrames
            };
            ShowFrame(frames, phase == PhonePhase.PhoneDown || phase == PhonePhase.DownWaiting
                ? LastFrame(frames)
                : 0);
        }

        private void EnsureRiskState(bool phoneExposed, bool attentionNarrowed)
        {
            var snapshot = _target.Snapshot;
            if (snapshot.PhoneExposed == phoneExposed &&
                snapshot.AttentionNarrowed == attentionNarrowed)
            {
                return;
            }

            _target.SetRiskState(phoneExposed, attentionNarrowed, Vector2.down, true);
            _currentFrame = -1;
        }

        private void ShowFrame(Sprite[] frames, int frameIndex)
        {
            if (!HasFrames(frames))
            {
                return;
            }

            frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
            if (_currentFrame == frameIndex)
            {
                return;
            }

            _target.SetPresentationSprite(frames[frameIndex], Rect.zero);
            _currentFrame = frameIndex;
        }

        private static int LastFrame(Sprite[] frames)
        {
            return HasFrames(frames) ? frames.Length - 1 : 0;
        }

        private static bool HasFrames(Sprite[] frames)
        {
            return frames != null && frames.Length > 0;
        }
    }
}
