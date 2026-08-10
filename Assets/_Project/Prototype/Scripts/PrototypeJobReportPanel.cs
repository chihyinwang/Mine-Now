using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    internal sealed class PrototypeJobReportShape : MaskableGraphic
    {
        public Color BorderColor = Color.clear;
        public float BorderThickness = 2f;
        public float CornerCut = 20f;

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();

            var bounds = rectTransform.rect;
            var cut = Mathf.Clamp(
                CornerCut,
                0f,
                Mathf.Min(bounds.width, bounds.height) * 0.25f);
            var points = new[]
            {
                new Vector2(bounds.xMin, bounds.yMax),
                new Vector2(bounds.xMax - cut, bounds.yMax),
                new Vector2(bounds.xMax, bounds.yMax - cut),
                new Vector2(bounds.xMax, bounds.yMin),
                new Vector2(bounds.xMin + cut, bounds.yMin),
                new Vector2(bounds.xMin, bounds.yMin + cut)
            };

            AddPolygon(vertexHelper, points, color);
            AddBorder(vertexHelper, points);
        }

        private static void AddPolygon(
            VertexHelper vertexHelper,
            IReadOnlyList<Vector2> points,
            Color fill)
        {
            var center = Vector2.zero;
            for (var index = 0; index < points.Count; index++)
            {
                center += points[index];
            }

            center /= points.Count;
            AddVertex(vertexHelper, center, fill);
            for (var index = 0; index < points.Count; index++)
            {
                AddVertex(vertexHelper, points[index], fill);
            }

            for (var index = 0; index < points.Count; index++)
            {
                var next = (index + 1) % points.Count;
                vertexHelper.AddTriangle(0, index + 1, next + 1);
            }
        }

        private void AddBorder(
            VertexHelper vertexHelper,
            IReadOnlyList<Vector2> points)
        {
            if (BorderThickness <= 0f || BorderColor.a <= 0f)
            {
                return;
            }

            for (var index = 0; index < points.Count; index++)
            {
                var next = (index + 1) % points.Count;
                var start = points[index];
                var end = points[next];
                var direction = (end - start).normalized;
                var inward = new Vector2(direction.y, -direction.x) *
                             BorderThickness;
                var first = vertexHelper.currentVertCount;
                AddVertex(vertexHelper, start, BorderColor);
                AddVertex(vertexHelper, end, BorderColor);
                AddVertex(vertexHelper, end + inward, BorderColor);
                AddVertex(vertexHelper, start + inward, BorderColor);
                vertexHelper.AddTriangle(first, first + 1, first + 2);
                vertexHelper.AddTriangle(first, first + 2, first + 3);
            }
        }

        private static void AddVertex(
            VertexHelper vertexHelper,
            Vector2 position,
            Color vertexColor)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = vertexColor;
            vertex.uv0 = Vector2.zero;
            vertexHelper.AddVert(vertex);
        }
    }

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
            public Image Accent;
            public Image NumberDiamond;
            public TextMeshProUGUI Number;
            public TextMeshProUGUI Title;
        }

        private const float ReportWidth = 1840f;
        private const float ReportHeight = 760f;
        private const float NavigationHeight = 112f;
        private const float DetailPadding = 30f;
        private const float DetailGap = 30f;
        private const float MediaWidth = 720f;
        private const float CopyLeft = DetailPadding + MediaWidth + DetailGap;
        private const float CopyWidth =
            ReportWidth - CopyLeft - DetailPadding;
        private const float TargetCopyTop = -300f;
        private const float CopyParagraphGap = 24f;
        private const float MaxTargetCopyHeight = 172f;

        private static readonly Color OverlayColor =
            new(0.012f, 0.035f, 0.045f, 0.965f);
        private static readonly Color ReportColor =
            new(0.018f, 0.075f, 0.092f, 0.985f);
        private static readonly Color NavigationColor =
            new(0.008f, 0.036f, 0.047f, 0.985f);
        private static readonly Color SelectedTabColor =
            new(0.13f, 0.42f, 0.45f, 0.26f);
        private static readonly Color HoverTabColor =
            new(0.09f, 0.27f, 0.3f, 0.22f);
        private static readonly Color TextColor =
            new(0.93f, 0.97f, 0.96f, 1f);
        private static readonly Color MutedColor =
            new(0.57f, 0.66f, 0.66f, 1f);
        private static readonly Color CyanColor =
            new(0.44f, 0.92f, 0.96f, 1f);
        private static readonly Color StarColor =
            new(1f, 0.84f, 0.22f, 1f);
        private static readonly Color SecuredColor =
            new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color MissedColor =
            new(0.94f, 0.45f, 0.41f, 1f);
        private static readonly Color DividerColor =
            new(0.18f, 0.4f, 0.42f, 0.78f);

        private readonly OpportunityTabView[] _tabs =
            new OpportunityTabView[3];
        private readonly Image[] _progressSegments = new Image[3];
        private readonly PrototypeJobReportCardDefinition[] _definitions =
            new PrototypeJobReportCardDefinition[3];

        private GameObject _panel;
        private TextMeshProUGUI _title;
        private TextMeshProUGUI _scoreValue;
        private TextMeshProUGUI _scoreLabel;
        private PrototypeStarRow _scoreStars;
        private TextMeshProUGUI _progressCount;
        private Image _statusMarker;
        private PrototypeJobReportStatusMark _statusMarkerGlyph;
        private TextMeshProUGUI _status;
        private TextMeshProUGUI _detailTitle;
        private TextMeshProUGUI _heading;
        private Image _explanationAccent;
        private TextMeshProUGUI _targetCopy;
        private TextMeshProUGUI _methodCopy;
        private Image _snapshotBorder;
        private RawImage _snapshot;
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

            _panel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{objectPrefix} Job Report",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1920f, 1080f),
                OverlayColor);
            StretchToParent(_panel.GetComponent<RectTransform>());

            CreateHeader(_panel.transform, objectPrefix);

            var report = CreateClippedReport(
                _panel.transform,
                $"{objectPrefix} Job Report Fixed Layout",
                new Vector2(0f, -226f),
                new Vector2(ReportWidth, ReportHeight));
            CreateNavigation(report.transform, objectPrefix);
            CreateDetail(report.transform);
            CreateActions(
                report.transform,
                objectPrefix,
                retryLevel);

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
            _title.text =
                $"JOB REPORT / <color=#{ColorUtility.ToHtmlStringRGB(CyanColor)}>" +
                $"{(sceneTitle ?? string.Empty).ToUpperInvariant()}</color>";
            _scoreValue.text = $"{clampedSecuredCount} / 3";
            _scoreValue.color = clampedSecuredCount switch
            {
                0 => MissedColor,
                3 => SecuredColor,
                _ => CyanColor
            };
            _scoreLabel.text = "PHONES SECURED";
            _scoreStars.SetFilledCount(clampedSecuredCount);

            for (var index = 0; index < _definitions.Length; index++)
            {
                _definitions[index] = cards[index];
                _tabs[index].Title.text =
                    (cards[index].Title ?? string.Empty).ToUpperInvariant();
            }

            // The approved fixed layout intentionally omits the old reaction line.
            // Keep the parameter in the shared API so all four scene adapters remain
            // stable and retain ownership of their authored copy.
            _ = reaction;

            SelectOpportunity(0);
            _panel.SetActive(true);
        }

        public void Hide()
        {
            if (_panel != null)
            {
                _panel.SetActive(false);
            }
        }

        private void CreateHeader(Transform parent, string objectPrefix)
        {
            CreateStyledText(
                parent,
                $"{objectPrefix} Job Report Kicker",
                BuildSceneKicker(objectPrefix),
                21,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(40f, -26f),
                new Vector2(760f, 32f),
                CyanColor,
                FontStyle.Normal);

            _title = CreateStyledText(
                parent,
                $"{objectPrefix} Job Report Title",
                "JOB REPORT",
                52,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(40f, -62f),
                new Vector2(1380f, 64f),
                TextColor,
                FontStyle.Normal,
                true);
            _title.richText = true;

            _scoreValue = CreateStyledText(
                parent,
                $"{objectPrefix} Job Report Score",
                "0 / 3",
                46,
                TextAnchor.MiddleRight,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-40f, -30f),
                new Vector2(220f, 52f),
                MissedColor,
                FontStyle.Normal,
                true);
            _scoreLabel = CreateStyledText(
                parent,
                $"{objectPrefix} Job Report Score Label",
                "PHONES SECURED",
                19,
                TextAnchor.MiddleRight,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-166f, -87f),
                new Vector2(260f, 30f),
                MutedColor,
                FontStyle.Normal);
            _scoreStars = PrototypeUIFactory.CreateStarRow(
                parent,
                $"{objectPrefix} Job Report Score Stars",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-40f, -87f),
                new Vector2(108f, 30f),
                StarColor,
                filledCount: 0,
                starSize: 21f,
                spacing: 12f);

            PrototypeUIFactory.CreatePanel(
                parent,
                $"{objectPrefix} Job Report Header Divider",
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -140f),
                new Vector2(1840f, 2f),
                DividerColor);

            _progressCount = CreateStyledText(
                parent,
                $"{objectPrefix} Job Report Progress",
                "OPPORTUNITY 1 OF 3",
                20,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(40f, -162f),
                new Vector2(330f, 34f),
                TextColor,
                FontStyle.Normal);

            const float trackStart = 374f;
            const float trackWidth = 1506f;
            const float trackGap = 5f;
            var segmentWidth = (trackWidth - trackGap * 2f) / 3f;
            for (var index = 0; index < _progressSegments.Length; index++)
            {
                var x = trackStart + index * (segmentWidth + trackGap);
                _progressSegments[index] = PrototypeUIFactory.CreatePanel(
                        parent,
                        $"{objectPrefix} Job Report Progress {index + 1}",
                        new Vector2(0f, 1f),
                        new Vector2(0f, 1f),
                        new Vector2(x, -178f),
                        new Vector2(segmentWidth, 4f),
                        MutedColor)
                    .GetComponent<Image>();
            }
        }

        private void CreateNavigation(Transform parent, string objectPrefix)
        {
            var navigation = PrototypeUIFactory.CreatePanel(
                parent,
                $"{objectPrefix} Job Report Opportunities",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                Vector2.zero,
                new Vector2(ReportWidth, NavigationHeight),
                NavigationColor);

            PrototypeUIFactory.CreatePanel(
                navigation.transform,
                "Navigation Divider",
                new Vector2(0f, 0f),
                new Vector2(0f, 0f),
                Vector2.zero,
                new Vector2(ReportWidth, 2f),
                DividerColor);

            for (var index = 0; index < _tabs.Length; index++)
            {
                _tabs[index] = CreateOpportunityTab(
                    navigation.transform,
                    objectPrefix,
                    index);
            }
        }

        private OpportunityTabView CreateOpportunityTab(
            Transform parent,
            string objectPrefix,
            int index)
        {
            var tabWidth = ReportWidth / _tabs.Length;
            var buttonObject = PrototypeUIFactory.CreatePanel(
                parent,
                $"{objectPrefix} Job Report Opportunity {index + 1}",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(index * tabWidth, 0f),
                new Vector2(tabWidth, NavigationHeight),
                Color.clear);
            var background = buttonObject.GetComponent<Image>();
            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = background;

            var buttonIndex = index;
            button.onClick.AddListener(() => SelectOpportunity(buttonIndex));

            var accent = PrototypeUIFactory.CreatePanel(
                    buttonObject.transform,
                    "Selection Accent",
                    new Vector2(0f, 0f),
                    new Vector2(0f, 0f),
                    Vector2.zero,
                    new Vector2(tabWidth, 4f),
                    CyanColor)
                .GetComponent<Image>();

            var diamond = PrototypeUIFactory.CreatePanel(
                    buttonObject.transform,
                    "Number Diamond",
                    new Vector2(0f, 1f),
                    new Vector2(0.5f, 0.5f),
                    new Vector2(58f, -56f),
                    new Vector2(36f, 36f),
                    MutedColor)
                .GetComponent<Image>();
            diamond.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            var number = CreateStyledText(
                diamond.transform,
                "Number",
                $"{index + 1:00}",
                17,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(36f, 36f),
                OverlayColor,
                FontStyle.Normal);
            number.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);

            var title = CreateStyledText(
                buttonObject.transform,
                "Title",
                string.Empty,
                23,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(94f, -18f),
                new Vector2(tabWidth - 116f, 76f),
                MutedColor,
                FontStyle.Bold);

            return new OpportunityTabView
            {
                Button = button,
                Background = background,
                Accent = accent,
                NumberDiamond = diamond,
                Number = number,
                Title = title
            };
        }

        private void CreateDetail(Transform parent)
        {
            CreateStyledText(
                parent,
                "Snapshot Heading",
                "OPPORTUNITY SNAPSHOT",
                19,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(DetailPadding, -142f),
                new Vector2(MediaWidth, 30f),
                CyanColor,
                FontStyle.Normal);

            _snapshotBorder = PrototypeUIFactory.CreatePanel(
                    parent,
                    "Snapshot Border",
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    new Vector2(DetailPadding, -180f),
                    new Vector2(MediaWidth, 405f),
                    DividerColor)
                .GetComponent<Image>();
            _snapshot = PrototypeUIFactory.CreateRawImage(
                parent,
                "Opportunity Snapshot",
                null,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(DetailPadding + 2f, -182f),
                new Vector2(MediaWidth - 4f, 401f),
                Color.white);
            _snapshotCaption = CreateStyledText(
                parent,
                "Snapshot Caption",
                string.Empty,
                18,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(DetailPadding, -600f),
                new Vector2(MediaWidth, 92f),
                MutedColor,
                FontStyle.Normal);

            _statusMarker = PrototypeUIFactory.CreatePanel(
                    parent,
                    "Status Marker",
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    new Vector2(CopyLeft, -142f),
                    new Vector2(28f, 28f),
                    MissedColor)
                .GetComponent<Image>();
            var statusGlyphObject = new GameObject(
                "Glyph",
                typeof(RectTransform),
                typeof(PrototypeJobReportStatusMark));
            var statusGlyphRect =
                statusGlyphObject.GetComponent<RectTransform>();
            statusGlyphRect.SetParent(_statusMarker.transform, false);
            statusGlyphRect.anchorMin = Vector2.zero;
            statusGlyphRect.anchorMax = Vector2.one;
            statusGlyphRect.offsetMin = Vector2.zero;
            statusGlyphRect.offsetMax = Vector2.zero;
            _statusMarkerGlyph =
                statusGlyphObject.GetComponent<PrototypeJobReportStatusMark>();
            _statusMarkerGlyph.color = OverlayColor;
            _statusMarkerGlyph.raycastTarget = false;
            _statusMarkerGlyph.SetSecured(false);
            _status = CreateStyledText(
                parent,
                "Status",
                "MISSED OPPORTUNITY",
                19,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(CopyLeft + 40f, -142f),
                new Vector2(CopyWidth - 40f, 28f),
                MissedColor,
                FontStyle.Normal);
            _detailTitle = CreateStyledText(
                parent,
                "Title",
                string.Empty,
                42,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(CopyLeft, -187f),
                new Vector2(CopyWidth, 54f),
                TextColor,
                FontStyle.Normal,
                true);
            _heading = CreateStyledText(
                parent,
                "Heading",
                string.Empty,
                19,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(CopyLeft, -261f),
                new Vector2(CopyWidth, 30f),
                CyanColor,
                FontStyle.Normal);
            _explanationAccent = PrototypeUIFactory.CreatePanel(
                    parent,
                    "Explanation Accent",
                    new Vector2(0f, 1f),
                    new Vector2(0f, 1f),
                    new Vector2(CopyLeft, TargetCopyTop),
                    new Vector2(3f, 30f),
                    CyanColor)
                .GetComponent<Image>();
            _targetCopy = CreateStyledText(
                parent,
                "Target Copy",
                string.Empty,
                23,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(CopyLeft + 18f, TargetCopyTop),
                new Vector2(CopyWidth - 18f, MaxTargetCopyHeight),
                TextColor,
                FontStyle.Normal);
            _methodCopy = CreateStyledText(
                parent,
                "Method Copy",
                string.Empty,
                23,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(CopyLeft + 18f, TargetCopyTop - 60f),
                new Vector2(CopyWidth - 18f, 150f),
                TextColor,
                FontStyle.Normal);
        }

        private void CreateActions(
            Transform parent,
            string objectPrefix,
            Action retryLevel)
        {
            var retryButton = PrototypeUIFactory.CreateTextMeshProButton(
                parent,
                $"{objectPrefix} Retry Level Button",
                "RETRY LEVEL",
                new Vector2(430f, 58f),
                new Vector2(225f, 56f),
                new Color(0.035f, 0.105f, 0.13f, 1f),
                retryLevel,
                TextColor,
                out _);
            CreateInsetButtonBorder(
                retryButton.transform,
                new Color(
                    TextColor.r,
                    TextColor.g,
                    TextColor.b,
                    0.72f));
            _primaryButton = PrototypeUIFactory.CreateTextMeshProButton(
                parent,
                $"{objectPrefix} Next Job Button",
                "NEXT OPPORTUNITY  →",
                new Vector2(725f, 58f),
                new Vector2(330f, 56f),
                CyanColor,
                Advance,
                OverlayColor,
                out _primaryButtonLabel);
        }

        private static void CreateInsetButtonBorder(
            Transform parent,
            Color color)
        {
            var borderObject = new GameObject(
                "Inset Border",
                typeof(RectTransform),
                typeof(CanvasRenderer));
            var borderRect = borderObject.GetComponent<RectTransform>();
            borderRect.SetParent(parent, false);
            StretchToParent(borderRect);

            var border = borderObject.AddComponent<PrototypeJobReportShape>();
            border.color = Color.clear;
            border.BorderColor = color;
            border.BorderThickness = 1.5f;
            border.CornerCut = 0f;
            border.raycastTarget = false;
        }

        private void SelectOpportunity(int index)
        {
            if (index < 0 || index >= _definitions.Length ||
                _definitions[index] == null)
            {
                return;
            }

            _currentIndex = index;
            _progressCount.text = $"OPPORTUNITY {index + 1} OF 3";
            for (var tabIndex = 0; tabIndex < _tabs.Length; tabIndex++)
            {
                var selected = tabIndex == index;
                ApplyTabState(_tabs[tabIndex], selected);
                _progressSegments[tabIndex].color = selected
                    ? CyanColor
                    : new Color(MutedColor.r, MutedColor.g, MutedColor.b, 0.32f);
            }

            ApplyDefinition(_definitions[index]);
            _primaryButtonLabel.text = index < _definitions.Length - 1
                ? "NEXT OPPORTUNITY  →"
                : $"{_nextActionLabel}  →";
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

        private void ApplyDefinition(
            PrototypeJobReportCardDefinition definition)
        {
            var secured = definition.Status ==
                          InterventionOpportunityStatus.Secured;
            var accent = secured ? SecuredColor : MissedColor;
            _statusMarker.color = accent;
            _statusMarkerGlyph.SetSecured(secured);
            _status.text = secured ? "PHONE SECURED" : "MISSED OPPORTUNITY";
            _status.color = accent;
            _detailTitle.text =
                (definition.Title ?? string.Empty).ToUpperInvariant();
            _heading.text = secured
                ? "HOW YOU STOLE IT"
                : "HOW IT COULD HAVE HAPPENED";
            _heading.color = secured ? SecuredColor : CyanColor;
            _explanationAccent.color = secured ? SecuredColor : CyanColor;
            SplitExplanation(
                definition.Explanation,
                out var targetCopy,
                out var methodCopy);
            _targetCopy.text = targetCopy;
            _methodCopy.text = methodCopy;
            UpdateExplanationLayout(targetCopy);
            _snapshotCaption.text = definition.SnapshotCaption ?? string.Empty;

            var hasSnapshot = definition.Snapshot != null;
            _snapshotBorder.gameObject.SetActive(hasSnapshot);
            _snapshot.gameObject.SetActive(hasSnapshot);
            _snapshotCaption.gameObject.SetActive(hasSnapshot);
            if (hasSnapshot)
            {
                _snapshot.texture = definition.Snapshot;
            }
        }

        private static void ApplyTabState(
            OpportunityTabView tab,
            bool selected)
        {
            var colors = tab.Button.colors;
            colors.normalColor = selected ? SelectedTabColor : Color.clear;
            colors.highlightedColor = selected
                ? new Color(
                    SelectedTabColor.r,
                    SelectedTabColor.g,
                    SelectedTabColor.b,
                    0.36f)
                : HoverTabColor;
            colors.pressedColor = new Color(
                CyanColor.r,
                CyanColor.g,
                CyanColor.b,
                0.2f);
            colors.selectedColor = colors.normalColor;
            colors.disabledColor = colors.normalColor;
            colors.colorMultiplier = 1f;
            tab.Button.colors = colors;
            tab.Background.color = colors.normalColor;
            tab.Accent.gameObject.SetActive(selected);
            tab.NumberDiamond.color = selected ? CyanColor : MutedColor;
            tab.Number.color = OverlayColor;
            tab.Title.color = selected ? TextColor : MutedColor;
        }

        private void UpdateExplanationLayout(string targetCopy)
        {
            var preferred = _targetCopy.GetPreferredValues(
                targetCopy ?? string.Empty,
                _targetCopy.rectTransform.rect.width,
                0f);
            var targetHeight = Mathf.Clamp(
                Mathf.Ceil(preferred.y),
                28f,
                MaxTargetCopyHeight);

            var targetSize = _targetCopy.rectTransform.sizeDelta;
            targetSize.y = targetHeight;
            _targetCopy.rectTransform.sizeDelta = targetSize;

            var accentSize = _explanationAccent.rectTransform.sizeDelta;
            accentSize.y = targetHeight;
            _explanationAccent.rectTransform.sizeDelta = accentSize;

            var methodPosition = _methodCopy.rectTransform.anchoredPosition;
            methodPosition.y =
                TargetCopyTop - targetHeight - CopyParagraphGap;
            _methodCopy.rectTransform.anchoredPosition = methodPosition;
        }

        private static TextMeshProUGUI CreateStyledText(
            Transform parent,
            string name,
            string value,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color,
            FontStyle style,
            bool displayFont = false)
        {
            var text = PrototypeUIFactory.CreateTextMeshPro(
                parent,
                name,
                value,
                fontSize,
                alignment,
                anchor,
                anchor,
                pivot,
                anchoredPosition,
                size,
                color,
                displayFont);
            text.fontStyle = style == FontStyle.Bold
                ? FontStyles.Bold
                : FontStyles.Normal;
            text.fontWeight = style == FontStyle.Bold
                ? FontWeight.Bold
                : FontWeight.Regular;
            return text;
        }

        private static GameObject CreateClippedReport(
            Transform parent,
            string name,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            var report = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer));
            var rect = report.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            var shape = report.AddComponent<PrototypeJobReportShape>();
            shape.color = ReportColor;
            shape.BorderColor = DividerColor;
            shape.BorderThickness = 2f;
            shape.CornerCut = 20f;
            shape.raycastTarget = false;

            var mask = report.AddComponent<Mask>();
            mask.showMaskGraphic = true;
            return report;
        }

        private static void SplitExplanation(
            string explanation,
            out string targetCopy,
            out string methodCopy)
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

        private static string BuildSceneKicker(string objectPrefix)
        {
            const string scenePrefix = "Scene ";
            if (!string.IsNullOrEmpty(objectPrefix) &&
                objectPrefix.StartsWith(
                    scenePrefix,
                    StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(
                    objectPrefix.Substring(scenePrefix.Length),
                    out var sceneNumber))
            {
                return $"SCENE {sceneNumber:00}  ·  COMPLETE";
            }

            return $"{(objectPrefix ?? "SCENE").ToUpperInvariant()}  ·  COMPLETE";
        }

    }
}
