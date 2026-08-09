using UnityEditor;
using UnityEditor.SceneManagement;

namespace MineNow.Prototype.Editor
{
    public static class MineNowMainMenuEditor
    {
        private const string MainMenuPath =
            "Assets/_Project/Prototype/Scenes/MainMenu.unity";

        [MenuItem("Tools/Mine Now/Play Full Game", priority = 1)]
        private static void PlayFullGame()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EditorSceneManager.OpenScene(MainMenuPath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Mine Now/Open Main Menu", priority = 2)]
        private static void OpenMainMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(MainMenuPath);
            }
        }
    }
}
