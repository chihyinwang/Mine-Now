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
        private PrototypeTutorialController _tutorial;

        public bool IsVisible => _panel != null && _panel.activeSelf;

        public void Initialize(
            Canvas canvas,
            PrototypeEncounterController encounter,
            PrototypeTutorialController tutorial)
        {
            _encounter = encounter;
            _tutorial = tutorial;
            _panel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "PROTOTYPE DEBUG PANEL",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(20f, -20f),
                new Vector2(620f, 340f),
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
                new Vector2(580f, 32f),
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
                new Vector2(580f, 30f),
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
                new Vector2(580f, 132f),
                new Color(0.78f, 0.9f, 0.95f, 1f));

            CreateScenarioButton("STABLE", -190f, PrototypeScenario.Stable);
            CreateScenarioButton("ATTENTION", 0f, PrototypeScenario.AttentionReturns);
            CreateScenarioButton("PHONE", 190f, PrototypeScenario.PhoneHidden);

            CreateBottomButton(
                "Tutorial",
                "TUTORIAL",
                -110f,
                new Color(0.48f, 0.26f, 0.12f, 1f),
                _tutorial.StartTutorial);
            CreateBottomButton(
                "Restart Current",
                "RESTART",
                110f,
                new Color(0.28f, 0.3f, 0.34f, 1f),
                _tutorial.RestartCurrent);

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
            if (!IsVisible || _encounter == null)
            {
                return;
            }

            _scenarioText.text = _tutorial != null && _tutorial.IsActive
                ? $"Tutorial: {_tutorial.BeatLabel}"
                : $"Scenario: {_encounter.CurrentScenario}";
            var activeTarget = _encounter.ActiveTarget;
            if (activeTarget == null)
            {
                _stateText.text =
                    $"Phase: {_encounter.CurrentPhase}\n" +
                    "Target: none";
                return;
            }

            var snapshot = activeTarget.Snapshot;
            _stateText.text =
                $"Phase: {_encounter.CurrentPhase}\n" +
                $"Target: {activeTarget.name}\n" +
                $"Phone exposed: {snapshot.PhoneExposed}\n" +
                $"Awareness fully 360°: {activeTarget.IsFullyAlert}\n" +
                $"Awareness expansion: {_encounter.AwarenessProgress:P0}  " +
                $"Steal: {_encounter.StealProgress:P0}";
        }

        private void CreateScenarioButton(string label, float x, PrototypeScenario scenario)
        {
            var button = PrototypeUIFactory.CreateButton(
                _panel.transform,
                $"{label} Scenario",
                label,
                new Vector2(x, 76f),
                new Vector2(170f, 44f),
                new Color(0.12f, 0.38f, 0.46f, 1f),
                () => _tutorial.PlayScenario(scenario));
            AnchorToBottom(button);
        }

        private void CreateBottomButton(
            string name,
            string label,
            float x,
            Color color,
            System.Action callback)
        {
            var button = PrototypeUIFactory.CreateButton(
                _panel.transform,
                name,
                label,
                new Vector2(x, 20f),
                new Vector2(200f, 44f),
                color,
                callback);
            AnchorToBottom(button);
        }

        private static void AnchorToBottom(Button button)
        {
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
        }
    }
}
