using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class PrototypeDebugPanel : MonoBehaviour
    {
        private GameObject _panel;
        private Text _scenarioText;
        private Text _stateText;
        private PrototypeEncounterController _encounter;

        public bool IsVisible => _panel != null && _panel.activeSelf;

        public void Initialize(Canvas canvas, PrototypeEncounterController encounter)
        {
            _encounter = encounter;
            _panel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "PROTOTYPE DEBUG PANEL",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(20f, -20f),
                new Vector2(510f, 275f),
                new Color(0.04f, 0.05f, 0.07f, 0.94f));

            PrototypeUIFactory.CreateText(
                _panel.transform,
                "Title",
                "THROWAWAY PROTOTYPE DEBUG — F1",
                21,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -16f),
                new Vector2(470f, 32f),
                new Color(1f, 0.78f, 0.35f, 1f));

            _scenarioText = PrototypeUIFactory.CreateText(
                _panel.transform,
                "Scenario",
                string.Empty,
                21,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -52f),
                new Vector2(470f, 30f),
                Color.white);
            _stateText = PrototypeUIFactory.CreateText(
                _panel.transform,
                "State",
                string.Empty,
                19,
                TextAnchor.UpperLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(18f, -84f),
                new Vector2(470f, 76f),
                new Color(0.78f, 0.9f, 0.95f, 1f));

            CreateScenarioButton("STABLE", -154f, PrototypeScenario.Stable);
            CreateScenarioButton("ATTENTION", 0f, PrototypeScenario.AttentionReturns);
            CreateScenarioButton("PHONE", 154f, PrototypeScenario.PhoneHidden);

            PrototypeUIFactory.CreateButton(
                _panel.transform,
                "Restart Current Scenario",
                "RESTART CURRENT",
                new Vector2(0f, 16f),
                new Vector2(220f, 44f),
                new Color(0.28f, 0.3f, 0.34f, 1f),
                () => _encounter.Restart(_encounter.CurrentScenario));

            _panel.SetActive(false);
        }

        public void Toggle()
        {
            _panel.SetActive(!_panel.activeSelf);
            if (_panel.activeSelf)
            {
                Refresh();
            }
        }

        public void Refresh()
        {
            if (!IsVisible || _encounter == null || _encounter.Target == null)
            {
                return;
            }

            var snapshot = _encounter.Target.Snapshot;
            _scenarioText.text = $"Scenario: {_encounter.CurrentScenario}";
            _stateText.text =
                $"Phase: {_encounter.CurrentPhase}\n" +
                $"Phone exposed: {snapshot.PhoneExposed}\n" +
                $"Attention narrowed: {snapshot.AttentionNarrowed}";
        }

        private void CreateScenarioButton(string label, float x, PrototypeScenario scenario)
        {
            var button = PrototypeUIFactory.CreateButton(
                _panel.transform,
                $"{label} Scenario",
                label,
                new Vector2(x, 72f),
                new Vector2(140f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => _encounter.Restart(scenario));
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
        }
    }
}
