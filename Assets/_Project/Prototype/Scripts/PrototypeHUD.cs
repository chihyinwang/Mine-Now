using System;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype
{
    public sealed class PrototypeHUD : MonoBehaviour
    {
        private Text _instruction;
        private Text _feedback;
        private Button _sendButton;
        private Button _abortButton;
        private Button _restartButton;

        public void Initialize(Canvas canvas, Action send, Action abort, Action restart)
        {
            var statusPanel = PrototypeUIFactory.CreatePanel(
                canvas.transform,
                "Status Panel",
                new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f),
                new Vector2(0f, 30f),
                new Vector2(780f, 132f),
                new Color(0.025f, 0.06f, 0.065f, 0.92f));

            _instruction = PrototypeUIFactory.CreateText(
                statusPanel.transform,
                "Instruction",
                string.Empty,
                26,
                TextAnchor.UpperCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -16f),
                new Vector2(720f, 42f),
                new Color(0.92f, 0.96f, 0.94f, 1f));

            _sendButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Send Button",
                "SEND",
                new Vector2(0f, 14f),
                new Vector2(220f, 58f),
                new Color(0.12f, 0.48f, 0.58f, 1f),
                send);
            _abortButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Abort Button",
                "ABORT",
                new Vector2(0f, 14f),
                new Vector2(220f, 58f),
                new Color(0.52f, 0.18f, 0.18f, 1f),
                abort);
            _restartButton = PrototypeUIFactory.CreateButton(
                statusPanel.transform,
                "Restart Button",
                "RESTART",
                new Vector2(0f, 14f),
                new Vector2(220f, 58f),
                new Color(0.22f, 0.36f, 0.25f, 1f),
                restart);

            _feedback = PrototypeUIFactory.CreateText(
                canvas.transform,
                "Feedback",
                string.Empty,
                38,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 220f),
                new Vector2(920f, 80f),
                new Color(1f, 0.96f, 0.77f, 1f));

            SetPhase(AttemptPhase.Observe, string.Empty);
        }

        public void SetPhase(AttemptPhase phase, string feedback)
        {
            _sendButton.gameObject.SetActive(phase == AttemptPhase.Focus);
            _abortButton.gameObject.SetActive(phase == AttemptPhase.Approaching);
            _restartButton.gameObject.SetActive(phase == AttemptPhase.Resolved);

            _instruction.text = phase switch
            {
                AttemptPhase.Observe => "點選目標，進入 Focus Mode",
                AttemptPhase.Focus => "觀察手機與注意力，再決定是否 Send",
                AttemptPhase.Approaching => "持續監控。情況改變就 Abort。",
                AttemptPhase.Resolved => string.Empty,
                _ => string.Empty
            };
            _feedback.text = feedback;
        }
    }
}
