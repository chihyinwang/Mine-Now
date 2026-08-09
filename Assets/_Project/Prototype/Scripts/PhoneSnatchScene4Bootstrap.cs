using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class PhoneSnatchScene4Bootstrap
    {
        private const string SceneName = "Scene4PhoneSnatch";
        private const string RuntimeRootName = "[PROTOTYPE] Scene 4 Phone Snatch";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoadHandler()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            BuildScene(scene);
        }

        private static void BuildScene(Scene scene)
        {
            if (scene.name != SceneName ||
                GameObject.Find(RuntimeRootName) != null)
            {
                return;
            }

            ConfigureCamera();

            var root = new GameObject(RuntimeRootName);
            CreateBackground(root.transform);
            var audio = root.AddComponent<PhoneSnatchScene4Audio>();
            audio.Initialize();
            root.AddComponent<PhoneSnatchScene4Controller>().Initialize(
                root.transform,
                audio);
            Debug.Log("[PhoneSnatchScene4] Runtime prototype built.");
        }

        private static void ConfigureCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 4.705f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.045f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
        }

        private static void CreateBackground(Transform parent)
        {
            var texture =
                Resources.Load<Texture2D>("Prototype/Art/scene4-two-sided-street");
            if (texture == null)
            {
                Debug.LogError(
                    "[PhoneSnatchScene4] Missing " +
                    "Resources/Prototype/Art/scene4-two-sided-street.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = "Scene 4 Two-Sided Street Map";

            var background = new GameObject("Two-Sided Street Map");
            background.transform.SetParent(parent, false);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = -100;
        }
    }
}
