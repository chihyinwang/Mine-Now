using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class BusStopScene3HUD : MonoBehaviour
    {
        private Text _timer;
        private Text _stars;
        private Text _instruction;
        private Text _feedback;
        private readonly Text[] _eventRows = new Text[3];
        private Button _sendButton;
        private Button _cancelButton;
        private Button _abortButton;
        private GameObject _stealPanel;
        private RectTransform _stealFill;
        private GameObject _summaryPanel;
        private Text _summaryTitle;
        private Text _summaryBody;
        private GameObject _introPanel;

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
            CreateStealProgress(canvas);
            CreateSummary(canvas, restart);
            CreateIntro(canvas, startScene);

            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Scene 3 Feedback",
                string.Empty,
                32,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 250f),
                new Vector2(1160f, 78f),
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
            _abortButton.gameObject.SetActive(
                phase == AttemptPhase.Approaching || phase == AttemptPhase.Stealing);
            _stealPanel.SetActive(phase == AttemptPhase.Stealing);

            _instruction.text = phase switch
            {
                AttemptPhase.Observe =>
                    "Your accomplice creates distractions. Inspect everyone affected.",
                AttemptPhase.Focus =>
                    "Check the same two cues: exposed phone and 45° attention.",
                AttemptPhase.Approaching =>
                    "Approaching from behind — ABORT if attention starts returning.",
                AttemptPhase.Stealing =>
                    "Stealing — finish before attention reaches a full 360°.",
                AttemptPhase.Resolved => "Returning to a safe position…",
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

        public void SetStealProgress(float normalizedProgress)
        {
            var anchors = _stealFill.anchorMax;
            anchors.x = Mathf.Clamp01(normalizedProgress);
            _stealFill.anchorMax = anchors;
        }

        public void ShowSummary(int stars)
        {
            _summaryPanel.SetActive(true);
            if (stars <= 0)
            {
                _summaryTitle.text = "TRY AGAIN";
                _summaryBody.text =
                    "0 / 3 phones\n\nA distraction alone is not enough. " +
                    "Check whether a phone is also exposed.";
            }
            else if (stars >= 3)
            {
                _summaryTitle.text = "FULL MASTERY  ★★★";
                _summaryBody.text =
                    "3 / 3 phones\n\nYou recognised the full cue combination " +
                    "during directions, conversation, and boarding.";
            }
            else
            {
                _summaryTitle.text = "SCENE CLEARED";
                _summaryBody.text =
                    $"{stars} / 3 phones\n\nReplay to practise the remaining teamwork events.";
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
                "Scene 3 Top Bar",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -18f),
                new Vector2(1780f, 92f),
                new Color(0.025f, 0.06f, 0.065f, 0.9f));

            PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene 3 Name",
                "SCENE 3  •  BUS STOP TEAMWORK",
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
                "Scene 3 Timer",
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
                "Scene 3 Stars",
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
                "Scene 3 Event Tracker",
                Vector2.one,
                Vector2.one,
                new Vector2(-20f, -126f),
                new Vector2(550f, 196f),
                new Color(0.025f, 0.06f, 0.065f, 0.88f));

            PrototypeUIFactory.CreateText(
                tracker.transform,
                "Scene 3 Tracker Label",
                "EVENTS  •  DISTRACTION IS NOT THE ANSWER",
                19,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                Vector2.one,
                new Vector2(0.5f, 1f),
                new Vector2(0f, -12f),
                new Vector2(500f, 34f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            for (var index = 0; index < _eventRows.Length; index++)
            {
                _eventRows[index] = PrototypeUIFactory.CreateText(
                    tracker.transform,
                    $"Scene 3 Event {index + 1}",
                    string.Empty,
                    20,
                    TextAnchor.MiddleLeft,
                    new Vector2(0f, 1f),
                    Vector2.one,
                    new Vector2(0.5f, 1f),
                    new Vector2(0f, -53f - index * 43f),
                    new Vector2(500f, 36f),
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
                "Scene 3 Action Bar",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 26f),
                new Vector2(980f, 128f),
                new Color(0.025f, 0.06f, 0.065f, 0.93f));

            _instruction = PrototypeUIFactory.CreateText(
                actionBar.transform,
                "Scene 3 Instruction",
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
                "Scene 3 Send Button",
                "SEND",
                new Vector2(-130f, 13f),
                new Vector2(220f, 56f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _cancelButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 3 Cancel Button",
                "CANCEL",
                new Vector2(130f, 13f),
                new Vector2(220f, 56f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 3 Abort Button",
                "ABORT",
                new Vector2(0f, 13f),
                new Vector2(230f, 56f),
                new Color(0.52f, 0.18f, 0.18f, 1f),
                abort);
        }

        private void CreateStealProgress(Canvas canvas)
        {
            _stealPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 3 Steal Progress",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 171f),
                new Vector2(620f, 70f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));

            PrototypeUIFactory.CreateText(
                _stealPanel.transform,
                "Scene 3 Steal Label",
                "STEALING…",
                21,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(22f, -9f),
                new Vector2(150f, 28f),
                Color.white);

            var track = PrototypeUIFactory.CreatePanel(
                _stealPanel.transform,
                "Scene 3 Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(576f, 21f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject(
                "Scene 3 Progress Fill",
                typeof(RectTransform),
                typeof(Image));
            _stealFill = fillObject.GetComponent<RectTransform>();
            _stealFill.SetParent(track.transform, false);
            _stealFill.anchorMin = Vector2.zero;
            _stealFill.anchorMax = new Vector2(0f, 1f);
            _stealFill.pivot = new Vector2(0f, 0.5f);
            _stealFill.offsetMin = Vector2.zero;
            _stealFill.offsetMax = Vector2.zero;
            fillObject.GetComponent<Image>().color = new Color(0.18f, 0.78f, 0.86f, 1f);
        }

        private void CreateSummary(Canvas canvas, Action restart)
        {
            _summaryPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 3 Summary",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(850f, 440f),
                new Color(0.02f, 0.05f, 0.055f, 0.97f));

            _summaryTitle = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Scene 3 Summary Title",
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
                "Scene 3 Summary Body",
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
                "Scene 3 Restart Button",
                "RESTART",
                new Vector2(0f, 46f),
                new Vector2(250f, 64f),
                new Color(0.18f, 0.48f, 0.3f, 1f),
                restart);
        }

        private void CreateIntro(Canvas canvas, Action startScene)
        {
            _introPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 3 Accomplice Intro",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1920f, 1080f),
                new Color(0.01f, 0.025f, 0.03f, 0.72f));

            var card = PrototypeUIFactory.CreatePanel(
                _introPanel.transform,
                "Scene 3 Intro Card",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-180f, 70f),
                new Vector2(980f, 390f),
                new Color(0.025f, 0.07f, 0.075f, 0.97f));

            PrototypeUIFactory.CreateText(
                card.transform,
                "Scene 3 Intro Title",
                "YOUR ACCOMPLICE",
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
                "Scene 3 Intro Body",
                "They will create distractions, but they will not tell you who the correct target is.\n\n" +
                "Everyone directly engaged becomes distracted, but some secure their phone first. " +
                "Look for an exposed phone together with 45° attention.",
                29,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -20f),
                new Vector2(870f, 210f),
                Color.white);

            PrototypeUIFactory.CreateText(
                _introPanel.transform,
                "Scene 3 Accomplice Pointer",
                "ACCOMPLICE\n↓",
                34,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(445f, 95f),
                new Vector2(300f, 120f),
                new Color(1f, 0.7f, 0.22f, 1f));

            PrototypeUIFactory.CreateButton(
                _introPanel.transform,
                "Scene 3 Start Button",
                "START",
                new Vector2(0f, 120f),
                new Vector2(280f, 70f),
                new Color(0.16f, 0.54f, 0.35f, 1f),
                startScene);
        }
    }
}
