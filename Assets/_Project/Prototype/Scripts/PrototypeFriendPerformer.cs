using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class PrototypeFriendPerformer : MonoBehaviour
    {
        private enum PerformanceMode
        {
            ConversationLeft,
            ConversationRight,
            Goodbye,
            WalkingRight,
            WalkingBack,
            StandingRight,
            StandingBack
        }

        private SpriteRenderer _renderer;
        private Sprite _idleLeft;
        private Sprite _idleFront;
        private Sprite _idleRight;
        private Sprite _walkRight;
        private Sprite _idleBack;
        private Sprite _walkBack;
        private Transform _character;
        private Vector3 _baseLocalPosition;
        private PerformanceMode _mode;

        public void Initialize(
            SpriteRenderer renderer,
            Sprite idleLeft,
            Sprite idleFront,
            Sprite idleRight,
            Sprite walkRight,
            Sprite idleBack,
            Sprite walkBack)
        {
            _renderer = renderer;
            _idleLeft = idleLeft;
            _idleFront = idleFront;
            _idleRight = idleRight;
            _walkRight = walkRight;
            _idleBack = idleBack;
            _walkBack = walkBack;
            _character = renderer.transform;
            _baseLocalPosition = _character.localPosition;
            PlayConversation(false);
        }

        public void PlayConversation(bool faceRight)
        {
            _mode = faceRight
                ? PerformanceMode.ConversationRight
                : PerformanceMode.ConversationLeft;
        }

        public void ShowGoodbyeGesture()
        {
            _mode = PerformanceMode.Goodbye;
            _renderer.sprite = _idleFront;
        }

        public void PlayWalkingRight()
        {
            _mode = PerformanceMode.WalkingRight;
        }

        public void StandRight()
        {
            _mode = PerformanceMode.StandingRight;
            _renderer.sprite = _idleRight;
            _character.localPosition = _baseLocalPosition;
        }

        public void PlayWalkingBack()
        {
            _mode = PerformanceMode.WalkingBack;
        }

        public void StandBack()
        {
            _mode = PerformanceMode.StandingBack;
            _renderer.sprite = _idleBack;
            _character.localPosition = _baseLocalPosition;
        }

        private void Update()
        {
            if (_renderer == null)
            {
                return;
            }

            switch (_mode)
            {
                case PerformanceMode.ConversationLeft:
                case PerformanceMode.ConversationRight:
                {
                    var faceSprite = _mode == PerformanceMode.ConversationRight
                        ? _idleRight
                        : _idleLeft;
                    var gesture = Mathf.FloorToInt(Time.time * 1.4f) % 5 == 4;
                    _renderer.sprite = gesture ? _idleFront : faceSprite;
                    SetPixelBob(gesture ? 1f : 0f);
                    break;
                }
                case PerformanceMode.Goodbye:
                {
                    var waveBeat = Mathf.FloorToInt(Time.time * 8f) % 2;
                    _renderer.sprite = waveBeat == 0 ? _idleFront : _idleRight;
                    SetPixelBob(waveBeat);
                    break;
                }
                case PerformanceMode.WalkingRight:
                {
                    var step = Mathf.FloorToInt(Time.time * 7f) % 2;
                    _renderer.sprite = step == 0 ? _idleRight : _walkRight;
                    SetPixelBob(step);
                    break;
                }
                case PerformanceMode.WalkingBack:
                {
                    var step = Mathf.FloorToInt(Time.time * 7f) % 2;
                    _renderer.sprite = step == 0 ? _idleBack : _walkBack;
                    SetPixelBob(step);
                    break;
                }
                case PerformanceMode.StandingRight:
                    _renderer.sprite = _idleRight;
                    SetPixelBob(0f);
                    break;
                case PerformanceMode.StandingBack:
                    _renderer.sprite = _idleBack;
                    SetPixelBob(0f);
                    break;
            }
        }

        private void SetPixelBob(float pixels)
        {
            _character.localPosition = _baseLocalPosition + new Vector3(0f, pixels / 80f, 0f);
        }
    }
}
