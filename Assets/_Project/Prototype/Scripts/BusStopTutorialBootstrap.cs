using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class BusStopTutorialBootstrap
    {
        private const string TutorialSceneName = "TutorialScene";
        private const string RuntimeRootName = "[PROTOTYPE] Bus Stop Tutorial";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoadHandler()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            BuildTutorial(scene);
        }

        private static void BuildTutorial(Scene scene)
        {
            if (scene.name != TutorialSceneName ||
                GameObject.Find(RuntimeRootName) != null)
            {
                return;
            }

            var placeholder = GameObject.Find("Square");
            if (placeholder != null)
            {
                Object.Destroy(placeholder);
            }

            ConfigureCamera();

            var root = new GameObject(RuntimeRootName);
            CreateBackground(root.transform);
            var audio = root.AddComponent<BusStopTutorialAudio>();
            audio.Initialize();
            root.AddComponent<BusStopTutorialController>().Initialize(
                root.transform,
                audio);
            Debug.Log("[BusStopTutorial] TutorialScene runtime prototype built.");
        }

        private static void ConfigureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 4.705f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.045f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            if (camera.GetComponent<AudioListener>() == null)
            {
                camera.gameObject.AddComponent<AudioListener>();
            }
        }

        private static void CreateBackground(Transform parent)
        {
            var texture = Resources.Load<Texture2D>("Prototype/Art/bus-map-02");
            if (texture == null)
            {
                Debug.LogError("[BusStopTutorial] Missing Resources/Prototype/Art/bus-map-02.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = "Bus Stop Tutorial Map";

            var background = new GameObject("Bus Stop Map");
            background.transform.SetParent(parent, false);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = -100;
        }
    }
}
