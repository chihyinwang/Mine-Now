using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class PhoneSnatchScene4Menu
    {
        private const string ScenePath =
            "Assets/_Project/Prototype/Scenes/Scene4PhoneSnatch.unity";

        [MenuItem("Tools/Mine Now/Play Scene 4 Phone Snatch")]
        private static void PlayScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EnsureSceneAsset();
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Mine Now/Open Scene 4 Phone Snatch")]
        private static void OpenScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EnsureSceneAsset();
                EditorSceneManager.OpenScene(ScenePath);
            }
        }

        public static void CreateSceneAssetBatch()
        {
            EnsureSceneAsset();
            Debug.Log("[PhoneSnatchScene4] Scene asset and Build Settings entry ready.");
        }

        private static void EnsureSceneAsset()
        {
            if (!System.IO.File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.All(scene => scene.path != ScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
