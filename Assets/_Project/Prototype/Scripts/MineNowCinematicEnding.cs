using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    /// <summary>
    /// Full-screen narrative ending shown after Scene 4's final Job Report.
    /// Street foley owns the short aftermath beat; the ending theme enters only
    /// when the title treatment appears.
    /// </summary>
    internal sealed class MineNowCinematicEnding : MonoBehaviour
    {
        private const float FadeInDuration = 0.5f;
        private const float ThiefStartTime = 0.45f;
        private const float ThiefExitDuration = 5.1f;
        private const float VictimStartTime = 2.25f;
        private const float VictimFramesPerSecond = 12f;
        private const float PocketFoleyTime = 2.83f;
        private const float RealisationTime = 4.55f;
        private const float InterfaceStartTime = 5.6f;
        private const float InterfaceRevealDuration = 0.72f;
        private const float ButtonsStartTime = 6.02f;
        private const float ButtonsRevealDuration = 0.42f;
        private const float SequenceEndTime = 6.45f;
        private const float MaximumSequenceDeltaTime = 0.05f;

        private const string BackgroundPath =
            "Prototype/Art/high-street-scene-02";
        private const string ThiefFramesPath =
            "Prototype/Art/Thief03Scene4/RunningWest/Loop";
        private const string VictimFramesPath =
            "Prototype/Art/Scene1Ambient/target-backpocket-03/east/" +
            "FindingPhone/Action";
        private static readonly Color Cyan =
            new Color32(114, 239, 255, 255);
        private static readonly Color Ink =
            new Color32(238, 248, 245, 255);
        private static readonly Color Muted =
            new Color32(159, 180, 179, 255);
        private static readonly Vector2 ThiefStart = new(305f, -135f);
        private static readonly Vector2 ThiefExit = new(-1220f, -205f);
        private static readonly Vector2 VictimPosition = new(425f, -95f);
        private static readonly Vector2 NowTightPosition = new(0f, -190f);
        private static readonly Vector2 NowOverlapPosition = new(0f, -146f);

        private Action _playAgain;
        private Action _mainMenu;
        private MineNowEndingAudio _audio;
        private GameObject _root;
        private CanvasGroup _rootGroup;
        private RectTransform _world;
        private RawImage _thief;
        private RectTransform _thiefRect;
        private RawImage _victim;
        private CanvasGroup _phoneGlow;
        private CanvasGroup _interfaceGroup;
        private RectTransform _interfaceRect;
        private RectTransform _nowRect;
        private CanvasGroup _actionsGroup;
        private Button _playAgainButton;
        private Button _mainMenuButton;
        private Button _skipButton;
        private Texture2D _leftShadeTexture;
        private Texture2D[] _thiefFrames;
        private Texture2D[] _victimFrames;
        private Coroutine _sequence;
        private bool _showing;
        private bool _buttonsRevealed;
        private bool _skipRequested;
        private bool _thiefRunPlayed;
        private bool _pocketFoleyPlayed;
        private bool _realisationPlayed;
        private bool _titleMusicPlayed;

        public void Initialize(
            Canvas canvas,
            Action playAgain,
            Action mainMenu)
        {
            _playAgain = playAgain;
            _mainMenu = mainMenu;
            LoadArt();
            BuildInterface(canvas.transform);
            _root.SetActive(false);
        }

        public void Show(MineNowEndingAudio audio)
        {
            if (_showing)
            {
                return;
            }

            _audio = audio;
            _showing = true;
            _skipRequested = false;
            _buttonsRevealed = false;
            _realisationPlayed = false;
            MineNowClickableCursor.SetClickable(false);
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            if (_sequence != null)
            {
                StopCoroutine(_sequence);
            }
            _sequence = StartCoroutine(PlaySequence());
        }

        public void Hide()
        {
            _showing = false;
            _buttonsRevealed = false;
            _skipRequested = false;
            if (_sequence != null)
            {
                StopCoroutine(_sequence);
                _sequence = null;
            }
            _audio?.StopSequenceCues();
            MineNowClickableCursor.SetClickable(false);
            EventSystem.current?.SetSelectedGameObject(null);
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_showing || _buttonsRevealed || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Skip();
            }
        }

        private void OnDisable()
        {
            MineNowClickableCursor.SetClickable(false);
        }

        private void OnDestroy()
        {
            if (_leftShadeTexture != null)
            {
                Destroy(_leftShadeTexture);
                _leftShadeTexture = null;
            }
        }

        private void LoadArt()
        {
            _thiefFrames = LoadFrames(ThiefFramesPath);
            _victimFrames = LoadFrames(VictimFramesPath);
        }

        private void BuildInterface(Transform canvas)
        {
            _root = CreateRect(
                canvas,
                "MINE NOW Cinematic Ending",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            Stretch(_root.GetComponent<RectTransform>());
            _rootGroup = _root.AddComponent<CanvasGroup>();
            _rootGroup.alpha = 0f;
            _rootGroup.interactable = true;
            _rootGroup.blocksRaycasts = true;

            _world = CreateRect(
                _root.transform,
                "Cinematic World",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.62f, 0.58f),
                Vector2.zero,
                Vector2.zero).GetComponent<RectTransform>();
            _world.offsetMin = new Vector2(-80f, -45f);
            _world.offsetMax = new Vector2(80f, 45f);

            var backgroundTexture = Resources.Load<Texture2D>(BackgroundPath);
            if (backgroundTexture == null)
            {
                Debug.LogError(
                    "[MINE NOW Ending] Missing Resources/" +
                    BackgroundPath + ".png");
            }
            else
            {
                backgroundTexture.filterMode = FilterMode.Bilinear;
            }
            var background = CreateRawImage(
                _world,
                "High Street Aftermath",
                backgroundTexture,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero,
                new Color(0.7f, 0.78f, 0.8f, 1f));
            Stretch(background.rectTransform);

            _victim = CreateActor(
                _world,
                "Victim Discovering Missing Phone",
                First(_victimFrames),
                VictimPosition,
                new Vector2(230f, 230f),
                Color.white);

            _thief = CreateActor(
                _world,
                "Thief 03 Leaving",
                First(_thiefFrames),
                ThiefStart,
                new Vector2(230f, 230f),
                Color.white);
            _thiefRect = _thief.rectTransform;
            BuildPhoneGlow(_thief.transform);

            CreateSolidOverlay(
                _root.transform,
                "Cool Street Grade",
                new Color(0.01f, 0.055f, 0.075f, 0.32f));
            CreateGradientOverlay(
                _root.transform,
                "Left Cinematic Shade",
                new Color(0f, 0.004f, 0.006f, 0.99f),
                new Color(0f, 0.008f, 0.012f, 0.88f),
                new Color(0f, 0.008f, 0.012f, 0.06f),
                0.36f);
            BuildLetterbox(_root.transform);
            BuildSkipButton(_root.transform);
            BuildEndingCopy(_root.transform);
        }

        private void BuildPhoneGlow(Transform thief)
        {
            var glowObject = CreateRect(
                thief,
                "Phone Glow",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-11f, -7f),
                new Vector2(18f, 27f));
            glowObject.transform.SetAsFirstSibling();
            var glow = glowObject.AddComponent<Image>();
            glow.color = new Color(Cyan.r, Cyan.g, Cyan.b, 0.34f);
            glow.raycastTarget = false;
            var outline = glowObject.AddComponent<Outline>();
            outline.effectColor = new Color(Cyan.r, Cyan.g, Cyan.b, 0.3f);
            outline.effectDistance = new Vector2(2f, -2f);
            _phoneGlow = glowObject.AddComponent<CanvasGroup>();
            _phoneGlow.alpha = 0.1f;

            var phoneObject = CreateRect(
                thief,
                "Phone Screen",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(-11f, -7f),
                new Vector2(7f, 14f));
            phoneObject.transform.SetAsFirstSibling();
            var phone = phoneObject.AddComponent<Image>();
            phone.color = Cyan;
            phone.raycastTarget = false;
        }

        private void BuildLetterbox(Transform parent)
        {
            var top = CreateRect(
                parent,
                "Top Letterbox",
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(0.5f, 1f),
                Vector2.zero,
                new Vector2(0f, 58f));
            top.GetComponent<RectTransform>().offsetMin = new Vector2(0f, -58f);
            top.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            top.AddComponent<Image>().color = new Color(0.003f, 0.012f, 0.016f, 1f);

            var bottom = CreateRect(
                parent,
                "Bottom Letterbox",
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0.5f, 0f),
                Vector2.zero,
                new Vector2(0f, 58f));
            bottom.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            bottom.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 58f);
            bottom.AddComponent<Image>().color = new Color(0.003f, 0.012f, 0.016f, 1f);
        }

        private void BuildSkipButton(Transform parent)
        {
            var buttonRoot = CreateRect(
                parent,
                "Skip Ending",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-72f, -86f),
                new Vector2(190f, 44f));
            _skipButton = BuildMenuButton(
                buttonRoot.transform,
                "Skip",
                "SKIP",
                190f,
                Skip);
        }

        private void BuildEndingCopy(Transform parent)
        {
            var interfaceObject = CreateRect(
                parent,
                "Ending Interface",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(138f, -168f),
                new Vector2(620f, 720f));
            _interfaceRect = interfaceObject.GetComponent<RectTransform>();
            _interfaceGroup = interfaceObject.AddComponent<CanvasGroup>();
            _interfaceGroup.alpha = 0f;
            _interfaceGroup.interactable = false;
            _interfaceGroup.blocksRaycasts = false;

            var eyebrow = CreateText(
                interfaceObject.transform,
                "Ending Tagline",
                "’CAUSE YOU LOOKED AWAY.",
                19f,
                TextAnchor.UpperLeft,
                new Vector2(0f, 0f),
                new Vector2(530f, 40f),
                Cyan);
            eyebrow.fontStyle = FontStyles.Bold;
            eyebrow.fontWeight = FontWeight.Bold;

            var mine = CreateText(
                interfaceObject.transform,
                "MINE",
                "MINE",
                148f,
                TextAnchor.UpperLeft,
                new Vector2(0f, -36f),
                new Vector2(570f, 164f),
                Ink,
                true);
            mine.fontStyle = FontStyles.Bold;
            mine.fontWeight = FontWeight.Bold;

            var now = CreateText(
                interfaceObject.transform,
                "NOW",
                "NOW",
                148f,
                TextAnchor.UpperLeft,
                NowTightPosition,
                new Vector2(570f, 164f),
                Cyan,
                true);
            now.fontStyle = FontStyles.Bold;
            now.fontWeight = FontWeight.Bold;
            _nowRect = now.rectTransform;

            var subline = CreateText(
                interfaceObject.transform,
                "Ending Subline",
                "ONE GLANCE WAS ALL IT TOOK.",
                19f,
                TextAnchor.MiddleLeft,
                new Vector2(0f, -337f),
                new Vector2(480f, 36f),
                Ink);
            subline.fontStyle = FontStyles.Bold;
            subline.fontWeight = FontWeight.Bold;

            var actionsObject = CreateRect(
                interfaceObject.transform,
                "Ending Actions",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, -416f),
                new Vector2(360f, 116f));
            _actionsGroup = actionsObject.AddComponent<CanvasGroup>();
            _actionsGroup.alpha = 0f;
            _actionsGroup.interactable = false;
            _actionsGroup.blocksRaycasts = false;

            _playAgainButton = BuildMenuButton(
                actionsObject.transform,
                "Play Again",
                "PLAY AGAIN",
                360f,
                () => _playAgain?.Invoke());
            var playRect = _playAgainButton.GetComponent<RectTransform>();
            playRect.anchoredPosition = Vector2.zero;

            _mainMenuButton = BuildMenuButton(
                actionsObject.transform,
                "Main Menu",
                "MAIN MENU",
                360f,
                () => _mainMenu?.Invoke());
            var menuRect = _mainMenuButton.GetComponent<RectTransform>();
            menuRect.anchoredPosition = new Vector2(0f, -54f);

            _playAgainButton.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _mainMenuButton,
                selectOnDown = _mainMenuButton
            };
            _mainMenuButton.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _playAgainButton,
                selectOnDown = _playAgainButton
            };
        }

        private IEnumerator PlaySequence()
        {
            ResetPresentation();
            var elapsed = 0f;
            while (elapsed < SequenceEndTime && !_skipRequested)
            {
                // Entering Play Mode can report a multi-second first-frame
                // delta while Unity finishes switching to the Game view.
                // Keep the cinematic clock continuous so direct scene preview
                // and an in-game scene transition show the same opening beat.
                elapsed += Mathf.Min(
                    Time.unscaledDeltaTime,
                    MaximumSequenceDeltaTime);
                UpdatePresentation(elapsed);
                yield return null;
            }

            ApplyFinalPresentation();
            _sequence = null;
        }

        private void ResetPresentation()
        {
            _audio?.StopSequenceCues();
            _thiefRunPlayed = false;
            _pocketFoleyPlayed = false;
            _realisationPlayed = false;
            _titleMusicPlayed = false;
            _rootGroup.alpha = 0f;
            _world.localScale = Vector3.one * 1.02f;
            _world.anchoredPosition = Vector2.zero;
            _thiefRect.anchoredPosition = ThiefStart;
            _thief.gameObject.SetActive(true);
            _victim.texture = First(_victimFrames);
            _interfaceRect.anchoredPosition = new Vector2(120f, -168f);
            _interfaceGroup.alpha = 0f;
            _interfaceGroup.interactable = false;
            _interfaceGroup.blocksRaycasts = false;
            _nowRect.anchoredPosition = NowTightPosition;
            _actionsGroup.alpha = 0f;
            _actionsGroup.interactable = false;
            _actionsGroup.blocksRaycasts = false;
            _skipButton.gameObject.SetActive(true);
            _phoneGlow.alpha = 0.1f;
            EventSystem.current?.SetSelectedGameObject(null);
        }

        private void UpdatePresentation(float elapsed)
        {
            _rootGroup.alpha = EaseOutCubic(
                Mathf.Clamp01(elapsed / FadeInDuration));

            var cameraProgress = EaseInOutCubic(
                Mathf.Clamp01(elapsed / SequenceEndTime));
            _world.localScale = Vector3.one * Mathf.Lerp(
                1.02f,
                1.2f,
                cameraProgress);
            _world.anchoredPosition = PixelLerp(
                Vector2.zero,
                new Vector2(-78f, 26f),
                cameraProgress);

            var thiefProgress = Mathf.Clamp01(
                (elapsed - ThiefStartTime) / ThiefExitDuration);
            if (!_thiefRunPlayed && elapsed >= ThiefStartTime)
            {
                _thiefRunPlayed = true;
                _audio?.PlayThiefRun();
            }
            _thiefRect.anchoredPosition = PixelLerp(
                ThiefStart,
                ThiefExit,
                thiefProgress);
            SetLoopFrame(_thief, _thiefFrames, elapsed, 10f);
            if (thiefProgress >= 1f)
            {
                _thief.gameObject.SetActive(false);
                _audio?.StopThiefRun();
            }

            var victimFrame = Mathf.Clamp(
                Mathf.FloorToInt(
                    (elapsed - VictimStartTime) * VictimFramesPerSecond),
                0,
                Mathf.Max(0, _victimFrames.Length - 1));
            if (_victimFrames.Length > 0)
            {
                _victim.texture = _victimFrames[victimFrame];
            }

            if (!_pocketFoleyPlayed && elapsed >= PocketFoleyTime)
            {
                _pocketFoleyPlayed = true;
                _audio?.PlayPocketSearch();
            }

            var glowPulse = 0.18f + 0.42f *
                (0.5f + 0.5f * Mathf.Sin(elapsed * 7.2f));
            var glowFade = 1f - Mathf.Clamp01(
                (elapsed - RealisationTime) / 0.5f);
            _phoneGlow.alpha = glowPulse * glowFade;

            if (!_realisationPlayed && elapsed >= RealisationTime)
            {
                _realisationPlayed = true;
                _audio?.PlayEndingRealisation();
            }

            var interfaceProgress = EaseOutCubic(Mathf.Clamp01(
                (elapsed - InterfaceStartTime) / InterfaceRevealDuration));
            _interfaceGroup.alpha = interfaceProgress;
            _interfaceRect.anchoredPosition = PixelLerp(
                new Vector2(120f, -168f),
                new Vector2(138f, -168f),
                interfaceProgress);
            _nowRect.anchoredPosition = PixelLerp(
                NowTightPosition,
                NowOverlapPosition,
                interfaceProgress);
            if (!_titleMusicPlayed && elapsed >= InterfaceStartTime)
            {
                _titleMusicPlayed = true;
                _audio?.PlayEndingTitleMusic();
            }

            var buttonProgress = EaseOutCubic(Mathf.Clamp01(
                (elapsed - ButtonsStartTime) / ButtonsRevealDuration));
            _actionsGroup.alpha = buttonProgress;
        }

        private void ApplyFinalPresentation()
        {
            _audio?.StopThiefRun();
            _audio?.StopPocketSearch();
            if (!_titleMusicPlayed)
            {
                _titleMusicPlayed = true;
                _audio?.PlayEndingTitleMusic();
            }
            _rootGroup.alpha = 1f;
            _world.localScale = Vector3.one * 1.2f;
            _world.anchoredPosition = new Vector2(-78f, 26f);
            _thief.gameObject.SetActive(false);
            if (_victimFrames.Length > 0)
            {
                _victim.texture = _victimFrames[^1];
            }
            _phoneGlow.alpha = 0f;
            _interfaceGroup.alpha = 1f;
            _interfaceRect.anchoredPosition = new Vector2(138f, -168f);
            _nowRect.anchoredPosition = NowOverlapPosition;
            _interfaceGroup.interactable = true;
            _interfaceGroup.blocksRaycasts = true;
            _actionsGroup.alpha = 1f;
            _actionsGroup.interactable = true;
            _actionsGroup.blocksRaycasts = true;
            _skipButton.gameObject.SetActive(false);
            _buttonsRevealed = true;
            EventSystem.current?.SetSelectedGameObject(
                _playAgainButton.gameObject);
        }

        private void Skip()
        {
            if (!_showing || _buttonsRevealed)
            {
                return;
            }

            _audio?.PlayConfirm();
            _skipRequested = true;
        }

        private Button BuildMenuButton(
            Transform parent,
            string name,
            string label,
            float width,
            Action callback)
        {
            var buttonObject = CreateRect(
                parent,
                name,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                Vector2.zero,
                new Vector2(width, 46f));
            var background = buttonObject.AddComponent<Image>();
            background.color = Color.clear;

            var accentObject = CreateRect(
                buttonObject.transform,
                "Accent",
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                new Vector2(2f, 0f));
            var accentRect = accentObject.GetComponent<RectTransform>();
            accentRect.offsetMin = Vector2.zero;
            accentRect.offsetMax = new Vector2(2f, 0f);
            var accent = accentObject.AddComponent<Image>();
            accent.color = Color.clear;
            accent.raycastTarget = false;

            var caret = CreateText(
                buttonObject.transform,
                "Caret",
                "▶",
                17f,
                TextAnchor.MiddleCenter,
                new Vector2(5f, 0f),
                new Vector2(24f, 46f),
                Color.clear);
            var labelText = CreateText(
                buttonObject.transform,
                "Label",
                label,
                24f,
                TextAnchor.MiddleLeft,
                new Vector2(34f, 0f),
                new Vector2(width - 50f, 46f),
                Muted);
            labelText.fontStyle = FontStyles.Bold;
            labelText.fontWeight = FontWeight.Bold;

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => callback?.Invoke());
            buttonObject.AddComponent<MineNowMenuButtonView>().Initialize(
                background,
                accent,
                caret,
                labelText,
                Cyan,
                Ink,
                Muted);
            return button;
        }

        private static RawImage CreateActor(
            Transform parent,
            string name,
            Texture texture,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            var actor = CreateRawImage(
                parent,
                name,
                texture,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                anchoredPosition,
                size,
                color);
            actor.raycastTarget = false;
            return actor;
        }

        private static RawImage CreateRawImage(
            Transform parent,
            string name,
            Texture texture,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            var imageObject = CreateRect(
                parent,
                name,
                anchorMin,
                anchorMax,
                pivot,
                anchoredPosition,
                size);
            var image = imageObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void CreateSolidOverlay(
            Transform parent,
            string name,
            Color color)
        {
            var overlay = CreateRect(
                parent,
                name,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            Stretch(overlay.GetComponent<RectTransform>());
            var image = overlay.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private void CreateGradientOverlay(
            Transform parent,
            string name,
            Color left,
            Color middle,
            Color right,
            float middlePoint)
        {
            var overlay = CreateRect(
                parent,
                name,
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            Stretch(overlay.GetComponent<RectTransform>());
            _leftShadeTexture = new Texture2D(
                256,
                1,
                TextureFormat.RGBA32,
                false)
            {
                name = "MINE NOW Ending Left Shade",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color[256];
            for (var index = 0; index < pixels.Length; index++)
            {
                var progress = index / (pixels.Length - 1f);
                pixels[index] = progress <= middlePoint
                    ? Color.Lerp(
                        left,
                        middle,
                        progress / Mathf.Max(0.001f, middlePoint))
                    : Color.Lerp(
                        middle,
                        right,
                        (progress - middlePoint) /
                        Mathf.Max(0.001f, 1f - middlePoint));
            }
            _leftShadeTexture.SetPixels(pixels);
            _leftShadeTexture.Apply(false, true);
            var gradient = overlay.AddComponent<RawImage>();
            gradient.texture = _leftShadeTexture;
            gradient.color = Color.white;
            gradient.raycastTarget = false;
        }

        private static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string value,
            float fontSize,
            TextAnchor alignment,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color,
            bool displayFont = false)
        {
            var text = PrototypeUIFactory.CreateTextMeshPro(
                parent,
                name,
                value,
                fontSize,
                alignment,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                anchoredPosition,
                size,
                color,
                displayFont);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.extraPadding = true;
            return text;
        }

        private static GameObject CreateRect(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            var rect = gameObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return gameObject;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Texture2D[] LoadFrames(string resourcePath)
        {
            var frames = Resources.LoadAll<Texture2D>(resourcePath);
            Array.Sort(
                frames,
                (left, right) => string.CompareOrdinal(left.name, right.name));
            foreach (var frame in frames)
            {
                frame.filterMode = FilterMode.Point;
                frame.wrapMode = TextureWrapMode.Clamp;
            }
            if (frames.Length == 0)
            {
                Debug.LogError(
                    "[MINE NOW Ending] No animation frames at Resources/" +
                    resourcePath);
            }
            return frames;
        }

        private static Texture2D First(Texture2D[] frames) =>
            frames.Length > 0 ? frames[0] : null;

        private static void SetLoopFrame(
            RawImage image,
            Texture2D[] frames,
            float elapsed,
            float framesPerSecond)
        {
            if (frames.Length == 0)
            {
                return;
            }
            var frame = Mathf.FloorToInt(elapsed * framesPerSecond) %
                frames.Length;
            image.texture = frames[frame];
        }

        private static Vector2 PixelLerp(Vector2 from, Vector2 to, float time)
        {
            var value = Vector2.LerpUnclamped(from, to, time);
            return new Vector2(Mathf.Round(value.x), Mathf.Round(value.y));
        }

        private static float EaseOutCubic(float value) =>
            1f - Mathf.Pow(1f - Mathf.Clamp01(value), 3f);

        private static float EaseInOutCubic(float value)
        {
            value = Mathf.Clamp01(value);
            return value < 0.5f
                ? 4f * value * value * value
                : 1f - Mathf.Pow(-2f * value + 2f, 3f) / 2f;
        }
    }

}
