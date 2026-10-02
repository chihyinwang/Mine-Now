using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    /// <summary>The game's UI palette and bundled typefaces, in the 1920 × 1080 Canvas units.</summary>
    internal static class MineNowUITheme
    {
        public enum Surface { Light, Dark }

        public static readonly Color Orange = new Color32(255, 163, 31, 255);
        public static readonly Color Ink = new Color32(25, 26, 23, 255);
        public static readonly Color Paper = new Color32(245, 241, 232, 255);
        public static readonly Color Muted = new Color32(92, 91, 82, 255);
        public static readonly Color Missed = new Color32(149, 62, 40, 255);
        public static readonly Color Secured = new Color32(34, 92, 56, 255);
        public static readonly Color ActionDisabledBackground = new Color32(61, 61, 53, 255);
        public static readonly Color ActionDisabledText = new Color32(151, 150, 137, 255);
        public static readonly Color ReportHoverBackground = new Color32(239, 145, 20, 255);

        public static void ConfigurePrimaryButton(Button button, Surface surface)
        {
            var dark = surface == Surface.Dark;
            ConfigureButton(button, Orange, Ink, dark ? Paper : Ink,
                dark ? Ink : Paper, dark ? Paper : Ink);
        }

        public static void ConfigureSecondaryButton(Button button, Surface surface,
            bool filled = false)
        {
            var dark = surface == Surface.Dark;
            var background = filled && dark ? Ink : Color.clear;
            ConfigureButton(button, background, dark ? Paper : Ink,
                background, dark ? Orange : Ink, dark ? Paper : Ink,
                underlineOnHover: !dark);
        }

        public static void ConfigureReportTabButton(Button button, bool selected)
        {
            ConfigureButton(button, selected ? Ink : Orange, selected ? Orange : Ink,
                selected ? Ink : ReportHoverBackground, selected ? Orange : Ink,
                selected ? Paper : Ink, focusInset: true);
        }

        public static Color SelectionColor(float alpha = 1f)
        {
            var color = Orange;
            color.a = alpha;
            return color;
        }

        public static void ConfigureActionButton(Button button, bool interactable = true)
        {
            button.interactable = interactable;
            ConfigurePrimaryButton(button, Surface.Dark);
            var label = button.GetComponentInChildren<Text>(true);
            if (label != null) ApplyFont(label, 700);
        }

        private const string FontRoot = "Prototype/UI/Fonts/";
        private static readonly Dictionary<int, TMP_FontAsset> BodyFonts = new();
        private static readonly Dictionary<int, Font> LegacyFonts = new();
        private static TMP_FontAsset _displayFont;

        public static Font GetLegacyBodyFont(int weight = 400)
        {
            weight = weight >= 700 ? 700 : weight >= 600 ? 600 : 400;
            if (LegacyFonts.TryGetValue(weight, out var cached) && cached != null)
                return cached;
            var suffix = weight == 700 ? "Bold" : weight == 600 ? "SemiBold" : "Regular";
            var font = Resources.Load<Font>(FontRoot + "Barlow-" + suffix);
            if (font == null)
                Debug.LogError($"[MINE NOW] Missing bundled Barlow {suffix} font.");
            LegacyFonts[weight] = font;
            return font;
        }

        public static TMP_FontAsset GetBodyFont(int weight = 400)
        {
            weight = weight >= 700 ? 700 : weight >= 600 ? 600 : 400;
            if (BodyFonts.TryGetValue(weight, out var cached) && cached != null)
                return cached;
            var font = CreateFont(GetLegacyBodyFont(weight));
            BodyFonts[weight] = font;
            if (font != null)
            {
                // Real weight files also serve callers which set TMP's fontWeight after creation.
                font.fontWeightTable[4].regularTypeface = font;
                font.fontWeightTable[6].regularTypeface = weight == 600 ? font : GetBodyFont(600);
                font.fontWeightTable[7].regularTypeface = weight == 700 ? font : GetBodyFont(700);
            }
            return font;
        }

        public static TMP_FontAsset GetDisplayFont()
        {
            if (_displayFont == null)
                _displayFont = CreateFont(Resources.Load<Font>(FontRoot + "Anton-Regular"));
            return _displayFont;
        }

        public static void ApplyFont(TextMeshProUGUI text, bool display = false, int weight = 400)
        {
            text.font = display ? GetDisplayFont() : GetBodyFont(weight);
            text.fontStyle = FontStyles.Normal;
            text.fontWeight = FontWeight.Regular;
        }

        public static void ApplyFont(Text text, int weight = 400)
        {
            text.font = GetLegacyBodyFont(weight);
            text.fontStyle = FontStyle.Normal;
        }

        private static TMP_FontAsset CreateFont(Font source)
        {
            if (source == null)
                return TMP_Settings.defaultFontAsset;
            var font = TMP_FontAsset.CreateFontAsset(source, 96, 9, GlyphRenderMode.SDFAA,
                1024, 1024, AtlasPopulationMode.Dynamic, true);
            font.name = source.name + " UI SDF";
            font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 /.,:;!?'-’…&()+");
            return font;
        }

        public static void ConfigureButton(Button button, Color normalBackground, Color normalText,
            Color hoverBackground, Color hoverText, Color focusColor,
            bool underlineOnHover = false, bool focusInset = false)
        {
            button.transition = Selectable.Transition.None;
            // Selectable may have applied its disabled tint while an entrance
            // CanvasGroup was not interactable. Our feedback owns the colours.
            if (button.targetGraphic != null)
                button.targetGraphic.canvasRenderer.SetColor(Color.white);
            var feedback = button.GetComponent<PrototypeButtonHoverFeedback>() ??
                button.gameObject.AddComponent<PrototypeButtonHoverFeedback>();
            feedback.Initialize(button.image, normalBackground);
            feedback.Configure(normalText, hoverBackground, hoverText, focusColor,
                underlineOnHover, focusInset);
        }

        public static Graphic CreateArrow(Transform parent, string name, Vector2 anchor,
            Vector2 position, float size, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            var rect = obj.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
            var graphic = obj.AddComponent<MineNowArrowGraphic>();
            graphic.color = color;
            graphic.raycastTarget = false;
            return graphic;
        }

        public static Graphic CreatePhone(Transform parent, string name, Vector2 anchor,
            Vector2 position, float size, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            var rect = obj.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
            var graphic = obj.AddComponent<MineNowPhoneGraphic>();
            graphic.color = color;
            graphic.raycastTarget = false;
            return graphic;
        }
    }

    internal sealed class MineNowPhoneGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var size = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height);
            var x = size * .22f;
            var y = size * .36f;
            var line = size * .075f;
            AddBar(mesh, new Rect(-x, -y, line, 2 * y));
            AddBar(mesh, new Rect(x - line, -y, line, 2 * y));
            AddBar(mesh, new Rect(-x, -y, 2 * x, line));
            AddBar(mesh, new Rect(-x, y - line, 2 * x, line));
            AddBar(mesh, new Rect(-size * .06f, -y + size * .13f, size * .12f, line));
        }

        private void AddBar(VertexHelper mesh, Rect rect)
        {
            var index = mesh.currentVertCount;
            mesh.AddVert(new Vector2(rect.xMin, rect.yMin), color, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin, rect.yMax), color, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMax), color, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMin), color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }

    internal sealed class MineNowArrowGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var size = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height);
            var thickness = size * 0.075f;
            AddLine(mesh, new Vector2(-size * .36f, 0), new Vector2(size * .36f, 0), thickness);
            AddLine(mesh, new Vector2(size * .08f, size * .28f), new Vector2(size * .36f, 0), thickness);
            AddLine(mesh, new Vector2(size * .08f, -size * .28f), new Vector2(size * .36f, 0), thickness);
        }

        private void AddLine(VertexHelper mesh, Vector2 a, Vector2 b, float thickness)
        {
            var perpendicular = Vector2.Perpendicular((b - a).normalized) * thickness * .5f;
            var index = mesh.currentVertCount;
            mesh.AddVert(a - perpendicular, color, Vector2.zero);
            mesh.AddVert(a + perpendicular, color, Vector2.zero);
            mesh.AddVert(b + perpendicular, color, Vector2.zero);
            mesh.AddVert(b - perpendicular, color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }
}
