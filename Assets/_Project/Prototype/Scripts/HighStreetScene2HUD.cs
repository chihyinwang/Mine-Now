using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class HighStreetScene2HUD : MonoBehaviour
    {
        private Text _timer;
        private Text _stars;
        private Text _instruction;
        private Text _feedback;
        private readonly Text[] _targetRows = new Text[3];
        private Button _sendButton;
        private Button _cancelButton;
        private Button _abortButton;
        private GameObject _stealPanel;
        private RectTransform _stealFill;
        private GameObject _summaryPanel;
        private Text _summaryTitle;
        private Text _summaryBody;
        private GameObject _debugTimelinePanel;
        private Slider _debugTimelineSlider;
        private Text _debugTimelineValue;

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart,
            Action<float> seek)
        {
            CreateTopBar(canvas);
            CreateTargetTracker(canvas);
            CreateActionBar(canvas, send, cancel, abort);
            CreateStealProgress(canvas);
            CreateSummary(canvas, restart);
            CreateDebugTimeline(canvas, seek);

            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Scene 2 Feedback",
                string.Empty,
                32,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 250f),
                new Vector2(1100f, 76f),
                new Color(1f, 0.95f, 0.68f, 1f));

            SetPhase(AttemptPhase.Observe);
            HideSummary();
            SetDebugTimelineVisible(false);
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

        public void SetTargetStatus(int index, string value, Color color)
        {
            if (index < 0 || index >= _targetRows.Length || _targetRows[index] == null)
            {
                return;
            }

            _targetRows[index].text = value;
            _targetRows[index].color = color;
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
                    "Click a moving target to inspect their phone and attention.",
                AttemptPhase.Focus =>
                    "Wait for an exposed phone and a fully narrowed 45° attention cone.",
                AttemptPhase.Approaching =>
                    "Approaching from behind — ABORT if their attention starts returning.",
                AttemptPhase.Stealing =>
                    "Stealing — finish before attention reaches a full 360°.",
                AttemptPhase.Resolved => "Returning to your last safe position…",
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
                    "0 / 3 phones\n\nRead all three conditions: phone exposed, distracted, and approachable from behind.";
            }
            else if (stars >= 3)
            {
                _summaryTitle.text = "FULL MASTERY  ★★★";
                _summaryBody.text =
                    "3 / 3 phones\n\nYou read the shop-window, performer, and food-queue opportunities.";
            }
            else
            {
                _summaryTitle.text = "SCENE CLEARED";
                _summaryBody.text =
                    $"{stars} / 3 phones\n\nOne star clears the scene. Replay to master the remaining moving targets.";
            }
        }

        public void HideSummary()
        {
            _summaryPanel.SetActive(false);
        }

        public void ToggleDebugTimeline()
        {
            SetDebugTimelineVisible(!_debugTimelinePanel.activeSelf);
        }

        public void SetDebugTimelineVisible(bool visible)
        {
            _debugTimelinePanel.SetActive(visible);
        }

        public void SetDebugTimelineTime(float seconds)
        {
            seconds = Mathf.Clamp(seconds, 0f, 120f);
            var wholeSeconds = Mathf.FloorToInt(seconds);
            _debugTimelineSlider.SetValueWithoutNotify(wholeSeconds);
            _debugTimelineValue.text =
                $"{wholeSeconds / 60:00}:{wholeSeconds % 60:00}  /  02:00";
        }

        private void CreateTopBar(Canvas canvas)
        {
            var topBar = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 2 Top Bar",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -18f),
                new Vector2(1780f, 92f),
                new Color(0.025f, 0.06f, 0.065f, 0.9f));

            PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene 2 Name",
                "SCENE 2  •  HIGH STREET",
                30,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(0f, 0.5f),
                new Vector2(28f, 0f),
                new Vector2(540f, 72f),
                new Color(0.78f, 0.96f, 0.9f, 1f));

            _timer = PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene 2 Timer",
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
                "Scene 2 Stars",
                "STARS  ☆☆☆",
                34,
                TextAnchor.MiddleRight,
                new Vector2(1f, 0f),
                new Vector2(1f, 1f),
                new Vector2(1f, 0.5f),
                new Vector2(-28f, 0f),
                new Vector2(520f, 72f),
                new Color(1f, 0.84f, 0.22f, 1f));
        }

        private void CreateTargetTracker(Canvas canvas)
        {
            var tracker = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Scene 2 Target Tracker",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-20f, -126f),
                new Vector2(520f, 196f),
                new Color(0.025f, 0.06f, 0.065f, 0.88f));

            PrototypeUIFactory.CreateText(
                tracker.transform,
                "Scene 2 Tracker Label",
                "TARGETS  •  1 PHONE = 1 STAR",
                22,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -12f),
                new Vector2(470f, 34f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            for (var index = 0; index < _targetRows.Length; index++)
            {
                _targetRows[index] = PrototypeUIFactory.CreateText(
                    tracker.transform,
                    $"Scene 2 Target {index + 1} Status",
                    string.Empty,
                    20,
                    TextAnchor.MiddleLeft,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(0.5f, 1f),
                    new Vector2(0f, -53f - index * 43f),
                    new Vector2(470f, 36f),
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
                "Scene 2 Action Bar",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 26f),
                new Vector2(940f, 128f),
                new Color(0.025f, 0.06f, 0.065f, 0.93f));

            _instruction = PrototypeUIFactory.CreateText(
                actionBar.transform,
                "Scene 2 Instruction",
                string.Empty,
                24,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -13f),
                new Vector2(890f, 40f),
                new Color(0.92f, 0.96f, 0.94f, 1f));

            _sendButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 2 Send Button",
                "SEND",
                new Vector2(-130f, 13f),
                new Vector2(220f, 56f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _cancelButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 2 Cancel Button",
                "CANCEL",
                new Vector2(130f, 13f),
                new Vector2(220f, 56f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene 2 Abort Button",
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
                "Scene 2 Steal Progress",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 171f),
                new Vector2(620f, 70f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));

            PrototypeUIFactory.CreateText(
                _stealPanel.transform,
                "Scene 2 Steal Label",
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
                "Scene 2 Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(576f, 21f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject(
                "Scene 2 Progress Fill",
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
                "Scene 2 Summary",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(830f, 430f),
                new Color(0.02f, 0.05f, 0.055f, 0.97f));

            _summaryTitle = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Scene 2 Summary Title",
                string.Empty,
                46,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -42f),
                new Vector2(740f, 70f),
                new Color(1f, 0.84f, 0.22f, 1f));

            _summaryBody = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Scene 2 Summary Body",
                string.Empty,
                28,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f),
                new Vector2(730f, 200f),
                Color.white);

            PrototypeUIFactory.CreateButton(
                _summaryPanel.transform,
                "Scene 2 Restart Button",
                "RESTART",
                new Vector2(0f, 46f),
                new Vector2(250f, 64f),
                new Color(0.18f, 0.48f, 0.3f, 1f),
                restart);
        }

        private void CreateDebugTimeline(Canvas canvas, Action<float> seek)
        {
            _debugTimelinePanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "[DEBUG] Scene 2 Timeline",
                new Vector2(1f, 0f),
                new Vector2(1f, 0f),
                new Vector2(-20f, 26f),
                new Vector2(430f, 178f),
                new Color(0.025f, 0.06f, 0.065f, 0.96f));

            PrototypeUIFactory.CreateText(
                _debugTimelinePanel.transform,
                "Debug Timeline Title",
                "DEBUG TIME  •  P: HIDE",
                18,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -11f),
                new Vector2(225f, 30f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            _debugTimelineValue = PrototypeUIFactory.CreateText(
                _debugTimelinePanel.transform,
                "Debug Timeline Value",
                "00:00  /  02:00",
                20,
                TextAnchor.MiddleRight,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-18f, -11f),
                new Vector2(150f, 30f),
                Color.white);

            var track = PrototypeUIFactory.CreatePanel(
                _debugTimelinePanel.transform,
                "Debug Timeline Track",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 20f),
                new Vector2(388f, 14f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            _debugTimelineSlider = track.AddComponent<Slider>();
            _debugTimelineSlider.minValue = 0f;
            _debugTimelineSlider.maxValue = 120f;
            _debugTimelineSlider.wholeNumbers = true;
            _debugTimelineSlider.direction = Slider.Direction.LeftToRight;

            var fillObject = new GameObject(
                "Debug Timeline Fill",
                typeof(RectTransform),
                typeof(Image));
            var fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.SetParent(track.transform, false);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillObject.GetComponent<Image>().color = new Color(0.18f, 0.78f, 0.86f, 1f);

            var handleObject = new GameObject(
                "Debug Timeline Handle",
                typeof(RectTransform),
                typeof(Image));
            var handleRect = handleObject.GetComponent<RectTransform>();
            handleRect.SetParent(track.transform, false);
            handleRect.anchorMin = new Vector2(0f, 0.5f);
            handleRect.anchorMax = new Vector2(0f, 0.5f);
            handleRect.sizeDelta = new Vector2(22f, 30f);
            handleObject.GetComponent<Image>().color = new Color(1f, 0.84f, 0.22f, 1f);

            _debugTimelineSlider.fillRect = fillRect;
            _debugTimelineSlider.handleRect = handleRect;
            _debugTimelineSlider.targetGraphic = handleObject.GetComponent<Image>();
            _debugTimelineSlider.onValueChanged.AddListener(value => seek?.Invoke(value));

            PrototypeUIFactory.CreateButton(
                _debugTimelinePanel.transform,
                "Debug Jump 30 Seconds",
                "00:30",
                new Vector2(-120f, 21f),
                new Vector2(104f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => seek?.Invoke(30f));
            PrototypeUIFactory.CreateButton(
                _debugTimelinePanel.transform,
                "Debug Jump 60 Seconds",
                "01:00",
                new Vector2(0f, 21f),
                new Vector2(104f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => seek?.Invoke(60f));
            PrototypeUIFactory.CreateButton(
                _debugTimelinePanel.transform,
                "Debug Jump 90 Seconds",
                "01:30",
                new Vector2(120f, 21f),
                new Vector2(104f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => seek?.Invoke(90f));

            SetDebugTimelineTime(0f);
        }
    }
}
