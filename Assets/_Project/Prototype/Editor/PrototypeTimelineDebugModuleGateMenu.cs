using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MineNow.Prototype.Editor
{
    internal static class PrototypeTimelineDebugModuleGateMenu
    {
        [MenuItem("Tools/Mine Now/Validate Shared Timeline Debug Module")]
        public static void Validate()
        {
            var canvasObject = new GameObject(
                "Timeline Debug Gate Canvas",
                typeof(RectTransform),
                typeof(Canvas));
            try
            {
                var canvas = canvasObject.GetComponent<Canvas>();
                var module = canvasObject.AddComponent<
                    PrototypeTimelineDebugModule>();
                var appliedSpeed = -1f;
                var seekCount = 0;
                module.Initialize(
                    canvas,
                    120f,
                    _ =>
                    {
                        seekCount++;
                        // Scene 1 rebuilds through Restart while seeking. The
                        // Module must restore the requested speed afterward.
                        module.SetPlaybackSpeed(1f);
                    },
                    speed => appliedSpeed = speed);

                var buttons = canvasObject
                    .GetComponentsInChildren<Button>(true);
                var requiredButtons = new[]
                {
                    "Debug Playback SLOW",
                    "Debug Playback PLAY",
                    "Debug Playback PAUSE",
                    "Debug Playback FAST"
                };
                if (requiredButtons.Any(
                        name => buttons.All(
                            button => button.gameObject.name != name)))
                {
                    throw new InvalidOperationException(
                        "Shared timeline debug Module is missing a playback control.");
                }

                Invoke(buttons, "Debug Playback PAUSE");
                if (module.PlaybackSpeed != 0f || appliedSpeed != 0f)
                {
                    throw new InvalidOperationException(
                        "Pause did not cross the playback Adapter seam.");
                }

                Invoke(buttons, "Debug Playback FAST");
                if (module.PlaybackSpeed != 2f || appliedSpeed != 2f)
                {
                    throw new InvalidOperationException(
                        "First Fast press did not select 2x playback.");
                }

                Invoke(buttons, "Debug Playback FAST");
                if (module.PlaybackSpeed != 3f || appliedSpeed != 3f)
                {
                    throw new InvalidOperationException(
                        "Second Fast press did not select 3x playback.");
                }

                var slider = canvasObject
                    .GetComponentsInChildren<Slider>(true)
                    .Single();
                slider.value = 60f;
                if (seekCount != 1 ||
                    module.PlaybackSpeed != 3f ||
                    appliedSpeed != 3f)
                {
                    throw new InvalidOperationException(
                        "Timeline seek did not preserve the requested playback speed.");
                }

                module.SetVisible(true);
                module.Toggle();
                if (module.IsVisible)
                {
                    throw new InvalidOperationException(
                        "Shared timeline debug Module did not toggle visibility.");
                }

                Debug.Log(
                    "[PrototypeTimelineDebugModule] Shared slider, playback " +
                    "controls, Adapter, and retained-speed checks passed.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(canvasObject);
            }
        }

        private static void Invoke(Button[] buttons, string name)
        {
            var button = buttons.Single(
                candidate => candidate.gameObject.name == name);
            button.onClick.Invoke();
        }
    }
}
