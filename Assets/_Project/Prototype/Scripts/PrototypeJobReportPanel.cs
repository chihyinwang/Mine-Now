using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    internal sealed class PrototypeJobReportCardDefinition
    {
        public string Identity = string.Empty;
        public string Title = string.Empty;
        public InterventionOpportunityStatus Status;
        public string Explanation = string.Empty;
    }

    internal sealed class PrototypeJobReportPanel : MonoBehaviour
    {
        private sealed class CardView
        {
            public Image Background;
            public Text Identity;
            public Text Title;
            public Text Status;
            public Text Heading;
            public Text Explanation;
        }

        private static readonly Color SecuredPanelColor =
            new(0.055f, 0.19f, 0.16f, 0.98f);
        private static readonly Color MissedPanelColor =
            new(0.13f, 0.14f, 0.145f, 0.98f);
        private static readonly Color SecuredColor =
            new(0.38f, 1f, 0.64f, 1f);
        private static readonly Color MissedColor =
            new(0.76f, 0.78f, 0.8f, 1f);

        private readonly CardView[] _cards = new CardView[3];
        private GameObject _panel;
        private Text _title;
        private Text _progress;
        private Text _contactReaction;

        public void Initialize(
            Canvas canvas,
            string objectPrefix,
            Action retryLevel,
            Action nextJob)
        {
            _panel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                $"{objectPrefix} Job Report",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(1920f, 1080f),
                new Color(0.01f, 0.025f, 0.03f, 0.985f));
            var panelRect = _panel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = Vector2.zero;

            _title = PrototypeUIFactory.CreateText(
                _panel.transform,
                $"{objectPrefix} Job Report Title",
                "JOB REPORT",
                52,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -36f),
                new Vector2(1040f, 72f),
                new Color(1f, 0.7f, 0.22f, 1f));

            _progress = PrototypeUIFactory.CreateText(
                _panel.transform,
                $"{objectPrefix} Job Report Progress",
                string.Empty,
                27,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -105f),
                new Vector2(900f, 44f),
                Color.white);

            _contactReaction = PrototypeUIFactory.CreateText(
                _panel.transform,
                $"{objectPrefix} Job Report Contact",
                string.Empty,
                24,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -158f),
                new Vector2(1420f, 46f),
                new Color(0.78f, 0.96f, 0.9f, 1f));

            for (var index = 0; index < _cards.Length; index++)
            {
                _cards[index] = CreateCard(
                    _panel.transform,
                    objectPrefix,
                    index,
                    (index - 1) * 560f);
            }

            PrototypeUIFactory.CreateButton(
                _panel.transform,
                $"{objectPrefix} Retry Level Button",
                "RETRY LEVEL",
                new Vector2(-175f, 42f),
                new Vector2(300f, 68f),
                new Color(0.34f, 0.37f, 0.4f, 1f),
                retryLevel);

            PrototypeUIFactory.CreateButton(
                _panel.transform,
                $"{objectPrefix} Next Job Button",
                "NEXT JOB",
                new Vector2(175f, 42f),
                new Vector2(300f, 68f),
                new Color(0.16f, 0.54f, 0.35f, 1f),
                nextJob);

            Hide();
        }

        public void Show(
            string sceneTitle,
            string reaction,
            int securedCount,
            IReadOnlyList<PrototypeJobReportCardDefinition> cards)
        {
            if (cards == null || cards.Count != _cards.Length)
            {
                throw new ArgumentException(
                    "A Job Report requires exactly three authored opportunity cards.",
                    nameof(cards));
            }

            _title.text = $"JOB REPORT  •  {sceneTitle}";
            _progress.text = $"PHONES SECURED  {Mathf.Clamp(securedCount, 0, 3)} / 3";
            _contactReaction.text = reaction ?? string.Empty;

            for (var index = 0; index < _cards.Length; index++)
            {
                ApplyCard(_cards[index], cards[index]);
            }

            _panel.SetActive(true);
        }

        public void Hide()
        {
            if (_panel != null)
            {
                _panel.SetActive(false);
            }
        }

        private static CardView CreateCard(
            Transform parent,
            string objectPrefix,
            int index,
            float x)
        {
            var cardObject = PrototypeUIFactory.CreatePanel(
                parent,
                $"{objectPrefix} Job Report Card {index + 1}",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(x, -30f),
                new Vector2(510f, 520f),
                MissedPanelColor);

            var view = new CardView
            {
                Background = cardObject.GetComponent<Image>()
            };
            view.Identity = PrototypeUIFactory.CreateText(
                cardObject.transform,
                "Identity",
                string.Empty,
                20,
                TextAnchor.MiddleLeft,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 214f),
                new Vector2(438f, 34f),
                MissedColor);
            view.Title = PrototypeUIFactory.CreateText(
                cardObject.transform,
                "Title",
                string.Empty,
                31,
                TextAnchor.MiddleLeft,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 150f),
                new Vector2(438f, 76f),
                Color.white);
            view.Status = PrototypeUIFactory.CreateText(
                cardObject.transform,
                "Status",
                string.Empty,
                29,
                TextAnchor.MiddleLeft,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 82f),
                new Vector2(438f, 44f),
                MissedColor);
            view.Heading = PrototypeUIFactory.CreateText(
                cardObject.transform,
                "Heading",
                string.Empty,
                19,
                TextAnchor.MiddleLeft,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 28f),
                new Vector2(438f, 38f),
                MissedColor);
            view.Explanation = PrototypeUIFactory.CreateText(
                cardObject.transform,
                "Explanation",
                string.Empty,
                23,
                TextAnchor.UpperLeft,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -92f),
                new Vector2(438f, 188f),
                Color.white);
            return view;
        }

        private static void ApplyCard(
            CardView view,
            PrototypeJobReportCardDefinition definition)
        {
            var secured = definition.Status ==
                          InterventionOpportunityStatus.Secured;
            var accent = secured ? SecuredColor : MissedColor;
            view.Background.color = secured
                ? SecuredPanelColor
                : MissedPanelColor;
            view.Identity.text = definition.Identity ?? string.Empty;
            view.Identity.color = accent;
            view.Title.text = definition.Title ?? string.Empty;
            view.Status.text = secured ? "SECURED" : "MISSED";
            view.Status.color = accent;
            view.Heading.text = secured
                ? "HOW YOU STOLE IT"
                : "HOW IT COULD HAVE HAPPENED";
            view.Heading.color = accent;
            view.Explanation.text = definition.Explanation ?? string.Empty;
            view.Explanation.color = secured
                ? Color.white
                : new Color(0.88f, 0.89f, 0.9f, 1f);
        }
    }
}
