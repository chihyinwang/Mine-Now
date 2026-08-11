using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    /// <summary>
    /// One interaction treatment for runtime-created prototype buttons.
    /// Button colours can vary by hierarchy (primary/secondary), but hover,
    /// keyboard focus, and press motion must read the same everywhere.
    /// </summary>
    internal sealed class PrototypeButtonHoverFeedback : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        ISelectHandler,
        IDeselectHandler
    {
        private const float HoverScale = 1.04f;
        private const float PressedScale = 0.98f;
        private const float ResponseSpeed = 22f;
        private const float HoverLighten = 0.26f;
        private const float PressDarken = 0.18f;

        private RectTransform _rect;
        private Image _background;
        private Selectable _selectable;
        private Color _baseColor;
        private bool _pointerInside;
        private bool _selected;
        private bool _pressed;

        public void Initialize(Image background, Color baseColor)
        {
            _rect = transform as RectTransform;
            _background = background;
            _selectable = GetComponent<Selectable>();
            _baseColor = baseColor;
            ApplyImmediate();
        }

        public void SetBaseColor(Color baseColor)
        {
            _baseColor = baseColor;
            ApplyImmediate();
        }

        private void Update()
        {
            if (_rect == null || _background == null)
            {
                return;
            }

            var interactable = _selectable == null ||
                               _selectable.IsInteractable();
            var engaged = interactable && (_pointerInside || _selected);
            var targetScale = _pressed
                ? (interactable ? PressedScale : 1f)
                : engaged
                    ? HoverScale
                    : 1f;
            var targetColor = _pressed && interactable
                ? Color.Lerp(_baseColor, Color.black, PressDarken)
                : engaged
                    ? Color.Lerp(_baseColor, Color.white, HoverLighten)
                    : _baseColor;
            var blend = 1f - Mathf.Exp(-ResponseSpeed * Time.unscaledDeltaTime);
            _rect.localScale = Vector3.Lerp(
                _rect.localScale,
                Vector3.one * targetScale,
                blend);
            _background.color = Color.Lerp(
                _background.color,
                targetColor,
                blend);
        }

        public void OnPointerEnter(PointerEventData eventData) =>
            _pointerInside = true;

        public void OnPointerExit(PointerEventData eventData)
        {
            _pointerInside = false;
            _pressed = false;
            if (EventSystem.current != null &&
                EventSystem.current.currentSelectedGameObject == gameObject)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        public void OnPointerDown(PointerEventData eventData) =>
            _pressed = true;

        public void OnPointerUp(PointerEventData eventData) =>
            _pressed = false;

        public void OnSelect(BaseEventData eventData) => _selected = true;

        public void OnDeselect(BaseEventData eventData)
        {
            _selected = false;
            _pressed = false;
        }

        private void OnDisable()
        {
            _pointerInside = false;
            _selected = false;
            _pressed = false;
            ApplyImmediate();
        }

        private void ApplyImmediate()
        {
            if (_rect != null)
            {
                _rect.localScale = Vector3.one;
            }
            if (_background != null)
            {
                _background.color = _baseColor;
            }
        }
    }

    internal static class PrototypeUIFactory
    {
        private static Font _font;
        private static TMP_FontAsset _bodyTmpFont;
        private static TMP_FontAsset _displayTmpFont;

        public static Canvas CreateCanvas()
        {
            EnsureEventSystem();

            var canvasObject = new GameObject("Prototype Canvas", typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static GameObject CreatePanel(
            Transform parent,
            string name,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            var panel = CreateRectObject(parent, name, anchor, anchor, pivot, anchoredPosition, size);
            panel.AddComponent<Image>().color = color;
            return panel;
        }

        public static Text CreateText(
            Transform parent,
            string name,
            string value,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            var textObject = CreateRectObject(
                parent,
                name,
                anchorMin,
                anchorMax,
                pivot,
                anchoredPosition,
                size);
            var text = textObject.AddComponent<Text>();
            text.font = GetFont();
            text.text = value;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;

            var shadow = textObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return text;
        }

        public static TextMeshProUGUI CreateTextMeshPro(
            Transform parent,
            string name,
            string value,
            float fontSize,
            TextAnchor alignment,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color,
            bool displayFont = false)
        {
            var textObject = CreateRectObject(
                parent,
                name,
                anchorMin,
                anchorMax,
                pivot,
                anchoredPosition,
                size);
            var text = textObject.AddComponent<TextMeshProUGUI>();
            text.font = GetTmpFont(displayFont);
            text.text = value;
            text.fontSize = fontSize;
            text.alignment = ToTmpAlignment(alignment);
            text.color = color;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Truncate;
            text.raycastTarget = false;
            text.richText = true;
            text.extraPadding = false;
            return text;
        }

        public static RawImage CreateRawImage(
            Transform parent,
            string name,
            Texture texture,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            var imageObject = CreateRectObject(
                parent,
                name,
                anchor,
                anchor,
                pivot,
                anchoredPosition,
                size);
            var image = imageObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPosition,
            Vector2 size,
            Color background,
            Action callback,
            Color? labelColor = null)
        {
            var buttonObject = CreateRectObject(
                parent,
                name,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0.5f),
                anchoredPosition,
                size);
            var image = buttonObject.AddComponent<Image>();
            image.color = background;

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => callback?.Invoke());
            buttonObject.AddComponent<PrototypeButtonHoverFeedback>()
                .Initialize(image, background);

            var labelText = CreateText(
                buttonObject.transform,
                "Label",
                label,
                28,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                labelColor ?? Color.white);
            var labelRect = labelText.rectTransform;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
        }

        public static Button CreateTextMeshProButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPosition,
            Vector2 size,
            Color background,
            Action callback,
            Color labelColor,
            out TextMeshProUGUI labelText,
            float fontSize = 22f)
        {
            var buttonObject = CreateRectObject(
                parent,
                name,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0.5f),
                anchoredPosition,
                size);
            var image = buttonObject.AddComponent<Image>();
            image.color = background;

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => callback?.Invoke());
            buttonObject.AddComponent<PrototypeButtonHoverFeedback>()
                .Initialize(image, background);

            labelText = CreateTextMeshPro(
                buttonObject.transform,
                "Label",
                label,
                fontSize,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                labelColor);
            labelText.textWrappingMode = TextWrappingModes.NoWrap;
            labelText.overflowMode = TextOverflowModes.Truncate;
            // Scene-opening Start and Job Report actions share one readable
            // action-button treatment instead of drifting per scene.
            labelText.fontStyle = FontStyles.Bold;
            labelText.fontWeight = FontWeight.Bold;
            labelText.characterSpacing = 0.8f;
            var labelRect = labelText.rectTransform;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
        }

        public static PrototypeStarRow CreateStarRow(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color,
            int filledCount = 0,
            float starSize = 28f,
            float spacing = 16f)
        {
            var rowObject = CreateRectObject(
                parent,
                name,
                anchorMin,
                anchorMax,
                pivot,
                anchoredPosition,
                size);
            var row = rowObject.AddComponent<PrototypeStarRow>();
            row.Initialize(3, starSize, spacing, color, filledCount);
            return row;
        }

        private static GameObject CreateRectObject(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            var rect = gameObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return gameObject;
        }

        private static Font GetFont()
        {
            if (_font != null)
            {
                return _font;
            }

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return _font;
        }

        private static TMP_FontAsset GetTmpFont(bool displayFont)
        {
            if (displayFont)
            {
                _displayTmpFont ??=
                    TMP_FontAsset.CreateFontAsset("Impact", "Regular", 96) ??
                    TMP_FontAsset.CreateFontAsset("Arial Narrow", "Bold", 96) ??
                    TMP_FontAsset.CreateFontAsset("Arial", "Bold", 96);
                return _displayTmpFont;
            }

            _bodyTmpFont ??=
                TMP_FontAsset.CreateFontAsset("Courier New", "Regular", 96) ??
                TMP_FontAsset.CreateFontAsset("Courier", "Regular", 96) ??
                TMP_FontAsset.CreateFontAsset("Arial", "Regular", 96);
            return _bodyTmpFont;
        }

        private static TextAlignmentOptions ToTmpAlignment(
            TextAnchor alignment)
        {
            return alignment switch
            {
                TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft,
                TextAnchor.UpperCenter => TextAlignmentOptions.Top,
                TextAnchor.UpperRight => TextAlignmentOptions.TopRight,
                TextAnchor.MiddleLeft => TextAlignmentOptions.Left,
                TextAnchor.MiddleCenter => TextAlignmentOptions.Center,
                TextAnchor.MiddleRight => TextAlignmentOptions.Right,
                TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft,
                TextAnchor.LowerCenter => TextAlignmentOptions.Bottom,
                TextAnchor.LowerRight => TextAlignmentOptions.BottomRight,
                _ => TextAlignmentOptions.Center
            };
        }

        private static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }
    }

    internal sealed class PrototypeStarRow : MonoBehaviour
    {
        private PrototypeStarGraphic[] _stars;

        public void Initialize(
            int starCount,
            float starSize,
            float spacing,
            Color color,
            int filledCount)
        {
            starCount = Mathf.Max(1, starCount);
            starSize = Mathf.Max(8f, starSize);
            var totalWidth = starSize * starCount +
                             spacing * (starCount - 1);
            _stars = new PrototypeStarGraphic[starCount];

            for (var index = 0; index < starCount; index++)
            {
                var starObject = new GameObject(
                    $"Star {index + 1}",
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(PrototypeStarGraphic));
                var rect = starObject.GetComponent<RectTransform>();
                rect.SetParent(transform, false);
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(starSize, starSize);
                rect.anchoredPosition = new Vector2(
                    -totalWidth * 0.5f + starSize * 0.5f +
                    index * (starSize + spacing),
                    0f);

                var star = starObject.GetComponent<PrototypeStarGraphic>();
                star.color = color;
                star.raycastTarget = false;
                star.OutlineThickness = Mathf.Max(1.6f, starSize * 0.085f);
                _stars[index] = star;
            }

            SetFilledCount(filledCount);
        }

        public void SetFilledCount(int count)
        {
            if (_stars == null)
            {
                return;
            }

            count = Mathf.Clamp(count, 0, _stars.Length);
            for (var index = 0; index < _stars.Length; index++)
            {
                _stars[index].SetFilled(index < count);
            }
        }
    }

    internal sealed class PrototypeStarGraphic : MaskableGraphic
    {
        public float OutlineThickness = 2.2f;

        private bool _filled;

        public void SetFilled(bool filled)
        {
            if (_filled == filled)
            {
                SetVerticesDirty();
                return;
            }

            _filled = filled;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
            var bounds = rectTransform.rect;
            var center = bounds.center;
            var outerRadius = Mathf.Min(bounds.width, bounds.height) * 0.46f;
            var innerRadius = outerRadius * 0.43f;
            var points = new Vector2[10];

            for (var index = 0; index < points.Length; index++)
            {
                var radius = index % 2 == 0 ? outerRadius : innerRadius;
                var angle = Mathf.PI * 0.5f - index * Mathf.PI * 0.2f;
                points[index] = center + new Vector2(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius);
            }

            if (_filled)
            {
                AddVertex(vertexHelper, center);
                for (var index = 0; index < points.Length; index++)
                {
                    AddVertex(vertexHelper, points[index]);
                }

                for (var index = 0; index < points.Length; index++)
                {
                    var next = (index + 1) % points.Length;
                    vertexHelper.AddTriangle(0, index + 1, next + 1);
                }

                return;
            }

            var halfThickness = Mathf.Max(0.5f, OutlineThickness * 0.5f);
            for (var index = 0; index < points.Length; index++)
            {
                var next = (index + 1) % points.Length;
                AddLine(
                    vertexHelper,
                    points[index],
                    points[next],
                    halfThickness);
            }
        }

        private void AddLine(
            VertexHelper vertexHelper,
            Vector2 start,
            Vector2 end,
            float halfThickness)
        {
            var direction = (end - start).normalized;
            var normal = new Vector2(-direction.y, direction.x) *
                         halfThickness;
            var first = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, start + normal);
            AddVertex(vertexHelper, end + normal);
            AddVertex(vertexHelper, end - normal);
            AddVertex(vertexHelper, start - normal);
            vertexHelper.AddTriangle(first, first + 1, first + 2);
            vertexHelper.AddTriangle(first, first + 2, first + 3);
        }

        private void AddVertex(VertexHelper vertexHelper, Vector2 position)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = color;
            vertex.uv0 = Vector2.zero;
            vertexHelper.AddVert(vertex);
        }
    }

    internal sealed class PrototypeContextFeedbackBubble : MonoBehaviour
    {
        private RectTransform _canvasRect;
        private RectTransform _bubbleRect;
        private Text _text;
        private float _hideAt;

        public void Initialize(Canvas canvas)
        {
            _canvasRect = canvas.GetComponent<RectTransform>();
            var bubble = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Context Feedback",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(440f, 58f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));
            _bubbleRect = bubble.GetComponent<RectTransform>();
            _text = PrototypeUIFactory.CreateText(
                bubble.transform,
                "Context Feedback Text",
                string.Empty,
                22,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                new Color(0.96f, 0.98f, 1f, 1f));
            _text.rectTransform.offsetMin = new Vector2(12f, 4f);
            _text.rectTransform.offsetMax = new Vector2(-12f, -4f);
            bubble.GetComponent<Image>().raycastTarget = false;
            bubble.SetActive(false);
        }

        public void Show(string message, Vector2 screenPosition)
        {
            if (_text == null || _bubbleRect == null || _canvasRect == null)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect,
                screenPosition,
                null,
                out var localPoint);
            var bounds = _canvasRect.rect;
            localPoint += new Vector2(0f, 76f);
            localPoint.x = Mathf.Clamp(localPoint.x, bounds.xMin + 230f, bounds.xMax - 230f);
            localPoint.y = Mathf.Clamp(localPoint.y, bounds.yMin + 45f, bounds.yMax - 45f);
            _bubbleRect.anchoredPosition = localPoint;
            _text.text = message ?? string.Empty;
            _bubbleRect.gameObject.SetActive(!string.IsNullOrWhiteSpace(message));
            _hideAt = Time.unscaledTime + 1.8f;
        }

        private void Update()
        {
            if (_bubbleRect != null && _bubbleRect.gameObject.activeSelf &&
                Time.unscaledTime >= _hideAt)
            {
                _bubbleRect.gameObject.SetActive(false);
            }
        }
    }

    internal sealed class PrototypeFocusActionCard : MonoBehaviour
    {
        private enum CardPlacement
        {
            Right,
            Left,
            Above,
            Below
        }

        private const float CardWidth = 350f;
        private const float CardHeight = 70f;
        private const float CardHeightWithOperative = 96f;
        private const float HorizontalTargetGap = 48f;
        private const float VerticalTargetGap = 38f;
        private const float HorizontalInset = 24f;
        private const float TopInset = 128f;
        private const float BottomInset = 224f;
        private const float FollowSmoothTime = 0.075f;
        private static readonly Color SendEnabledColor =
            new(0.12f, 0.48f, 0.58f, 1f);
        private static readonly Color SendDisabledColor =
            new(0.16f, 0.2f, 0.21f, 1f);
        private static readonly Color SendEnabledTextColor = Color.white;
        private static readonly Color SendDisabledTextColor =
            new(0.54f, 0.6f, 0.6f, 1f);

        private RectTransform _canvasRect;
        private RectTransform _cardRect;
        private Camera _camera;
        private IPrototypeFocusCardTarget _trackedTarget;
        private Button _sendButton;
        private Button _cancelButton;
        private Button _abortButton;
        private Text _sendLabel;
        private string _defaultSendLabel;
        private Text _operativeLabel;
        private Button _highlightedButton;
        private Color _highlightBaseColor;
        private AttemptPhase _phase;
        private bool _abortVisible = true;
        private CardPlacement _placement = CardPlacement.Right;
        private bool _placementChosen;
        private bool _positionInitialized;
        private Vector2 _positionVelocity;
        private PrototypeFocusCardSide _placementPreference =
            PrototypeFocusCardSide.Auto;

        public void Initialize(
            Canvas canvas,
            Camera camera,
            Action send,
            Action cancel,
            Action abort,
            string sendLabel = "STEAL PHONE")
        {
            _canvasRect = canvas.GetComponent<RectTransform>();
            _camera = camera;

            var card = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Focus Action Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(CardWidth, CardHeight),
                new Color(0.025f, 0.06f, 0.065f, 0.96f));
            _cardRect = card.GetComponent<RectTransform>();

            _sendButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Send Button",
                sendLabel,
                new Vector2(-61f, 35f),
                new Vector2(196f, 48f),
                SendEnabledColor,
                send);
            _sendLabel = _sendButton.transform.Find("Label")?.
                GetComponent<Text>();
            _defaultSendLabel = string.IsNullOrWhiteSpace(sendLabel)
                ? "STEAL PHONE"
                : sendLabel.Trim().ToUpperInvariant();
            _cancelButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Cancel Button",
                "CANCEL",
                new Vector2(103f, 35f),
                new Vector2(112f, 48f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Abort Button",
                "ABORT",
                new Vector2(0f, 35f),
                new Vector2(250f, 52f),
                new Color(0.52f, 0.18f, 0.18f, 1f),
                abort);
            SetButtonFontSize(_sendButton, 24);
            SetButtonFontSize(_cancelButton, 23);
            SetButtonFontSize(_abortButton, 24);

            _operativeLabel = PrototypeUIFactory.CreateText(
                card.transform,
                "Focus Operative Label",
                string.Empty,
                21,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -7f),
                new Vector2(330f, 26f),
                new Color(1f, 0.74f, 0.28f, 1f));
            _operativeLabel.gameObject.SetActive(false);

            _phase = AttemptPhase.Observe;
            RefreshVisibility();
        }

        public void SetTrackedTarget(IPrototypeFocusCardTarget target)
        {
            if (ReferenceEquals(_trackedTarget, target))
            {
                RefreshVisibility();
                return;
            }

            _trackedTarget = target;
            _placementPreference = NormalizeSide(
                target?.PreferredFocusCardSide ?? PrototypeFocusCardSide.Auto);
            _placementChosen = false;
            _positionInitialized = false;
            _positionVelocity = Vector2.zero;
            RefreshVisibility();
            UpdatePosition();
        }

        public void SetPhase(AttemptPhase phase)
        {
            _phase = phase;
            _abortVisible = true;
            RefreshVisibility();
        }

        public void SetOperativeLabel(string operative)
        {
            if (_operativeLabel == null || _cardRect == null)
            {
                return;
            }

            var hasOperative = !string.IsNullOrWhiteSpace(operative);
            _operativeLabel.text = hasOperative
                ? $"YOUR THIEF: {operative.Trim().ToUpperInvariant()}"
                : string.Empty;
            _operativeLabel.gameObject.SetActive(hasOperative);
            var height = hasOperative ? CardHeightWithOperative : CardHeight;
            _cardRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

            var buttonY = hasOperative ? 33f : 35f;
            SetButtonY(_sendButton, buttonY);
            SetButtonY(_cancelButton, buttonY);
            SetButtonY(_abortButton, buttonY);
        }

        public void SetSendInteractable(bool interactable)
        {
            if (_sendButton != null)
            {
                _sendButton.interactable = interactable;
                var color = interactable
                    ? SendEnabledColor
                    : SendDisabledColor;
                _sendButton.image.color = color;
                _sendButton.GetComponent<PrototypeButtonHoverFeedback>()?.
                    SetBaseColor(color);
            }
            if (_sendLabel != null)
            {
                _sendLabel.color = interactable
                    ? SendEnabledTextColor
                    : SendDisabledTextColor;
            }
        }

        public void SetSendLabel(string label)
        {
            if (_sendLabel != null)
            {
                var normalized = string.IsNullOrWhiteSpace(label)
                    ? _defaultSendLabel
                    : label.Trim().ToUpperInvariant();
                _sendLabel.text = normalized;
                _sendLabel.fontSize = normalized.Length > 14 ? 20 : 24;
            }
        }

        public void SetAbortVisible(bool visible)
        {
            _abortVisible = visible;
            RefreshVisibility();
        }

        public void SetHighlight(TutorialActionHighlight highlight)
        {
            if (_highlightedButton != null)
            {
                _highlightedButton.image.color = _highlightBaseColor;
            }

            _highlightedButton = highlight switch
            {
                TutorialActionHighlight.Send => _sendButton,
                TutorialActionHighlight.Abort => _abortButton,
                _ => null
            };

            if (_highlightedButton != null)
            {
                _highlightBaseColor = _highlightedButton.image.color;
            }
        }

        private void LateUpdate()
        {
            RefreshVisibility();
            UpdatePosition();
            UpdateHighlight();
        }

        private void RefreshVisibility()
        {
            if (_cardRect == null)
            {
                return;
            }

            var targetTransform = _trackedTarget?.FocusTransform;
            var hasTarget = targetTransform != null &&
                            targetTransform.gameObject.activeInHierarchy;
            var showFocus = _phase == AttemptPhase.Focus;
            var showAbort = (_phase == AttemptPhase.Approaching ||
                             _phase == AttemptPhase.Stealing) &&
                            _abortVisible;

            _sendButton.gameObject.SetActive(hasTarget && showFocus);
            _cancelButton.gameObject.SetActive(hasTarget && showFocus);
            _abortButton.gameObject.SetActive(hasTarget && showAbort);
            _cardRect.gameObject.SetActive(hasTarget && (showFocus || showAbort));
        }

        private void UpdatePosition()
        {
            if (_cardRect == null || !_cardRect.gameObject.activeSelf ||
                _trackedTarget == null || _canvasRect == null)
            {
                return;
            }

            var camera = _camera != null ? _camera : Camera.main;
            if (camera == null)
            {
                _cardRect.gameObject.SetActive(false);
                return;
            }

            if (!TryGetTargetLocalBounds(camera, out var targetBounds))
            {
                _cardRect.gameObject.SetActive(false);
                return;
            }

            var canvasBounds = _canvasRect.rect;
            var currentHeight = _operativeLabel != null &&
                                _operativeLabel.gameObject.activeSelf
                ? CardHeightWithOperative
                : CardHeight;
            var safeLeft = canvasBounds.xMin + HorizontalInset;
            var safeRight = canvasBounds.xMax - HorizontalInset;
            var safeBottom = canvasBounds.yMin + BottomInset;
            var safeTop = canvasBounds.yMax - TopInset;
            var safeBounds = Rect.MinMaxRect(
                safeLeft,
                safeBottom,
                safeRight,
                safeTop);

            if (!_placementChosen)
            {
                _placement = _placementPreference == PrototypeFocusCardSide.Auto
                    ? ChoosePlacement(
                        targetBounds,
                        safeBounds,
                        currentHeight,
                        camera)
                    : PreferredPlacement(_placementPreference);
                _placementChosen = true;
            }

            var desired = PlacementCenter(
                _placement,
                targetBounds,
                currentHeight);
            desired.x = Mathf.Clamp(
                desired.x,
                safeLeft + CardWidth * 0.5f,
                safeRight - CardWidth * 0.5f);
            desired.y = Mathf.Clamp(
                desired.y,
                safeBottom + currentHeight * 0.5f,
                safeTop - currentHeight * 0.5f);

            if (!_positionInitialized)
            {
                _cardRect.anchoredPosition = desired;
                _positionInitialized = true;
            }
            else
            {
                _cardRect.anchoredPosition = Vector2.SmoothDamp(
                    _cardRect.anchoredPosition,
                    desired,
                    ref _positionVelocity,
                    FollowSmoothTime,
                    Mathf.Infinity,
                    Time.unscaledDeltaTime);
            }

        }

        private CardPlacement ChoosePlacement(
            Rect targetBounds,
            Rect safeBounds,
            float cardHeight,
            Camera camera)
        {
            var placements = new[]
            {
                CardPlacement.Right,
                CardPlacement.Left,
                CardPlacement.Above,
                CardPlacement.Below
            };
            var focusTargets = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            var bestPlacement = CardPlacement.Right;
            var bestScore = float.PositiveInfinity;

            for (var index = 0; index < placements.Length; index++)
            {
                var placement = placements[index];
                var center = PlacementCenter(placement, targetBounds, cardHeight);
                var cardBounds = Rect.MinMaxRect(
                    center.x - CardWidth * 0.5f,
                    center.y - cardHeight * 0.5f,
                    center.x + CardWidth * 0.5f,
                    center.y + cardHeight * 0.5f);
                var score = index * 2f + OverflowPenalty(cardBounds, safeBounds);

                foreach (var behaviour in focusTargets)
                {
                    if (behaviour is not IPrototypeFocusCardTarget focusTarget ||
                        ReferenceEquals(focusTarget, _trackedTarget) ||
                        !focusTarget.TryGetFocusVisualBounds(out var worldBounds) ||
                        !TryWorldBoundsToCanvasRect(camera, worldBounds, out var personBounds))
                    {
                        continue;
                    }

                    if (!cardBounds.Overlaps(personBounds))
                    {
                        continue;
                    }

                    var overlapWidth = Mathf.Min(cardBounds.xMax, personBounds.xMax) -
                                       Mathf.Max(cardBounds.xMin, personBounds.xMin);
                    var overlapHeight = Mathf.Min(cardBounds.yMax, personBounds.yMax) -
                                        Mathf.Max(cardBounds.yMin, personBounds.yMin);
                    score += 100000f +
                             Mathf.Max(0f, overlapWidth) * Mathf.Max(0f, overlapHeight);
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    bestPlacement = placement;
                }
            }

            return bestPlacement;
        }

        private static Vector2 PlacementCenter(
            CardPlacement placement,
            Rect targetBounds,
            float cardHeight)
        {
            return placement switch
            {
                CardPlacement.Left => new Vector2(
                    targetBounds.xMin - HorizontalTargetGap - CardWidth * 0.5f,
                    targetBounds.center.y),
                CardPlacement.Above => new Vector2(
                    targetBounds.center.x,
                    targetBounds.yMax + VerticalTargetGap + cardHeight * 0.5f),
                CardPlacement.Below => new Vector2(
                    targetBounds.center.x,
                    targetBounds.yMin - VerticalTargetGap - cardHeight * 0.5f),
                _ => new Vector2(
                    targetBounds.xMax + HorizontalTargetGap + CardWidth * 0.5f,
                    targetBounds.center.y)
            };
        }

        private static float OverflowPenalty(Rect cardBounds, Rect safeBounds)
        {
            var overflow =
                Mathf.Max(0f, safeBounds.xMin - cardBounds.xMin) +
                Mathf.Max(0f, cardBounds.xMax - safeBounds.xMax) +
                Mathf.Max(0f, safeBounds.yMin - cardBounds.yMin) +
                Mathf.Max(0f, cardBounds.yMax - safeBounds.yMax);
            return overflow * 10000f;
        }

        private bool TryGetTargetLocalBounds(Camera camera, out Rect bounds)
        {
            if (_trackedTarget != null &&
                _trackedTarget.TryGetFocusVisualBounds(out var worldBounds))
            {
                return TryWorldBoundsToCanvasRect(camera, worldBounds, out bounds);
            }

            var targetTransform = _trackedTarget?.FocusTransform;
            if (targetTransform == null)
            {
                bounds = default;
                return false;
            }

            var fallback = new Bounds(
                targetTransform.position + Vector3.up * 0.75f,
                new Vector3(0.9f, 1.5f, 0.1f));
            return TryWorldBoundsToCanvasRect(camera, fallback, out bounds);
        }

        private bool TryWorldBoundsToCanvasRect(
            Camera camera,
            Bounds worldBounds,
            out Rect bounds)
        {
            bounds = default;
            var worldCorners = new[]
            {
                new Vector3(worldBounds.min.x, worldBounds.min.y, worldBounds.center.z),
                new Vector3(worldBounds.min.x, worldBounds.max.y, worldBounds.center.z),
                new Vector3(worldBounds.max.x, worldBounds.min.y, worldBounds.center.z),
                new Vector3(worldBounds.max.x, worldBounds.max.y, worldBounds.center.z)
            };
            var min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

            foreach (var corner in worldCorners)
            {
                var screenPoint = camera.WorldToScreenPoint(corner);
                if (screenPoint.z < 0f ||
                    !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        _canvasRect,
                        screenPoint,
                        null,
                        out var localPoint))
                {
                    return false;
                }

                min = Vector2.Min(min, localPoint);
                max = Vector2.Max(max, localPoint);
            }

            bounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            return true;
        }

        private static void SetButtonY(Button button, float y)
        {
            if (button == null)
            {
                return;
            }

            var rect = button.GetComponent<RectTransform>();
            var position = rect.anchoredPosition;
            position.y = y;
            rect.anchoredPosition = position;
        }

        private static void SetButtonFontSize(Button button, int fontSize)
        {
            var label = button != null
                ? button.GetComponentInChildren<Text>()
                : null;
            if (label != null)
            {
                label.fontSize = fontSize;
            }
        }

        private static CardPlacement PreferredPlacement(
            PrototypeFocusCardSide preference)
        {
            return preference switch
            {
                PrototypeFocusCardSide.West => CardPlacement.Left,
                PrototypeFocusCardSide.North => CardPlacement.Above,
                PrototypeFocusCardSide.South => CardPlacement.Below,
                _ => CardPlacement.Right
            };
        }

        private static PrototypeFocusCardSide NormalizeSide(
            PrototypeFocusCardSide side)
        {
            return side is PrototypeFocusCardSide.Auto or
                PrototypeFocusCardSide.North or
                PrototypeFocusCardSide.South or
                PrototypeFocusCardSide.East or
                PrototypeFocusCardSide.West
                ? side
                : PrototypeFocusCardSide.Auto;
        }

        private void UpdateHighlight()
        {
            if (_highlightedButton == null ||
                !_highlightedButton.gameObject.activeInHierarchy)
            {
                return;
            }

            var pulse = (Mathf.Sin(Time.unscaledTime * 8f) + 1f) * 0.5f;
            _highlightedButton.image.color = Color.Lerp(
                _highlightBaseColor,
                new Color(1f, 0.82f, 0.12f, 1f),
                0.4f + pulse * 0.6f);
        }
    }
}
