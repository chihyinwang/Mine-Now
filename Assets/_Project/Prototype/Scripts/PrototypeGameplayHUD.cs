using System;
using System.Collections;
using TMPro;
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
        public Color ProgressColor = MineNowUITheme.Orange;
        public PrototypeGameplayHUDIntroDefinition Intro;
    }

    internal sealed class PrototypeGameplayHUDIntroDefinition
    {
        public string Kicker = string.Empty;
        public string Title = string.Empty;
        public string Body = string.Empty;
        public string Objective = string.Empty;
        public string StartLabel = "START";
        public Vector2 CardPosition = Vector2.zero;
    }

    /// <summary>
    /// Owns the stable HUD behaviour shared by the playable scenes. Scene HUD
    /// adapters provide copy and optional content; they do not rebuild layout,
    /// focus-card behaviour, progress, feedback, or modal infrastructure.
    /// </summary>
    internal sealed class PrototypeGameplayHUD : MonoBehaviour
    {
        private static readonly Color PanelColor = MineNowUITheme.Ink;
        private static readonly Color TitleColor = MineNowUITheme.Paper;
        private static readonly Color TextColor = MineNowUITheme.Paper;
        private static readonly Color MutedColor = MineNowUITheme.Muted;
        private static readonly Color CyanColor = MineNowUITheme.Orange;
        private static readonly Color StarColor = MineNowUITheme.Orange;
        private const float IntroDismissDuration = 0.34f;

        private PrototypeGameplayHUDDefinition _definition;
        private Text _timer;
        private PrototypeStarRow _stars;
        private Text _securedCount;
        private GameObject _countPanel;
        private Text _instruction;
        private Text _feedback;
        private GameObject _feedbackPanel;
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
        private CanvasGroup _introCanvasGroup;
        private RectTransform _introCardRect;
        private Vector2 _introCardRestingPosition;
        private Button _introStartButton;
        private Coroutine _introDismissal;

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
            _focusActionCard.SetOccludingPanels(_instructionPanel.GetComponent<RectTransform>(),
                _progressPanel != null ? _progressPanel.GetComponent<RectTransform>() : null,
                _feedbackPanel.GetComponent<RectTransform>());

            SetPhase(AttemptPhase.Observe);
            HideSummary();
            LayoutBottomPanels();
        }

        public void SetClock(float secondsRemaining)
        {
            var totalSeconds = Mathf.Max(0, Mathf.CeilToInt(secondsRemaining));
            _timer.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
            _timer.color = totalSeconds <= 15
                ? new Color(1f, 0.38f, 0.28f, 1f)
                : TextColor;
        }

        public void SetStars(int count)
        {
            var secured = Mathf.Clamp(count, 0, 3);
            _stars?.SetFilledCount(secured);
            if (_securedCount != null) _securedCount.text = $"{secured} / 3";
        }

        public void SetPhase(AttemptPhase phase)
        {
            _focusActionCard.SetPhase(phase);
            if (_progressPanel != null)
            {
                _progressPanel.SetActive(_definition.ProgressPhase == phase);
            }

            SetInstruction(_definition.InstructionForPhase?.Invoke(phase));
            LayoutBottomPanels();
        }

        public void SetActionTarget(IPrototypeFocusCardTarget target)
        {
            _focusActionCard?.SetTrackedTarget(target);
        }

        public void SetSendInteractable(bool interactable) =>
            _focusActionCard?.SetSendInteractable(interactable);

        public void SetSendLabel(string label) =>
            _focusActionCard?.SetSendLabel(label);

        public void SetActionOperative(string operative)
        {
            _focusActionCard?.SetOperativeLabel(operative);
        }

        public void SetInstruction(string value)
        {
            if (_instruction != null)
            {
                _instruction.text = value ?? string.Empty;
                var rect = _instructionPanel.GetComponent<RectTransform>();
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                    Mathf.Max(64f, Mathf.Ceil(_instruction.preferredHeight + 24f)));
                LayoutBottomPanels();
            }
        }

        public void SetInstructionVisible(bool visible)
        {
            if (_instructionPanel != null)
            {
                _instructionPanel.SetActive(visible);
                LayoutBottomPanels();
            }
        }

        public void SetFeedback(string value, Color color)
        {
            _feedback.text = value ?? string.Empty;
            // All four scene controllers use this legacy gold for secured phones.
            var isSuccess = color == new Color(1f, 0.84f, 0.22f, 1f) ||
                            color == MineNowUITheme.Orange;
            _feedback.color = isSuccess ? MineNowUITheme.Orange : MineNowUITheme.Paper;
            var hasMessage = !string.IsNullOrWhiteSpace(_feedback.text);
            _feedbackPanel.SetActive(hasMessage);
            if (!hasMessage) return;

            var rect = _feedbackPanel.GetComponent<RectTransform>();
            var width = Mathf.Clamp(Mathf.Ceil(_feedback.preferredWidth) + 40f, 160f, 1120f);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            var height = Mathf.Max(60f, Mathf.Ceil(_feedback.preferredHeight) + 24f);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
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
            if (_introPanel == null)
            {
                return;
            }

            if (_introDismissal != null)
            {
                StopCoroutine(_introDismissal);
                _introDismissal = null;
            }

            _introPanel.SetActive(visible);
            if (_countPanel != null) _countPanel.SetActive(!visible);
            if (_stars != null) _stars.gameObject.SetActive(visible);
            if (!visible)
            {
                return;
            }

            _introCanvasGroup.alpha = 1f;
            _introCanvasGroup.interactable = true;
            _introCanvasGroup.blocksRaycasts = true;
            _introCardRect.anchoredPosition = _introCardRestingPosition;
            _introCardRect.localScale = Vector3.one;
            _introStartButton.interactable = true;
        }

        private void CreateTopBar(Canvas canvas)
        {
            var scene = PrototypeUIFactory.CreatePanel(canvas.transform,
                $"{_definition.ObjectPrefix} Top Bar", Vector2.up, Vector2.up,
                new Vector2(48f, -48f), new Vector2(520f, 80f), PanelColor);
            scene.GetComponent<Image>().raycastTarget = false;
            var name = PrototypeUIFactory.CreateText(scene.transform,
                $"{_definition.ObjectPrefix} Name", _definition.SceneTitle, 32,
                TextAnchor.MiddleLeft, Vector2.zero, Vector2.one,
                new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, TextColor);
            MineNowUITheme.ApplyFont(name, 600);
            name.rectTransform.offsetMin = new Vector2(25f, 0f);
            name.rectTransform.offsetMax = new Vector2(-25f, 0f);
            scene.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal, Mathf.Ceil(name.preferredWidth + 50f));

            var clock = PrototypeUIFactory.CreatePanel(canvas.transform,
                $"{_definition.ObjectPrefix} Clock Background", new Vector2(.5f, 1f),
                new Vector2(.5f, 1f), new Vector2(0f, -48f), new Vector2(154f, 80f), PanelColor);
            clock.GetComponent<Image>().raycastTarget = false;
            _timer = PrototypeUIFactory.CreateText(clock.transform,
                $"{_definition.ObjectPrefix} Timer", "02:00", 42,
                TextAnchor.MiddleCenter, Vector2.zero, Vector2.one,
                new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, TextColor);
            MineNowUITheme.ApplyFont(_timer, 700);
            _timer.rectTransform.offsetMin = _timer.rectTransform.offsetMax = Vector2.zero;

            _countPanel = PrototypeUIFactory.CreatePanel(canvas.transform,
                $"{_definition.ObjectPrefix} Secured Count", Vector2.one, Vector2.one,
                new Vector2(-48f, -48f), new Vector2(182f, 80f), PanelColor);
            _countPanel.GetComponent<Image>().raycastTarget = false;
            MineNowUITheme.CreatePhone(_countPanel.transform, "Phone Icon",
                new Vector2(0f, .5f), new Vector2(32f, 0f), 32f, StarColor);
            _securedCount = PrototypeUIFactory.CreateText(_countPanel.transform,
                $"{_definition.ObjectPrefix} Count", "0 / 3", 39,
                TextAnchor.MiddleCenter, Vector2.zero, Vector2.one,
                new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, StarColor);
            MineNowUITheme.ApplyFont(_securedCount, 700);
            _securedCount.rectTransform.offsetMin = new Vector2(55f, 0f);
            _securedCount.rectTransform.offsetMax = new Vector2(-18f, 0f);

            _stars = PrototypeUIFactory.CreateStarRow(canvas.transform,
                $"{_definition.ObjectPrefix} Stars", Vector2.one, Vector2.one,
                Vector2.one, new Vector2(-72f, -71f), new Vector2(132f, 34f),
                StarColor, 0, 32f, 16f);
            _stars.gameObject.SetActive(false);
        }

        private void CreateActionBar(Canvas canvas, Action send, Action cancel, Action abort)
        {
            _instructionPanel = PrototypeUIFactory.CreatePanel(canvas.transform,
                $"{_definition.ObjectPrefix} Action Bar", new Vector2(.5f, 0f), new Vector2(.5f, 0f),
                new Vector2(0f, 48f), new Vector2(960f, 64f), PanelColor);
            _instructionPanel.GetComponent<Image>().raycastTarget = false;
            _instruction = PrototypeUIFactory.CreateText(_instructionPanel.transform,
                $"{_definition.ObjectPrefix} Instruction", string.Empty, 24,
                TextAnchor.MiddleCenter, Vector2.zero, Vector2.one,
                new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, TextColor);
            _instruction.lineSpacing = 1.32f;
            _instruction.rectTransform.offsetMin = new Vector2(20f, 12f);
            _instruction.rectTransform.offsetMax = new Vector2(-20f, -12f);
            _instructionPanel.SetActive(_definition.ShowInstructionBar);
            _focusActionCard = canvas.gameObject.AddComponent<PrototypeFocusActionCard>();
            _focusActionCard.Initialize(canvas, Camera.main, send, cancel, abort, _definition.SendLabel);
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
                new Vector2(.5f, 0f),
                new Vector2(.5f, 0f),
                new Vector2(0f, 48f),
                new Vector2(420f, 64f),
                PanelColor);

            _progressLabel = PrototypeUIFactory.CreateText(
                _progressPanel.transform,
                $"{_definition.ObjectPrefix} Progress Label",
                _definition.ProgressLabel,
                22,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(20f, -6f),
                new Vector2(280f, 28f),
                Color.white);

            var track = PrototypeUIFactory.CreatePanel(
                _progressPanel.transform,
                $"{_definition.ObjectPrefix} Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(380f, 12f),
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
            fillObject.GetComponent<Image>().color = MineNowUITheme.Orange;
        }

        private void LayoutBottomPanels()
        {
            if (_instructionPanel == null) return;
            var instructionRect = _instructionPanel.GetComponent<RectTransform>();
            instructionRect.anchoredPosition = new Vector2(0f, 48f);
            if (_progressPanel == null) return;
            var progressBottom = 48f;
            if (_instructionPanel.activeSelf)
                progressBottom += instructionRect.rect.height + 12f;
            _progressPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, progressBottom);
        }

        private void CreateFeedback(Canvas canvas)
        {
            _feedbackPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{_definition.ObjectPrefix} Feedback Backplate",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -152f),
                new Vector2(1120f, 78f),
                MineNowUITheme.Ink);
            _feedbackPanel.GetComponent<Image>().raycastTarget = false;
            _feedback = PrototypeUIFactory.CreateText(
                _feedbackPanel.transform,
                $"{_definition.ObjectPrefix} Feedback",
                string.Empty,
                32,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                MineNowUITheme.Paper);
            _feedback.rectTransform.offsetMin = new Vector2(20f, 12f);
            _feedback.rectTransform.offsetMax = new Vector2(-20f, -12f);
            _feedbackPanel.SetActive(false);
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
                MineNowUITheme.Paper);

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
                MineNowUITheme.Ink);
            _summaryTitle.font = Resources.Load<Font>("Prototype/UI/Fonts/Anton-Regular");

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
                MineNowUITheme.Ink);
            _summaryBody.lineSpacing = 1.35f;

            _summaryButton = PrototypeUIFactory.CreateButton(
                _summaryPanel.transform,
                $"{_definition.ObjectPrefix} Summary Button",
                "RESTART",
                new Vector2(0f, 46f),
                new Vector2(250f, 64f),
                MineNowUITheme.Orange,
                summaryAction, MineNowUITheme.Ink);
            MineNowUITheme.ConfigurePrimaryButton(_summaryButton, MineNowUITheme.Surface.Light);
        }

        private void CreateIntro(Canvas canvas, Action startScene)
        {
            var intro = _definition.Intro;
            if (intro == null) return;
            _introPanel = PrototypeUIFactory.CreatePanel(canvas.transform,
                $"{_definition.ObjectPrefix} Intro", new Vector2(.5f, .5f),
                new Vector2(.5f, .5f), Vector2.zero, new Vector2(1920f, 1080f),
                new Color(25f / 255f, 26f / 255f, 23f / 255f, .42f));
            _introCanvasGroup = _introPanel.AddComponent<CanvasGroup>();
            var card = PrototypeUIFactory.CreatePanel(_introPanel.transform,
                $"{_definition.ObjectPrefix} Intro Card", new Vector2(.5f, .5f),
                new Vector2(.5f, .5f), intro.CardPosition, new Vector2(1232f, 624f),
                MineNowUITheme.Paper);
            _introCardRect = card.GetComponent<RectTransform>();
            _introCardRestingPosition = _introCardRect.anchoredPosition;

            var title = PrototypeUIFactory.CreateTextMeshPro(card.transform,
                $"{_definition.ObjectPrefix} Intro Title", intro.Title, 96f,
                TextAnchor.UpperLeft, Vector2.up, Vector2.up, Vector2.up,
                new Vector2(64f, -64f), new Vector2(1104f, 116f), MineNowUITheme.Ink, true);
            title.characterSpacing = -1.5f;
            title.ForceMeshUpdate();
            var titleHeight = Mathf.Max(104f, title.GetPreferredValues(intro.Title, 1104f, 1000f).y);
            title.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, titleHeight);
            var bodyTop = 64f + titleHeight + 32f;
            var body = PrototypeUIFactory.CreateTextMeshPro(card.transform,
                $"{_definition.ObjectPrefix} Intro Body", intro.Body, 38f,
                TextAnchor.UpperLeft, Vector2.up, Vector2.up, Vector2.up,
                new Vector2(64f, -bodyTop), new Vector2(1104f, 174f), MineNowUITheme.Ink);
            body.lineSpacing = 6f;
            body.ForceMeshUpdate();
            var bodyHeight = body.GetPreferredValues(intro.Body, 1104f, 1000f).y;
            body.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight + 8f);
            var cardHeight = Mathf.Max(624f, Mathf.Ceil((bodyTop + bodyHeight + 48f + 144f + 128f) / 8f) * 8f);
            _introCardRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cardHeight);

            const float footerHeight = 96f;
            const float footerCenterY = 176f;
            const float objectiveValueCenterY = 24f;
            var objectiveGroup = new GameObject(
                $"{_definition.ObjectPrefix} Intro Objective Group", typeof(RectTransform));
            var objectiveGroupRect = objectiveGroup.GetComponent<RectTransform>();
            objectiveGroupRect.SetParent(card.transform, false);
            objectiveGroupRect.anchorMin = objectiveGroupRect.anchorMax = Vector2.zero;
            objectiveGroupRect.pivot = Vector2.zero;
            objectiveGroupRect.anchoredPosition = new Vector2(64f, footerCenterY - footerHeight * .5f);
            objectiveGroupRect.sizeDelta = new Vector2(736f, footerHeight);

            var objectiveLabel = PrototypeUIFactory.CreateTextMeshPro(objectiveGroup.transform,
                $"{_definition.ObjectPrefix} Intro Objective Label", "OBJECTIVE", 28f,
                TextAnchor.UpperLeft, Vector2.up, Vector2.up, Vector2.up,
                Vector2.zero, new Vector2(600f, 36f), MineNowUITheme.Muted);
            MineNowUITheme.ApplyFont(objectiveLabel, false, 600);
            var objective = PrototypeUIFactory.CreateTextMeshPro(objectiveGroup.transform,
                $"{_definition.ObjectPrefix} Intro Objective", intro.Objective, 34f,
                TextAnchor.MiddleLeft, Vector2.zero, Vector2.zero, new Vector2(0f, .5f),
                new Vector2(0f, objectiveValueCenterY), new Vector2(590f, 48f), MineNowUITheme.Ink);
            MineNowUITheme.ApplyFont(objective, false, 700);
            objective.alignment = TextAlignmentOptions.MidlineLeft;
            objective.textWrappingMode = TextWrappingModes.NoWrap;
            objective.ForceMeshUpdate();
            var targetWidth = objective.GetPreferredValues(intro.Objective).x;
            PrototypeUIFactory.CreateStarRow(objectiveGroup.transform,
                $"{_definition.ObjectPrefix} Intro Stars", Vector2.zero, Vector2.zero,
                new Vector2(0f, .5f), new Vector2(targetWidth + 24f, objectiveValueCenterY),
                new Vector2(128f, 32f), new Color32(155, 88, 0, 255), 0, 32f, 16f);

            _introStartButton = PrototypeUIFactory.CreateTextMeshProButton(card.transform,
                $"{_definition.ObjectPrefix} Start Button", intro.StartLabel,
                Vector2.zero, new Vector2(320f, footerHeight), MineNowUITheme.Orange,
                () => BeginIntroDismissal(startScene), MineNowUITheme.Ink,
                out var startLabel, 35f);
            var startRect = _introStartButton.GetComponent<RectTransform>();
            startRect.anchorMin = startRect.anchorMax = Vector2.right;
            startRect.pivot = new Vector2(1f, .5f);
            startRect.anchoredPosition = new Vector2(-64f, footerCenterY);
            startLabel.alignment = TextAlignmentOptions.MidlineLeft;
            startLabel.rectTransform.offsetMin = new Vector2(28f, 0f);
            startLabel.rectTransform.offsetMax = new Vector2(-80f, 0f);
            MineNowUITheme.ApplyFont(startLabel, false, 700);
            MineNowUITheme.CreateArrow(_introStartButton.transform, "Start Arrow",
                new Vector2(1f, .5f), new Vector2(-49f, 0f), 42f, MineNowUITheme.Ink);
            MineNowUITheme.ConfigurePrimaryButton(_introStartButton, MineNowUITheme.Surface.Light);

            var context = PrototypeUIFactory.CreateTextMeshPro(card.transform,
                $"{_definition.ObjectPrefix} Intro Kicker", intro.Kicker, 27f,
                TextAnchor.LowerLeft, Vector2.zero, Vector2.zero, Vector2.zero,
                new Vector2(64f, 48f), new Vector2(1000f, 36f), MineNowUITheme.Muted);
            MineNowUITheme.ApplyFont(context, false, 600);
        }

        private void BeginIntroDismissal(Action startScene)
        {
            if (_introPanel == null ||
                !_introPanel.activeSelf ||
                _introDismissal != null)
            {
                return;
            }

            _introStartButton.interactable = false;
            _introCanvasGroup.interactable = false;
            _introCanvasGroup.blocksRaycasts = true;
            _introDismissal = StartCoroutine(DismissIntro(startScene));
        }

        private IEnumerator DismissIntro(Action startScene)
        {
            var elapsed = 0f;
            while (elapsed < IntroDismissDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var normalized = Mathf.Clamp01(elapsed / IntroDismissDuration);
                var eased = normalized * normalized * (3f - 2f * normalized);
                _introCanvasGroup.alpha = 1f - eased;
                _introCardRect.anchoredPosition =
                    _introCardRestingPosition + Vector2.down * (8f * eased);
                _introCardRect.localScale = Vector3.one * Mathf.Lerp(
                    1f,
                    0.985f,
                    eased);
                yield return null;
            }

            _introCanvasGroup.alpha = 0f;
            _introCanvasGroup.blocksRaycasts = false;
            _introPanel.SetActive(false);
            _introDismissal = null;
            startScene?.Invoke();
        }
    }
}
