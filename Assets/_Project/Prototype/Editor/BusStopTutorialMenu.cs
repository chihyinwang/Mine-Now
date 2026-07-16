using UnityEditor;
using UnityEditor.SceneManagement;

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
    }
}
