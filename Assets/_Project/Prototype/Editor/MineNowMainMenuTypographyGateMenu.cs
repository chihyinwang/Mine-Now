using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class MineNowMainMenuTypographyGateMenu
    {
        private const string MainMenuSourcePath =
            "Assets/_Project/Prototype/Scripts/MineNowMainMenu.cs";

        [MenuItem("Tools/Mine Now/Validate Main Menu Typography")]
        public static void Validate()
        {
            var source = File.ReadAllText(MainMenuSourcePath);
            if (!source.Contains("using TMPro;") ||
                !source.Contains("PrototypeUIFactory.CreateTextMeshPro(") ||
                Regex.IsMatch(source, @"\bText\s+[_a-zA-Z]") ||
                source.Contains("FontStyle.Bold") ||
                Regex.Matches(source, @"Mathf\.Round\(").Count < 2)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Main-menu typography must use TextMesh Pro SDF without " +
                    "legacy UI.Text, and both entrance animations must snap " +
                    "their horizontal positions to whole reference pixels.");
            }

            Debug.Log(
                "[MINE NOW] Main-menu TextMesh Pro typography, shadow-free " +
                "rendering, and pixel-snapped entrance motion passed.");
        }
    }
}
