using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    public sealed class TargetRiskController : MonoBehaviour
    {
        private Sprite _visibleSprite;
        private Sprite _emptySprite;
        private SpriteRenderer _characterRenderer;
        private SpriteRenderer _phoneFlashRenderer;
        private AwarenessIndicator _awarenessIndicator;
        private LineRenderer _selectionRing;
        private Material _selectionMaterial;
        private Sprite _phoneSprite;
        private Rect _basePhoneRect;
        private Sprite _attentionMiddleSprite;
        private Sprite _attentionAlertSprite;
        private Rect _attentionMiddlePhoneRect;
        private Rect _attentionAlertPhoneRect;
        private Coroutine _attentionPoseRoutine;
        private Vector3 _characterBaseLocalPosition;
        private float _idlePhase;
        private bool _hintsVisible;
        private bool _tutorialMarked;

        public RiskSnapshot Snapshot { get; private set; }
        public bool IsFullyAlert => _awarenessIndicator != null && _awarenessIndicator.IsFullyAlert;
        public float AlertProgress => _awarenessIndicator != null
            ? _awarenessIndicator.AlertProgress
            : 0f;
        public bool HintsVisible => _hintsVisible;

        public void Initialize(Sprite visibleSprite, Sprite emptySprite)
        {
            Initialize(visibleSprite, emptySprite, new Rect(59f, 68f, 17f, 21f));
        }

        public void Initialize(Sprite visibleSprite, Sprite emptySprite, Rect phoneRect)
        {
            _visibleSprite = visibleSprite;
            _emptySprite = emptySprite;
            _basePhoneRect = phoneRect;
            _idlePhase = Mathf.Abs(GetInstanceID() % 97) * 0.19f;

            var character = new GameObject("Character");
            character.transform.SetParent(transform, false);
            _characterRenderer = character.AddComponent<SpriteRenderer>();
            _characterRenderer.sprite = visibleSprite;
            _characterRenderer.sortingOrder = 30;
            _characterBaseLocalPosition = character.transform.localPosition;

            var collider = gameObject.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.78f, 1.45f);
            collider.offset = new Vector2(0f, 0.72f);

            CreateSelectionRing();
            if (phoneRect.width > 0f && phoneRect.height > 0f)
            {
                CreatePhoneFlash(phoneRect);
            }

            var awareness = new GameObject("Awareness Indicator");
            awareness.transform.SetParent(transform, false);
            awareness.transform.localPosition = Vector3.zero;
            _awarenessIndicator = awareness.AddComponent<AwarenessIndicator>();
            _awarenessIndicator.Initialize(1.08f);

            SetRiskState(true, true, Vector2.right, true);
            SetHintsVisible(false);
        }

        public void ConfigureAttentionReturnPoses(
            Sprite middleSprite,
            Rect middlePhoneRect,
            Sprite alertSprite,
            Rect alertPhoneRect)
        {
            _attentionMiddleSprite = middleSprite;
            _attentionMiddlePhoneRect = middlePhoneRect;
            _attentionAlertSprite = alertSprite;
            _attentionAlertPhoneRect = alertPhoneRect;
        }

        public void SetRiskState(
            bool phoneExposed,
            bool attentionNarrowed,
            Vector2 attentionDirection,
            bool immediate = false)
        {
            Snapshot = new RiskSnapshot(phoneExposed, attentionNarrowed, attentionDirection);
            StopAttentionPose();
            ResetPresentation();

            if (_awarenessIndicator != null)
            {
                _awarenessIndicator.SetState(attentionNarrowed, Snapshot.AttentionDirection, immediate);
            }

            if (!attentionNarrowed && !immediate && phoneExposed && _attentionMiddleSprite != null)
            {
                _attentionPoseRoutine = StartCoroutine(PlayAttentionReturnPoses());
            }

            UpdateHintVisibility();
        }

        public void SetHintsVisible(bool visible)
        {
            _hintsVisible = visible;
            UpdateHintVisibility();
        }

        public void SetTutorialMarked(bool marked)
        {
            _tutorialMarked = marked;
            UpdateHintVisibility();
        }

        public void SetPresentationSprite(Sprite sprite, Rect phoneRect, bool flipX = false)
        {
            if (_characterRenderer == null || sprite == null)
            {
                return;
            }

            _characterRenderer.sprite = sprite;
            _characterRenderer.flipX = flipX;
            if (_phoneFlashRenderer != null && phoneRect.width > 0f && phoneRect.height > 0f)
            {
                ConfigurePhoneFlash(sprite, phoneRect);
            }
        }

        public void ResetPresentation()
        {
            if (_characterRenderer == null)
            {
                return;
            }

            var sprite = Snapshot.PhoneExposed ? _visibleSprite : _emptySprite;
            _characterRenderer.sprite = sprite;
            _characterRenderer.flipX = false;
            if (_phoneFlashRenderer != null && Snapshot.PhoneExposed)
            {
                ConfigurePhoneFlash(_visibleSprite, _basePhoneRect);
            }
        }

        private void Update()
        {
            if (_characterRenderer != null)
            {
                var speed = Snapshot.AttentionNarrowed ? 2.2f : 1.25f;
                var pixelBob = Mathf.Sin((Time.time + _idlePhase) * speed) > 0.72f ? 0.0125f : 0f;
                _characterRenderer.transform.localPosition =
                    _characterBaseLocalPosition + new Vector3(0f, pixelBob, 0f);
            }

            if (_phoneFlashRenderer == null || !_phoneFlashRenderer.enabled)
            {
                return;
            }

            var pulse = (Mathf.Sin(Time.unscaledTime * 8f) + 1f) * 0.5f;
            _phoneFlashRenderer.color = Color.Lerp(
                new Color(1f, 0.28f, 0.62f, 0.3f),
                new Color(1f, 0.08f, 0.5f, 1f),
                pulse);
        }

        private void UpdateHintVisibility()
        {
            if (_selectionRing != null)
            {
                _selectionRing.enabled = _hintsVisible || _tutorialMarked;
            }

            if (_awarenessIndicator != null)
            {
                _awarenessIndicator.SetVisible(_hintsVisible);
            }

            if (_phoneFlashRenderer != null)
            {
                _phoneFlashRenderer.enabled = _hintsVisible && Snapshot.PhoneExposed;
            }
        }

        private void CreateSelectionRing()
        {
            var ringObject = new GameObject("Selection Ring");
            ringObject.transform.SetParent(transform, false);
            ringObject.transform.localPosition = Vector3.zero;

            _selectionRing = ringObject.AddComponent<LineRenderer>();
            _selectionRing.useWorldSpace = false;
            _selectionRing.loop = true;
            _selectionRing.positionCount = 48;
            _selectionRing.widthMultiplier = 0.04f;
            _selectionRing.numCornerVertices = 2;
            _selectionMaterial = new Material(FindUnlitShader())
            {
                name = "Prototype Selection Ring",
                color = new Color(0.25f, 0.9f, 1f, 0.95f)
            };
            _selectionRing.sharedMaterial = _selectionMaterial;
            _selectionRing.startColor = _selectionMaterial.color;
            _selectionRing.endColor = _selectionMaterial.color;
            _selectionRing.sortingOrder = 12;

            var points = new Vector3[48];
            for (var i = 0; i < points.Length; i++)
            {
                var angle = i / (float)points.Length * Mathf.PI * 2f;
                points[i] = new Vector3(Mathf.Cos(angle) * 0.4f, Mathf.Sin(angle) * 0.13f, 0f);
            }

            _selectionRing.SetPositions(points);
        }

        private void CreatePhoneFlash(Rect phoneRect)
        {
            var phone = new GameObject("Phone Exposed Flash");
            phone.transform.SetParent(_characterRenderer.transform, false);
            _phoneFlashRenderer = phone.AddComponent<SpriteRenderer>();
            _phoneFlashRenderer.color = new Color(1f, 0.08f, 0.5f, 1f);
            _phoneFlashRenderer.sortingOrder = 40;
            ConfigurePhoneFlash(_visibleSprite, phoneRect);
        }

        private void ConfigurePhoneFlash(Sprite sourceSprite, Rect phoneRect)
        {
            if (_phoneFlashRenderer == null || sourceSprite == null)
            {
                return;
            }

            if (_phoneSprite != null)
            {
                Destroy(_phoneSprite);
            }

            _phoneSprite = Sprite.Create(
                sourceSprite.texture,
                phoneRect,
                new Vector2(0.5f, 0.5f),
                sourceSprite.pixelsPerUnit);
            _phoneSprite.name = "Prototype Phone Flash";
            _phoneFlashRenderer.sprite = _phoneSprite;

            var phoneCenterInSprite = phoneRect.center - sourceSprite.rect.position;
            var localPhonePosition = (phoneCenterInSprite - sourceSprite.pivot) /
                                     sourceSprite.pixelsPerUnit;
            _phoneFlashRenderer.transform.localPosition = new Vector3(
                localPhonePosition.x,
                localPhonePosition.y,
                0f);
        }

        private IEnumerator PlayAttentionReturnPoses()
        {
            // The body turns before the UI reaches 360°, so the player can read
            // attention returning from the character rather than only the circle.
            yield return new WaitForSeconds(0.35f);
            SetPresentationSprite(_attentionMiddleSprite, _attentionMiddlePhoneRect);
            yield return new WaitForSeconds(0.85f);
            SetPresentationSprite(_attentionAlertSprite, _attentionAlertPhoneRect);
            _attentionPoseRoutine = null;
        }

        private void StopAttentionPose()
        {
            if (_attentionPoseRoutine == null)
            {
                return;
            }

            StopCoroutine(_attentionPoseRoutine);
            _attentionPoseRoutine = null;
        }

        private static Shader FindUnlitShader()
        {
            return Shader.Find("Sprites/Default")
                   ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                   ?? Shader.Find("UI/Default");
        }

        private void OnDestroy()
        {
            StopAttentionPose();
            if (_selectionMaterial != null)
            {
                Destroy(_selectionMaterial);
            }

            if (_phoneSprite != null)
            {
                Destroy(_phoneSprite);
            }
        }
    }
}
