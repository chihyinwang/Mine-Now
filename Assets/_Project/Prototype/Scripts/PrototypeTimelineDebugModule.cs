using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    /// <summary>
    /// PROTOTYPE-ONLY timeline and playback debug module. Scene controllers
    /// provide two adapters: deterministic seeking and scene-aware playback
    /// speed application. The module owns the reusable panel, labels, slider,
    /// and Slow / Play / Pause / Fast controls. P toggles the panel without
    /// requiring scene-specific keyboard code.
    /// </summary>
    public sealed class PrototypeTimelineDebugModule : MonoBehaviour
    {
        private GameObject _panel;
        private Slider _slider;
        private Text _value;
        private float _duration;
        private Action<float> _seek;
        private Action<float> _applyPlaybackSpeed;
        private Text _playbackValue;

        public bool IsVisible => _panel != null && _panel.activeSelf;
        public float PlaybackSpeed { get; private set; } = 1f;

        public void Initialize(
            Canvas canvas,
            float durationSeconds,
            Action<float> seek,
            Action<float> applyPlaybackSpeed)
        {
            _duration = Mathf.Max(1f, durationSeconds);
            _seek = seek ?? throw new ArgumentNullException(nameof(seek));
            _applyPlaybackSpeed = applyPlaybackSpeed ??
                throw new ArgumentNullException(nameof(applyPlaybackSpeed));
            BuildPanel(canvas);
            SetTime(0f);
            SetPlaybackSpeed(1f);
            SetVisible(false);
        }

        public void SetTime(float seconds)
        {
            if (_slider == null || _value == null)
            {
                return;
            }

            var clamped = Mathf.Clamp(seconds, 0f, _duration);
            _slider.SetValueWithoutNotify(Mathf.Floor(clamped));
            _value.text = $"{Clock(clamped)}  /  {Clock(_duration)}";
        }

        public void Toggle()
        {
            SetVisible(!IsVisible);
        }

        public void SetVisible(bool visible)
        {
            if (_panel != null)
            {
                _panel.SetActive(visible);
            }
        }

        public void SetPlaybackSpeed(float speed)
        {
            var normalized = NormalizePlaybackSpeed(speed);
            PlaybackSpeed = normalized;

            if (_playbackValue != null)
            {
                _playbackValue.text = PlaybackLabel(normalized);
            }
            _applyPlaybackSpeed?.Invoke(normalized);
        }

        private void Seek(float seconds)
        {
            var retainedPlaybackSpeed = PlaybackSpeed;
            try
            {
                _seek(seconds);
            }
            finally
            {
                // Some scene seek adapters rebuild their scene through the
                // same restart path used by R. A timeline seek must preserve
                // the requested debug speed even when that reset selects 1x.
                SetPlaybackSpeed(retainedPlaybackSpeed);
            }
        }

        private static float NormalizePlaybackSpeed(float speed) =>
            Mathf.Clamp(speed, 0f, 3f);

        private static string PlaybackLabel(float speed) =>
            speed <= 0f
                ? "PAUSED"
                : $"{speed:0.0}x";

        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.pKey.wasPressedThisFrame)
            {
                Toggle();
            }
        }

        private void BuildPanel(Canvas canvas)
        {
            _panel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "[DEBUG] Reusable Timeline Module",
                Vector2.zero,
                Vector2.zero,
                new Vector2(20f, 26f),
                new Vector2(430f, 178f),
                new Color(0.025f, 0.06f, 0.065f, 0.97f));
            _panel.transform.SetAsLastSibling();

            PrototypeUIFactory.CreateText(
                _panel.transform,
                "Debug Timeline Title",
                "DEBUG TIME  •  O / P: HIDE",
                18,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -11f),
                new Vector2(225f, 30f),
                new Color(0.45f, 0.9f, 0.84f, 1f));

            _value = PrototypeUIFactory.CreateText(
                _panel.transform,
                "Debug Timeline Value",
                "00:00  /  02:00",
                20,
                TextAnchor.MiddleRight,
                Vector2.one,
                Vector2.one,
                Vector2.one,
                new Vector2(-18f, -11f),
                new Vector2(170f, 30f),
                Color.white);

            var track = PrototypeUIFactory.CreatePanel(
                _panel.transform,
                "Debug Timeline Track",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 20f),
                new Vector2(388f, 14f),
                new Color(0.02f, 0.025f, 0.03f, 1f));

            _slider = track.AddComponent<Slider>();
            _slider.minValue = 0f;
            _slider.maxValue = _duration;
            _slider.wholeNumbers = true;
            _slider.direction = Slider.Direction.LeftToRight;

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
            fillObject.GetComponent<Image>().color =
                new Color(0.18f, 0.78f, 0.86f, 1f);

            var handleObject = new GameObject(
                "Debug Timeline Handle",
                typeof(RectTransform),
                typeof(Image));
            var handleRect = handleObject.GetComponent<RectTransform>();
            handleRect.SetParent(track.transform, false);
            handleRect.anchorMin = new Vector2(0f, 0.5f);
            handleRect.anchorMax = new Vector2(0f, 0.5f);
            handleRect.sizeDelta = new Vector2(22f, 30f);
            handleObject.GetComponent<Image>().color =
                new Color(1f, 0.84f, 0.22f, 1f);

            _slider.fillRect = fillRect;
            _slider.handleRect = handleRect;
            _slider.targetGraphic = handleObject.GetComponent<Image>();
            _slider.onValueChanged.AddListener(Seek);

            _playbackValue = PrototypeUIFactory.CreateText(
                _panel.transform,
                "Debug Playback Value",
                "1.0x",
                14,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 62f),
                new Vector2(100f, 20f),
                new Color(1f, 0.84f, 0.22f, 1f));
            CreatePlaybackButton(-135f, "SLOW", 0.5f);
            CreatePlaybackButton(-45f, "PLAY", 1f);
            CreatePlaybackButton(45f, "PAUSE", 0f);
            CreateFastPlaybackButton(135f);
        }

        private void CreatePlaybackButton(float x, string label, float speed)
        {
            PrototypeUIFactory.CreateButton(
                _panel.transform,
                $"Debug Playback {label}",
                label,
                new Vector2(x, 21f),
                new Vector2(82f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => SetPlaybackSpeed(speed));
        }

        private void CreateFastPlaybackButton(float x)
        {
            PrototypeUIFactory.CreateButton(
                _panel.transform,
                "Debug Playback FAST",
                "FAST",
                new Vector2(x, 21f),
                new Vector2(82f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => SetPlaybackSpeed(PlaybackSpeed >= 2f ? 3f : 2f));
        }

        private static string Clock(float seconds)
        {
            var total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
