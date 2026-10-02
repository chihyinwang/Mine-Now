using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    /// <summary>
    /// One interaction treatment for runtime-created prototype buttons.
    /// Hover, keyboard focus and press are independent of persistent Report selection.
    /// Visual feedback never changes a button's hit rectangle or invokes its callback.
    /// </summary>
    internal sealed class PrototypeButtonHoverFeedback : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerUpHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler
    {
        private const float ResponseSpeed = 22f;
        private const float SubmitFeedbackDuration = .10f;
        private static readonly Vector2 PressOffset = new Vector2(0f, -2f);
        private RectTransform _rect;
        private Image _background;
        private Selectable _selectable;
        private Color _baseColor;
        private Color _normalText;
        private Color _hoverBackground;
        private Color _hoverText;
        private bool _themed;
        private bool _pointerInside;
        private bool _selected;
        private bool _keyboardFocus;
        private bool _pressed;
        private bool _tutorialEmphasis;
        private bool _underlineOnHover;
        private bool _visualsDirty = true;
        private float _submitPressedUntil;
        private Color _focusColor;
        private bool _focusInset;
        private Graphic[] _foregrounds = Array.Empty<Graphic>();
        private readonly Dictionary<Graphic, Vector2> _restPositions = new();
        private readonly Dictionary<TextMeshProUGUI, FontStyles> _textStyles = new();
        private MineNowButtonFocusGraphic _focusOutline;

        public void Initialize(Image background, Color baseColor)
        {
            if (_background == background && _rect != null && _baseColor == baseColor) return;
            _rect = transform as RectTransform;
            _background = background;
            _selectable = GetComponent<Selectable>();
            _baseColor = baseColor;
            ApplyImmediate();
        }

        public void Configure(Color normalText, Color hoverBackground, Color hoverText,
            Color focusColor, bool underlineOnHover, bool focusInset)
        {
            if (_themed && _normalText == normalText && _hoverBackground == hoverBackground &&
                _hoverText == hoverText && _focusColor == focusColor &&
                _underlineOnHover == underlineOnHover && _focusInset == focusInset)
            {
                RefreshVisuals();
                return;
            }
            _normalText = normalText;
            _hoverBackground = hoverBackground;
            _hoverText = hoverText;
            _focusColor = focusColor;
            _underlineOnHover = underlineOnHover;
            _focusInset = focusInset;
            _themed = true;
            if (_focusOutline == null)
            {
                var obj = new GameObject("Keyboard Focus", typeof(RectTransform),
                    typeof(CanvasRenderer));
                obj.transform.SetParent(transform, false);
                _focusOutline = obj.AddComponent<MineNowButtonFocusGraphic>();
                _focusOutline.raycastTarget = false;
            }
            var focusRect = _focusOutline.rectTransform;
            focusRect.anchorMin = Vector2.zero;
            focusRect.anchorMax = Vector2.one;
            focusRect.offsetMin = Vector2.one * (focusInset ? 8f : -8f);
            focusRect.offsetMax = -focusRect.offsetMin;
            _focusOutline.color = focusColor;
            _focusOutline.enabled = false;
            RefreshVisuals();
            ApplyImmediate();
        }

        private void OnTransformChildrenChanged() => _visualsDirty = true;

        private void OnEnable()
        {
            // Unity hot reload restores Graphic references but not Dictionaries.
            // Rebuild the rest-position cache before existing buttons resume.
            _visualsDirty = true;
            ApplyImmediate();
        }

        private void RefreshVisuals()
        {
            if (!_visualsDirty) return;
            _visualsDirty = false;
            var graphics = new List<Graphic>();
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
            {
                if (graphic == _background || graphic == _focusOutline ||
                    graphic is TMP_SubMeshUI) continue;
                graphics.Add(graphic);
                // Retain original positions when late-added glyphs refresh the cache.
                if (!_restPositions.ContainsKey(graphic))
                    _restPositions[graphic] = graphic.rectTransform.anchoredPosition;
                if (graphic is TextMeshProUGUI text && !_textStyles.ContainsKey(text))
                    _textStyles[text] = text.fontStyle;
            }
            _foregrounds = graphics.ToArray();
        }

        public void SetBaseColor(Color baseColor)
        {
            _baseColor = baseColor;
            ApplyImmediate();
        }

        public void SetTutorialEmphasis(bool emphasized) => _tutorialEmphasis = emphasized;

        private void Update()
        {
            if (_rect == null || _background == null) return;
            RefreshVisuals();
            var eventSystem = EventSystem.current;
            // Unity may retain selection while a button is temporarily hidden.
            _selected = eventSystem != null && eventSystem.currentSelectedGameObject == gameObject;
            var module = eventSystem == null ? null :
                eventSystem.currentInputModule as InputSystemUIInputModule;
            var submit = module?.submit?.action;
            var move = module?.move?.action;
            if (_selected && ((submit?.WasPerformedThisFrame() ?? false) ||
                (move?.WasPerformedThisFrame() ?? false))) _keyboardFocus = true;
            var interactable = _selectable == null || _selectable.IsInteractable();
            if (!interactable)
            {
                _pressed = _keyboardFocus = false;
                _submitPressedUntil = 0f;
            }
            var hovered = interactable && _pointerInside;
            var focused = interactable && _selected && _keyboardFocus;
            var pressed = interactable && (_pressed ||
                (focused && (submit?.IsPressed() ?? false)) ||
                Time.unscaledTime < _submitPressedUntil);
            var disabled = _selectable != null && !_selectable.interactable;
            var target = disabled && _themed ? MineNowUITheme.ActionDisabledBackground : hovered
                ? (_themed ? _hoverBackground : Color.Lerp(_baseColor, Color.white, .26f))
                : _baseColor;
            // Tutorial emphasis shares the same fill; hover has priority and
            // never leaves an independently coloured border outside the button.
            if (_tutorialEmphasis && interactable && !hovered && !focused && _themed)
            {
                var pulse = (Mathf.Sin(Time.unscaledTime * 8f) + 1f) * .5f;
                target = Color.Lerp(target, _hoverBackground, pulse * .18f);
            }
            if (pressed && target.a > 0f)
                target = Color.Lerp(target, new Color(0f, 0f, 0f, target.a), .12f);
            var blend = 1f - Mathf.Exp(-ResponseSpeed * Time.unscaledDeltaTime);
            // Hover never changes type size, weight, or the button's hit area.
            _background.color = Color.Lerp(_background.color, target, blend);
            if (_themed)
            {
                var foreground = disabled ? MineNowUITheme.ActionDisabledText :
                    hovered ? _hoverText : _normalText;
                ApplyForeground(foreground, hovered, pressed, blend);
                _focusOutline.enabled = focused;
            }
        }

        private void ApplyForeground(Color color, bool hovered, bool pressed, float blend)
        {
            foreach (var graphic in _foregrounds)
            {
                if (graphic == null) continue;
                graphic.color = Color.Lerp(graphic.color, color, blend);
                var position = _restPositions[graphic] + (pressed ? PressOffset : Vector2.zero);
                if (hovered && graphic is MineNowArrowGraphic) position += Vector2.right * 6f;
                graphic.rectTransform.anchoredPosition = Vector2.Lerp(
                    graphic.rectTransform.anchoredPosition, position, blend);
                if (graphic is TextMeshProUGUI text)
                    text.fontStyle = _textStyles[text] |
                        (_underlineOnHover && hovered ? FontStyles.Underline : FontStyles.Normal);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _pointerInside = true;
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            _pointerInside = false;
            _pressed = false;
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            _pressed = true;
            _keyboardFocus = false;
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) _pressed = false;
        }
        public void OnSelect(BaseEventData eventData)
        {
            _selected = true;
            _keyboardFocus = eventData is AxisEventData;
        }
        public void OnDeselect(BaseEventData eventData)
        {
            _selected = false;
            _keyboardFocus = false;
            _pressed = false;
            _submitPressedUntil = 0f;
        }
        public void OnMove(AxisEventData eventData)
        {
            // A retained selection can receive navigation without another OnSelect.
            // Selectable continues to own navigation; this only restores its focus cue.
            if (isActiveAndEnabled && (_selectable == null || _selectable.IsInteractable()))
                _keyboardFocus = true;
        }
        public void OnSubmit(BaseEventData eventData)
        {
            // Button owns activation. This handler adds only the visual quick-tap feedback.
            if (!isActiveAndEnabled || (_selectable != null && !_selectable.IsInteractable())) return;
            _keyboardFocus = true;
            _submitPressedUntil = Time.unscaledTime + SubmitFeedbackDuration;
        }
        private void OnDisable()
        {
            _pointerInside = _selected = _keyboardFocus = _pressed = false;
            _submitPressedUntil = 0f;
            ApplyImmediate();
        }
        private void ApplyImmediate()
        {
            if (_rect != null) _rect.localScale = Vector3.one;
            var disabled = _themed && _selectable != null && !_selectable.interactable;
            if (_background != null) _background.color = disabled
                ? MineNowUITheme.ActionDisabledBackground : _baseColor;
            if (!_themed) return;
            RefreshVisuals();
            ApplyForeground(disabled ? MineNowUITheme.ActionDisabledText : _normalText,
                false, false, 1f);
            if (_focusOutline != null) _focusOutline.enabled = false;
        }
    }

    /// <summary>A keyboard-only outline; it does not participate in pointer raycasts.</summary>
    internal sealed class MineNowButtonFocusGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            const float thickness = 4f;
            AddBar(mesh, new Rect(rect.xMin, rect.yMin, rect.width, thickness));
            AddBar(mesh, new Rect(rect.xMin, rect.yMax - thickness, rect.width, thickness));
            AddBar(mesh, new Rect(rect.xMin, rect.yMin + thickness, thickness,
                Mathf.Max(0f, rect.height - 2f * thickness)));
            AddBar(mesh, new Rect(rect.xMax - thickness, rect.yMin + thickness, thickness,
                Mathf.Max(0f, rect.height - 2f * thickness)));
        }

        private void AddBar(VertexHelper mesh, Rect rect)
        {
            var index = mesh.currentVertCount;
            mesh.AddVert(new Vector2(rect.xMin, rect.yMin), color, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin, rect.yMax), color, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMax), color, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMin), color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }

    internal static class PrototypeUIFactory
    {

        internal static Rect GetRectInCanvas(RectTransform rect, RectTransform canvas)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            var min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            foreach (var corner in corners)
            {
                var point = (Vector2)canvas.InverseTransformPoint(corner);
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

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
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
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
            labelText.characterSpacing = 0f;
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

        private static Font GetFont() => MineNowUITheme.GetLegacyBodyFont();

        private static TMP_FontAsset GetTmpFont(bool displayFont) => displayFont
            ? MineNowUITheme.GetDisplayFont()
            : MineNowUITheme.GetBodyFont();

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
                new Vector2(610f, 82f),
                MineNowUITheme.Ink);
            _bubbleRect = bubble.GetComponent<RectTransform>();
            _text = PrototypeUIFactory.CreateText(
                bubble.transform,
                "Context Feedback Text",
                string.Empty,
                29,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                MineNowUITheme.Paper);
            _text.rectTransform.offsetMin = new Vector2(24f, 16f);
            _text.rectTransform.offsetMax = new Vector2(-24f, -16f);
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
            _text.text = message ?? string.Empty;
            var height = Mathf.Max(82f, Mathf.Ceil(_text.preferredHeight + 32f));
            _bubbleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            var bounds = _canvasRect.rect;
            localPoint += new Vector2(0f, 76f);
            localPoint.x = Mathf.Clamp(localPoint.x, bounds.xMin + 315f, bounds.xMax - 315f);
            localPoint.y = Mathf.Clamp(localPoint.y, bounds.yMin + height * .5f + 8f,
                bounds.yMax - height * .5f - 8f);
            _bubbleRect.anchoredPosition = localPoint;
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
        private const float AbortCardWidth = 274f;
        private const float CardHeight = 70f;
        private const float CardHeightWithOperative = 96f;
        private const float HorizontalTargetGap = 48f;
        private const float VerticalTargetGap = 38f;
        private const float HorizontalInset = 24f;
        private const float TopInset = 128f;
        private const float BottomInset = 224f;
        private const float FollowSmoothTime = 0.075f;
        private static readonly Color SendEnabledColor = MineNowUITheme.Orange;
        private static readonly Color SendDisabledColor = MineNowUITheme.ActionDisabledBackground;
        private static readonly Color SendEnabledTextColor = MineNowUITheme.Ink;
        private static readonly Color SendDisabledTextColor = MineNowUITheme.ActionDisabledText;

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
        private PrototypeButtonHoverFeedback _highlightFeedback;
        private RectTransform[] _occludingPanels = Array.Empty<RectTransform>();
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
                MineNowUITheme.Ink);
            _cardRect = card.GetComponent<RectTransform>();

            _sendButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Send Button",
                sendLabel,
                new Vector2(-61f, 35f),
                new Vector2(196f, 48f),
                SendEnabledColor,
                send, SendEnabledTextColor);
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
                MineNowUITheme.Ink,
                cancel, MineNowUITheme.Paper);
            _abortButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Abort Button",
                "ABORT",
                new Vector2(0f, 35f),
                new Vector2(250f, 48f),
                MineNowUITheme.Orange,
                abort, MineNowUITheme.Ink);
            SetButtonFontSize(_sendButton, 24);
            SetButtonFontSize(_cancelButton, 23);
            SetButtonFontSize(_abortButton, 24);
            MineNowUITheme.ApplyFont(_sendLabel, 700);
            MineNowUITheme.ApplyFont(_cancelButton.GetComponentInChildren<Text>(), 600);
            MineNowUITheme.ApplyFont(_abortButton.GetComponentInChildren<Text>(), 600);
            _sendLabel.alignment = TextAnchor.MiddleCenter;
            _sendLabel.rectTransform.offsetMin = new Vector2(8f, 0f);
            _sendLabel.rectTransform.offsetMax = new Vector2(-8f, 0f);
            MineNowUITheme.ConfigureActionButton(_sendButton);
            MineNowUITheme.ConfigureSecondaryButton(_cancelButton,
                MineNowUITheme.Surface.Dark, filled: true);
            MineNowUITheme.ConfigureActionButton(_abortButton);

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
                new Vector2(326f, 26f),
                MineNowUITheme.Orange);
            _operativeLabel.gameObject.SetActive(false);

            _phase = AttemptPhase.Observe;
            RefreshVisibility();
        }

        public void SetOccludingPanels(params RectTransform[] panels)
        {
            _occludingPanels = panels ?? Array.Empty<RectTransform>();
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
                MineNowUITheme.ConfigureActionButton(_sendButton, interactable);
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
            _highlightFeedback?.SetTutorialEmphasis(false);
            _highlightedButton = highlight switch
            {
                TutorialActionHighlight.Send => _sendButton,
                TutorialActionHighlight.Abort => _abortButton,
                _ => null
            };
            _highlightFeedback = _highlightedButton == null ? null :
                _highlightedButton.GetComponent<PrototypeButtonHoverFeedback>();
            _highlightFeedback?.SetTutorialEmphasis(true);
        }

        private void LateUpdate()
        {
            RefreshVisibility();
            UpdatePosition();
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

            var width = showAbort ? AbortCardWidth : CardWidth;
            _cardRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            if (_operativeLabel != null)
                _operativeLabel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - 24f);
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
                safeLeft + _cardRect.rect.width * 0.5f,
                safeRight - _cardRect.rect.width * 0.5f);
            desired.y = Mathf.Clamp(
                desired.y,
                safeBottom + currentHeight * 0.5f,
                safeTop - currentHeight * 0.5f);

            desired = AvoidPanels(desired, currentHeight, safeBounds, targetBounds);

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
            // Smoothing must not pass through an instruction panel after it appears.
            var clearPosition = AvoidPanels(_cardRect.anchoredPosition,
                currentHeight, safeBounds, targetBounds);
            if (clearPosition != _cardRect.anchoredPosition)
            {
                _cardRect.anchoredPosition = clearPosition;
                _positionVelocity = Vector2.zero;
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
                    center.x - _cardRect.rect.width * 0.5f,
                    center.y - cardHeight * 0.5f,
                    center.x + _cardRect.rect.width * 0.5f,
                    center.y + cardHeight * 0.5f);
                var score = index * 2f + OverflowPenalty(cardBounds, safeBounds) + PanelOverlapPenalty(cardBounds);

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

        private Vector2 PlacementCenter(
            CardPlacement placement,
            Rect targetBounds,
            float cardHeight)
        {
            return placement switch
            {
                CardPlacement.Left => new Vector2(
                    targetBounds.xMin - HorizontalTargetGap - _cardRect.rect.width * 0.5f,
                    targetBounds.center.y),
                CardPlacement.Above => new Vector2(
                    targetBounds.center.x,
                    targetBounds.yMax + VerticalTargetGap + cardHeight * 0.5f),
                CardPlacement.Below => new Vector2(
                    targetBounds.center.x,
                    targetBounds.yMin - VerticalTargetGap - cardHeight * 0.5f),
                _ => new Vector2(
                    targetBounds.xMax + HorizontalTargetGap + _cardRect.rect.width * 0.5f,
                    targetBounds.center.y)
            };
        }

        private float PanelOverlapPenalty(Rect cardBounds)
        {
            var penalty = 0f;
            foreach (var panel in _occludingPanels)
            {
                if (panel == null || !panel.gameObject.activeInHierarchy) continue;
                var bounds = PrototypeUIFactory.GetRectInCanvas(panel, _canvasRect);
                bounds.xMin -= 16f; bounds.xMax += 16f;
                bounds.yMin -= 16f; bounds.yMax += 16f;
                if (cardBounds.Overlaps(bounds)) penalty += 10000000f;
            }
            return penalty;
        }

        private Vector2 AvoidPanels(Vector2 desired, float height, Rect safe, Rect target)
        {
            var half = new Vector2(_cardRect.rect.width * .5f, height * .5f);
            Rect BoundsAt(Vector2 center) => new Rect(center - half, half * 2f);
            Vector2 Clamp(Vector2 center) => new Vector2(
                Mathf.Clamp(center.x, safe.xMin + half.x, safe.xMax - half.x),
                Mathf.Clamp(center.y, safe.yMin + half.y, safe.yMax - half.y));
            if (PanelOverlapPenalty(BoundsAt(desired)) == 0f) return desired;
            var candidates = new System.Collections.Generic.List<Vector2> { desired };
            foreach (var panel in _occludingPanels)
            {
                if (panel == null || !panel.gameObject.activeInHierarchy) continue;
                var bounds = PrototypeUIFactory.GetRectInCanvas(panel, _canvasRect);
                candidates.Add(Clamp(new Vector2(desired.x, bounds.yMin - 16f - half.y)));
                candidates.Add(Clamp(new Vector2(desired.x, bounds.yMax + 16f + half.y)));
                candidates.Add(Clamp(new Vector2(bounds.xMin - 16f - half.x, desired.y)));
                candidates.Add(Clamp(new Vector2(bounds.xMax + 16f + half.x, desired.y)));
            }
            var best = desired;
            var bestScore = float.PositiveInfinity;
            foreach (var candidate in candidates)
            {
                var bounds = BoundsAt(candidate);
                var score = PanelOverlapPenalty(bounds) + (candidate - desired).sqrMagnitude;
                if (bounds.Overlaps(target)) score += 1000000f;
                if (score < bestScore) { best = candidate; bestScore = score; }
            }
            return best;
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


    }
}
