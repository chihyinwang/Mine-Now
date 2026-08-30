using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class BusStopTutorialMenu
    {
        private const string TutorialPath =
            "Assets/_Project/Prototype/Scenes/TutorialScene.unity";

        [MenuItem("Tools/Mine Now/Play Bus Stop Tutorial")]
        private static void PlayTutorial()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EditorSceneManager.OpenScene(TutorialPath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Mine Now/Open Bus Stop Tutorial")]
        private static void OpenTutorial()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(TutorialPath);
            }
        }

        [MenuItem("Tools/Mine Now/Validate Bus Stop Tutorial Route")]
        public static void ValidateRoute()
        {
            if (!BusStopTutorialController.ValidateTutorialRules(out var failure))
            {
                throw new InvalidOperationException(
                    $"Tutorial route policy failed: {failure}");
            }

            Debug.Log(
                "[BusStopTutorial] North-east-north thief route validation passed.");
        }
    }
}
