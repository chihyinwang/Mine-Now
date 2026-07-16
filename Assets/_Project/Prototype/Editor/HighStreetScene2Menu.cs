using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class HighStreetScene2Menu
    {
        private const string ScenePath =
            "Assets/_Project/Prototype/Scenes/Scene2HighStreet.unity";

        [MenuItem("Tools/Mine Now/Play Scene 2 High Street")]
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

        [MenuItem("Tools/Mine Now/Open Scene 2 High Street")]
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
            Debug.Log("[HighStreetScene2] Scene asset and Build Settings entry ready.");
        }

        private static void EnsureSceneAsset()
        {
            if (!System.IO.File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single);
                var cameraObject = new GameObject(
                    "Main Camera",
                    typeof(Camera),
                    typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                cameraObject.transform.position = new Vector3(0f, 0f, -10f);
                var camera = cameraObject.GetComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 4.705f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.025f, 0.035f, 0.045f, 1f);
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
