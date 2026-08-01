using System.Collections.Generic;
using UnityEngine;

namespace MineNow.Prototype
{
    internal static class TutorialGeometryFactory
    {
        private static Mesh _quadMesh;
        private static Mesh _discMesh;

        public static GameObject Quad(
            string name,
            Transform parent,
            Vector3 localPosition,
            Vector2 size,
            Color color,
            int sortingOrder)
        {
            return Shape(name, parent, QuadMesh(), localPosition, size, color, sortingOrder);
        }

        public static GameObject Disc(
            string name,
            Transform parent,
            Vector3 localPosition,
            float radius,
            Color color,
            int sortingOrder)
        {
            return Shape(
                name,
                parent,
                DiscMesh(),
                localPosition,
                new Vector2(radius, radius),
                color,
                sortingOrder);
        }

        public static LineRenderer Line(
            string name,
            Transform parent,
            IReadOnlyList<Vector3> points,
            Color color,
            float width,
            int sortingOrder,
            bool loop)
        {
            var lineObject = new GameObject(name);
            lineObject.transform.SetParent(parent, false);
            var line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = loop;
            line.positionCount = points.Count;
            for (var index = 0; index < points.Count; index++)
            {
                line.SetPosition(index, points[index]);
            }

            line.widthMultiplier = width;
            line.numCornerVertices = 2;
            line.numCapVertices = 2;
            line.sharedMaterial = Material(color);
            line.startColor = color;
            line.endColor = color;
            line.sortingOrder = sortingOrder;
            return line;
        }

        public static TextMesh Label(
            string name,
            Transform parent,
            Vector3 localPosition,
            string value,
            Color color,
            float characterSize,
            int sortingOrder)
        {
            var labelObject = new GameObject(name);
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = localPosition;
            var label = labelObject.AddComponent<TextMesh>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 40;
            label.characterSize = characterSize;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.text = value;
            label.color = color;
            label.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
            return label;
        }

        private static GameObject Shape(
            string name,
            Transform parent,
            Mesh mesh,
            Vector3 localPosition,
            Vector2 size,
            Color color,
            int sortingOrder)
        {
            var shape = new GameObject(name);
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = localPosition;
            shape.transform.localScale = new Vector3(size.x, size.y, 1f);
            var filter = shape.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            var renderer = shape.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Material(color);
            renderer.sortingOrder = sortingOrder;
            return shape;
        }

        private static Material Material(Color color)
        {
            var shader = Shader.Find("Sprites/Default")
                         ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                         ?? Shader.Find("UI/Default");
            return new Material(shader) { color = color };
        }

