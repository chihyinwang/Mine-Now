using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class PhoneSnatchScene4HUD : MonoBehaviour
    {
        private Text _timer;
        private Text _stars;
        private Text _instruction;
        private Text _feedback;
        private readonly Text[] _eventRows = new Text[3];
        private Button _sendButton;
        private Button _cancelButton;
        private Button _abortButton;
        private GameObject _interceptPanel;
        private RectTransform _interceptFill;
        private Text _interceptLabel;
        private GameObject _introPanel;
        private GameObject _summaryPanel;
        private Text _summaryTitle;
        private Text _summaryBody;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart,
            Action startScene)
        {
            CreateTopBar(canvas);
            CreateActionBar(canvas, send, cancel, abort);
            CreateInterceptProgress(canvas);
            CreateIntro(canvas, startScene);
            CreateSummary(canvas, restart);

            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Scene 4 Feedback",
                string.Empty,
                31,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 250f),
                new Vector2(1120f, 76f),
                new Color(1f, 0.95f, 0.68f, 1f));

            SetPhase(AttemptPhase.Observe);
            HideSummary();
        }

        public void SetIntroVisible(bool visible)
        {
            _introPanel.SetActive(visible);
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
            _stars.text = $"STARS  {new string('★', count)}{new string('☆', 3 - count)}";
        }

        public void SetEventStatus(int index, string value, Color color)
        {
            if (index < 0 ||
                index >= _eventRows.Length ||
                _eventRows[index] == null)
            {
                return;
            }

            _eventRows[index].text = value ?? string.Empty;
            _eventRows[index].color = color;
        }

        public void SetPhase(AttemptPhase phase)
        {
            _sendButton.gameObject.SetActive(phase == AttemptPhase.Focus);
            _cancelButton.gameObject.SetActive(phase == AttemptPhase.Focus);
            _abortButton.gameObject.SetActive(phase == AttemptPhase.Approaching);
            _interceptPanel.SetActive(phase == AttemptPhase.Approaching);

            _instruction.text = phase switch
            {
                AttemptPhase.Observe =>
                    "Scan both pavements. Phone use always narrows attention to 45°.",
                AttemptPhase.Focus =>
                    "SEND only when phone-in-hand and 45° distraction are both present.",
                AttemptPhase.Approaching =>
                    "Snatcher approaching — ABORT if attention starts returning.",
                AttemptPhase.Resolved => "Snatcher escaping or returning…",
                _ => string.Empty
            };
        }

        public void SetInstruction(string value)
        {
            _instruction.text = value ?? string.Empty;
        }

        public void SetFeedback(string value, Color color)
        {
            _feedback.text = value ?? string.Empty;
            _feedback.color = color;
        }

        public void SetInterceptProgress(float normalizedProgress)
        {
            var anchors = _interceptFill.anchorMax;
            anchors.x = Mathf.Clamp01(normalizedProgress);
            _interceptFill.anchorMax = anchors;
        }

        public void SetApproachAgent(string agent)
        {
            if (_interceptLabel != null)
            {
                _interceptLabel.text = $"{agent} APPROACHING…";
            }
        }

        public void ShowSummary(int stars)
        {
            _summaryPanel.SetActive(true);
            if (stars <= 0)
            {
                _summaryTitle.text = "TRY AGAIN";
                _summaryBody.text =
                    "0 / 3 phones\n\nCheck the whole street for phone-in-hand plus 45° distraction.";
            }
            else if (stars >= 3)
            {
                _summaryTitle.text = "FULL MASTERY  ★★★";
                _summaryBody.text =
                    "3 / 3 phones\n\nYou found both kerbside rider windows and the inland runner window.";
            }
            else
            {
                _summaryTitle.text = "SCENE CLEARED";
                _summaryBody.text =
                    $"{stars} / 3 phones\n\nReplay to compare rider and runner approaches.";
            }
        }

        public void HideSummary()
        {
            _summaryPanel.SetActive(false);
        }

        private void CreateTopBar(Canvas canvas)
        {
            var topBar = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 4 Top Bar",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -18f),
                new Vector2(1780f, 92f),
                new Color(0.025f, 0.06f, 0.065f, 0.9f));

            PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene 4 Name",
                "SCENE 4  •  PHONE SNATCHING",
                29,
                TextAnchor.MiddleLeft,
                Vector2.zero,
                Vector2.up,
                new Vector2(0f, 0.5f),
                new Vector2(28f, 0f),
                new Vector2(650f, 72f),
                new Color(0.78f, 0.96f, 0.9f, 1f));

            _timer = PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene 4 Timer",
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
                "Scene 4 Stars",
                "STARS  ☆☆☆",
                34,
                TextAnchor.MiddleRight,
                Vector2.right,
                Vector2.one,
                new Vector2(1f, 0.5f),
                new Vector2(-28f, 0f),
                new Vector2(520f, 72f),
                new Color(1f, 0.84f, 0.22f, 1f));
        }

        private void CreateEventTracker(Canvas canvas)
        {
            var tracker = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 4 Event Tracker",
                new Vector2(1f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(-20f, -300f),
                new Vector2(470f, 160f),
                new Color(0.025f, 0.06f, 0.065f, 0.88f));

            PrototypeUIFactory.CreateText(
                tracker.transform,
                "Scene 4 Tracker Label",
                "PHONE WINDOWS  •  1 PHONE = 1 STAR",
                17,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0.5f, 1f),
                new Vector2(0f, -12f),
                new Vector2(430f, 30f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            for (var index = 0; index < _eventRows.Length; index++)
            {
                _eventRows[index] = PrototypeUIFactory.CreateText(
                    tracker.transform,
                    $"Scene 4 Event {index + 1}",
                    string.Empty,
                    18,
                    TextAnchor.MiddleLeft,
                    new Vector2(0f, 1f),
                    Vector2.one,
                    new Vector2(0.5f, 1f),
                    new Vector2(0f, -45f - index * 34f),
                    new Vector2(430f, 30f),
                    Color.white);
            }
        }

        private void CreateActionBar(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort)
        {
            var actionBar = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 4 Action Bar",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 26f),
                new Vector2(980f, 128f),
                new Color(0.025f, 0.06f, 0.065f, 0.93f));

            _instruction = PrototypeUIFactory.CreateText(
                actionBar.transform,
                "Scene 4 Instruction",
                string.Empty,
                23,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -13f),
                new Vector2(930f, 42f),
                new Color(0.92f, 0.96f, 0.94f, 1f));

            _sendButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 4 Send Button",
                "SEND SNATCHER",
                new Vector2(-135f, 13f),
                new Vector2(240f, 56f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _cancelButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 4 Cancel Button",
                "CANCEL",
                new Vector2(135f, 13f),
                new Vector2(220f, 56f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 4 Abort Button",
                "ABORT",
                new Vector2(0f, 13f),
                new Vector2(230f, 56f),
                new Color(0.52f, 0.18f, 0.18f, 1f),
                abort);
        }

        private void CreateInterceptProgress(Canvas canvas)
        {
            _interceptPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 4 Intercept Progress",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 171f),
                new Vector2(620f, 70f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));

            _interceptLabel = PrototypeUIFactory.CreateText(
                _interceptPanel.transform,
                "Scene 4 Intercept Label",
                "SNATCHER APPROACHING…",
                20,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(22f, -9f),
                new Vector2(250f, 28f),
                Color.white);

            var track = PrototypeUIFactory.CreatePanel(
                _interceptPanel.transform,
                "Scene 4 Intercept Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(576f, 21f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject(
                "Scene 4 Intercept Fill",
                typeof(RectTransform),
                typeof(Image));
            _interceptFill = fillObject.GetComponent<RectTransform>();
            _interceptFill.SetParent(track.transform, false);
            _interceptFill.anchorMin = Vector2.zero;
            _interceptFill.anchorMax = new Vector2(0f, 1f);
            _interceptFill.pivot = new Vector2(0f, 0.5f);
            _interceptFill.offsetMin = Vector2.zero;
            _interceptFill.offsetMax = Vector2.zero;
            fillObject.GetComponent<Image>().color = new Color(1f, 0.62f, 0.18f, 1f);
        }

        private void CreateIntro(Canvas canvas, Action startScene)
        {
            _introPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 4 Intro",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1920f, 1080f),
                new Color(0.01f, 0.025f, 0.03f, 0.68f));

            var card = PrototypeUIFactory.CreatePanel(
                _introPanel.transform,
                "Scene 4 Intro Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 15f),
                new Vector2(980f, 390f),
                new Color(0.025f, 0.07f, 0.075f, 0.97f));

            PrototypeUIFactory.CreateText(
                card.transform,
                "Scene 4 Intro Title",
                "PHONE SNATCHING",
                48,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0.5f, 1f),
                new Vector2(0f, -42f),
                new Vector2(900f, 74f),
                new Color(1f, 0.7f, 0.22f, 1f));

            PrototypeUIFactory.CreateText(
                card.transform,
                "Scene 4 Intro Body",
                "A rider patrols the road and a runner patrols the pavement. " +
                "Select anyone with both cues; SEND dispatches the nearby snatcher.\n\n" +
                "Anyone using a phone is distracted: the phone appears as attention narrows to 45°. " +
                "ABORT if attention starts returning before contact.",
                27,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -18f),
                new Vector2(870f, 210f),
                Color.white);

            PrototypeUIFactory.CreateText(
                _introPanel.transform,
                "Scene 4 Rider Pointer",
                "RIDER ON ROAD  +  RUNNER ON PAVEMENT",
                27,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 305f),
                new Vector2(720f, 90f),
                new Color(1f, 0.7f, 0.22f, 1f));

            PrototypeUIFactory.CreateButton(
                _introPanel.transform,
                "Scene 4 Start Button",
                "START",
                new Vector2(0f, 115f),
                new Vector2(280f, 70f),
                new Color(0.16f, 0.54f, 0.35f, 1f),
                startScene);
        }

        private void CreateSummary(Canvas canvas, Action restart)
        {
            _summaryPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 4 Summary",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(850f, 440f),
                new Color(0.02f, 0.05f, 0.055f, 0.97f));

            _summaryTitle = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Scene 4 Summary Title",
                string.Empty,
                46,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0.5f, 1f),
                new Vector2(0f, -42f),
                new Vector2(760f, 70f),
                new Color(1f, 0.84f, 0.22f, 1f));

            _summaryBody = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Scene 4 Summary Body",
                string.Empty,
                27,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f),
                new Vector2(750f, 210f),
                Color.white);

            PrototypeUIFactory.CreateButton(
                _summaryPanel.transform,
                "Scene 4 Restart Button",
                "RESTART",
                new Vector2(0f, 46f),
                new Vector2(250f, 64f),
                new Color(0.18f, 0.48f, 0.3f, 1f),
                restart);
        }
    }
}
