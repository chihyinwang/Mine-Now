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

        private Text _instruction;
        private Text _feedback;
        private GameObject _feedbackBackground;
        private Button _sendButton;
        private Button _cancelButton;
        private Button _abortButton;
        private Button _restartButton;
        private GameObject _stealPanel;
        private RectTransform _stealFill;
        private GameObject _tutorialPanel;
        private RectTransform _tutorialPanelRect;
        private RectTransform _tutorialAccentRect;
        private Text _tutorialText;
        private Button _continueButton;
        private Button _highlightedButton;
        private Color _highlightBaseColor;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart,
            Action continueTutorial)
        {
            var statusPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Status Panel",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 30f),
                new Vector2(780f, 132f),
                new Color(0.025f, 0.06f, 0.065f, 0.92f));

            _instruction = PrototypeUIFactory.CreateText(
                statusPanel.transform,
                "Instruction",
                string.Empty,
                26,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -16f),
                new Vector2(720f, 42f),
                new Color(0.92f, 0.96f, 0.94f, 1f));

            _sendButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Send Button",
                "SEND",
                new Vector2(-120f, 14f),
                new Vector2(210f, 58f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _cancelButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Cancel Selection Button",
                "CANCEL",
                new Vector2(120f, 14f),
                new Vector2(210f, 58f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Abort Button",
                "ABORT",
                new Vector2(0f, 14f),
                new Vector2(220f, 58f),
                new Color(0.52f, 0.18f, 0.18f, 1f),
                abort);
            _restartButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Restart Button",
                "RESTART",
                new Vector2(0f, 14f),
                new Vector2(220f, 58f),
                new Color(0.22f, 0.36f, 0.25f, 1f),
                restart);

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
            _sendButton.gameObject.SetActive(phase == AttemptPhase.Focus);
            _cancelButton.gameObject.SetActive(phase == AttemptPhase.Focus);
            _abortButton.gameObject.SetActive(
                phase == AttemptPhase.Approaching || phase == AttemptPhase.Stealing);
            _restartButton.gameObject.SetActive(phase == AttemptPhase.Resolved);
            _stealPanel.SetActive(phase == AttemptPhase.Stealing);

            _instruction.text = phase switch
            {
                AttemptPhase.Observe => "Select a target to enter Focus Mode",
                AttemptPhase.Focus => "Watch the phone and awareness, then decide whether to Send",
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
            _feedback.color = caught
                ? Color.white
                : new Color(1f, 0.96f, 0.77f, 1f);
            _feedback.text = feedback;
        }

        public void SetInstruction(string instruction)
        {
            if (_instruction != null)
            {
                _instruction.text = instruction;
            }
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

        public void SetSendEnabled(bool enabled)
        {
            if (_sendButton != null)
            {
                _sendButton.interactable = enabled;
            }
        }

        public void SetAbortVisible(bool visible)
        {
            if (_abortButton != null)
            {
                _abortButton.gameObject.SetActive(visible);
            }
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

        private void Update()
        {
            if (_highlightedButton == null)
            {
                return;
            }

            var pulse = (Mathf.Sin(Time.unscaledTime * 8f) + 1f) * 0.5f;
            _highlightedButton.image.color = Color.Lerp(
                _highlightBaseColor,
                new Color(1f, 0.82f, 0.12f, 1f),
                0.4f + pulse * 0.6f);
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

            PrototypeUIFactory.CreateText(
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
            _tutorialText.rectTransform.offsetMax = new Vector2(-245f, -48f);

            _continueButton = PrototypeUIFactory.CreateButton(
                _tutorialPanel.transform,
                "Tutorial Continue Button",
                "CONTINUE",
                new Vector2(405f, 20f),
                new Vector2(190f, 52f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                continueTutorial);
            _continueButton.gameObject.SetActive(false);
            _tutorialPanel.SetActive(false);
        }
    }
}
