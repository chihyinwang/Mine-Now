using UnityEditor;
using UnityEditor.SceneManagement;

namespace MineNow.Prototype.Editor
{
    public static class SupermarketScene1Menu
    {
        private const string ScenePath =
            "Assets/_Project/Prototype/Scenes/Scene1Supermarket.unity";

        [MenuItem("Tools/Mine Now/Play Scene 1 Supermarket")]
        private static void PlayScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Mine Now/Open Scene 1 Supermarket")]
        private static void OpenScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(ScenePath);
            }
        }
    }
}
