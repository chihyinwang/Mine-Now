using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class SupermarketScene1HUD : MonoBehaviour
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

        public void Initialize(
            Canvas canvas,
            Action send,
            Action cancel,
            Action abort,
            Action restart)
        {
            CreateTopBar(canvas);
            CreateTargetTracker(canvas);
            CreateActionBar(canvas, send, cancel, abort);
            CreateStealProgress(canvas);
            CreateSummary(canvas, restart);

            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Scene Feedback",
                string.Empty,
                34,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 250f),
                new Vector2(1040f, 74f),
                new Color(1f, 0.95f, 0.68f, 1f));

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
                    "Click any shopper. Only someone with both cues is a valid target.",
                AttemptPhase.Focus =>
                    "Compare phone exposure with attention, then SEND or CANCEL.",
                AttemptPhase.Approaching => "Approaching — keep watching. ABORT if attention returns.",
                AttemptPhase.Stealing => "Stealing — the scene clock and attention still move.",
                AttemptPhase.Resolved => "Returning to a nearby safe position…",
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
                    "0 / 3 phones\n\nWatch for an exposed phone and 45° attention.";
            }
            else if (stars >= 3)
            {
                _summaryTitle.text = "FULL MASTERY  ★★★";
                _summaryBody.text =
                    "3 / 3 phones\n\nYou read both repeating windows and the one-time queue window.";
            }
            else
            {
                _summaryTitle.text = "SCENE CLEARED";
                _summaryBody.text =
                    $"{stars} / 3 phones\n\nOne star clears the scene. Replay for the remaining targets.";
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
                "Scene Top Bar",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -18f),
                new Vector2(1780f, 92f),
                new Color(0.025f, 0.06f, 0.065f, 0.9f));

            PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene Name",
                "SCENE 1  •  SUPERMARKET",
                30,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(0f, 0.5f),
                new Vector2(28f, 0f),
                new Vector2(520f, 72f),
                new Color(0.78f, 0.96f, 0.9f, 1f));

            _timer = PrototypeUIFactory.CreateText(
                topBar.transform,
                "Scene Timer",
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
                "Scene Stars",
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
                "Target Tracker",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-20f, -126f),
                new Vector2(465f, 196f),
                new Color(0.025f, 0.06f, 0.065f, 0.88f));

            PrototypeUIFactory.CreateText(
                tracker.transform,
                "Target Tracker Label",
                "TARGETS  •  1 PHONE = 1 STAR",
                22,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -12f),
                new Vector2(415f, 34f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            for (var index = 0; index < _targetRows.Length; index++)
            {
                _targetRows[index] = PrototypeUIFactory.CreateText(
                    tracker.transform,
                    $"Target {index + 1} Status",
                    string.Empty,
                    21,
                    TextAnchor.MiddleLeft,
                    new Vector2(0f, 1f),
                    new Vector2(1f, 1f),
                    new Vector2(0.5f, 1f),
                    new Vector2(0f, -53f - index * 43f),
                    new Vector2(415f, 36f),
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
                "Scene Action Bar",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 26f),
                new Vector2(900f, 128f),
                new Color(0.025f, 0.06f, 0.065f, 0.93f));

            _instruction = PrototypeUIFactory.CreateText(
                actionBar.transform,
                "Scene Instruction",
                string.Empty,
                25,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -13f),
                new Vector2(850f, 40f),
                new Color(0.92f, 0.96f, 0.94f, 1f));

            _sendButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene Send Button",
                "SEND",
                new Vector2(-130f, 13f),
                new Vector2(220f, 56f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _cancelButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene Cancel Button",
                "CANCEL",
                new Vector2(130f, 13f),
                new Vector2(220f, 56f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                cancel);
            _abortButton = PrototypeUIFactory.CreateButton(
                actionBar.transform,
                "Scene Abort Button",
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
                "Scene Steal Progress",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 171f),
                new Vector2(620f, 70f),
                new Color(0.025f, 0.06f, 0.065f, 0.94f));

            PrototypeUIFactory.CreateText(
                _stealPanel.transform,
                "Scene Steal Label",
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
                "Scene Progress Track",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 12f),
                new Vector2(576f, 21f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            var fillObject = new GameObject("Scene Progress Fill", typeof(RectTransform), typeof(Image));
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
                "Scene Summary",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(790f, 420f),
                new Color(0.02f, 0.05f, 0.055f, 0.97f));

            _summaryTitle = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Summary Title",
                string.Empty,
                46,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -42f),
                new Vector2(700f, 70f),
                new Color(1f, 0.84f, 0.22f, 1f));

            _summaryBody = PrototypeUIFactory.CreateText(
                _summaryPanel.transform,
                "Summary Body",
                string.Empty,
                29,
                TextAnchor.MiddleCenter,
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f),
                new Vector2(690f, 190f),
                Color.white);

            PrototypeUIFactory.CreateButton(
                _summaryPanel.transform,
                "Summary Restart Button",
                "RESTART",
                new Vector2(0f, 46f),
                new Vector2(250f, 64f),
                new Color(0.18f, 0.48f, 0.3f, 1f),
                restart);
        }
    }
}
