using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    internal static class PrototypeUIFactory
    {
        private static Font _font;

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

        public static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPosition,
            Vector2 size,
            Color background,
            Action callback)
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
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.72f, 0.72f, 0.72f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.onClick.AddListener(() => callback?.Invoke());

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
                Color.white);
            var labelRect = labelText.rectTransform;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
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

    internal sealed class PrototypeFocusActionCard : MonoBehaviour
    {
        private const float CardWidth = 460f;
        private const float CardHeight = 78f;
        private const float HorizontalInset = 24f;
        private const float TopInset = 128f;
        private const float BottomInset = 224f;

        private RectTransform _canvasRect;
        private RectTransform _cardRect;
        private Camera _camera;
        private Transform _trackedTarget;
        private Button _sendButton;
        private Button _cancelButton;
        private Button _abortButton;
        private Button _highlightedButton;
        private Color _highlightBaseColor;
        private AttemptPhase _phase;
        private bool _abortVisible = true;

        public void Initialize(
            Canvas canvas,
            Camera camera,
            Action send,
            Action cancel,
            Action abort,
            string sendLabel = "SEND")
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
                new Vector2(-112f, 10f),
                new Vector2(210f, 58f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _cancelButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Cancel Button",
                "CANCEL",
                new Vector2(112f, 10f),
                new Vector2(190f, 58f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                card.transform,
                "Focus Abort Button",
                "ABORT",
                new Vector2(0f, 10f),
                new Vector2(230f, 58f),
                new Color(0.52f, 0.18f, 0.18f, 1f),
                abort);

            _phase = AttemptPhase.Observe;
            RefreshVisibility();
        }

        public void SetTrackedTarget(Transform target)
        {
            _trackedTarget = target;
            RefreshVisibility();
            UpdatePosition();
        }

        public void SetPhase(AttemptPhase phase)
        {
            _phase = phase;
            _abortVisible = true;
            RefreshVisibility();
        }

        public void SetSendInteractable(bool interactable)
        {
            if (_sendButton != null)
            {
                _sendButton.interactable = interactable;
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

            var hasTarget = _trackedTarget != null &&
                            _trackedTarget.gameObject.activeInHierarchy;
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

            var screenPoint = camera.WorldToScreenPoint(
                _trackedTarget.position + Vector3.up * 1.65f);
            if (screenPoint.z < 0f ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenPoint,
                    null,
                    out var localPoint))
            {
                _cardRect.gameObject.SetActive(false);
                return;
            }

            localPoint.y += CardHeight * 0.5f + 10f;
            var canvasBounds = _canvasRect.rect;
            localPoint.x = Mathf.Clamp(
                localPoint.x,
                canvasBounds.xMin + HorizontalInset + CardWidth * 0.5f,
                canvasBounds.xMax - HorizontalInset - CardWidth * 0.5f);
            localPoint.y = Mathf.Clamp(
                localPoint.y,
                canvasBounds.yMin + BottomInset + CardHeight * 0.5f,
                canvasBounds.yMax - TopInset - CardHeight * 0.5f);
            _cardRect.anchoredPosition = localPoint;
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