        private static Mesh QuadMesh()
        {
            if (_quadMesh != null)
            {
                return _quadMesh;
            }

            _quadMesh = new Mesh { name = "Tutorial Geometry Quad" };
            _quadMesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f),
                new Vector3(0.5f, -0.5f),
                new Vector3(0.5f, 0.5f),
                new Vector3(-0.5f, 0.5f)
            };
            _quadMesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            _quadMesh.RecalculateBounds();
            return _quadMesh;
        }

        private static Mesh DiscMesh()
        {
            if (_discMesh != null)
            {
                return _discMesh;
            }

            const int segments = 32;
            var vertices = new Vector3[segments + 1];
            var triangles = new int[segments * 3];
            vertices[0] = Vector3.zero;
            for (var index = 0; index < segments; index++)
            {
                var angle = index / (float)segments * Mathf.PI * 2f;
                vertices[index + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
                triangles[index * 3] = 0;
                triangles[index * 3 + 1] = index + 1;
                triangles[index * 3 + 2] = index == segments - 1 ? 1 : index + 2;
            }

            _discMesh = new Mesh { name = "Tutorial Geometry Disc" };
            _discMesh.vertices = vertices;
            _discMesh.triangles = triangles;
            _discMesh.RecalculateBounds();
            return _discMesh;
        }
    }

    public sealed class TutorialGeometryPerson : MonoBehaviour
    {
        private static readonly Color NeutralPhoneColor =
            new(0.43f, 0.47f, 0.5f, 1f);
        private static readonly Color FocusedPhoneColor =
            new(1f, 0.08f, 0.52f, 1f);

        private Transform _facePointer;
        private GameObject _bodyVisual;
        private GameObject _headVisual;
        private Transform _waveArm;
        private Transform _reachArm;
        private GameObject _phone;
        private GameObject _carriedPhone;
        private MeshRenderer _phoneRenderer;
        private MeshRenderer _carriedPhoneRenderer;
        private GameObject _phoneSpriteVisual;
        private SpriteRenderer _phoneSpriteRenderer;
        private SpriteRenderer _phoneHighlightRenderer;
        private Vector3[] _phoneSpriteFrameSockets;
        private bool _phoneHighlightFlashing;
        private GameObject _angerMark;
        private LineRenderer _selectionRing;
        private AwarenessIndicator _awareness;
        private TextMesh _actionLabel;
        private Vector2 _facing = Vector2.down;
        private Vector2 _targetFacing = Vector2.down;
        private Vector2 _lookBaseDirection = Vector2.left;
        private bool _lookOscillating;
        private bool _talking;
        private bool _greeting;
        private bool _reaching;
        private bool _angry;
        private bool _attentionNarrowed;
        private bool _phoneExposed;
        private bool _phoneAttachmentVisible = true;
        private bool _phoneInHand;
        private bool _geometryPhoneVisualsVisible = true;
        private bool _worldLabelsVisible = true;
        private bool _actionLabelsVisible = true;
        private GameObject _spriteVisual;
        private SpriteRenderer _spriteRenderer;
        private Sprite[] _spriteFrames;
        private bool _spriteAnimationPlaying;
        private bool _spriteAnimationLoop = true;
        private float _spriteFramesPerSecond;
        private float _spriteFrameElapsed;
        private int _spriteFrameIndex;
        private float _spriteTargetHeight;
        private TextMesh _roleLabel;

        public bool IsFullyAlert => _awareness != null && _awareness.IsFullyAlert;
        public bool IsFullyNarrowed => _awareness != null && _awareness.IsFullyNarrowed;
        public float AlertProgress => _awareness != null ? _awareness.AlertProgress : 0f;
        public bool IsAngry => _angry;
        public bool IsAttentionNarrowed => _attentionNarrowed;
        public bool HasExposedPhone => _phoneExposed;
        public bool HasPhoneInHand => _phoneInHand;

        public void Initialize(
            string roleLabel,
            Color bodyColor,
            bool showAwareness,
            bool selectable)
        {
            _bodyVisual = TutorialGeometryFactory.Quad(
                "Body",
                transform,
                new Vector3(0f, 0.46f),
                new Vector2(0.58f, 0.86f),
                bodyColor,
                30);
            _headVisual = TutorialGeometryFactory.Disc(
                "Head",
                transform,
                new Vector3(0f, 1.12f),
                0.27f,
                Color.Lerp(bodyColor, Color.white, 0.38f),
                32);

            _facePointer = TutorialGeometryFactory.Quad(
                "Head Direction",
                transform,
                new Vector3(0.14f, 1.12f),
                new Vector2(0.38f, 0.085f),
                new Color(0.04f, 0.055f, 0.065f, 1f),
                34).transform;

            _waveArm = TutorialGeometryFactory.Quad(
                "Wave Arm",
                transform,
                new Vector3(-0.42f, 0.75f),
                new Vector2(0.13f, 0.62f),
                Color.Lerp(bodyColor, Color.white, 0.2f),
                33).transform;
            _waveArm.gameObject.SetActive(false);

            _reachArm = TutorialGeometryFactory.Quad(
                "Reach Arm",
                transform,
                new Vector3(0.42f, 0.58f),
                new Vector2(0.65f, 0.12f),
                Color.Lerp(bodyColor, Color.white, 0.2f),
                33).transform;
            _reachArm.gameObject.SetActive(false);

            _phone = TutorialGeometryFactory.Quad(
                "Accessible Phone",
                transform,
                new Vector3(0.39f, 0.46f),
                new Vector2(0.16f, 0.32f),
                NeutralPhoneColor,
                36);
            _phoneRenderer = _phone.GetComponent<MeshRenderer>();
            _phone.SetActive(false);

            _carriedPhone = TutorialGeometryFactory.Quad(
                "Carried Phone",
                transform,
                new Vector3(-0.38f, 0.55f),
                new Vector2(0.16f, 0.32f),
                NeutralPhoneColor,
                36);
            _carriedPhoneRenderer = _carriedPhone.GetComponent<MeshRenderer>();
            _carriedPhone.SetActive(false);

            _roleLabel = TutorialGeometryFactory.Label(
                "Role Label",
                transform,
                new Vector3(0f, 1.63f),
                roleLabel,
                Color.white,
                0.052f,
                60);
            _actionLabel = TutorialGeometryFactory.Label(
                "Action Label",
                transform,
                new Vector3(0f, 1.96f),
                string.Empty,
                new Color(1f, 0.84f, 0.22f, 1f),
                0.048f,
                62);
            SetWorldLabelsVisible(_worldLabelsVisible);

            _angerMark = TutorialGeometryFactory.Label(
                "Anger Mark",
                transform,
                new Vector3(0.48f, 1.42f),
                "!!",
                new Color(1f, 0.14f, 0.08f, 1f),
                0.12f,
                66).gameObject;
            _angerMark.SetActive(false);

            var awarenessObject = new GameObject("Awareness 45 to 360");
            awarenessObject.transform.SetParent(transform, false);
            awarenessObject.transform.localPosition = new Vector3(0f, 0.08f);
            _awareness = awarenessObject.AddComponent<AwarenessIndicator>();
            _awareness.Initialize(1.05f, 0.5f);
            _awareness.SetVisible(showAwareness);

            var ringPoints = new List<Vector3>();
            const int ringSegments = 36;
            for (var index = 0; index < ringSegments; index++)
            {
                var angle = index / (float)ringSegments * Mathf.PI * 2f;
                ringPoints.Add(new Vector3(
                    Mathf.Cos(angle) * 0.52f,
                    Mathf.Sin(angle) * 0.2f + 0.04f));
            }

            _selectionRing = TutorialGeometryFactory.Line(
                "Selection Ring",
                transform,
                ringPoints,
                new Color(0.15f, 0.95f, 1f, 1f),
                0.055f,
                50,
                true);
            _selectionRing.enabled = false;

            if (selectable)
            {
                var collider = gameObject.AddComponent<CapsuleCollider2D>();
                collider.size = new Vector2(0.85f, 1.55f);
                collider.offset = new Vector2(0f, 0.72f);
            }

            SetFacing(Vector2.down, true);
        }

        public void SetAttention(bool narrowed, Vector2 direction, bool immediate)
        {
            _attentionNarrowed = narrowed;
            _awareness.SetVisible(true);
            _awareness.SetState(narrowed, direction, immediate);
        }

        public void SetAwarenessVisible(bool visible)
        {
            _awareness.SetVisible(visible);
        }

        public void SetAwarenessDanger(bool danger)
        {
            _awareness.SetDanger(danger);
        }

        public void ConfigureSpriteVisual(
            Sprite[] frames,
            float framesPerSecond,
            float targetHeight,
            Vector3 localPosition)
        {
            if (frames == null || frames.Length == 0 || frames[0] == null)
            {
                return;
            }

            _bodyVisual?.SetActive(false);
            _headVisual?.SetActive(false);
            _facePointer?.gameObject.SetActive(false);
            _waveArm?.gameObject.SetActive(false);
            _reachArm?.gameObject.SetActive(false);

            if (_spriteVisual == null)
            {
                _spriteVisual = new GameObject("Character Sprite");
                _spriteVisual.transform.SetParent(transform, false);
                _spriteRenderer = _spriteVisual.AddComponent<SpriteRenderer>();
                _spriteRenderer.sortingOrder = 35;
            }

            _spriteFrames = frames;
            _spriteTargetHeight = Mathf.Max(0.01f, targetHeight);
            _spriteFramesPerSecond = Mathf.Max(1f, framesPerSecond);
            _spriteFrameElapsed = 0f;
            _spriteFrameIndex = 0;
            _spriteRenderer.sprite = frames[0];
            _spriteVisual.transform.localPosition = localPosition;

            var spriteHeight = Mathf.Max(0.01f, frames[0].bounds.size.y);
            var scale = _spriteTargetHeight / spriteHeight;
            _spriteVisual.transform.localScale = Vector3.one * scale;
            _spriteAnimationPlaying = false;
        }

        public void SetSpriteClip(
            Sprite[] frames,
            float framesPerSecond,
            bool playing,
            int stoppedFrameIndex = 0)
        {
            SetSpriteClipAtHeight(
                frames,
                framesPerSecond,
                _spriteTargetHeight,
                playing,
                stoppedFrameIndex);
        }

        public void SetSpriteClipAtHeight(
            Sprite[] frames,
            float framesPerSecond,
            float targetHeight,
            bool playing,
            int stoppedFrameIndex = 0,
            bool loop = true)
        {
            if (_spriteRenderer == null ||
                frames == null ||
                frames.Length == 0 ||
                frames[0] == null)
            {
                return;
            }

            _spriteFrames = frames;
            _spriteTargetHeight = Mathf.Max(0.01f, targetHeight);
            _spriteFramesPerSecond = Mathf.Max(1f, framesPerSecond);
            _spriteFrameElapsed = 0f;
            _spriteFrameIndex = Mathf.Clamp(
                stoppedFrameIndex,
                0,
                frames.Length - 1);
            _spriteRenderer.sprite = frames[_spriteFrameIndex];
            ApplyPhoneSpriteFrameSocket();

            var spriteHeight = Mathf.Max(0.01f, frames[0].bounds.size.y);
            var scale = Mathf.Max(0.01f, _spriteTargetHeight) / spriteHeight;
            _spriteVisual.transform.localScale = Vector3.one * scale;
            _spriteAnimationPlaying = playing;
            _spriteAnimationLoop = loop;
        }

        public void SetSpriteAnimationPlaying(
            bool playing,
            int stoppedFrameIndex = 0)
        {
            if (_spriteRenderer == null || _spriteFrames == null || _spriteFrames.Length == 0)
            {
                return;
            }

            _spriteAnimationPlaying = playing;
            _spriteFrameElapsed = 0f;
            if (!playing)
            {
                _spriteFrameIndex = Mathf.Clamp(
                    stoppedFrameIndex,
                    0,
                    _spriteFrames.Length - 1);
                _spriteRenderer.sprite = _spriteFrames[_spriteFrameIndex];
                ApplyPhoneSpriteFrameSocket();
            }
        }

        public void SetWorldSortingOrder(int bodySortingOrder)
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.sortingOrder = bodySortingOrder;
            }

            if (_phoneRenderer != null)
            {
                _phoneRenderer.sortingOrder = bodySortingOrder + 1;
            }

            if (_carriedPhoneRenderer != null)
            {
                _carriedPhoneRenderer.sortingOrder = bodySortingOrder + 1;
            }

            if (_phoneSpriteRenderer != null)
            {
                _phoneSpriteRenderer.sortingOrder = bodySortingOrder + 1;
            }

            if (_phoneHighlightRenderer != null)
            {
                _phoneHighlightRenderer.sortingOrder = bodySortingOrder + 2;
            }

            if (_selectionRing != null)
            {
                _selectionRing.sortingOrder = bodySortingOrder + 3;
            }
        }

        public void SetPhonePresentation(
            Vector3 localPosition,
            Vector2 size,
            int sortingOrder = 36)
        {
            if (_phone == null)
            {
                return;
            }

            _phone.transform.localPosition = localPosition;
            _phone.transform.localScale = new Vector3(size.x, size.y, 1f);
            if (_phoneRenderer != null)
            {
                _phoneRenderer.sortingOrder = sortingOrder;
            }
        }

        public void ConfigurePhoneSprite(
            Sprite sprite,
            Sprite highlightSprite,
            float targetHeight,
            Vector3 localPosition,
            int sortingOrder)
        {
            if (sprite == null)
            {
                return;
            }

            _phone.SetActive(false);
            _phoneSpriteVisual = new GameObject("Accessible Phone Sprite");
            _phoneSpriteVisual.transform.SetParent(transform, false);
            _phoneSpriteVisual.transform.localPosition = localPosition;

            _phoneSpriteRenderer = _phoneSpriteVisual.AddComponent<SpriteRenderer>();
            _phoneSpriteRenderer.sprite = sprite;
            _phoneSpriteRenderer.color = Color.white;
            _phoneSpriteRenderer.sortingOrder = sortingOrder;

            var highlightObject = new GameObject("Flashing Pink Phone Highlight");
            highlightObject.transform.SetParent(_phoneSpriteVisual.transform, false);
            _phoneHighlightRenderer = highlightObject.AddComponent<SpriteRenderer>();
            _phoneHighlightRenderer.sprite = highlightSprite != null
                ? highlightSprite
                : sprite;
            _phoneHighlightRenderer.color = FocusedPhoneColor;
            _phoneHighlightRenderer.sortingOrder = sortingOrder + 1;
            _phoneHighlightRenderer.enabled = false;

            SetPhoneSpritePresentation(targetHeight, localPosition, sortingOrder);
            _phoneSpriteVisual.SetActive(
                _phoneExposed && _phoneAttachmentVisible);
        }

        public void SetPhoneSpriteAssets(
            Sprite sprite,
            Sprite highlightSprite)
        {
            if (_phoneSpriteRenderer == null || sprite == null)
            {
                return;
            }

            _phoneSpriteRenderer.sprite = sprite;
            if (_phoneHighlightRenderer != null)
            {
                _phoneHighlightRenderer.sprite = highlightSprite != null
                    ? highlightSprite
                    : sprite;
            }
        }

        public void SetPhoneSpritePresentation(
            float targetHeight,
            Vector3 localPosition,
            int sortingOrder)
        {
            if (_phoneSpriteVisual == null ||
                _phoneSpriteRenderer == null ||
                _phoneSpriteRenderer.sprite == null)
            {
                return;
            }

            _phoneSpriteVisual.transform.localPosition = localPosition;
            _phoneSpriteFrameSockets = null;
            var spriteHeight =
                Mathf.Max(0.01f, _phoneSpriteRenderer.sprite.bounds.size.y);
            var scale = Mathf.Max(0.01f, targetHeight) / spriteHeight;
            _phoneSpriteVisual.transform.localScale = Vector3.one * scale;
            _phoneSpriteRenderer.sortingOrder = sortingOrder;
            if (_phoneHighlightRenderer != null)
            {
                _phoneHighlightRenderer.sortingOrder = sortingOrder + 1;
            }
        }

        public void SetPhoneSpriteFrameSockets(Vector3[] localPositions)
        {
            if (localPositions == null || localPositions.Length == 0)
            {
                _phoneSpriteFrameSockets = null;
                return;
            }

            _phoneSpriteFrameSockets = (Vector3[])localPositions.Clone();
            ApplyPhoneSpriteFrameSocket();
        }

        private void ApplyPhoneSpriteFrameSocket()
        {
            if (_phoneSpriteVisual == null ||
                _phoneSpriteFrameSockets == null ||
                _phoneSpriteFrameSockets.Length == 0)
            {
                return;
            }

            var socketIndex = Mathf.Clamp(
                _spriteFrameIndex,
                0,
                _phoneSpriteFrameSockets.Length - 1);
            _phoneSpriteVisual.transform.localPosition =
                _phoneSpriteFrameSockets[socketIndex];
        }

        public void SetPhoneHighlight(bool highlighted)
        {
            _phoneHighlightFlashing = highlighted;
            if (_phoneHighlightRenderer != null)
            {
                _phoneHighlightRenderer.enabled = highlighted;
                _phoneHighlightRenderer.color = FocusedPhoneColor;
            }
        }

        public void SetFacing(Vector2 direction, bool immediate = false)
        {
            if (direction.sqrMagnitude <= 0.001f)
            {
                return;
            }

            _targetFacing = direction.normalized;
            if (immediate)
            {
                _facing = _targetFacing;
                UpdateFacePointer();
            }
        }

        public void StartLookingAtSign(
            Vector2 baseDirection,
            bool immediateAttention = true)
        {
            _lookBaseDirection = baseDirection.sqrMagnitude > 0.001f
                ? baseDirection.normalized
                : Vector2.left;
            _lookOscillating = true;
            _talking = false;
            _actionLabel.text = "READING SIGN / LOOKING UP + DOWN";
            SetAttention(true, _lookBaseDirection, immediateAttention);
        }

        public void StopLookingAtSign(Vector2 newFacing)
        {
            _lookOscillating = false;
            _actionLabel.text = "NOT READING / MONITORING RETURNS";
            SetFacing(newFacing);
            SetAttention(false, newFacing, false);
        }

        public void SetTalking(bool talking, Vector2 partnerDirection)
        {
            _talking = talking;
            _lookOscillating = false;
            _lookBaseDirection = partnerDirection.sqrMagnitude > 0.001f
                ? partnerDirection.normalized
                : Vector2.right;
            _actionLabel.text = talking ? "CHATTING" : string.Empty;
            if (talking)
            {
                SetFacing(_lookBaseDirection);
            }
        }

        public void SetGreeting(bool greeting)
        {
            _greeting = greeting;
            _waveArm.gameObject.SetActive(
                (greeting || _angry) && _spriteVisual == null);
            _actionLabel.text = greeting ? "HELLO!" : (_talking ? "CHATTING" : string.Empty);
        }

        public void SetReaching(bool reaching)
        {
            _reaching = reaching;
            _reachArm.gameObject.SetActive(
                reaching && _spriteVisual == null);
            if (reaching)
            {
                _actionLabel.text = "REACHING";
            }
            else if (_actionLabel.text == "REACHING")
            {
                _actionLabel.text = string.Empty;
            }
        }

        public void SetPhoneExposed(bool exposed)
        {
            _phoneExposed = exposed;
            UpdateExposedPhoneVisibility();
        }

        public void SetPhoneAttachmentVisible(bool visible)
        {
            _phoneAttachmentVisible = visible;
            UpdateExposedPhoneVisibility();
        }

        private void UpdateExposedPhoneVisibility()
        {
            var visible = _phoneExposed && _phoneAttachmentVisible;
            _phone.SetActive(
                visible &&
                _geometryPhoneVisualsVisible &&
                _phoneSpriteVisual == null);
            if (_phoneSpriteVisual != null)
            {
                _phoneSpriteVisual.SetActive(visible);
            }
        }

        public void SetCarryingPhone(bool carrying)
        {
            _phoneInHand = carrying;
            _carriedPhone.SetActive(
                carrying && _geometryPhoneVisualsVisible);
        }

        public void SetGeometryPhoneVisualsVisible(bool visible)
        {
            _geometryPhoneVisualsVisible = visible;
            UpdateExposedPhoneVisibility();
            _carriedPhone.SetActive(
                _phoneInHand && _geometryPhoneVisualsVisible);
        }

        public void SetWorldLabelsVisible(bool visible)
        {
            _worldLabelsVisible = visible;
            if (_roleLabel != null)
            {
                _roleLabel.gameObject.SetActive(visible);
            }
            if (_actionLabel != null)
            {
                _actionLabel.gameObject.SetActive(
                    visible && _actionLabelsVisible);
            }
        }

        public void SetActionLabelsVisible(bool visible)
        {
            _actionLabelsVisible = visible;
            if (_actionLabel != null)
            {
                _actionLabel.gameObject.SetActive(
                    _worldLabelsVisible && visible);
            }
        }

        public void SetAngry(bool angry)
        {
            _angry = angry;
            _angerMark.SetActive(angry);
            _waveArm.gameObject.SetActive(
                (angry || _greeting) && _spriteVisual == null);
            _actionLabel.color = angry
                ? new Color(1f, 0.14f, 0.08f, 1f)
                : new Color(1f, 0.84f, 0.22f, 1f);
            if (angry)
            {
                _actionLabel.text = "PHONE MISSING! ANGRY";
            }
        }

        public void SetSelected(bool selected)
        {
            _selectionRing.enabled = selected;
            var phoneColor = selected ? FocusedPhoneColor : NeutralPhoneColor;
            if (_phoneRenderer != null && _phoneSpriteVisual == null)
            {
                _phoneRenderer.sharedMaterial.color = phoneColor;
            }
            if (_phoneSpriteRenderer != null)
            {
                _phoneSpriteRenderer.color = Color.white;
            }
            if (_phoneHighlightRenderer != null && !selected)
            {
                SetPhoneHighlight(false);
            }
            else if (_phoneHighlightRenderer != null && selected)
            {
                SetPhoneHighlight(true);
            }
            if (_carriedPhoneRenderer != null)
            {
                _carriedPhoneRenderer.sharedMaterial.color = phoneColor;
            }
        }

        public void ClearActionLabel()
        {
            _actionLabel.text = string.Empty;
        }

        public void SetActionLabel(string value)
        {
            if (_actionLabel != null)
            {
                _actionLabel.text = value ?? string.Empty;
            }
        }

        private void Update()
        {
            if (_phoneHighlightFlashing && _phoneHighlightRenderer != null)
            {
                var pulse = (Mathf.Sin(Time.unscaledTime * 9f) + 1f) * 0.5f;
                _phoneHighlightRenderer.color = Color.Lerp(
                    FocusedPhoneColor,
                    new Color(1f, 0.62f, 0.82f, 1f),
                    pulse);
            }

            if (_spriteAnimationPlaying &&
                _spriteRenderer != null &&
                _spriteFrames != null &&
                _spriteFrames.Length > 0)
            {
                _spriteFrameElapsed += Time.unscaledDeltaTime;
                var secondsPerFrame = 1f / _spriteFramesPerSecond;
                while (_spriteFrameElapsed >= secondsPerFrame)
                {
                    _spriteFrameElapsed -= secondsPerFrame;
                    if (!_spriteAnimationLoop &&
                        _spriteFrameIndex >= _spriteFrames.Length - 1)
                    {
                        _spriteAnimationPlaying = false;
                        _spriteFrameElapsed = 0f;
                        break;
                    }

                    _spriteFrameIndex = _spriteAnimationLoop
                        ? (_spriteFrameIndex + 1) % _spriteFrames.Length
                        : _spriteFrameIndex + 1;
                    _spriteRenderer.sprite = _spriteFrames[_spriteFrameIndex];
                    ApplyPhoneSpriteFrameSocket();
                }
            }

            if (_lookOscillating)
            {
                var vertical = Mathf.Sin(Time.unscaledTime * 4.2f) * 0.72f;
                _targetFacing = new Vector2(_lookBaseDirection.x, vertical).normalized;
            }
            else if (_talking)
            {
                var vertical = Mathf.Sin(Time.unscaledTime * 3.1f) * 0.18f;
                _targetFacing = new Vector2(_lookBaseDirection.x, vertical).normalized;
            }

            _facing = Vector2.Lerp(_facing, _targetFacing, Time.unscaledDeltaTime * 9f);
            if (_facing.sqrMagnitude > 0.001f)
            {
                _facing.Normalize();
            }
            UpdateFacePointer();

            if (_angry)
            {
                var angryWave = Mathf.Sin(Time.unscaledTime * 15f) * 28f;
                _waveArm.localRotation = Quaternion.Euler(0f, 0f, -48f + angryWave);
            }
            else if (_greeting)
            {
                var wave = Mathf.Sin(Time.unscaledTime * 9f) * 20f;
                _waveArm.localRotation = Quaternion.Euler(0f, 0f, 48f + wave);
            }

            if (_reaching)
            {
                var direction = _facing.x < 0f ? -1f : 1f;
                _reachArm.localPosition = new Vector3(direction * 0.42f, 0.58f);
                _reachArm.localScale = new Vector3(0.65f, 0.12f, 1f);
                _reachArm.localRotation = Quaternion.Euler(0f, 0f, direction < 0f ? 180f : 0f);
            }

            if (_angry)
            {
                var pulse = 1f + Mathf.Sin(Time.unscaledTime * 10f) * 0.12f;
                _angerMark.transform.localScale = Vector3.one * pulse;
                _angerMark.transform.localRotation = Quaternion.Euler(
                    0f,
                    0f,
                    Mathf.Sin(Time.unscaledTime * 13f) * 8f);
            }
        }

        private void UpdateFacePointer()
        {
            var angle = Mathf.Atan2(_facing.y, _facing.x) * Mathf.Rad2Deg;
            _facePointer.localRotation = Quaternion.Euler(0f, 0f, angle);
            _facePointer.localPosition = new Vector3(
                _facing.x * 0.14f,
                1.12f + _facing.y * 0.14f);
        }
    }
}
