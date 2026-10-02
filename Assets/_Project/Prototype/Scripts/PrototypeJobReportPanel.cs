using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
#if UNITY_EDITOR
    /// <summary>Report-only world-space strokes, tinted once with the Canvas palette.</summary>
    internal static class PrototypeJobReportAnnotationStyle
    {
        public static LineRenderer Line(
            string name, Transform parent, IReadOnlyList<Vector3> points,
            Color color, float width, int sortingOrder, bool loop)
        {
            var line = TutorialGeometryFactory.Line(
                name, parent, points, color, width, sortingOrder, loop);
            // Sprites/Default multiplies material and vertex tint. Leaving
            // both orange makes the baked report lines darker than its labels.
            line.startColor = Color.white;
            line.endColor = Color.white;
            return line;
        }
    }
#endif
    /// <summary>
    /// Font-independent result mark. The display font does not contain a
    /// reliable check glyph on every platform, so drawing the two strokes
    /// directly avoids the missing-glyph square seen in the report.
    /// </summary>
    internal sealed class PrototypeJobReportStatusMark : MaskableGraphic
    {
        private const float StrokeWidth = 3.4f;
        private bool _secured;

        public void SetSecured(bool secured)
        {
            _secured = secured;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
            if (_secured)
            {
                AddStroke(
                    vertexHelper,
                    new Vector2(-7.5f, -0.5f),
                    new Vector2(-2f, -6f));
                AddStroke(
                    vertexHelper,
                    new Vector2(-2f, -6f),
                    new Vector2(8.5f, 6.5f));
                return;
            }

            AddStroke(
                vertexHelper,
                new Vector2(-6.5f, -6.5f),
                new Vector2(6.5f, 6.5f));
            AddStroke(
                vertexHelper,
                new Vector2(-6.5f, 6.5f),
                new Vector2(6.5f, -6.5f));
        }

        private void AddStroke(
            VertexHelper vertexHelper,
            Vector2 start,
            Vector2 end)
        {
            var direction = (end - start).normalized;
            var normal = new Vector2(-direction.y, direction.x) *
                         (StrokeWidth * 0.5f);
            var first = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, start - normal);
            AddVertex(vertexHelper, start + normal);
            AddVertex(vertexHelper, end + normal);
            AddVertex(vertexHelper, end - normal);
            vertexHelper.AddTriangle(first, first + 1, first + 2);
            vertexHelper.AddTriangle(first, first + 2, first + 3);
        }

        private void AddVertex(VertexHelper vertexHelper, Vector2 position)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = color;
            vertexHelper.AddVert(vertex);
        }
    }

    internal sealed class PrototypeJobReportCardDefinition
    {
        public string Identity = string.Empty;
        public string Title = string.Empty;
        public InterventionOpportunityStatus Status;
        public string Explanation = string.Empty;
        public Texture2D Snapshot;
        public string SnapshotCaption = string.Empty;
    }

    internal sealed class PrototypeJobReportPanel : MonoBehaviour
    {
        private sealed class OpportunityTabView
        {
            public Button Button;
            public Image Background;
            public Graphic Arrow;
            public TextMeshProUGUI Number;
            public TextMeshProUGUI Title;
        }

        private const float RailWidth = 286f;
        private const float ContentLeft = 350f;
        private const float CopyLeft = 1218f;
        private const float CopyWidth = 638f;
        private const float MediaWidth = 820f;
        private const float MediaHeight = 461.25f;
        private const float ContentTop = 278f;
        private const float CopyParagraphGap = 24f;
        private const float ActionsTop = 928f;
        private const float ChapterDarkenDuration = 0.24f;
        private const float ChapterTitleInDuration = 0.20f;
        private const float ChapterTitleHoldDuration = 0.68f;
        private const float ChapterTitleOutDuration = 0.16f;
        private const float ReportFadeDuration = 0.52f;

        private readonly OpportunityTabView[] _tabs =
            new OpportunityTabView[3];
        private readonly PrototypeJobReportCardDefinition[] _definitions =
            new PrototypeJobReportCardDefinition[3];

        private GameObject _presentationRoot;
        private GameObject _chapterPanel;
        private CanvasGroup _chapterGroup;
        private CanvasGroup _chapterTitleGroup;
        private CanvasGroup _reportGroup;
        private Coroutine _reportEntry;
        private GameObject _panel;
        private TextMeshProUGUI _sceneTitle;
        private TextMeshProUGUI _scoreValue;
        private TextMeshProUGUI _scoreLabel;
        private PrototypeJobReportStatusMark _statusMarkerGlyph;
        private TextMeshProUGUI _status;
        private TextMeshProUGUI _detailTitle;
        private TextMeshProUGUI _heading;
        private TextMeshProUGUI _targetCopy;
        private TextMeshProUGUI _methodCopy;
        private Image _snapshotBacking;
        private RawImage _snapshot;
        private readonly GameObject[] _snapshotAnnotations = new GameObject[3];
        private TextMeshProUGUI _snapshotCaption;
        private Button _primaryButton;
        private TextMeshProUGUI _primaryButtonLabel;
        private Action _nextJob;
        private string _nextActionLabel = "NEXT JOB";
        private int _currentIndex;

        public void Initialize(
            Canvas canvas,
            string objectPrefix,
            Action retryLevel,
            Action nextJob,
            string nextActionLabel = "NEXT JOB")
        {
            _nextJob = nextJob;
            _nextActionLabel = string.IsNullOrWhiteSpace(nextActionLabel)
                ? "NEXT JOB"
                : nextActionLabel.Trim().ToUpperInvariant();

            _presentationRoot = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{objectPrefix} Report Presentation",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1920f, 1080f), Color.clear);
            StretchToParent(_presentationRoot.GetComponent<RectTransform>());
            // Catch pointer input even before the visible scrim has faded in.
            _presentationRoot.GetComponent<Image>().canvasRenderer.cullTransparentMesh = false;

            var scrimColor = MineNowUITheme.Ink;
            scrimColor.a = 0.72f;
            _chapterPanel = PrototypeUIFactory.CreatePanel(
                _presentationRoot.transform, $"{objectPrefix} Job Complete",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1920f, 1080f), scrimColor);
            StretchToParent(_chapterPanel.GetComponent<RectTransform>());
            _chapterGroup = _chapterPanel.AddComponent<CanvasGroup>();
            var chapterTitle = CreateStyledText(
                _chapterPanel.transform, $"{objectPrefix} Job Complete Title",
                "JOB COMPLETE", 132, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1600f, 240f),
                MineNowUITheme.Paper, FontStyle.Normal, true);
            chapterTitle.textWrappingMode = TextWrappingModes.NoWrap;
            _chapterTitleGroup = chapterTitle.gameObject.AddComponent<CanvasGroup>();

            _panel = PrototypeUIFactory.CreatePanel(
                _presentationRoot.transform,
                $"{objectPrefix} Job Report",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1920f, 1080f),
                MineNowUITheme.Paper);
            StretchToParent(_panel.GetComponent<RectTransform>());
            _reportGroup = _panel.AddComponent<CanvasGroup>();

            CreateNavigation(_panel.transform, objectPrefix);
            CreateHeader(_panel.transform, objectPrefix);
            CreateDetail(_panel.transform);
            CreateActions(_panel.transform, objectPrefix, retryLevel);
            Hide();
        }

        public void Show(
            string sceneTitle,
            string reaction,
            int securedCount,
            IReadOnlyList<PrototypeJobReportCardDefinition> cards)
        {
            if (cards == null || cards.Count != _definitions.Length)
            {
                throw new ArgumentException(
                    "A Job Report requires exactly three authored opportunity cards.",
                    nameof(cards));
            }

            var clampedSecuredCount = Mathf.Clamp(securedCount, 0, 3);
            _sceneTitle.text = $"/ {(sceneTitle ?? string.Empty).ToUpperInvariant()}";
            _scoreValue.text = $"{clampedSecuredCount} / 3";
            _scoreLabel.text = "PHONES SECURED";

            for (var index = 0; index < _definitions.Length; index++)
            {
                _definitions[index] = cards[index];
                _tabs[index].Title.text =
                    (cards[index].Title ?? string.Empty).ToUpperInvariant();
            }

            // The report keeps the adapters' API and authored copy ownership.
            // This design uses the opportunity explanations rather than the old
            // duplicate reaction/progress strip.
            _ = reaction;
            SelectOpportunity(0);
            CancelReportEntry();
            _chapterGroup.alpha = 0f;
            _chapterTitleGroup.alpha = 0f;
            _reportGroup.alpha = 0f;
            _reportGroup.interactable = false;
            _reportGroup.blocksRaycasts = false;
            _chapterPanel.SetActive(true);
            _panel.SetActive(true);
            _presentationRoot.SetActive(true);
            _presentationRoot.transform.SetAsLastSibling();
            _reportEntry = StartCoroutine(PresentReport());
        }

        public void Hide()
        {
            CancelReportEntry();
            if (_presentationRoot != null)
            {
                if (_reportGroup != null)
                {
                    _reportGroup.interactable = false;
                    _reportGroup.blocksRaycasts = false;
                }
                _presentationRoot.SetActive(false);
            }
        }

        private void OnDisable() => Hide();

        private void CancelReportEntry()
        {
            if (_reportEntry == null) return;
            StopCoroutine(_reportEntry);
            _reportEntry = null;
        }

        private IEnumerator PresentReport()
        {
            var titleInEnd = ChapterDarkenDuration + ChapterTitleInDuration;
            var titleOutStart = titleInEnd + ChapterTitleHoldDuration;
            var reportStart = titleOutStart + ChapterTitleOutDuration;
            var duration = reportStart + ReportFadeDuration;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                _chapterGroup.alpha = Mathf.Clamp01(elapsed / ChapterDarkenDuration);
                var titleIn = Mathf.Clamp01(
                    (elapsed - ChapterDarkenDuration) / ChapterTitleInDuration);
                var titleOut = Mathf.Clamp01(
                    (elapsed - titleOutStart) / ChapterTitleOutDuration);
                _chapterTitleGroup.alpha = Mathf.Min(titleIn, 1f - titleOut);
                var reportProgress = Mathf.Clamp01(
                    (elapsed - reportStart) / ReportFadeDuration);
                _reportGroup.alpha = EaseReportFade(reportProgress);
                yield return null;
                // Controllers already pause the completed job. Only its UI
                // presentation runs on real time; completion/audio stay intact.
                elapsed += Time.unscaledDeltaTime;
            }
            _reportGroup.alpha = 1f;
            _reportGroup.blocksRaycasts = true;
            _reportGroup.interactable = true;
            _chapterPanel.SetActive(false);
            _reportEntry = null;
        }

        private static float EaseReportFade(float progress)
        {
            // Match the approved preview's cubic-bezier(.2, 0, .2, 1).
            if (progress <= 0f || progress >= 1f) return progress;
            var lower = 0f;
            var upper = 1f;
            var parameter = progress;
            for (var index = 0; index < 10; index++)
            {
                parameter = (lower + upper) * 0.5f;
                var x = 0.6f * parameter * (1f - parameter) +
                        parameter * parameter * parameter;
                if (x < progress) lower = parameter;
                else upper = parameter;
            }
            return parameter * parameter * (3f - 2f * parameter);
        }

        private void CreateHeader(Transform parent, string objectPrefix)
        {
            var reportTitle = CreateStyledText(
                parent, $"{objectPrefix} Job Report Title", "JOB REPORT", 88,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(ContentLeft, -42f),
                new Vector2(1080f, 160f), MineNowUITheme.Ink,
                FontStyle.Normal, true);
            reportTitle.textWrappingMode = TextWrappingModes.NoWrap;
            _sceneTitle = CreateStyledText(
                parent, $"{objectPrefix} Job Report Scene", string.Empty, 39,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(ContentLeft, -166f),
                new Vector2(1080f, 50f), MineNowUITheme.Ink,
                FontStyle.Bold);
            MineNowUITheme.ApplyFont(_sceneTitle, false, 600);

            _scoreValue = CreateStyledText(
                parent, $"{objectPrefix} Job Report Score", "0 / 3", 68,
                TextAnchor.UpperRight, new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-64f, -62f),
                new Vector2(280f, 112f), MineNowUITheme.Ink,
                FontStyle.Bold);
            _scoreValue.textWrappingMode = TextWrappingModes.NoWrap;
            _scoreLabel = CreateStyledText(
                parent, $"{objectPrefix} Job Report Score Label",
                "PHONES SECURED", 27,
                TextAnchor.UpperRight, new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-64f, -144f),
                new Vector2(280f, 37f), MineNowUITheme.Muted,
                FontStyle.Bold);
            MineNowUITheme.ApplyFont(_scoreLabel, false, 600);
        }

        private void CreateNavigation(Transform parent, string objectPrefix)
        {
            var rail = PrototypeUIFactory.CreatePanel(
                parent, $"{objectPrefix} Job Report Opportunities",
                new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero,
                new Vector2(RailWidth, 1080f), MineNowUITheme.Orange);
            var railRect = rail.GetComponent<RectTransform>();
            railRect.anchorMin = new Vector2(0f, 0f);
            railRect.anchorMax = new Vector2(0f, 1f);
            railRect.offsetMin = Vector2.zero;
            railRect.offsetMax = new Vector2(RailWidth, 0f);

            for (var index = 0; index < _tabs.Length; index++)
            {
                _tabs[index] = CreateOpportunityTab(
                    rail.transform, objectPrefix, index);
            }
        }

        private OpportunityTabView CreateOpportunityTab(
            Transform parent, string objectPrefix, int index)
        {
            var tabObject = PrototypeUIFactory.CreatePanel(
                parent, $"{objectPrefix} Job Report Opportunity {index + 1}",
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(0f, -205f - index * 231f),
                new Vector2(RailWidth, 212f), MineNowUITheme.Orange);
            var background = tabObject.GetComponent<Image>();
            var button = tabObject.AddComponent<Button>();
            button.targetGraphic = background;
            var buttonIndex = index;
            button.onClick.AddListener(() => SelectOpportunity(buttonIndex));

            var number = CreateStyledText(
                tabObject.transform, "Number", $"{index + 1:00}", 65,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(30f, -15f),
                new Vector2(170f, 112f), MineNowUITheme.Ink,
                FontStyle.Normal, true);
            number.textWrappingMode = TextWrappingModes.NoWrap;
            var title = CreateStyledText(
                tabObject.transform, "Title", string.Empty, 29,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(30f, -111f),
                new Vector2(226f, 83f), MineNowUITheme.Ink,
                FontStyle.Bold);
            var arrow = MineNowUITheme.CreateArrow(
                tabObject.transform, "Selected Opportunity Arrow",
                new Vector2(1f, 1f), new Vector2(-41f, -47f),
                32f, MineNowUITheme.Orange);
            arrow.gameObject.SetActive(false);

            return new OpportunityTabView
            {
                Button = button,
                Background = background,
                Arrow = arrow,
                Number = number,
                Title = title
            };
        }

        private void CreateDetail(Transform parent)
        {
            _snapshotBacking = PrototypeUIFactory.CreatePanel(
                parent, "Snapshot Backing", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(ContentLeft, -ContentTop),
                new Vector2(MediaWidth, MediaHeight),
                new Color(0.835f, 0.808f, 0.757f, 1f)).GetComponent<Image>();
            _snapshotBacking.raycastTarget = false;
            _snapshot = PrototypeUIFactory.CreateRawImage(
                parent, "Opportunity Snapshot", null, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(ContentLeft, -ContentTop),
                new Vector2(MediaWidth, MediaHeight), Color.white);
            CreateFirstSnapshotAnnotations();
            _snapshotCaption = CreateStyledText(
                parent, "Snapshot Caption", string.Empty, 30,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(ContentLeft, -ContentTop - MediaHeight - 24f),
                new Vector2(MediaWidth, 132f), MineNowUITheme.Muted,
                FontStyle.Normal);

            var markObject = new GameObject(
                "Status Mark", typeof(RectTransform), typeof(CanvasRenderer),
                typeof(PrototypeJobReportStatusMark));
            var markRect = markObject.GetComponent<RectTransform>();
            markRect.SetParent(parent, false);
            markRect.anchorMin = new Vector2(0f, 1f);
            markRect.anchorMax = new Vector2(0f, 1f);
            markRect.pivot = new Vector2(0.5f, 0.5f);
            markRect.anchoredPosition = new Vector2(CopyLeft + 14.5f, -ContentTop - 17f);
            markRect.sizeDelta = new Vector2(29f, 29f);
            _statusMarkerGlyph = markObject.GetComponent<PrototypeJobReportStatusMark>();
            _statusMarkerGlyph.color = MineNowUITheme.Missed;
            _statusMarkerGlyph.raycastTarget = false;
            _statusMarkerGlyph.SetSecured(false);
            _status = CreateStyledText(
                parent, "Status", "MISSED OPPORTUNITY", 27,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(CopyLeft + 39f, -ContentTop),
                new Vector2(CopyWidth - 39f, 36f), MineNowUITheme.Missed,
                FontStyle.Bold);
            _detailTitle = CreateStyledText(
                parent, "Opportunity Title", string.Empty, 60,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(CopyLeft, -336f),
                new Vector2(CopyWidth, 144f), MineNowUITheme.Ink,
                FontStyle.Normal, true);
            _heading = CreateStyledText(
                parent, "Explanation Heading", string.Empty, 27,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(CopyLeft, -500f),
                new Vector2(CopyWidth, 36f), MineNowUITheme.Ink,
                FontStyle.Bold);
            _targetCopy = CreateStyledText(
                parent, "Target Copy", string.Empty, 34,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(CopyLeft, -550f),
                new Vector2(CopyWidth, 240f), MineNowUITheme.Ink,
                FontStyle.Normal);
            _methodCopy = CreateStyledText(
                parent, "Method Copy", string.Empty, 34,
                TextAnchor.UpperLeft, new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(CopyLeft, -710f),
                new Vector2(CopyWidth, 240f), MineNowUITheme.Ink,
                FontStyle.Normal);
            _targetCopy.lineSpacing = 7f;
            _methodCopy.lineSpacing = 7f;
        }

        private void CreateFirstSnapshotAnnotations()
        {
            // All three overlays use the existing annotated 720x405 crops as
            // geometry authority. The matching clean photo prevents baking
            // the old blue/yellow marks under this orange UI layer.
            CreateSourceCropAnnotations(0);
            CreateSourceCropAnnotations(1);
            CreateSourceCropAnnotations(2);
        }

        private void CreateSourceCropAnnotations(int index)
        {
            var overlay = new GameObject(
                $"Verified Snapshot {index + 1} Annotations", typeof(RectTransform));
            _snapshotAnnotations[index] = overlay;
            var overlayRect = overlay.GetComponent<RectTransform>();
            overlayRect.SetParent(_snapshot.transform, false);
            StretchToParent(overlayRect);
            var marksObject = new GameObject(
                "Source-anchored Rings and Leaders", typeof(RectTransform), typeof(CanvasRenderer),
                typeof(PrototypeJobReportCropAnnotationGraphic));
            var marksRect = marksObject.GetComponent<RectTransform>();
            marksRect.SetParent(overlay.transform, false);
            StretchToParent(marksRect);
            var marks = marksObject.GetComponent<PrototypeJobReportCropAnnotationGraphic>();
            marks.CropIndex = index;
            marks.color = MineNowUITheme.Orange;
            marks.raycastTarget = false;
            if (index == 0)
            {
                CreateSourceCropLabel(overlay.transform, "EXPOSED PHONE",
                    new Vector2(286f, 347f), 190f, true);
                CreateSourceCropLabel(overlay.transform, "ATTENTION: FRIDGE LABELS",
                    new Vector2(400f, 18f), 300f, false);
            }
            else if (index == 1)
            {
                CreateSourceCropLabel(overlay.transform, "EXPOSED PHONE",
                    new Vector2(301f, 307f), 190f, true);
                CreateSourceCropLabel(overlay.transform, "ATTENTION: PRODUCT SHELF",
                    new Vector2(18f, 18f), 315f, false);
            }
            else
            {
                CreateSourceCropLabel(overlay.transform, "EXPOSED PHONE",
                    new Vector2(268f, 302f), 190f, true);
                CreateSourceCropLabel(overlay.transform, "ATTENTION: PAYMENT TERMINAL",
                    new Vector2(370f, 18f), 332f, false);
            }
            overlay.SetActive(false);
        }

        private static void CreateSourceCropLabel(
            Transform parent, string value, Vector2 sourcePosition, float sourceWidth,
            bool phone)
        {
            const float scale = MediaWidth / 720f;
            var background = phone ? MineNowUITheme.Orange : MineNowUITheme.Ink;
            var foreground = phone ? MineNowUITheme.Ink : MineNowUITheme.Paper;
            var size = new Vector2(sourceWidth * scale, 38f * scale);
            var label = PrototypeUIFactory.CreatePanel(
                parent, value, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(sourcePosition.x * scale, -sourcePosition.y * scale),
                size, background);
            label.GetComponent<Image>().raycastTarget = false;
            var text = CreateStyledText(
                label.transform, "Label", value, 26, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(15f, 0f), new Vector2(size.x - 30f, size.y),
                foreground, FontStyle.Bold);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = true;
            text.fontSizeMin = 22f;
            text.fontSizeMax = 26f;
        }

        private void CreateActions(
            Transform parent, string objectPrefix, Action retryLevel)
        {
            var retry = CreateActionButton(
                parent, $"{objectPrefix} Retry Level Button", "RETRY LEVEL",
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(ContentLeft, 64f), new Vector2(300f, 88f),
                Color.clear, MineNowUITheme.Ink, retryLevel,
                out var retryLabel);
            retryLabel.fontSize = 31f;
            retryLabel.rectTransform.offsetMin = new Vector2(43f, 0f);
            CreateRetryIcon(retry.transform);
            MineNowUITheme.ConfigureSecondaryButton(retry, MineNowUITheme.Surface.Light);

            _primaryButton = CreateActionButton(
                parent, $"{objectPrefix} Next Job Button", "NEXT OPPORTUNITY",
                new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-64f, 64f), new Vector2(399f, 88f),
                MineNowUITheme.Orange, MineNowUITheme.Ink, Advance,
                out _primaryButtonLabel);
            _primaryButtonLabel.fontSize = 30f;
            _primaryButtonLabel.rectTransform.offsetMin = new Vector2(32f, 0f);
            _primaryButtonLabel.rectTransform.offsetMax = new Vector2(-84f, 0f);
            MineNowUITheme.CreateArrow(
                _primaryButton.transform, "Next Arrow", new Vector2(1f, 0.5f),
                new Vector2(-51.5f, 0f), 39f, MineNowUITheme.Ink);
            MineNowUITheme.ConfigurePrimaryButton(_primaryButton, MineNowUITheme.Surface.Light);
        }

        private static Button CreateActionButton(
            Transform parent, string name, string value,
            Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size,
            Color backgroundColor, Color textColor, Action callback,
            out TextMeshProUGUI label)
        {
            var buttonObject = PrototypeUIFactory.CreatePanel(
                parent, name, anchor, pivot, position, size, backgroundColor);
            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = buttonObject.GetComponent<Image>();
            button.onClick.AddListener(() => callback?.Invoke());
            label = CreateStyledText(
                buttonObject.transform, "Label", value, 30,
                TextAnchor.MiddleLeft, Vector2.zero,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                textColor, FontStyle.Bold);
            StretchToParent(label.rectTransform);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            return button;
        }

        private static void CreateRetryIcon(Transform parent)
        {
            var iconObject = new GameObject(
                "Retry Icon", typeof(RectTransform), typeof(CanvasRenderer),
                typeof(PrototypeJobReportRetryMark));
            var rect = iconObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(15f, 0f);
            rect.sizeDelta = new Vector2(30f, 30f);
            var icon = iconObject.GetComponent<PrototypeJobReportRetryMark>();
            icon.color = MineNowUITheme.Ink;
            icon.raycastTarget = false;
        }

        private void SelectOpportunity(int index)
        {
            if (index < 0 || index >= _definitions.Length ||
                _definitions[index] == null)
            {
                return;
            }

            _currentIndex = index;
            for (var tabIndex = 0; tabIndex < _tabs.Length; tabIndex++)
            {
                ApplyTabState(_tabs[tabIndex], tabIndex == index);
            }

            ApplyDefinition(_definitions[index]);
            _primaryButtonLabel.text = index < _definitions.Length - 1
                ? "NEXT OPPORTUNITY"
                : _nextActionLabel;
        }

        private void Advance()
        {
            if (_currentIndex < _definitions.Length - 1)
            {
                SelectOpportunity(_currentIndex + 1);
                return;
            }

            _nextJob?.Invoke();
        }

        private void ApplyDefinition(PrototypeJobReportCardDefinition definition)
        {
            var secured = definition.Status ==
                          InterventionOpportunityStatus.Secured;
            var accent = secured ? MineNowUITheme.Secured : MineNowUITheme.Missed;
            _statusMarkerGlyph.color = accent;
            _statusMarkerGlyph.SetSecured(secured);
            _status.text = secured ? "PHONE SECURED" : "MISSED OPPORTUNITY";
            _status.color = accent;
            _detailTitle.text =
                (definition.Title ?? string.Empty).ToUpperInvariant();
            _heading.text = secured
                ? "HOW YOU STOLE IT"
                : "HOW IT COULD HAVE HAPPENED";
            SplitExplanation(
                definition.Explanation, out var targetCopy, out var methodCopy);
            _targetCopy.text = targetCopy;
            _methodCopy.text = methodCopy;
            UpdateExplanationLayout(targetCopy, methodCopy);
            _snapshotCaption.text = definition.SnapshotCaption ?? string.Empty;

            var hasSnapshot = definition.Snapshot != null;
            _snapshotBacking.gameObject.SetActive(hasSnapshot);
            _snapshot.gameObject.SetActive(hasSnapshot);
            _snapshotCaption.gameObject.SetActive(hasSnapshot);
            foreach (var overlay in _snapshotAnnotations)
            {
                overlay.SetActive(false);
            }
            if (hasSnapshot)
            {
                _snapshot.texture = definition.Snapshot;
                for (var index = 0; index < _snapshotAnnotations.Length; index++)
                {
                    if (definition.Snapshot.name != $"target-{index + 1:00}-annotated")
                    {
                        continue;
                    }
                    var clean = Resources.Load<Texture2D>(
                        $"Prototype/UI/JobReport/Scene1/target-{index + 1:00}-clean");
                    if (clean != null)
                    {
                        _snapshot.texture = clean;
                        _snapshotAnnotations[index].SetActive(true);
                    }
                    break;
                }
            }
        }

        private static void ApplyTabState(OpportunityTabView tab, bool selected)
        {
            var normalBackground = selected
                ? MineNowUITheme.Ink : MineNowUITheme.Orange;
            var normalText = selected
                ? MineNowUITheme.Orange : MineNowUITheme.Ink;
            MineNowUITheme.ConfigureReportTabButton(tab.Button, selected);
            tab.Background.color = normalBackground;
            tab.Number.color = normalText;
            tab.Title.color = normalText;
            tab.Arrow.color = normalText;
            tab.Arrow.gameObject.SetActive(selected);
        }

        private void UpdateExplanationLayout(string targetCopy, string methodCopy)
        {
            var titleHeight = Mathf.Max(66f, Mathf.Ceil(
                _detailTitle.GetPreferredValues(
                    _detailTitle.text, CopyWidth, 0f).y));
            SetTextHeight(_detailTitle, titleHeight);
            var headingTop = 336f + titleHeight + 32f;
            SetTextTop(_heading, headingTop);
            var copyTop = headingTop + 36f + 16f;
            SetTextTop(_targetCopy, copyTop);

            // Every adapter keeps its full authored explanation. The longest
            // native card must fit above the unchanged report controls.
            var fontSize = 34f;
            var targetHeight = 0f;
            var methodHeight = 0f;
            while (true)
            {
                _targetCopy.fontSize = fontSize;
                _methodCopy.fontSize = fontSize;
                targetHeight = Mathf.Ceil(_targetCopy.GetPreferredValues(
                    targetCopy ?? string.Empty, CopyWidth, 0f).y);
                methodHeight = string.IsNullOrEmpty(methodCopy) ? 0f :
                    Mathf.Ceil(_methodCopy.GetPreferredValues(
                        methodCopy, CopyWidth, 0f).y);
                var gap = methodHeight > 0f ? CopyParagraphGap : 0f;
                if (copyTop + targetHeight + gap + methodHeight <= ActionsTop - 24f ||
                    fontSize <= 30f)
                {
                    break;
                }
                fontSize -= 1f;
            }

            SetTextHeight(_targetCopy, Mathf.Max(40f, targetHeight));
            SetTextHeight(_methodCopy, Mathf.Max(40f, methodHeight));
            SetTextTop(_methodCopy, copyTop + targetHeight + CopyParagraphGap);
        }

        private static void SetTextHeight(TextMeshProUGUI text, float height)
        {
            var size = text.rectTransform.sizeDelta;
            size.y = height;
            text.rectTransform.sizeDelta = size;
        }

        private static void SetTextTop(TextMeshProUGUI text, float top)
        {
            var position = text.rectTransform.anchoredPosition;
            position.y = -top;
            text.rectTransform.anchoredPosition = position;
        }

        private static TextMeshProUGUI CreateStyledText(
            Transform parent, string name, string value, int fontSize,
            TextAnchor alignment, Vector2 anchor, Vector2 pivot,
            Vector2 anchoredPosition, Vector2 size, Color color,
            FontStyle style, bool displayFont = false)
        {
            var text = PrototypeUIFactory.CreateTextMeshPro(
                parent, name, value, fontSize, alignment,
                anchor, anchor, pivot, anchoredPosition, size, color, displayFont);
            MineNowUITheme.ApplyFont(text, displayFont,
                style == FontStyle.Bold ? 700 : 400);
            text.fontStyle = FontStyles.Normal;
            return text;
        }

        private static void SplitExplanation(
            string explanation, out string targetCopy, out string methodCopy)
        {
            var value = (explanation ?? string.Empty).Trim();
            var boundary = value.IndexOf(". ", StringComparison.Ordinal);
            if (boundary < 0)
            {
                targetCopy = value;
                methodCopy = string.Empty;
                return;
            }

            targetCopy = value.Substring(0, boundary + 1).Trim();
            methodCopy = value.Substring(boundary + 2).Trim();
        }

        private static void StretchToParent(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }
    }

    /// <summary>
    /// The original Scene 1 crop renderer's anchors, rendered as UI geometry.
    /// Only colour and stroke treatment change; the underlying image stays byte-identical.
    /// </summary>
    internal sealed class PrototypeJobReportCropAnnotationGraphic : MaskableGraphic
    {
        public int CropIndex;

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            if (CropIndex == 0)
            {
                DrawRing(helper, new Vector2(426f, 298f), new Vector2(14f, 24f));
                DrawRing(helper, new Vector2(525f, 266f), new Vector2(43f, 44f));
                DrawLeader(helper, new Vector2(381f, 347f), new Vector2(418f, 317f));
                DrawLeader(helper, new Vector2(551f, 56f), new Vector2(532f, 222f));
                DrawLeader(helper, new Vector2(444f, 267f), new Vector2(482f, 267f));
            }
            else if (CropIndex == 1)
            {
                DrawRing(helper, new Vector2(278f, 219f), new Vector2(14f, 23f));
                DrawRing(helper, new Vector2(151f, 217f), new Vector2(42f, 48f));
                DrawLeader(helper, new Vector2(396f, 307f), new Vector2(286f, 238f));
                DrawLeader(helper, new Vector2(175.5f, 56f), new Vector2(139f, 168f));
                DrawLeader(helper, new Vector2(250f, 194f), new Vector2(196f, 211f));
            }
            else
            {
                DrawRing(helper, new Vector2(414f, 208f), new Vector2(14f, 24f));
                DrawRing(helper, new Vector2(485f, 160f), new Vector2(52f, 76f));
                DrawLeader(helper, new Vector2(363f, 302f), new Vector2(405f, 229f));
                DrawLeader(helper, new Vector2(536f, 56f), new Vector2(493f, 82f));
                DrawLeader(helper, new Vector2(427f, 169f), new Vector2(449f, 165f));
            }
        }

        private void DrawRing(VertexHelper helper, Vector2 center, Vector2 radius)
        {
            const int segments = 64;
            for (var index = 0; index < segments; index++)
            {
                var a = index * Mathf.PI * 2f / segments;
                var b = (index + 1) * Mathf.PI * 2f / segments;
                var first = center + new Vector2(Mathf.Cos(a) * radius.x, Mathf.Sin(a) * radius.y);
                var second = center + new Vector2(Mathf.Cos(b) * radius.x, Mathf.Sin(b) * radius.y);
                AddStroke(helper, first, second, 7f, MineNowUITheme.Ink);
                AddStroke(helper, first, second, 3f, color);
            }
        }

        private void DrawLeader(VertexHelper helper, Vector2 first, Vector2 second)
        {
            AddStroke(helper, first, second, 6f, MineNowUITheme.Ink);
            AddStroke(helper, first, second, 2.5f, color);
        }

        private void AddStroke(VertexHelper helper, Vector2 first, Vector2 second,
            float width, Color strokeColor)
        {
            var bounds = rectTransform.rect;
            var scale = bounds.width / 720f;
            first = new Vector2(bounds.xMin + first.x * scale, bounds.yMax - first.y * scale);
            second = new Vector2(bounds.xMin + second.x * scale, bounds.yMax - second.y * scale);
            var direction = (second - first).normalized;
            var normal = Vector2.Perpendicular(direction) * width * scale * 0.5f;
            var index = helper.currentVertCount;
            helper.AddVert(first - normal, strokeColor, Vector2.zero);
            helper.AddVert(first + normal, strokeColor, Vector2.zero);
            helper.AddVert(second + normal, strokeColor, Vector2.zero);
            helper.AddVert(second - normal, strokeColor, Vector2.zero);
            helper.AddTriangle(index, index + 1, index + 2);
            helper.AddTriangle(index, index + 2, index + 3);
        }
    }

    /// <summary>Drawn retry mark, with the same stroke family as the report arrows.</summary>
    internal sealed class PrototypeJobReportRetryMark : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            var bounds = rectTransform.rect;
            var center = bounds.center;
            var radius = Mathf.Min(bounds.width, bounds.height) * 0.34f;
            var stroke = Mathf.Min(bounds.width, bounds.height) * 0.075f;
            const int segments = 28;
            for (var index = 0; index < segments; index++)
            {
                var startAngle = Mathf.Lerp(145f, -165f, index / (float)segments) * Mathf.Deg2Rad;
                var endAngle = Mathf.Lerp(145f, -165f, (index + 1) / (float)segments) * Mathf.Deg2Rad;
                AddStroke(helper,
                    center + new Vector2(Mathf.Cos(startAngle), Mathf.Sin(startAngle)) * radius,
                    center + new Vector2(Mathf.Cos(endAngle), Mathf.Sin(endAngle)) * radius,
                    stroke);
            }
            AddStroke(helper, new Vector2(bounds.xMin + 2f, 11f),
                new Vector2(bounds.xMin + 2f, 1f), stroke);
            AddStroke(helper, new Vector2(bounds.xMin + 2f, 1f),
                new Vector2(bounds.xMin + 12f, 1f), stroke);
        }

        private void AddStroke(VertexHelper helper, Vector2 start, Vector2 end, float width)
        {
            var direction = (end - start).normalized;
            var normal = new Vector2(-direction.y, direction.x) * width * 0.5f;
            var first = helper.currentVertCount;
            AddVertex(helper, start - normal);
            AddVertex(helper, start + normal);
            AddVertex(helper, end + normal);
            AddVertex(helper, end - normal);
            helper.AddTriangle(first, first + 1, first + 2);
            helper.AddTriangle(first, first + 2, first + 3);
        }

        private void AddVertex(VertexHelper helper, Vector2 position)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = color;
            helper.AddVert(vertex);
        }
    }
}
