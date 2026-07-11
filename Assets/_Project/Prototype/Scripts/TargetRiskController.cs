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
        private Texture2D _phoneTexture;
        private Sprite _phoneSprite;
        private bool _hintsVisible;

        public RiskSnapshot Snapshot { get; private set; }

        public void Initialize(Sprite visibleSprite, Sprite emptySprite)
        {
            _visibleSprite = visibleSprite;
            _emptySprite = emptySprite;

            var character = new GameObject("Character");
            character.transform.SetParent(transform, false);
            _characterRenderer = character.AddComponent<SpriteRenderer>();
            _characterRenderer.sprite = visibleSprite;
            _characterRenderer.sortingOrder = 30;

            var collider = gameObject.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.78f, 1.45f);
            collider.offset = new Vector2(0f, 0.72f);

            CreateSelectionRing();
            CreatePhoneFlash();

            var awareness = new GameObject("Awareness Indicator");
            awareness.transform.SetParent(transform, false);
            awareness.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            _awarenessIndicator = awareness.AddComponent<AwarenessIndicator>();
            _awarenessIndicator.Initialize(1.08f);

            SetRiskState(true, true, Vector2.right, true);
            SetHintsVisible(false);
        }

        public void SetRiskState(
            bool phoneExposed,
            bool attentionNarrowed,
            Vector2 attentionDirection,
            bool immediate = false)
        {
            Snapshot = new RiskSnapshot(phoneExposed, attentionNarrowed, attentionDirection);

            if (_characterRenderer != null)
            {
                _characterRenderer.sprite = phoneExposed ? _visibleSprite : _emptySprite;
            }

            if (_awarenessIndicator != null)
            {
                _awarenessIndicator.SetState(attentionNarrowed, Snapshot.AttentionDirection, immediate);
            }

            UpdateHintVisibility();
        }

        public void SetHintsVisible(bool visible)
        {
            _hintsVisible = visible;
            UpdateHintVisibility();
        }

        private void Update()
        {
            if (_phoneFlashRenderer == null || !_phoneFlashRenderer.enabled)
            {
                return;
            }

            var pulse = (Mathf.Sin(Time.unscaledTime * 8f) + 1f) * 0.5f;
            _phoneFlashRenderer.color = Color.Lerp(
                new Color(1f, 0.12f, 0.58f, 0.28f),
                new Color(1f, 0.35f, 0.72f, 1f),
                pulse);
            _phoneFlashRenderer.transform.localScale = Vector3.one * Mathf.Lerp(0.9f, 1.12f, pulse);
        }

        private void UpdateHintVisibility()
        {
            if (_selectionRing != null)
            {
                _selectionRing.enabled = _hintsVisible;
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
            ringObject.transform.localPosition = new Vector3(0f, 0.08f, 0f);

            _selectionRing = ringObject.AddComponent<LineRenderer>();
            _selectionRing.useWorldSpace = false;
            _selectionRing.loop = true;
            _selectionRing.positionCount = 48;
            _selectionRing.widthMultiplier = 0.055f;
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
                points[i] = new Vector3(Mathf.Cos(angle) * 0.52f, Mathf.Sin(angle) * 0.19f, 0f);
            }

            _selectionRing.SetPositions(points);
        }

        private void CreatePhoneFlash()
        {
            _phoneTexture = new Texture2D(6, 10, TextureFormat.RGBA32, false)
            {
                name = "Prototype Phone Flash Texture",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color[60];
            for (var y = 0; y < 10; y++)
            {
                for (var x = 0; x < 6; x++)
                {
                    var edge = x == 0 || x == 5 || y == 0 || y == 9;
                    pixels[(y * 6) + x] = edge
                        ? new Color(1f, 0.1f, 0.55f, 1f)
                        : new Color(1f, 0.65f, 0.85f, 0.72f);
                }
            }

            _phoneTexture.SetPixels(pixels);
            _phoneTexture.Apply();
            _phoneSprite = Sprite.Create(
                _phoneTexture,
                new Rect(0f, 0f, 6f, 10f),
                new Vector2(0.5f, 0.5f),
                45f);
            _phoneSprite.name = "Prototype Phone Flash";

            var phone = new GameObject("Phone Exposed Flash");
            phone.transform.SetParent(transform, false);
            // The visible tote sprite carries the phone just behind the character's
            // left side. Keep the pulse on the object itself rather than beside it.
            phone.transform.localPosition = new Vector3(-0.28f, 0.78f, 0f);
            _phoneFlashRenderer = phone.AddComponent<SpriteRenderer>();
            _phoneFlashRenderer.sprite = _phoneSprite;
            _phoneFlashRenderer.sortingOrder = 40;
        }

        private static Shader FindUnlitShader()
        {
            return Shader.Find("Sprites/Default")
                   ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                   ?? Shader.Find("UI/Default");
        }

        private void OnDestroy()
        {
            if (_selectionMaterial != null)
            {
                Destroy(_selectionMaterial);
            }

            if (_phoneSprite != null)
            {
                Destroy(_phoneSprite);
            }

            if (_phoneTexture != null)
            {
                Destroy(_phoneTexture);
            }
        }
    }
}
