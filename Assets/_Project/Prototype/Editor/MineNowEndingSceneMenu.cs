using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class MineNowEndingSceneMenu
    {
        private const string ScenePath =
            "Assets/_Project/Prototype/Scenes/EndingScene.unity";
        private const string Scene4Path =
            "Assets/_Project/Prototype/Scenes/Scene4PhoneSnatch.unity";

        [MenuItem("Tools/Mine Now/Play Ending Scene")]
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

        [MenuItem("Tools/Mine Now/Open Ending Scene")]
        private static void OpenScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EnsureSceneAsset();
            EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Tools/Mine Now/Create Ending Scene Asset")]
        public static void CreateSceneAsset()
        {
            EnsureSceneAsset();
            Debug.Log(
                "[MINE NOW Ending] Scene asset and Build Settings entry ready.");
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
            var existingIndex = scenes.FindIndex(scene =>
                scene.path == ScenePath);
            if (existingIndex >= 0)
            {
                scenes[existingIndex] = new EditorBuildSettingsScene(
                    ScenePath,
                    true);
            }
            else
            {
                var scene4Index = scenes.FindIndex(scene =>
                    scene.path == Scene4Path);
                var insertionIndex = scene4Index >= 0
                    ? scene4Index + 1
                    : scenes.FindIndex(scene => !scene.enabled);
                if (insertionIndex < 0)
                {
                    insertionIndex = scenes.Count;
                }

                scenes.Insert(
                    insertionIndex,
                    new EditorBuildSettingsScene(ScenePath, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
