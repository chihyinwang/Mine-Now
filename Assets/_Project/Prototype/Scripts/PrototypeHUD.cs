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
        private const float TutorialBaseHeight = 170f;
        private const float TutorialTextVerticalPadding = 64f;
        private const float TutorialAccentInset = 24f;
        private const float ContextFeedbackDuration = 2.25f;

        private Canvas _canvas;
        private RectTransform _canvasRect;
        private Text _instruction;
        private Text _feedback;
        private GameObject _feedbackBackground;
        private PrototypeFocusActionCard _focusActionCard;
        private Button _restartButton;
        private GameObject _stealPanel;
        private RectTransform _stealFill;
        private GameObject _tutorialPanel;
        private RectTransform _tutorialPanelRect;
        private RectTransform _tutorialAccentRect;
        private Text _tutorialLabel;
        private Text _tutorialText;
        private Button _continueButton;
        private float _contextFeedbackHideAt;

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
            _instruction = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Instruction",
                string.Empty,
                26,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 32f),
                new Vector2(920f, 44f),
                new Color(0.92f, 0.96f, 0.94f, 1f));

            _restartButton = PrototypeUIFactory.CreateButton(
                canvas.transform,
                "Restart Button",
                "RESTART",
                new Vector2(0f, 74f),
                new Vector2(220f, 58f),
                new Color(0.22f, 0.36f, 0.25f, 1f),
                restart);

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

            _feedbackBackground = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Caught Feedback Background",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 220f),
                new Vector2(310f, 70f),
                new Color(0.72f, 0.06f, 0.08f, 0.96f));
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
                new Color(1f, 0.96f, 0.77f, 1f));

            _feedbackBackground.SetActive(false);
            SetPhase(AttemptPhase.Observe, string.Empty);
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
            var caught = string.Equals(
                feedback?.Trim(),
                "CAUGHT!",
                StringComparison.OrdinalIgnoreCase);
            _feedbackBackground.SetActive(caught);
            _feedback.fontSize = 38;
            _feedback.rectTransform.anchoredPosition = new Vector2(0f, 220f);
            _feedback.color = caught
                ? Color.white
                : new Color(1f, 0.96f, 0.77f, 1f);
            _feedback.text = feedback;
            _contextFeedbackHideAt = 0f;
        }

        public void SetActionTarget(IPrototypeFocusCardTarget target)
        {
            _focusActionCard?.SetTrackedTarget(target);
        }

        public void SetFeedback(string feedback)
        {
            _feedbackBackground.SetActive(false);
            _feedback.fontSize = 30;
            _feedback.rectTransform.anchoredPosition = new Vector2(0f, 220f);
            _feedback.color = new Color(1f, 0.96f, 0.77f, 1f);
            _feedback.text = feedback ?? string.Empty;
            _contextFeedbackHideAt = string.IsNullOrWhiteSpace(feedback)
                ? 0f
                : Time.unscaledTime + ContextFeedbackDuration;
        }

        public void SetContextFeedback(string feedback, Vector2 screenPosition)
        {
            if (_feedback == null || _canvasRect == null)
            {
                return;
            }

            _feedbackBackground.SetActive(false);
            _feedback.fontSize = 29;
            _feedback.color = new Color(1f, 0.96f, 0.77f, 1f);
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
                _feedback.rectTransform.anchoredPosition = localPoint;
            }

            _contextFeedbackHideAt = Time.unscaledTime + ContextFeedbackDuration;
        }

        public void SetInstruction(string instruction)
        {
            if (_instruction != null)
            {
                _instruction.text = instruction;
            }
        }

        public void SetInstructionVisible(bool visible)
        {
            if (_instruction != null)
            {
                _instruction.gameObject.SetActive(visible);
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
            Canvas.ForceUpdateCanvases();

            var requiredHeight = Mathf.Max(
                TutorialBaseHeight,
                Mathf.Ceil(_tutorialText.preferredHeight +
                           TutorialTextVerticalPadding));
            _tutorialPanelRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                requiredHeight);
            _tutorialAccentRect.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                requiredHeight - TutorialAccentInset);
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
        }

        public void SetContinueVisible(bool visible)
        {
            if (_continueButton != null)
            {
                _continueButton.gameObject.SetActive(visible);
            }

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
            }
        }

        private void CreateStealProgress(Canvas canvas)
        {
            _stealPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Steal Progress Panel",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 178f),
                new Vector2(620f, 72f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));

            PrototypeUIFactory.CreateText(
                _stealPanel.transform,
                "Steal Label",
                "STEALING…",
                22,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(22f, -10f),
                new Vector2(160f, 30f),
                new Color(0.9f, 0.96f, 0.94f, 1f));

            var track = PrototypeUIFactory.CreatePanel(
                _stealPanel.transform,
                "Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 13f),
                new Vector2(576f, 22f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject("Progress Fill", typeof(RectTransform), typeof(Image));
            _stealFill = fillObject.GetComponent<RectTransform>();
            _stealFill.SetParent(track.transform, false);
            _stealFill.anchorMin = Vector2.zero;
            _stealFill.anchorMax = new Vector2(0f, 1f);
            _stealFill.pivot = new Vector2(0f, 0.5f);
            _stealFill.offsetMin = Vector2.zero;
            _stealFill.offsetMax = Vector2.zero;
            fillObject.GetComponent<Image>().color = new Color(0.18f, 0.78f, 0.86f, 1f);
            SetStealProgress(0f);
        }

        private void CreateTutorialPanel(Canvas canvas, Action continueTutorial)
        {
            _tutorialPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Tutorial Dialogue",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -24f),
                new Vector2(1040f, TutorialBaseHeight),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));
            _tutorialPanelRect =
                _tutorialPanel.GetComponent<RectTransform>();
            _tutorialPanel.GetComponent<Image>().raycastTarget = false;

            var accent = PrototypeUIFactory.CreatePanel(
                _tutorialPanel.transform,
                "Tutorial Accent",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0f),
                new Vector2(
                    7f,
                    TutorialBaseHeight - TutorialAccentInset),
                new Color(0.18f, 0.78f, 0.86f, 1f));
            _tutorialAccentRect = accent.GetComponent<RectTransform>();
            accent.GetComponent<Image>().raycastTarget = false;

            _tutorialLabel = PrototypeUIFactory.CreateText(
                _tutorialPanel.transform,
                "Tutorial Label",
                "TUTORIAL",
                22,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(24f, -14f),
                new Vector2(180f, 30f),
                new Color(0.18f, 0.78f, 0.86f, 1f));

            _tutorialText = PrototypeUIFactory.CreateText(
                _tutorialPanel.transform,
                "Guide Text",
                string.Empty,
                27,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                new Color(1f, 0.96f, 0.77f, 1f));
            _tutorialText.rectTransform.offsetMin = new Vector2(28f, 14f);
            _tutorialText.rectTransform.offsetMax = new Vector2(-275f, -48f);

            _continueButton = PrototypeUIFactory.CreateButton(
                _tutorialPanel.transform,
                "Tutorial Continue Button",
                "CONTINUE",
                new Vector2(380f, 20f),
                new Vector2(240f, 52f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                continueTutorial);
            _continueButton.gameObject.SetActive(false);
            _tutorialPanel.SetActive(false);
        }

    }
}
