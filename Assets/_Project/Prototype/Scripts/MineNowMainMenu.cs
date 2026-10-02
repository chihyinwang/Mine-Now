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
        private static readonly Color Orange = MineNowUITheme.Orange;
        private static readonly Color Ink = MineNowUITheme.Ink;
        private static readonly Color Paper = MineNowUITheme.Paper;
        private static readonly Color Muted = MineNowUITheme.Muted;

        private Canvas _canvas;
        private CanvasGroup _interfaceGroup;
        private RectTransform _interfaceRect;
        private GameObject _mainMenu;
        private GameObject _settingsPanel;
        private CanvasGroup _settingsGroup;
        private RectTransform _settingsCard;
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
            // Keep the existing art's readability shade; the UI no longer
            // adds a decorative rule beside the title.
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
        }

        private void CreateBrand(Transform parent)
        {
            var brand = CreateRect(
                parent,
                "Brand",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(96f, -96f),
                new Vector2(650f, 600f));

            var mine = CreateText(
                brand.transform, "MINE", "MINE", 272,
                TextAnchor.UpperLeft, new Vector2(0f, 76f),
                new Vector2(650f, 264f), Orange, true);
            mine.characterSpacing = -1.8f;
            FitDisplayHeight(mine);
            var now = CreateText(
                brand.transform, "NOW", "NOW", 272,
                TextAnchor.UpperLeft, new Vector2(0f, -184.84f),
                new Vector2(650f, 264f), Orange, true);
            now.characterSpacing = -1.8f;
            FitDisplayHeight(now);

            var tagline = CreateText(
                brand.transform, "Tagline", "’CAUSE YOU LOOKED AWAY.", 34,
                TextAnchor.UpperLeft, new Vector2(0f, -556.68f),
                new Vector2(650f, 41f), Paper);
            MineNowUITheme.ApplyFont(tagline, false, 700);
            tagline.characterSpacing = 1.5f;
        }

        private void CreateMainMenu(Transform parent)
        {
            _mainMenu = CreateRect(
                parent,
                "Main Menu",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(96f, -757.48f),
                new Vector2(590f, 210f));

            _startButton = CreateMenuButton(
                _mainMenu.transform, "Start Game", "START GAME",
                Vector2.zero, new Vector2(590f, 106f), true, 41, BeginGame);
            _settingsButton = CreateMenuButton(
                _mainMenu.transform, "Settings", "SETTINGS",
                new Vector2(0f, -138f), new Vector2(152f, 64f),
                false, 34, OpenSettings);
            _quitButton = CreateMenuButton(
                _mainMenu.transform, "Quit", "QUIT",
                new Vector2(200f, -138f), new Vector2(90f, 64f),
                false, 34, QuitGame);

            _startButton.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _quitButton,
                selectOnDown = _settingsButton
            };
            _settingsButton.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _startButton,
                selectOnDown = _quitButton,
                selectOnRight = _quitButton
            };
            _quitButton.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnUp = _settingsButton,
                selectOnDown = _startButton,
                selectOnLeft = _settingsButton
            };
        }

        private Button CreateMenuButton(
            Transform parent,
            string name,
            string label,
            Vector2 position,
            Vector2 size,
            bool primary,
            int fontSize,
            Action callback)
        {
            var buttonObject = CreateRect(
                parent, name,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), position, size);
            var background = buttonObject.AddComponent<Image>();
            background.color = primary ? Orange : Color.clear;
            var labelText = CreateText(
                buttonObject.transform, "Label", label, fontSize,
                TextAnchor.MiddleLeft,
                new Vector2(primary ? 32f : 0f, 0f),
                new Vector2(primary ? size.x - 110f : size.x, size.y),
                primary ? Ink : Paper);
            MineNowUITheme.ApplyFont(labelText, false, primary ? 700 : 600);
            if (primary)
            {
                MineNowUITheme.CreateArrow(
                    buttonObject.transform, "Action Arrow",
                    new Vector2(1f, 0.5f), new Vector2(-58.5f, 0f),
                    53f, Ink);
            }
            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => callback?.Invoke());
            if (primary)
            {
                MineNowUITheme.ConfigurePrimaryButton(button, MineNowUITheme.Surface.Dark);
            }
            else
            {
                MineNowUITheme.ConfigureSecondaryButton(button, MineNowUITheme.Surface.Dark);
            }
            buttonObject.AddComponent<MineNowMenuPointerFeedback>();
            return button;
        }

        private void CreateSettings(Transform parent)
        {
            _settingsPanel = CreateRect(
                parent, "Settings Panel", Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var overlayRect = _settingsPanel.GetComponent<RectTransform>();
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;
            _settingsPanel.AddComponent<Image>().color =
                new Color(Ink.r, Ink.g, Ink.b, 0.72f);
            _settingsGroup = _settingsPanel.AddComponent<CanvasGroup>();

            var card = CreateRect(
                _settingsPanel.transform, "Settings Paper",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(1120f, 960f));
            _settingsCard = card.GetComponent<RectTransform>();
            card.AddComponent<Image>().color = Paper;
            var heading = CreateText(
                card.transform, "Heading", "SETTINGS", 96,
                TextAnchor.UpperLeft, new Vector2(64f, -64f),
                new Vector2(992f, 110f), Ink, true);
            heading.characterSpacing = -1.5f;
            FitDisplayHeight(heading);

            _masterSlider = CreateSliderRow(
                card.transform, "Master Volume", "MASTER VOLUME", -224f,
                MineNowAudioSettings.Master, MineNowAudioSettings.SetMaster);
            _musicSlider = CreateSliderRow(
                card.transform, "Music", "MUSIC", -364f,
                MineNowAudioSettings.Music, MineNowAudioSettings.SetMusic);
            _soundEffectsSlider = CreateSliderRow(
                card.transform, "Sound Effects", "SOUND EFFECTS", -504f,
                MineNowAudioSettings.SoundEffects,
                MineNowAudioSettings.SetSoundEffects);
            var backButton = CreateSettingsBackButton(card.transform, -760f);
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
                parent, name,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(64f, y),
                new Vector2(992f, 140f));
            var labelText = CreateText(
                row.transform, "Label", label, 44,
                TextAnchor.UpperLeft, Vector2.zero,
                new Vector2(752f, 56f), Ink);
            MineNowUITheme.ApplyFont(labelText, false, 600);
            var valueText = CreateText(
                row.transform, "Value", FormatPercent(initialValue), 44,
                TextAnchor.UpperRight, new Vector2(752f, 0f),
                new Vector2(240f, 56f), Muted);
            MineNowUITheme.ApplyFont(valueText, false, 600);

            var sliderObject = CreateRect(
                row.transform, "Slider",
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(0f, -72f),
                new Vector2(992f, 64f));
            var track = CreateRect(
                sliderObject.transform, "Track",
                new Vector2(0f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(0f, 8f));
            track.GetComponent<RectTransform>().offsetMin = new Vector2(0f, -4f);
            track.GetComponent<RectTransform>().offsetMax = new Vector2(0f, 4f);
            track.AddComponent<Image>().color = new Color32(184, 178, 166, 255);
            var fillArea = CreateRect(
                sliderObject.transform, "Fill Area",
                new Vector2(0f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(-32f, 8f));
            var fill = CreateRect(
                fillArea.transform, "Fill", Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fill.AddComponent<Image>().color = Ink;
            var handleArea = CreateRect(
                sliderObject.transform, "Handle Slide Area",
                Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(-32f, 0f));
            var handleAreaRect = handleArea.GetComponent<RectTransform>();
            handleAreaRect.offsetMin = new Vector2(16f, 0f);
            handleAreaRect.offsetMax = new Vector2(-16f, 0f);
            var handle = CreateRect(
                handleArea.transform, "Handle",
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero,
                // Slider.UpdateVisuals stretches the handle over the 64-unit
                // slide area, so this delta gives the intended 48-unit thumb.
                new Vector2(32f, -16f));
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
            var colors = slider.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Orange;
            colors.selectedColor = Orange;
            colors.pressedColor = Orange;
            slider.colors = colors;
            slider.SetValueWithoutNotify(initialValue);
            handleImage.canvasRenderer.SetColor(Color.white);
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
            var button = CreateMenuButton(
                parent, "Back", "BACK", new Vector2(64f, y),
                new Vector2(992f, 96f), true, 46, CloseSettings);
            MineNowUITheme.ConfigurePrimaryButton(button, MineNowUITheme.Surface.Light);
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
                30,
                TextAnchor.LowerLeft,
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                new Vector2(96f, 48f),
                new Vector2(360f, 48f),
                Orange,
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
            _settingsCard.anchoredPosition = new Vector2(-16f, 0f);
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
                var snappedX = Mathf.Round(Mathf.Lerp(-16f, 0f, progress));
                _settingsCard.anchoredPosition = new Vector2(snappedX, 0f);
                yield return null;
            }
            _settingsCard.anchoredPosition = Vector2.zero;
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

        private static void FitDisplayHeight(TextMeshProUGUI text)
        {
            var height = Mathf.Ceil(text.GetPreferredValues(
                text.text, text.rectTransform.rect.width, 1000f).y) + 8f;
            text.rectTransform.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                Mathf.Max(text.rectTransform.rect.height, height));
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

    /// <summary>
    /// Menu and ending buttons keep the existing pointer selection contract.
    /// The menu audio observes EventSystem selection changes for its feedback;
    /// the shared hover component owns only the visual treatment.
    /// </summary>
    internal sealed class MineNowMenuPointerFeedback : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler
    {
        private bool _pointerInside;

        public void OnPointerEnter(PointerEventData eventData)
        {
            _pointerInside = true;
            MineNowClickableCursor.SetClickable(true);
            EventSystem.current?.SetSelectedGameObject(gameObject);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            var eventSystem = EventSystem.current;
            // Menu navigation resumes from the last hovered choice, as before.
            // The shared visual feedback preserves EventSystem selection.
            if (_pointerInside && eventSystem != null &&
                eventSystem.currentSelectedGameObject == null)
                eventSystem.SetSelectedGameObject(gameObject);
            _pointerInside = false;
            MineNowClickableCursor.SetClickable(false);
        }

        private void OnDisable()
        {
            if (!_pointerInside) return;
            _pointerInside = false;
            MineNowClickableCursor.SetClickable(false);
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
