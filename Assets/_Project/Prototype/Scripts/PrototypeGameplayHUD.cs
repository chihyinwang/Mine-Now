using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    internal sealed class PrototypeGameplayHUDDefinition
    {
        public string ObjectPrefix = "Scene";
        public string SceneTitle = string.Empty;
        public string SendLabel = "STEAL PHONE";
        public Func<AttemptPhase, string> InstructionForPhase = _ => string.Empty;
        public bool ShowInstructionBar = true;
        public AttemptPhase? ProgressPhase;
        public string ProgressLabel = string.Empty;
        public Color ProgressColor = new(0.18f, 0.78f, 0.86f, 1f);
        public PrototypeGameplayHUDIntroDefinition Intro;
    }

    internal sealed class PrototypeGameplayHUDIntroDefinition
    {
        public string Title = string.Empty;
        public string Body = string.Empty;
        public string Pointer = string.Empty;
        public Vector2 CardPosition = new(0f, 15f);
        public Vector2 PointerPosition = new(0f, 305f);
    }

    /// <summary>
    /// Owns the stable HUD behaviour shared by the playable scenes. Scene HUD
    /// adapters provide copy and optional content; they do not rebuild layout,
    /// focus-card behaviour, progress, feedback, or modal infrastructure.
    /// </summary>
    internal sealed class PrototypeGameplayHUD : MonoBehaviour
    {
        private static readonly Color PanelColor =
            new(0.025f, 0.06f, 0.065f, 0.93f);
        private static readonly Color TitleColor =
            new(0.78f, 0.96f, 0.9f, 1f);
        private static readonly Color StarColor =
            new(1f, 0.84f, 0.22f, 1f);

        private PrototypeGameplayHUDDefinition _definition;
        private Text _timer;
        private Text _stars;
        private Text _instruction;
        private Text _feedback;
        private PrototypeFocusActionCard _focusActionCard;
        private PrototypeContextFeedbackBubble _contextFeedback;
        private GameObject _instructionPanel;
        private GameObject _progressPanel;
        private RectTransform _progressFill;
        private Text _progressLabel;
        private GameObject _summaryPanel;
        private Text _summaryTitle;
        private Text _summaryBody;
        private Button _summaryButton;
        private GameObject _introPanel;

        public void Initialize(
            Canvas canvas,
            PrototypeGameplayHUDDefinition definition,
            Action send,
            Action cancel,
            Action abort,
            Action summaryAction,
            Action startScene = null)
        {
            _definition = definition ?? throw new ArgumentNullException(nameof(definition));

            CreateTopBar(canvas);
            CreateActionBar(canvas, send, cancel, abort);
            CreateProgress(canvas);
            CreateSummary(canvas, summaryAction);
            CreateIntro(canvas, startScene);
            CreateFeedback(canvas);

            SetPhase(AttemptPhase.Observe);
            HideSummary();
        }

        public void SetClock(float secondsRemaining)
        {
            var totalSeconds = Mathf.Max(0, Mathf.CeilToInt(secondsRemaining));
            _timer.text = $"TIME  {totalSeconds / 60:00}:{totalSeconds % 60:00}";
            _timer.color = totalSeconds <= 15
                ? new Color(1f, 0.38f, 0.28f, 1f)
                : Color.white;
        }

        public void SetStars(int count)
        {
            count = Mathf.Clamp(count, 0, 3);
            _stars.text =
                $"STARS  {new string('★', count)}{new string('☆', 3 - count)}";
        }

        public void SetPhase(AttemptPhase phase)
        {
            _focusActionCard.SetPhase(phase);
            if (_progressPanel != null)
            {
                _progressPanel.SetActive(_definition.ProgressPhase == phase);
            }

            SetInstruction(_definition.InstructionForPhase?.Invoke(phase));
        }

        public void SetActionTarget(IPrototypeFocusCardTarget target)
        {
            _focusActionCard?.SetTrackedTarget(target);
        }

        public void SetSendInteractable(bool interactable) =>
            _focusActionCard?.SetSendInteractable(interactable);

        public void SetActionOperative(string operative)
        {
            _focusActionCard?.SetOperativeLabel(operative);
        }

        public void SetInstruction(string value)
        {
            if (_instruction != null)
            {
                _instruction.text = value ?? string.Empty;
            }
        }

        public void SetInstructionVisible(bool visible)
        {
            if (_instructionPanel != null)
            {
                _instructionPanel.SetActive(visible);
            }
        }

        public void SetFeedback(string value, Color color)
        {
            _feedback.text = value ?? string.Empty;
            _feedback.color = color;
        }

        public void SetContextFeedback(string value, Vector2 screenPosition)
        {
            _contextFeedback?.Show(value, screenPosition);
        }

        public void SetProgress(float normalizedProgress)
        {
            if (_progressFill == null)
            {
                return;
            }

            var anchors = _progressFill.anchorMax;
            anchors.x = Mathf.Clamp01(normalizedProgress);
            _progressFill.anchorMax = anchors;
        }

        public void SetProgressLabel(string value)
        {
            if (_progressLabel != null)
            {
                _progressLabel.text = value ?? string.Empty;
            }
        }

        public void ShowSummary(string title, string body)
        {
            _summaryTitle.text = title ?? string.Empty;
            _summaryBody.text = body ?? string.Empty;
            _summaryPanel.SetActive(true);
        }

        public void ShowCaught(
            bool phoneExposed,
            string subject = "target")
        {
            subject = string.IsNullOrWhiteSpace(subject)
                ? "target"
                : subject.Trim();
            var feedback = phoneExposed
                ? $"The phone was exposed, but the {subject} was already alert " +
                  "and spotted your thief."
                : $"The {subject} was already alert, and there was no exposed " +
                  "phone to take.";
            ShowSummary(
                "YOUR THIEF WAS CAUGHT!",
                feedback +
                $"\n\nWait until the {subject} is distracted, then try again.");
        }

        public void HideSummary()
        {
            _summaryPanel.SetActive(false);
        }

        public void SetSummaryAction(string label, Action action)
        {
            if (_summaryButton == null)
            {
                return;
            }

            var labelText = _summaryButton.transform.Find("Label")?.GetComponent<Text>();
            if (labelText != null)
            {
                labelText.text = label ?? string.Empty;
            }

            _summaryButton.onClick.RemoveAllListeners();
            _summaryButton.onClick.AddListener(() => action?.Invoke());
        }

        public void SetIntroVisible(bool visible)
        {
            if (_introPanel != null)
            {
                _introPanel.SetActive(visible);
            }
        }

        private void CreateTopBar(Canvas canvas)
        {
            var topBar = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{_definition.ObjectPrefix} Top Bar",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -18f),
                new Vector2(1780f, 92f),
                new Color(0.025f, 0.06f, 0.065f, 0.9f));

            PrototypeUIFactory.CreateText(
                topBar.transform,
                $"{_definition.ObjectPrefix} Name",
                _definition.SceneTitle,
                29,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                Vector2.up,
                new Vector2(0f, 0.5f),
                new Vector2(28f, 0f),
                new Vector2(650f, 72f),
                TitleColor);

            _timer = PrototypeUIFactory.CreateText(
                topBar.transform,
                $"{_definition.ObjectPrefix} Timer",
                "TIME  02:00",
                34,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(340f, 72f),
                Color.white);

            _stars = PrototypeUIFactory.CreateText(
                topBar.transform,
                $"{_definition.ObjectPrefix} Stars",
                "STARS  ☆☆☆",
                34,
                TextAnchor.MiddleRight,
                Vector2.right,
                Vector2.one,
                new Vector2(1f, 0.5f),
                new Vector2(-28f, 0f),
                new Vector2(520f, 72f),
                StarColor);
        }

        private void CreateActionBar(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort)
        {
            _instructionPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{_definition.ObjectPrefix} Action Bar",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 16f),
                new Vector2(980f, 66f),
                PanelColor);

            _instruction = PrototypeUIFactory.CreateText(
                _instructionPanel.transform,
                $"{_definition.ObjectPrefix} Instruction",
                string.Empty,
                22,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(-36f, -12f),
                new Color(0.92f, 0.96f, 0.94f, 1f));
            _instructionPanel.SetActive(_definition.ShowInstructionBar);

            _focusActionCard =
                canvas.gameObject.AddComponent<PrototypeFocusActionCard>();
            _focusActionCard.Initialize(
                canvas,
                Camera.main,
                send,
                cancel,
                abort,
                _definition.SendLabel);
        }

        private void CreateProgress(Canvas canvas)
        {
            if (!_definition.ProgressPhase.HasValue)
            {
                return;
            }

            _progressPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{_definition.ObjectPrefix} Progress",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 108f),
                new Vector2(620f, 70f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));

            _progressLabel = PrototypeUIFactory.CreateText(
                _progressPanel.transform,
                $"{_definition.ObjectPrefix} Progress Label",
                _definition.ProgressLabel,
                21,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(22f, -9f),
                new Vector2(280f, 28f),
                Color.white);

            var track = PrototypeUIFactory.CreatePanel(
                _progressPanel.transform,
                $"{_definition.ObjectPrefix} Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(576f, 21f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject(
                $"{_definition.ObjectPrefix} Progress Fill",
                typeof(RectTransform),
                typeof(Image));
            _progressFill = fillObject.GetComponent<RectTransform>();
            _progressFill.SetParent(track.transform, false);
            _progressFill.anchorMin = Vector2.zero;
            _progressFill.anchorMax = new Vector2(0f, 1f);
            _progressFill.pivot = new Vector2(0f, 0.5f);
            _progressFill.offsetMin = Vector2.zero;
            _progressFill.offsetMax = Vector2.zero;
            fillObject.GetComponent<Image>().color = _definition.ProgressColor;
        }

        private void CreateFeedback(Canvas canvas)
        {
            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                $"{_definition.ObjectPrefix} Feedback",
                string.Empty,
                32,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 250f),
                new Vector2(1120f, 78f),
                new Color(1f, 0.95f, 0.68f, 1f));
            _contextFeedback =
                canvas.gameObject.AddComponent<PrototypeContextFeedbackBubble>();
            _contextFeedback.Initialize(canvas);
        }

        private void CreateSummary(Canvas canvas, Action summaryAction)
        {
            _summaryPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{_definition.ObjectPrefix} Summary",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1120f, 440f),
                new Color(0.02f, 0.05f, 0.055f, 0.97f));

            _summaryTitle = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                $"{_definition.ObjectPrefix} Summary Title",
                string.Empty,
                46,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -42f),
                new Vector2(1040f, 70f),
                StarColor);

            _summaryBody = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                $"{_definition.ObjectPrefix} Summary Body",
                string.Empty,
                27,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f),
                new Vector2(1020f, 210f),
                Color.white);

            _summaryButton = PrototypeUIFactory.CreateButton(
                _summaryPanel.transform,
                $"{_definition.ObjectPrefix} Summary Button",
                "RESTART",
                new Vector2(0f, 46f),
                new Vector2(250f, 64f),
                new Color(0.18f, 0.48f, 0.3f, 1f),
                summaryAction);
        }

        private void CreateIntro(Canvas canvas, Action startScene)
        {
            var intro = _definition.Intro;
            if (intro == null)
            {
                return;
            }

            _introPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{_definition.ObjectPrefix} Intro",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1920f, 1080f),
                new Color(0.01f, 0.025f, 0.03f, 0.7f));

            var card = PrototypeUIFactory.CreatePanel(
                _introPanel.transform,
                $"{_definition.ObjectPrefix} Intro Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                intro.CardPosition,
                new Vector2(1280f, 390f),
                new Color(0.025f, 0.07f, 0.075f, 0.97f));

            PrototypeUIFactory.CreateText(
                card.transform,
                $"{_definition.ObjectPrefix} Intro Title",
                intro.Title,
                48,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -42f),
                new Vector2(1180f, 74f),
                new Color(1f, 0.7f, 0.22f, 1f));

            PrototypeUIFactory.CreateText(
                card.transform,
                $"{_definition.ObjectPrefix} Intro Body",
                intro.Body,
                29,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -20f),
                new Vector2(1160f, 210f),
                Color.white);

            if (!string.IsNullOrWhiteSpace(intro.Pointer))
            {
                PrototypeUIFactory.CreateText(
                    _introPanel.transform,
                    $"{_definition.ObjectPrefix} Intro Pointer",
                    intro.Pointer,
                    30,
                    TextAnchor.MiddleCenter,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f),
                    intro.PointerPosition,
                    new Vector2(720f, 120f),
                    new Color(1f, 0.7f, 0.22f, 1f));
            }

            PrototypeUIFactory.CreateButton(
                _introPanel.transform,
                $"{_definition.ObjectPrefix} Start Button",
                "START",
                new Vector2(0f, 120f),
                new Vector2(280f, 70f),
                new Color(0.16f, 0.54f, 0.35f, 1f),
                startScene);
        }
    }
}
