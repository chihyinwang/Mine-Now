using UnityEditor;
using UnityEditor.SceneManagement;

namespace MineNow.LowFiFlowPrototype.Editor
{
    internal static class LowFiFlowPrototypeMenu
    {
        private const string TutorialPath =
            "Assets/_Project/LowFiFlowPrototype/Scenes/LowFiFlow_Tutorial.unity";

        [MenuItem("Tools/Mine Now/Play Low-Fi Flow Prototype")]
        private static void PlayPrototype()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                UnityEngine.Debug.LogWarning("Exit Play Mode before starting the low-fi flow prototype.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EditorSceneManager.OpenScene(TutorialPath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Mine Now/Open Low-Fi Flow Tutorial")]
        private static void OpenTutorial()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(TutorialPath);
            }
        }
    }
}
