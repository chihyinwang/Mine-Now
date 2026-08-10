using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public static class MineNowMainMenuBootstrap
    {
        public const string SceneName = "MainMenu";
        public const string TutorialSceneName = "TutorialScene";
        private const string RuntimeRootName = "[MINE NOW] Main Menu";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoadHandler()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            BuildMainMenu(scene);
        }

        private static void BuildMainMenu(Scene scene)
        {
            if (scene.name != SceneName ||
                GameObject.Find(RuntimeRootName) != null)
            {
                return;
            }

            var placeholder = GameObject.Find("Square");
            if (placeholder != null)
            {
                UnityEngine.Object.Destroy(placeholder);
            }

            ConfigureCamera();
            var root = new GameObject(RuntimeRootName);
            var audio = root.AddComponent<MineNowMainMenuAudio>();
            audio.Initialize();
            root.AddComponent<MineNowMainMenuController>().Initialize(audio);
            Debug.Log("[MINE NOW] Main menu runtime UI built.");
        }

        private static void ConfigureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.035f, 0.045f, 1f);
            camera.transform.position = new Vector3(0f, 0f, -10f);
            if (camera.GetComponent<AudioListener>() == null)
            {
                camera.gameObject.AddComponent<AudioListener>();
            }
        }
    }

    internal sealed class MineNowMainMenuController : MonoBehaviour
    {
        private static readonly Color Cyan = new Color32(114, 239, 255, 255);
        private static readonly Color Ink = new Color32(238, 248, 245, 255);
        private static readonly Color Muted = new Color32(159, 180, 179, 255);

        private Canvas _canvas;
        private CanvasGroup _interfaceGroup;
        private RectTransform _interfaceRect;
        private GameObject _mainMenu;
        private GameObject _settingsPanel;
        private CanvasGroup _settingsGroup;
        private TextMeshProUGUI _loadingText;
        private Button _startButton;
        private Button _settingsButton;
        private Button _quitButton;
        private Slider _masterSlider;
        private Slider _musicSlider;
        private Slider _soundEffectsSlider;
        private MineNowMainMenuAudio _audio;
        private bool _settingsOpen;
        private bool _transitioning;

        public void Initialize(MineNowMainMenuAudio audio)
        {
            _audio = audio;
            BuildInterface();
            StartCoroutine(AnimateInterfaceIn());
        }

        private void Update()
        {
            if (!_settingsOpen || _transitioning || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseSettings();
            }
        }

        private void BuildInterface()
        {
            _canvas = PrototypeUIFactory.CreateCanvas();
            _canvas.name = "MINE NOW Main Menu Canvas";

            CreateStaticBackground();
            CreateStaticDecoration();

            var interfaceObject = CreateRect(
                _canvas.transform,
                "Animated Interface",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            _interfaceRect = interfaceObject.GetComponent<RectTransform>();
            _interfaceRect.offsetMin = Vector2.zero;
            _interfaceRect.offsetMax = Vector2.zero;
            _interfaceGroup = interfaceObject.AddComponent<CanvasGroup>();
            _interfaceGroup.alpha = 0f;
            _interfaceGroup.interactable = false;
            _interfaceGroup.blocksRaycasts = false;

            CreateBrand(interfaceObject.transform);
            CreateMainMenu(interfaceObject.transform);
            CreateSettings(interfaceObject.transform);
            CreateLoadingLabel();
        }

        private void CreateStaticBackground()
        {
            var texture = Resources.Load<Texture2D>(
                "Prototype/Art/mine-now-main-menu-background");
            if (texture == null)
            {
                Debug.LogError(
                    "[MINE NOW] Missing Resources/Prototype/Art/" +
                    "mine-now-main-menu-background.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            var backgroundObject = CreateRect(
                _canvas.transform,
                "Static High Street Background",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            var backgroundRect = backgroundObject.GetComponent<RectTransform>();
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;
            var background = backgroundObject.AddComponent<RawImage>();
            background.texture = texture;
            background.color = Color.white;
            background.raycastTarget = false;
        }

        private void CreateStaticDecoration()
        {
            var shade = CreateRect(
                _canvas.transform,
                "Left Readability Shade",
                new Vector2(0f, 0f),
                new Vector2(0.43f, 1f),
                new Vector2(0f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            var shadeRect = shade.GetComponent<RectTransform>();
            shadeRect.offsetMin = Vector2.zero;
            shadeRect.offsetMax = Vector2.zero;
            var shadeImage = shade.AddComponent<Image>();
            shadeImage.color = new Color(0.01f, 0.04f, 0.065f, 0.15f);
            shadeImage.raycastTarget = false;

            var rule = CreateRect(
                _canvas.transform,
                "Cyan Pixel Rule",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(81f, -108f),
                new Vector2(2f, 864f));
            var ruleImage = rule.AddComponent<Image>();
            ruleImage.color = new Color(Cyan.r, Cyan.g, Cyan.b, 0.76f);
            ruleImage.raycastTarget = false;
        }

        private void CreateBrand(Transform parent)
        {
            var brand = CreateRect(
                parent,
                "Brand",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(138f, -142f),
                new Vector2(600f, 360f));

            var mine = CreateText(
                brand.transform,
                "MINE",
                "MINE",
                148,
                TextAnchor.UpperLeft,
                new Vector2(0f, 0f),
                new Vector2(570f, 164f),
                Ink,
                true);
            mine.fontStyle = FontStyles.Bold;
            mine.fontWeight = FontWeight.Bold;

            var now = CreateText(
                brand.transform,
                "NOW",
                "NOW",
                148,
                TextAnchor.UpperLeft,
                new Vector2(0f, -106f),
                new Vector2(570f, 164f),
                Cyan,
                true);
            now.fontStyle = FontStyles.Bold;
            now.fontWeight = FontWeight.Bold;

            var taglineRule = CreateRect(
                brand.transform,
                "Tagline Rule",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(1f, -277f),
                new Vector2(3f, 29f));
            taglineRule.AddComponent<Image>().color = Cyan;

            var tagline = CreateText(
                brand.transform,
                "Tagline",
                "’CAUSE YOU LOOKED AWAY.",
                19,
                TextAnchor.MiddleLeft,
                new Vector2(13f, -271f),
                new Vector2(420f, 36f),
                Ink);
            tagline.fontStyle = FontStyles.Bold;
            tagline.fontWeight = FontWeight.Bold;
        }

        private void CreateMainMenu(Transform parent)
        {
            _mainMenu = CreateRect(
                parent,
                "Main Menu",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(138f, -594f),
                new Vector2(360f, 180f));

            _startButton = CreateMenuButton(
                _mainMenu.transform,
                "Start Game",
                "START GAME",
                0f,
                BeginGame);
            _settingsButton = CreateMenuButton(
                _mainMenu.transform,
                "Settings",
                "SETTINGS",
                -54f,
                OpenSettings);
            _quitButton = CreateMenuButton(
                _mainMenu.transform,
                "Quit",
                "QUIT",
                -108f,
                QuitGame);

            var startNavigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _quitButton,
                selectOnDown = _settingsButton
            };
            _startButton.navigation = startNavigation;

            var settingsNavigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _startButton,
                selectOnDown = _quitButton
            };
            _settingsButton.navigation = settingsNavigation;

            var quitNavigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _settingsButton,
                selectOnDown = _startButton
            };
            _quitButton.navigation = quitNavigation;
        }

        private Button CreateMenuButton(
            Transform parent,
            string name,
            string label,
            float y,
            Action callback)
        {
            var buttonObject = CreateRect(
                parent,
                name,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, y),
                new Vector2(360f, 46f));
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
                17,
                TextAnchor.MiddleCenter,
                new Vector2(5f, 0f),
                new Vector2(24f, 46f),
                Color.clear);

            var labelText = CreateText(
                buttonObject.transform,
                "Label",
                label,
                24,
                TextAnchor.MiddleLeft,
                new Vector2(34f, 0f),
                new Vector2(310f, 46f),
                Muted);
            labelText.fontStyle = FontStyles.Bold;
            labelText.fontWeight = FontWeight.Bold;

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => callback?.Invoke());

            var view = buttonObject.AddComponent<MineNowMenuButtonView>();
            view.Initialize(background, accent, caret, labelText, Cyan, Ink, Muted);
            return button;
        }

        private void CreateSettings(Transform parent)
        {
            _settingsPanel = CreateRect(
                parent,
                "Settings Panel",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(138f, -515f),
                new Vector2(410f, 500f));
            _settingsGroup = _settingsPanel.AddComponent<CanvasGroup>();

            var headingAccent = CreateRect(
                _settingsPanel.transform,
                "Heading Accent",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, -4f),
                new Vector2(10f, 10f));
            headingAccent.AddComponent<Image>().color = Cyan;
            var heading = CreateText(
                _settingsPanel.transform,
                "Heading",
                "SETTINGS",
                22,
                TextAnchor.UpperLeft,
                new Vector2(22f, 0f),
                new Vector2(300f, 32f),
                Cyan);
            heading.fontStyle = FontStyles.Bold;
            heading.fontWeight = FontWeight.Bold;

            _masterSlider = CreateSliderRow(
                _settingsPanel.transform,
                "Master Volume",
                "MASTER VOLUME",
                -58f,
                MineNowAudioSettings.Master,
                MineNowAudioSettings.SetMaster);
            _musicSlider = CreateSliderRow(
                _settingsPanel.transform,
                "Music",
                "MUSIC",
                -143f,
                MineNowAudioSettings.Music,
                MineNowAudioSettings.SetMusic);
            _soundEffectsSlider = CreateSliderRow(
                _settingsPanel.transform,
                "Sound Effects",
                "SOUND EFFECTS",
                -228f,
                MineNowAudioSettings.SoundEffects,
                MineNowAudioSettings.SetSoundEffects);
            var backButton = CreateSettingsBackButton(
                _settingsPanel.transform,
                -315f);

            LinkSettingsNavigation(backButton);
            _settingsPanel.SetActive(false);
        }

        private Slider CreateSliderRow(
            Transform parent,
            string name,
            string label,
            float y,
            float initialValue,
            Action<float> onChanged)
        {
            var row = CreateRect(
                parent,
                name,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, y),
                new Vector2(360f, 72f));
            var labelText = CreateText(
                row.transform,
                "Label",
                label,
                17,
                TextAnchor.UpperLeft,
                Vector2.zero,
                new Vector2(245f, 26f),
                Ink);
            var valueText = CreateText(
                row.transform,
                "Value",
                FormatPercent(initialValue),
                17,
                TextAnchor.UpperRight,
                new Vector2(260f, 0f),
                new Vector2(100f, 26f),
                Cyan);

            var sliderObject = CreateRect(
                row.transform,
                "Slider",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, -34f),
                new Vector2(360f, 30f));

            var track = CreateRect(
                sliderObject.transform,
                "Track",
                new Vector2(0f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(0f, 5f));
            track.GetComponent<RectTransform>().offsetMin = new Vector2(0f, -2.5f);
            track.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 2.5f);
            track.AddComponent<Image>().color = new Color(0.34f, 0.44f, 0.44f, 0.72f);

            var fillArea = CreateRect(
                sliderObject.transform,
                "Fill Area",
                new Vector2(0f, 0.5f),
                new Vector2(1f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(-8f, 5f));
            var fill = CreateRect(
                fillArea.transform,
                "Fill",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                Vector2.zero);
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fill.AddComponent<Image>().color = Cyan;

            var handleArea = CreateRect(
                sliderObject.transform,
                "Handle Slide Area",
                Vector2.zero,
                Vector2.one,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(-14f, 0f));
            var handleAreaRect = handleArea.GetComponent<RectTransform>();
            handleAreaRect.offsetMin = new Vector2(7f, 0f);
            handleAreaRect.offsetMax = new Vector2(-7f, 0f);
            var handle = CreateRect(
                handleArea.transform,
                "Handle",
                new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(12f, 22f));
            var handleImage = handle.AddComponent<Image>();
            handleImage.color = Ink;

            var slider = sliderObject.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.fillRect = fillRect;
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            slider.SetValueWithoutNotify(initialValue);
            slider.onValueChanged.AddListener(value =>
            {
                valueText.text = FormatPercent(value);
                onChanged?.Invoke(value);
                _audio?.PlayAdjust(value);
            });
            return slider;
        }

        private Button CreateSettingsBackButton(Transform parent, float y)
        {
            var buttonObject = CreateRect(
                parent,
                "Back",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, y),
                new Vector2(360f, 46f));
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
                15,
                TextAnchor.MiddleCenter,
                new Vector2(5f, 0f),
                new Vector2(24f, 46f),
                Color.clear);
            var label = CreateText(
                buttonObject.transform,
                "Label",
                "←  BACK",
                17,
                TextAnchor.MiddleLeft,
                new Vector2(34f, 0f),
                new Vector2(310f, 46f),
                Muted);
            label.fontStyle = FontStyles.Bold;
            label.fontWeight = FontWeight.Bold;
            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(CloseSettings);

            var view = buttonObject.AddComponent<MineNowMenuButtonView>();
            view.Initialize(
                background,
                accent,
                caret,
                label,
                Cyan,
                Ink,
                Muted);
            return button;
        }

        private void LinkSettingsNavigation(Button backButton)
        {
            _masterSlider.navigation = ExplicitNavigation(backButton, _musicSlider);
            _musicSlider.navigation = ExplicitNavigation(
                _masterSlider,
                _soundEffectsSlider);
            _soundEffectsSlider.navigation = ExplicitNavigation(
                _musicSlider,
                backButton);
            backButton.navigation = ExplicitNavigation(
                _soundEffectsSlider,
                _masterSlider);
        }

        private static UnityEngine.UI.Navigation ExplicitNavigation(
            Selectable up,
            Selectable down)
        {
            return new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = up,
                selectOnDown = down
            };
        }

        private void CreateLoadingLabel()
        {
            _loadingText = PrototypeUIFactory.CreateTextMeshPro(
                _canvas.transform,
                "Loading",
                "LOADING...",
                18,
                TextAnchor.LowerLeft,
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(138f, 36f),
                new Vector2(260f, 36f),
                Cyan,
                false);
            _loadingText.textWrappingMode = TextWrappingModes.NoWrap;
            _loadingText.overflowMode = TextOverflowModes.Overflow;
            _loadingText.extraPadding = true;
            _loadingText.gameObject.SetActive(false);
        }

        private IEnumerator AnimateInterfaceIn()
        {
            _interfaceRect.anchoredPosition = new Vector2(-24f, 0f);
            var elapsed = 0f;
            const float duration = 0.65f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(elapsed / duration);
                var eased = 1f - Mathf.Pow(1f - progress, 3f);
                _interfaceGroup.alpha = eased;
                var snappedX = Mathf.Round(Mathf.LerpUnclamped(
                    -24f,
                    0f,
                    eased));
                _interfaceRect.anchoredPosition = new Vector2(snappedX, 0f);
                yield return null;
            }

            _interfaceGroup.alpha = 1f;
            _interfaceRect.anchoredPosition = Vector2.zero;
            _interfaceGroup.interactable = true;
            _interfaceGroup.blocksRaycasts = true;
            EventSystem.current?.SetSelectedGameObject(_startButton.gameObject);
            _audio?.EnableSelectionFeedback();
        }

        private void OpenSettings()
        {
            if (_transitioning || _settingsOpen)
            {
                return;
            }

            _audio?.PlayConfirm();
            _settingsOpen = true;
            _mainMenu.SetActive(false);
            _settingsPanel.SetActive(true);
            StartCoroutine(AnimateSettingsIn());
        }

        private IEnumerator AnimateSettingsIn()
        {
            var settingsRect = _settingsPanel.GetComponent<RectTransform>();
            settingsRect.anchoredPosition = new Vector2(122f, -515f);
            _settingsGroup.alpha = 0f;
            _settingsGroup.interactable = false;
            _settingsGroup.blocksRaycasts = false;
            var elapsed = 0f;
            const float duration = 0.24f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(elapsed / duration);
                _settingsGroup.alpha = progress;
                var snappedX = Mathf.Round(Mathf.Lerp(122f, 138f, progress));
                settingsRect.anchoredPosition = new Vector2(snappedX, -515f);
                yield return null;
            }

            _settingsGroup.alpha = 1f;
            _settingsGroup.interactable = true;
            _settingsGroup.blocksRaycasts = true;
            EventSystem.current?.SetSelectedGameObject(_masterSlider.gameObject);
            _audio?.SynchronizeSelection();
        }

        private void CloseSettings()
        {
            if (_transitioning || !_settingsOpen)
            {
                return;
            }

            _audio?.PlayCancel();
            _settingsOpen = false;
            _settingsPanel.SetActive(false);
            _mainMenu.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(_settingsButton.gameObject);
            _audio?.SynchronizeSelection();
        }

        private void BeginGame()
        {
            if (!_transitioning)
            {
                _audio?.PlayStart();
                StartCoroutine(LoadTutorial());
            }
        }

        private IEnumerator LoadTutorial()
        {
            _transitioning = true;
            _interfaceGroup.interactable = false;
            _interfaceGroup.blocksRaycasts = false;

            if (!Application.CanStreamedLevelBeLoaded(
                    MineNowMainMenuBootstrap.TutorialSceneName))
            {
                Debug.LogError(
                    "[MINE NOW] TutorialScene is missing from Build Settings.");
                _transitioning = false;
                _interfaceGroup.interactable = true;
                _interfaceGroup.blocksRaycasts = true;
                yield break;
            }

            var loadStartedAt = Time.realtimeSinceStartup;
            var operation = SceneManager.LoadSceneAsync(
                MineNowMainMenuBootstrap.TutorialSceneName);
            if (operation == null)
            {
                _transitioning = false;
                yield break;
            }

            operation.allowSceneActivation = false;
            var startAlpha = _interfaceGroup.alpha;
            var elapsed = 0f;
            const float fadeDuration = 0.34f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _interfaceGroup.alpha = Mathf.Lerp(
                    startAlpha,
                    0f,
                    Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }

            _interfaceGroup.alpha = 0f;
            while (operation.progress < 0.9f)
            {
                if (!_loadingText.gameObject.activeSelf &&
                    Time.realtimeSinceStartup - loadStartedAt >= 1f)
                {
                    _loadingText.gameObject.SetActive(true);
                }
                yield return null;
            }

            _audio?.FadeMusicAcrossSceneTransition(1.15f);
            operation.allowSceneActivation = true;
        }

        private void QuitGame()
        {
            if (_transitioning)
            {
                return;
            }

            _transitioning = true;
            _audio?.PlayConfirm();
            _audio?.FadeOutMusic(0.2f);
            StartCoroutine(QuitAfterFeedback());
        }

        private static IEnumerator QuitAfterFeedback()
        {
            yield return new WaitForSecondsRealtime(0.2f);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static string FormatPercent(float value)
        {
            return Mathf.RoundToInt(Mathf.Clamp01(value) * 100f) + "%";
        }

        private static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string value,
            int fontSize,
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
    }

    internal sealed class MineNowMenuButtonView : MonoBehaviour,
        ISelectHandler,
        IDeselectHandler,
        IPointerEnterHandler,
        IPointerExitHandler
    {
        private Image _background;
        private Image _accent;
        private TextMeshProUGUI _caret;
        private TextMeshProUGUI _label;
        private Color _cyan;
        private Color _ink;
        private Color _muted;
        private bool _selected;
        private bool _pointerInside;

        public void Initialize(
            Image background,
            Image accent,
            TextMeshProUGUI caret,
            TextMeshProUGUI label,
            Color cyan,
            Color ink,
            Color muted)
        {
            _background = background;
            _accent = accent;
            _caret = caret;
            _label = label;
            _cyan = cyan;
            _ink = ink;
            _muted = muted;
            SetSelected(false);
        }

        private void Update()
        {
            if (!_selected || _caret == null)
            {
                return;
            }

            var alpha = 0.55f + 0.45f *
                Mathf.PingPong(Time.unscaledTime * 2.2f, 1f);
            _caret.color = new Color(_cyan.r, _cyan.g, _cyan.b, alpha);
        }

        public void OnSelect(BaseEventData eventData)
        {
            SetSelected(true);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            SetSelected(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _pointerInside = true;
            MineNowClickableCursor.SetClickable(true);
            EventSystem.current?.SetSelectedGameObject(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _pointerInside = false;
            MineNowClickableCursor.SetClickable(false);
        }

        private void OnDisable()
        {
            if (!_pointerInside)
            {
                return;
            }

            _pointerInside = false;
            MineNowClickableCursor.SetClickable(false);
        }

        private void SetSelected(bool selected)
        {
            _selected = selected;
            if (_background == null)
            {
                return;
            }

            _background.color = selected
                ? new Color(_cyan.r, _cyan.g, _cyan.b, 0.12f)
                : Color.clear;
            _accent.color = selected ? _cyan : Color.clear;
            _caret.color = selected ? _cyan : Color.clear;
            _label.color = selected ? _ink : _muted;
        }
    }

    /// <summary>
    /// Unity has no runtime API for the platform's native link cursor, so the
    /// menu creates one small pixel-art hand in memory. It is intentionally
    /// limited to buttons; sliders keep the normal pointer because they are
    /// drag controls rather than one-click actions.
    /// </summary>
    internal static class MineNowClickableCursor
    {
        private const int Width = 20;
        private const int Height = 26;
        private static Texture2D _handCursor;

        public static void SetClickable(bool clickable)
        {
            if (!clickable)
            {
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                return;
            }

            _handCursor ??= CreateHandCursor();
            Cursor.SetCursor(
                _handCursor,
                new Vector2(7f, 1f),
                CursorMode.Auto);
        }

        private static Texture2D CreateHandCursor()
        {
            var texture = new Texture2D(
                Width,
                Height,
                TextureFormat.RGBA32,
                false)
            {
                name = "MINE NOW Clickable Hand Cursor",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };

            var pixels = new Color32[Width * Height];
            var outline = new Color32(7, 18, 20, 255);
            var fill = new Color32(238, 248, 245, 255);
            for (var topY = 0; topY < Height; topY++)
            {
                for (var x = 0; x < Width; x++)
                {
                    var inside = IsHandPixel(x, topY);
                    var neighbouringHand = false;
                    for (var offsetY = -1; offsetY <= 1 && !inside; offsetY++)
                    {
                        for (var offsetX = -1; offsetX <= 1; offsetX++)
                        {
                            if (IsHandPixel(x + offsetX, topY + offsetY))
                            {
                                neighbouringHand = true;
                                break;
                            }
                        }
                    }

                    var bottomY = Height - 1 - topY;
                    pixels[bottomY * Width + x] = inside
                        ? fill
                        : neighbouringHand
                            ? outline
                            : new Color32(0, 0, 0, 0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static bool IsHandPixel(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
            {
                return false;
            }

            var indexFinger = x >= 6 && x <= 8 && y >= 1 && y <= 13;
            var palm = x >= 6 && x <= 16 && y >= 10 && y <= 19;
            var middleFinger = x >= 9 && x <= 11 && y >= 8 && y <= 15;
            var ringFinger = x >= 12 && x <= 14 && y >= 9 && y <= 16;
            var littleFinger = x >= 15 && x <= 17 && y >= 11 && y <= 17;
            var wrist = x >= 8 && x <= 15 && y >= 19 && y <= 24;
            var thumb = y >= 10 && y <= 17 &&
                        x >= 2 + (y - 10) / 2 && x <= 7;
            return indexFinger || palm || middleFinger || ringFinger ||
                   littleFinger || wrist || thumb;
        }
    }
}
