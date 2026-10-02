using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public enum TutorialActionHighlight
    {
        None,
        Send,
        Abort
    }

    public sealed class PrototypeHUD : MonoBehaviour
    {
        private const float TutorialBaseHeight = 220f;
        private const float ContextFeedbackDuration = 2.25f;

        private Canvas _canvas;
        private RectTransform _canvasRect;
        private Text _instruction;
        private GameObject _instructionBacking;
        private Text _feedback;
        private GameObject _feedbackBackground;
        private PrototypeFocusActionCard _focusActionCard;
        private Button _restartButton;
        private GameObject _stealPanel;
        private RectTransform _stealFill;
        private GameObject _tutorialPanel;
        private RectTransform _tutorialPanelRect;
        private Text _tutorialLabel;
        private Text _tutorialText;
        private Button _continueButton;
        private float _contextFeedbackHideAt;
        private Vector2 _feedbackDesiredPosition = new Vector2(0f, 220f);
        private bool _feedbackIsCaught;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart,
            Action continueTutorial)
        {
            _canvas = canvas;
            _canvasRect = canvas.GetComponent<RectTransform>();
            _instructionBacking = PrototypeUIFactory.CreatePanel(canvas.transform,
                "Tutorial Instruction Background", new Vector2(.5f, 0f), new Vector2(.5f, 0f),
                new Vector2(0f, 48f), new Vector2(960f, 64f), MineNowUITheme.Ink);
            _instructionBacking.GetComponent<Image>().raycastTarget = false;
            _instruction = PrototypeUIFactory.CreateText(_instructionBacking.transform,
                "Instruction", string.Empty, 24, TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, new Vector2(.5f, .5f), Vector2.zero,
                Vector2.zero, MineNowUITheme.Paper);
            _instruction.lineSpacing = 1.32f;
            _instruction.rectTransform.offsetMin = new Vector2(20f, 12f);
            _instruction.rectTransform.offsetMax = new Vector2(-20f, -12f);

            _restartButton = PrototypeUIFactory.CreateButton(
                canvas.transform,
                "Restart Button",
                "RESTART",
                new Vector2(0f, 92f),
                new Vector2(320f, 88f),
                MineNowUITheme.Orange,
                restart, MineNowUITheme.Ink);
            MineNowUITheme.ApplyFont(_restartButton.GetComponentInChildren<Text>(), 700);
            MineNowUITheme.ConfigurePrimaryButton(_restartButton, MineNowUITheme.Surface.Dark);

            _focusActionCard =
                canvas.gameObject.AddComponent<PrototypeFocusActionCard>();
            _focusActionCard.Initialize(
                canvas,
                Camera.main,
                send,
                cancel,
                abort);

            CreateStealProgress(canvas);
            CreateTutorialPanel(canvas, continueTutorial);
            _focusActionCard.SetOccludingPanels(_tutorialPanelRect,
                _instructionBacking.GetComponent<RectTransform>(),
                _stealPanel.GetComponent<RectTransform>());

            _feedbackBackground = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Caught Feedback Background",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 220f),
                new Vector2(310f, 70f),
                MineNowUITheme.Missed);
            _feedbackBackground.GetComponent<Image>().raycastTarget = false;

            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Feedback",
                string.Empty,
                38,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 220f),
                new Vector2(920f, 80f),
                MineNowUITheme.Paper);

            _feedbackBackground.SetActive(false);
            SetPhase(AttemptPhase.Observe, string.Empty);
            LayoutBottomPanels();
        }

        public void SetPhase(AttemptPhase phase, string feedback)
        {
            _focusActionCard.SetPhase(phase);
            _restartButton.gameObject.SetActive(phase == AttemptPhase.Resolved);
            _stealPanel.SetActive(phase == AttemptPhase.Stealing);

            _instruction.text = phase switch
            {
                AttemptPhase.Observe => "Select a target to enter Focus Mode",
                AttemptPhase.Focus => "Watch the person, then choose STEAL PHONE or CANCEL",
                AttemptPhase.Approaching => "Keep watching. Abort if the situation changes.",
                AttemptPhase.Stealing => "Stealing… Keep watching and Abort if needed.",
                AttemptPhase.Resolved => string.Empty,
                _ => string.Empty
            };
            LayoutInstruction();
            LayoutBottomPanels();
            var caught = string.Equals(
                feedback?.Trim(),
                "CAUGHT!",
                StringComparison.OrdinalIgnoreCase);
            _feedbackBackground.SetActive(caught);
            _feedbackIsCaught = caught;
            _feedback.fontSize = 38;
            _feedbackDesiredPosition = new Vector2(0f, 220f);
            _feedback.color = caught
                ? Color.white
                : MineNowUITheme.Paper;
            _feedback.text = feedback;
            _contextFeedbackHideAt = 0f;
            LayoutFeedback();
        }

        public void SetActionTarget(IPrototypeFocusCardTarget target)
        {
            _focusActionCard?.SetTrackedTarget(target);
        }

        public void SetFeedback(string feedback)
        {
            _feedbackBackground.SetActive(false);
            _feedbackIsCaught = false;
            _feedback.fontSize = 30;
            _feedbackDesiredPosition = new Vector2(0f, 220f);
            _feedback.color = MineNowUITheme.Paper;
            _feedback.text = feedback ?? string.Empty;
            _contextFeedbackHideAt = string.IsNullOrWhiteSpace(feedback)
                ? 0f
                : Time.unscaledTime + ContextFeedbackDuration;
            LayoutFeedback();
        }

        public void SetContextFeedback(string feedback, Vector2 screenPosition)
        {
            if (_feedback == null || _canvasRect == null)
            {
                return;
            }

            _feedbackBackground.SetActive(false);
            _feedbackIsCaught = false;
            _feedback.fontSize = 29;
            _feedback.color = MineNowUITheme.Paper;
            _feedback.text = feedback ?? string.Empty;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    screenPosition,
                    null,
                    out var localPoint))
            {
                var bounds = _canvasRect.rect;
                localPoint.x = Mathf.Clamp(localPoint.x, bounds.xMin + 310f, bounds.xMax - 310f);
                localPoint.y = Mathf.Clamp(localPoint.y + 72f, bounds.yMin + 120f, bounds.yMax - 190f);
                _feedbackDesiredPosition = localPoint;
            }

            _contextFeedbackHideAt = Time.unscaledTime + ContextFeedbackDuration;
            LayoutFeedback();
        }

        public void SetInstruction(string instruction)
        {
            if (_instruction != null)
            {
                _instruction.text = instruction;
                LayoutInstruction();
                LayoutBottomPanels();
            }
        }

        public void SetInstructionVisible(bool visible)
        {
            if (_instruction != null)
            {
                _instruction.gameObject.SetActive(visible);
                _instructionBacking.SetActive(visible);
                LayoutBottomPanels();
            }
        }

        public void HideWorldPrompt()
        {
        }

        public void SetStealProgress(float normalizedProgress)
        {
            if (_stealFill == null)
            {
                return;
            }

            var anchors = _stealFill.anchorMax;
            anchors.x = Mathf.Clamp01(normalizedProgress);
            _stealFill.anchorMax = anchors;
        }

        public void SetTutorialMessage(string message)
        {
            _tutorialPanel.SetActive(true);
            _tutorialText.text = message;
            LayoutTutorialPanel();
        }

        public void SetTutorialHeading(string heading)
        {
            if (_tutorialLabel != null)
            {
                _tutorialLabel.text = string.IsNullOrWhiteSpace(heading)
                    ? "TUTORIAL"
                    : heading.Trim().ToUpperInvariant();
            }
        }

        public void HideTutorialMessage()
        {
            _tutorialPanel.SetActive(false);
            SetContinueVisible(false);
            SetActionHighlight(TutorialActionHighlight.None);
            LayoutFeedback();
        }

        public void SetContinueVisible(bool visible)
        {
            if (_continueButton != null)
            {
                _continueButton.gameObject.SetActive(visible);
            }

            LayoutTutorialPanel();
            if (visible && _restartButton != null)
            {
                _restartButton.gameObject.SetActive(false);
            }
        }

        public void SetContinueLabel(string label)
        {
            if (_continueButton == null)
            {
                return;
            }

            var labelText = _continueButton.GetComponentInChildren<Text>(true);
            if (labelText != null)
            {
                labelText.text = string.IsNullOrWhiteSpace(label)
                    ? "CONTINUE"
                    : label.Trim().ToUpperInvariant();
            }
        }

        public void SetSendEnabled(bool enabled)
        {
            _focusActionCard?.SetSendInteractable(enabled);
        }

        public void SetAbortVisible(bool visible)
        {
            _focusActionCard?.SetAbortVisible(visible);
        }

        public void SetRestartLabel(string label)
        {
            if (_restartButton != null)
            {
                var text = _restartButton.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = label;
                }
            }
        }

        public void SetActionHighlight(TutorialActionHighlight highlight)
        {
            _focusActionCard?.SetHighlight(highlight);
        }

        public void SetActionOperative(string operative)
        {
            _focusActionCard?.SetOperativeLabel(operative);
        }

        private void Update()
        {
            if (_contextFeedbackHideAt > 0f && Time.unscaledTime >= _contextFeedbackHideAt)
            {
                _feedback.text = string.Empty;
                _contextFeedbackHideAt = 0f;
                LayoutFeedback();
            }
        }

        private void LateUpdate()
        {
            if (_feedback != null && !string.IsNullOrWhiteSpace(_feedback.text))
                LayoutFeedback();
        }

        private void CreateStealProgress(Canvas canvas)
        {
            _stealPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Steal Progress Panel",
                new Vector2(.5f, 0f),
                new Vector2(.5f, 0f),
                new Vector2(0f, 48f),
                new Vector2(420f, 64f),
                MineNowUITheme.Ink);

            PrototypeUIFactory.CreateText(
                _stealPanel.transform,
                "Steal Label",
                "STEALING…",
                22,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(20f, -6f),
                new Vector2(160f, 30f),
                new Color(0.9f, 0.96f, 0.94f, 1f));

            var track = PrototypeUIFactory.CreatePanel(
                _stealPanel.transform,
                "Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(380f, 12f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject("Progress Fill", typeof(RectTransform), typeof(Image));
            _stealFill = fillObject.GetComponent<RectTransform>();
            _stealFill.SetParent(track.transform, false);
            _stealFill.anchorMin = Vector2.zero;
            _stealFill.anchorMax = new Vector2(0f, 1f);
            _stealFill.pivot = new Vector2(0f, 0.5f);
            _stealFill.offsetMin = Vector2.zero;
            _stealFill.offsetMax = Vector2.zero;
            fillObject.GetComponent<Image>().color = MineNowUITheme.Orange;
            SetStealProgress(0f);
        }

        private void LayoutInstruction()
        {
            _instructionBacking.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical, Mathf.Max(64f, Mathf.Ceil(_instruction.preferredHeight + 24f)));
        }

        private void LayoutBottomPanels()
        {
            if (_instructionBacking == null || _stealPanel == null) return;
            var instructionRect = _instructionBacking.GetComponent<RectTransform>();
            instructionRect.anchoredPosition = new Vector2(0f, 48f);
            var progressBottom = 48f;
            if (_instructionBacking.activeSelf)
                progressBottom += instructionRect.rect.height + 12f;
            _stealPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, progressBottom);
        }

        private void LayoutFeedback()
        {
            if (_feedback == null || _feedbackBackground == null || _canvasRect == null) return;
            var hasMessage = !string.IsNullOrWhiteSpace(_feedback.text);
            _feedbackBackground.SetActive(hasMessage);
            if (!hasMessage) return;

            var textRect = _feedback.rectTransform;
            var backgroundRect = _feedbackBackground.GetComponent<RectTransform>();
            var width = Mathf.Clamp(Mathf.Ceil(_feedback.preferredWidth) + 40f, 160f, 920f);
            textRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - 40f);
            var height = Mathf.Max(52f, Mathf.Ceil(_feedback.preferredHeight) + 24f);
            textRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height - 24f);
            backgroundRect.sizeDelta = new Vector2(width, height);
            _feedbackBackground.GetComponent<Image>().color = _feedbackIsCaught
                ? MineNowUITheme.Missed : MineNowUITheme.Ink;

            var desired = _feedbackDesiredPosition;
            var feedbackBounds = new Rect(desired - new Vector2(width, height) * .5f,
                new Vector2(width, height));
            if (_tutorialPanel != null && _tutorialPanel.activeInHierarchy)
            {
                var tutorialBounds = PrototypeUIFactory.GetRectInCanvas(_tutorialPanelRect, _canvasRect);
                if (feedbackBounds.Overlaps(tutorialBounds))
                    desired.y = tutorialBounds.yMin - 16f - height * .5f;
            }
            var canvasBounds = _canvasRect.rect;
            desired.x = Mathf.Clamp(desired.x, canvasBounds.xMin + width * .5f + 16f,
                canvasBounds.xMax - width * .5f - 16f);
            desired.y = Mathf.Clamp(desired.y, canvasBounds.yMin + height * .5f + 16f,
                canvasBounds.yMax - height * .5f - 16f);
            textRect.anchoredPosition = desired;
            backgroundRect.anchoredPosition = desired;
        }

        private void LayoutTutorialPanel()
        {
            if (_tutorialText == null || _tutorialPanelRect == null) return;
            Canvas.ForceUpdateCanvases();
            var bodyHeight = Mathf.Ceil(_tutorialText.preferredHeight);
            _tutorialText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight + 4f);
            var actionHeight = _continueButton != null && _continueButton.gameObject.activeSelf ? 100f : 0f;
            _tutorialPanelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                Mathf.Max(TutorialBaseHeight, 92f + bodyHeight + actionHeight + 40f));
            LayoutFeedback();
        }

        private void CreateTutorialPanel(Canvas canvas, Action continueTutorial)
        {
            _tutorialPanel = PrototypeUIFactory.CreatePanel(canvas.transform,
                "Tutorial Dialogue", Vector2.up, Vector2.up,
                new Vector2(336f, -38f), new Vector2(1040f, TutorialBaseHeight), MineNowUITheme.Ink);
            _tutorialPanelRect = _tutorialPanel.GetComponent<RectTransform>();
            _tutorialPanel.GetComponent<Image>().raycastTarget = false;
            _tutorialLabel = PrototypeUIFactory.CreateText(_tutorialPanel.transform,
                "Tutorial Label", "TUTORIAL", 32, TextAnchor.UpperLeft,
                Vector2.up, Vector2.up, Vector2.up, new Vector2(40f, -40f),
                new Vector2(960f, 48f), MineNowUITheme.Orange);
            MineNowUITheme.ApplyFont(_tutorialLabel, 700);
            _tutorialText = PrototypeUIFactory.CreateText(_tutorialPanel.transform,
                "Guide Text", string.Empty, 31, TextAnchor.UpperLeft,
                Vector2.up, Vector2.up, Vector2.up, new Vector2(40f, -92f),
                new Vector2(960f, 300f), MineNowUITheme.Paper);
            _tutorialText.lineSpacing = 1.35f;
            _continueButton = PrototypeUIFactory.CreateButton(_tutorialPanel.transform,
                "Tutorial Continue Button", "CONTINUE", Vector2.zero,
                new Vector2(304f, 76f), MineNowUITheme.Orange,
                continueTutorial, MineNowUITheme.Ink);
            var rect = _continueButton.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = Vector2.right;
            rect.pivot = Vector2.right;
            rect.anchoredPosition = new Vector2(-40f, 40f);
            var label = _continueButton.GetComponentInChildren<Text>();
            label.fontSize = 30;
            label.alignment = TextAnchor.MiddleLeft;
            label.rectTransform.offsetMin = new Vector2(28f, 0f);
            label.rectTransform.offsetMax = new Vector2(-70f, 0f);
            MineNowUITheme.ApplyFont(label, 700);
            MineNowUITheme.CreateArrow(_continueButton.transform, "Continue Arrow",
                new Vector2(1f, .5f), new Vector2(-40f, 0f), 34f, MineNowUITheme.Ink);
            MineNowUITheme.ConfigurePrimaryButton(_continueButton, MineNowUITheme.Surface.Dark);
            _continueButton.gameObject.SetActive(false);
            _tutorialPanel.SetActive(false);
        }
    }
}
