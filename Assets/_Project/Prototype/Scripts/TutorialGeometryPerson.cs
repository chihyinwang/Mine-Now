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

    public enum PrototypeCrewRole
    {
        None,
        Operative,
        Accomplice
    }

    /// <summary>
    /// Shared layout rule for every player-aligned marker. Scenes provide the
    /// visible top of an actor, while this rule owns the world-space clearance
    /// between that head and the bottom tip of the marker.
    /// </summary>
    internal static class PrototypeCrewMarkerLayout
    {
        internal const float StandardThiefVisibleHeight = 1.67f;
        internal const float HeadToMarkerTipWorldGap = 0.115f;
        internal const float OperativeHalfHeight = 0.11f;
        internal const float AccompliceHalfHeight = 0.14f;

        internal static float LocalHeightAboveVisibleTop(
            float localVisibleTop,
            float ownerWorldScale,
            PrototypeCrewRole role,
            float markerScale = 1f)
        {
            var halfHeight = role == PrototypeCrewRole.Accomplice
                ? AccompliceHalfHeight
                : OperativeHalfHeight;
            return Mathf.Max(0f, localVisibleTop) +
                   HeadToMarkerTipWorldGap /
                   Mathf.Max(0.01f, Mathf.Abs(ownerWorldScale)) +
                   halfHeight * Mathf.Max(0.01f, markerScale);
        }
    }

    /// <summary>
    /// Small, non-verbal marker for player-aligned crew members.
    /// Operatives use a filled orange down-triangle; accomplices use an
    /// outlined amber diamond. It remains still unless a scene explicitly
    /// pulses it to introduce or dispatch that character.
    /// </summary>
    public sealed class PrototypeCrewMarker : MonoBehaviour
    {
        private static readonly Color OperativeColor =
            new(1f, 0.3f, 0.08f, 1f);
        private static readonly Color AccompliceColor =
            new(1f, 0.7f, 0.16f, 1f);

        private const float PulseDuration = 0.52f;

        private Transform _visual;
        private Renderer[] _renderers;
        private Color _baseColor;
        private float _pulseStartedAt = float.NegativeInfinity;
        private float _baseScale = 1f;

        public PrototypeCrewRole Role { get; private set; }

        public void Initialize(
            PrototypeCrewRole role,
            float localHeight,
            float scale = 1f)
        {
            Role = role;
            _baseScale = Mathf.Max(0.01f, scale);
            BuildVisual(role);
            SetLocalHeight(localHeight);
            SetVisible(role != PrototypeCrewRole.None);
        }

        public void SetLocalHeight(float localHeight)
        {
            if (_visual != null)
            {
                _visual.localPosition = new Vector3(0f, localHeight, 0f);
            }
        }

        public void SetVisible(bool visible)
        {
            if (_visual != null)
            {
                _visual.gameObject.SetActive(visible && Role != PrototypeCrewRole.None);
            }
        }

        public void Pulse()
        {
            _pulseStartedAt = Time.unscaledTime;
            SetVisible(true);
        }

        private void Update()
        {
            if (_visual == null || !_visual.gameObject.activeSelf)
            {
                return;
            }

            var elapsed = Time.unscaledTime - _pulseStartedAt;
            if (elapsed < 0f || elapsed >= PulseDuration)
            {
                _visual.localScale = Vector3.one * _baseScale;
                SetRendererColor(_baseColor);
                return;
            }

            var progress = elapsed / PulseDuration;
            var wave = Mathf.Sin(progress * Mathf.PI);
            _visual.localScale = Vector3.one * (_baseScale * (1f + wave * 0.28f));
            SetRendererColor(Color.Lerp(_baseColor, Color.white, wave * 0.5f));
        }

        private void BuildVisual(PrototypeCrewRole role)
        {
            if (_visual != null)
            {
                Destroy(_visual.gameObject);
            }

            var root = new GameObject($"{role} Crew Marker");
            root.transform.SetParent(transform, false);
            _visual = root.transform;

            switch (role)
            {
                case PrototypeCrewRole.Operative:
                    BuildOperativeTriangle(root.transform);
                    _baseColor = OperativeColor;
                    break;

                case PrototypeCrewRole.Accomplice:
                    BuildAccompliceDiamond(root.transform);
                    _baseColor = AccompliceColor;
                    break;

                default:
                    _baseColor = Color.clear;
                    break;
            }

            _renderers = root.GetComponentsInChildren<Renderer>(true);
            _visual.localScale = Vector3.one * _baseScale;
        }

        private static void BuildOperativeTriangle(Transform parent)
        {
            var marker = new GameObject(
                "Filled Operative Triangle",
                typeof(MeshFilter),
                typeof(MeshRenderer));
            marker.transform.SetParent(parent, false);

            var mesh = new Mesh { name = "Prototype Operative Down Triangle" };
            mesh.vertices = new[]
            {
                new Vector3(-0.17f, 0.11f, 0f),
                new Vector3(0.17f, 0.11f, 0f),
                new Vector3(0f, -0.11f, 0f)
            };
            mesh.triangles = new[] { 0, 1, 2 };
            mesh.RecalculateBounds();
            marker.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = marker.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateMaterial(OperativeColor);
            renderer.sortingOrder = 72;
        }

        private static void BuildAccompliceDiamond(Transform parent)
        {
            var points = new[]
            {
                new Vector3(0f, 0.14f, 0f),
                new Vector3(0.14f, 0f, 0f),
                new Vector3(0f, -0.14f, 0f),
                new Vector3(-0.14f, 0f, 0f)
            };
            var line = TutorialGeometryFactory.Line(
                "Outlined Accomplice Diamond",
                parent,
                points,
                AccompliceColor,
                0.055f,
                72,
                true);
            line.transform.localPosition = Vector3.zero;
        }

        private void SetRendererColor(Color color)
        {
            if (_renderers == null)
            {
                return;
            }

            foreach (var markerRenderer in _renderers)
            {
                if (markerRenderer == null)
                {
                    continue;
                }

                if (markerRenderer is LineRenderer line)
                {
                    line.startColor = color;
                    line.endColor = color;
                }

                if (markerRenderer.sharedMaterial != null)
                {
                    markerRenderer.sharedMaterial.color = color;
                }
            }
        }

        private static Material CreateMaterial(Color color)
        {
            var shader = Shader.Find("Sprites/Default")
                         ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                         ?? Shader.Find("UI/Default");
            return new Material(shader) { color = color };
        }
    }

    public sealed class TutorialGeometryPerson :
        MonoBehaviour,
        IPrototypeFocusCardTarget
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
        private bool[] _phoneSpriteFrameVisibility;
        private bool _phoneHighlightFlashing;
        private GameObject _angerMark;
        private readonly List<LineRenderer> _focusBrackets = new();
        private bool _focusBracketsSelected;
        private float _focusBracketsSelectedAt;
        private AwarenessIndicator _awareness;
        private TextMesh _actionLabel;
        private Vector2 _facing = Vector2.down;
        private Vector2 _targetFacing = Vector2.down;
        private Vector2 _lookBaseDirection = Vector2.left;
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
        private Vector3 _spriteBaseLocalPosition;
        private bool _hasFocusVisualBoundsOverride;
        private Rect _focusVisualLocalBounds;
        [SerializeField]
        private PrototypeFocusCardSide _preferredFocusCardSide =
            PrototypeFocusCardSide.Auto;
        private TextMesh _roleLabel;
        private bool _roleLabelVisible = true;
        private PrototypeCrewMarker _crewMarker;
        private float _crewMarkerHeightOverride = -1f;

        public bool IsFullyAlert => _awareness != null && _awareness.IsFullyAlert;
        public bool IsFullyNarrowed => _awareness != null && _awareness.IsFullyNarrowed;
        public float AlertProgress => _awareness != null ? _awareness.AlertProgress : 0f;
        public AttentionPhase CurrentAttentionPhase => _awareness != null
            ? _awareness.Phase
            : AttentionPhase.Alert;
        public AttentionSnapshot CurrentAttention => _awareness != null
            ? _awareness.Snapshot
            : new AttentionSnapshot(AttentionPhase.Alert, 360f, _facing);
        public Vector2 Facing => _facing;
        public bool IsAngry => _angry;
        public bool IsAttentionNarrowed => _attentionNarrowed;
        public bool HasExposedPhone => _phoneExposed;
        public bool HasPhoneInHand => _phoneInHand;
        public Transform FocusTransform => transform;
        public PrototypeFocusCardSide PreferredFocusCardSide =>
            _preferredFocusCardSide;

        public void SetFocusCardSide(PrototypeFocusCardSide side)
        {
            _preferredFocusCardSide = side;
        }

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

            CreateFocusBrackets();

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
            // The yellow area follows the same facing vector as the visible
            // character. The separate direction argument remains for caller
            // compatibility but may no longer create a sideways-looking cone.
            _awareness.SetState(narrowed, _facing, immediate);
        }

        public void SetAwarenessVisible(bool visible)
        {
            _awareness.SetVisible(visible);
        }

        public void SetAwarenessDanger(bool danger)
        {
            _awareness.SetDanger(danger);
        }

        public void EnsureClickCollider()
        {
            if (GetComponent<Collider2D>() != null)
            {
                return;
            }

            var collider = gameObject.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.85f, 1.55f);
            collider.offset = new Vector2(0f, 0.72f);
        }

        public bool TryGetFocusVisualBounds(out Bounds bounds)
        {
            bounds = default;
            var hasBounds = false;

            if (_hasFocusVisualBoundsOverride)
            {
                bounds = LocalRectToWorldBounds(_focusVisualLocalBounds);
                hasBounds = true;
            }
            else if (_spriteRenderer != null &&
                _spriteRenderer.gameObject.activeInHierarchy &&
                _spriteRenderer.sprite != null)
            {
                bounds = _spriteRenderer.bounds;
                hasBounds = true;
            }
            else
            {
                EncapsulateVisual(_bodyVisual, ref bounds, ref hasBounds);
                EncapsulateVisual(_headVisual, ref bounds, ref hasBounds);
            }

            EncapsulateVisual(_phone, ref bounds, ref hasBounds);
            EncapsulateVisual(_phoneSpriteVisual, ref bounds, ref hasBounds);
            return hasBounds;
        }

        public void SetFocusVisualBounds(Vector2 localCenter, Vector2 localSize)
        {
            var size = new Vector2(
                Mathf.Max(0.1f, localSize.x),
                Mathf.Max(0.1f, localSize.y));
            _focusVisualLocalBounds = new Rect(localCenter - size * 0.5f, size);
            _hasFocusVisualBoundsOverride = true;
            UpdateCrewMarkerHeight();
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
            _spriteBaseLocalPosition = localPosition;
            _spriteVisual.transform.localPosition = _spriteBaseLocalPosition;

            var spriteHeight = Mathf.Max(0.01f, frames[0].bounds.size.y);
            var scale = _spriteTargetHeight / spriteHeight;
            _spriteVisual.transform.localScale = Vector3.one * scale;
            _spriteAnimationPlaying = false;
            UpdateCrewMarkerHeight();
        }

        public void SetSpriteVisualLocalPosition(Vector3 localPosition)
        {
            _spriteBaseLocalPosition = localPosition;
            if (_spriteVisual != null)
            {
                _spriteVisual.transform.localPosition = _spriteBaseLocalPosition;
            }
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
            UpdateCrewMarkerHeight();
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

        public void SetSpriteFlipX(bool flipX)
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.flipX = flipX;
            }
        }

        public void SetWorldSortingOrder(int bodySortingOrder)
        {
            _awareness?.SetSortingOrder(
                bodySortingOrder - 2,
                bodySortingOrder - 1);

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

            foreach (var bracket in _focusBrackets)
            {
                if (bracket != null)
                {
                    bracket.sortingOrder = bodySortingOrder + 3;
                }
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
            _phoneSpriteFrameVisibility = null;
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

        public void SetPhoneSpriteLocalRotation(float degrees)
        {
            if (_phoneSpriteVisual == null)
            {
                return;
            }

            _phoneSpriteVisual.transform.localRotation =
                Quaternion.Euler(0f, 0f, degrees);
        }

        public void SetPhoneSpriteFrameSockets(Vector3[] localPositions)
        {
            SetPhoneSpriteFrameSockets(localPositions, null);
        }

        public void SetPhoneSpriteFrameSockets(
            Vector3[] localPositions,
            bool[] frameVisibility)
        {
            if (localPositions == null || localPositions.Length == 0)
            {
                _phoneSpriteFrameSockets = null;
                _phoneSpriteFrameVisibility = null;
                UpdateExposedPhoneVisibility();
                return;
            }

            _phoneSpriteFrameSockets = (Vector3[])localPositions.Clone();
            _phoneSpriteFrameVisibility =
                frameVisibility != null && frameVisibility.Length > 0
                    ? (bool[])frameVisibility.Clone()
                    : null;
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
            UpdateExposedPhoneVisibility();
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

        public void SetPhoneSpriteSortingOrder(int sortingOrder)
        {
            if (_phoneSpriteRenderer != null)
            {
                _phoneSpriteRenderer.sortingOrder = sortingOrder;
            }

            if (_phoneHighlightRenderer != null)
            {
                _phoneHighlightRenderer.sortingOrder = sortingOrder + 1;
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
            _talking = false;
            // The reading animation supplies the visible movement. Keep the
            // person's world-facing direction fixed on the sign so the yellow
            // attention area changes angle without sweeping around them.
            SetFacing(_lookBaseDirection, true);
            _actionLabel.text = "READING SIGN / LOOKING UP + DOWN";
            SetAttention(true, _lookBaseDirection, immediateAttention);
        }

        public void StopLookingAtSign(Vector2 newFacing)
        {
            _actionLabel.text = "NOT READING / MONITORING RETURNS";
            SetFacing(newFacing);
            SetAttention(false, newFacing, false);
        }

        public void SetTalking(bool talking, Vector2 partnerDirection)
        {
            _talking = talking;
            _lookBaseDirection = partnerDirection.sqrMagnitude > 0.001f
                ? partnerDirection.normalized
                : Vector2.right;
            _actionLabel.text = talking ? "CHATTING" : string.Empty;
            if (talking)
            {
                // The talking clip supplies the visible movement. Keep the
                // world-facing direction locked on the conversation partner so
                // the yellow attention area does not sway with the animation.
                SetFacing(_lookBaseDirection, true);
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
            var frameVisible = true;
            if (_phoneSpriteFrameVisibility != null &&
                _phoneSpriteFrameVisibility.Length > 0)
            {
                var visibilityIndex = Mathf.Clamp(
                    _spriteFrameIndex,
                    0,
                    _phoneSpriteFrameVisibility.Length - 1);
                frameVisible =
                    _phoneSpriteFrameVisibility[visibilityIndex];
            }
            var visible =
                _phoneExposed && _phoneAttachmentVisible && frameVisible;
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
                _roleLabel.gameObject.SetActive(visible && _roleLabelVisible);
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

        public void SetRoleLabel(string value)
        {
            if (_roleLabel != null)
            {
                _roleLabel.text = value ?? string.Empty;
            }
        }

        public void SetRoleLabelLocalHeight(float localHeight)
        {
            if (_roleLabel != null)
            {
                _roleLabel.transform.localPosition =
                    new Vector3(0f, localHeight, 0f);
            }
        }

        public void SetRoleLabelVisible(bool visible)
        {
            _roleLabelVisible = visible;
            if (_roleLabel != null)
            {
                _roleLabel.gameObject.SetActive(_worldLabelsVisible && visible);
            }
        }

        public void SetCrewRole(PrototypeCrewRole role, float markerHeight = -1f)
        {
            if (_crewMarker == null)
            {
                _crewMarker = gameObject.AddComponent<PrototypeCrewMarker>();
            }

            _crewMarkerHeightOverride = markerHeight;
            _crewMarker.Initialize(role, CrewMarkerHeight(role));
        }

        public void SetCrewRoleAboveVisibleSprite(
            PrototypeCrewRole role,
            float localVisibleHeight =
                PrototypeCrewMarkerLayout.StandardThiefVisibleHeight,
            float localVisibleWidth = 0.76f)
        {
            var visibleHeight = Mathf.Max(0.1f, localVisibleHeight);
            SetFocusVisualBounds(
                new Vector2(0f, visibleHeight * 0.5f),
                new Vector2(localVisibleWidth, visibleHeight));
            SetCrewRole(
                role,
                PrototypeCrewMarkerLayout.LocalHeightAboveVisibleTop(
                    visibleHeight,
                    transform.lossyScale.y,
                    role));
        }

        public void PulseCrewMarker()
        {
            _crewMarker?.Pulse();
        }

        public void SetCrewMarkerVisible(bool visible)
        {
            _crewMarker?.SetVisible(visible);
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
            SetFocusBracketsVisible(selected);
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
            UpdateFocusBrackets();
            UpdateCrewMarkerHeight();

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
                // Sprite clips are authored against each scene timeline. They
                // must accelerate with the P-panel playback speed and freeze
                // with briefing/report pauses instead of being truncated when
                // the timeline advances faster than real time.
                _spriteFrameElapsed += Time.deltaTime;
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

            _facing = Vector2.Lerp(_facing, _targetFacing, Time.unscaledDeltaTime * 9f);
            if (_facing.sqrMagnitude > 0.001f)
            {
                _facing.Normalize();
            }
            UpdateFacePointer();
            _awareness?.SetDirection(_facing);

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

        private void CreateFocusBrackets()
        {
            var selectionColor = MineNowUITheme.SelectionColor();
            var corners = new[]
            {
                new[]
                {
                    new Vector3(-0.62f, 1.48f),
                    new Vector3(-0.62f, 1.72f),
                    new Vector3(-0.38f, 1.72f)
                },
                new[]
                {
                    new Vector3(0.38f, 1.72f),
                    new Vector3(0.62f, 1.72f),
                    new Vector3(0.62f, 1.48f)
                },
                new[]
                {
                    new Vector3(-0.62f, 0.22f),
                    new Vector3(-0.62f, -0.02f),
                    new Vector3(-0.38f, -0.02f)
                },
                new[]
                {
                    new Vector3(0.38f, -0.02f),
                    new Vector3(0.62f, -0.02f),
                    new Vector3(0.62f, 0.22f)
                }
            };

            for (var index = 0; index < corners.Length; index++)
            {
                var bracket = TutorialGeometryFactory.Line(
                    $"Focus Corner {index + 1}",
                    transform,
                    corners[index],
                    selectionColor,
                    0.045f,
                    68,
                    false);
                // Line's material already carries the shared selection colour.
                // White vertices prevent multiplying the orange tint twice.
                bracket.startColor = bracket.endColor = Color.white;
                bracket.enabled = false;
                _focusBrackets.Add(bracket);
            }
        }

        private void SetFocusBracketsVisible(bool visible)
        {
            _focusBracketsSelected = visible;
            _focusBracketsSelectedAt = visible ? Time.unscaledTime : 0f;
            foreach (var bracket in _focusBrackets)
            {
                if (bracket == null)
                {
                    continue;
                }

                bracket.enabled = visible;
                var tint = Color.white;
                tint.a = visible ? 0.45f : 0f;
                bracket.startColor = tint;
                bracket.endColor = bracket.startColor;
            }
        }

        private void UpdateFocusBrackets()
        {
            if (!_focusBracketsSelected)
            {
                return;
            }

            var elapsed = Time.unscaledTime - _focusBracketsSelectedAt;
            var alpha = 0.45f;
            if (elapsed < 0.55f)
            {
                var pulse = Mathf.Sin(Mathf.Clamp01(elapsed / 0.55f) * Mathf.PI);
                alpha = Mathf.Lerp(0.45f, 1f, pulse);
            }
            var color = Color.white;
            color.a = alpha;
            foreach (var bracket in _focusBrackets)
            {
                if (bracket == null || !bracket.enabled)
                {
                    continue;
                }

                bracket.startColor = color;
                bracket.endColor = color;
            }
        }

        private float CrewMarkerHeight(
            PrototypeCrewRole? roleOverride = null)
        {
            if (_crewMarkerHeightOverride > 0f)
            {
                return _crewMarkerHeightOverride;
            }

            if (!TryGetFocusVisualBounds(out var worldBounds))
            {
                return PrototypeCrewMarkerLayout.LocalHeightAboveVisibleTop(
                    PrototypeCrewMarkerLayout.StandardThiefVisibleHeight,
                    transform.lossyScale.y,
                    roleOverride ?? PrototypeCrewRole.Operative);
            }

            var worldTop = new Vector3(
                worldBounds.center.x,
                worldBounds.max.y,
                transform.position.z);
            var localTop = transform.InverseTransformPoint(worldTop).y;
            var worldScale = Mathf.Max(0.01f, Mathf.Abs(transform.lossyScale.y));
            var role = roleOverride ??
                       (_crewMarker != null
                           ? _crewMarker.Role
                           : PrototypeCrewRole.Operative);
            return PrototypeCrewMarkerLayout.LocalHeightAboveVisibleTop(
                localTop,
                worldScale,
                role);
        }

        private void UpdateCrewMarkerHeight()
        {
            _crewMarker?.SetLocalHeight(CrewMarkerHeight());
        }

        private static void EncapsulateVisual(
            GameObject visual,
            ref Bounds bounds,
            ref bool hasBounds)
        {
            if (visual == null || !visual.activeInHierarchy)
            {
                return;
            }

            var renderer = visual.GetComponent<Renderer>();
            if (renderer == null || !renderer.enabled)
            {
                return;
            }

            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        private Bounds LocalRectToWorldBounds(Rect localBounds)
        {
            var corners = new[]
            {
                new Vector3(localBounds.xMin, localBounds.yMin, 0f),
                new Vector3(localBounds.xMin, localBounds.yMax, 0f),
                new Vector3(localBounds.xMax, localBounds.yMin, 0f),
                new Vector3(localBounds.xMax, localBounds.yMax, 0f)
            };
            var bounds = new Bounds(transform.TransformPoint(corners[0]), Vector3.zero);
            for (var index = 1; index < corners.Length; index++)
            {
                bounds.Encapsulate(transform.TransformPoint(corners[index]));
            }
            return bounds;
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
