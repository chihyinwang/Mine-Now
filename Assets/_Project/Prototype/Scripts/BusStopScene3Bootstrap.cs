using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class BusStopScene3Bootstrap
    {
        private const string SceneName = "Scene3BusStop";
        private const string RuntimeRootName = "[PROTOTYPE] Scene 3 Bus Stop";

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

            var placeholder = GameObject.Find("Square");
            if (placeholder != null)
            {
                Object.Destroy(placeholder);
            }

            ConfigureCamera();

            var root = new GameObject(RuntimeRootName);
            CreateBackground(root.transform);
            CreateStreetFurniture(root.transform);
            var audio = root.AddComponent<BusStopScene3Audio>();
            audio.Initialize();
            root.AddComponent<BusStopScene3Controller>().Initialize(
                root.transform,
                audio);
            Debug.Log("[BusStopScene3] Runtime prototype built.");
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
            var texture = Resources.Load<Texture2D>(
                "Prototype/Art/bus-map-03-tactile-layout-v1");
            if (texture == null)
            {
                Debug.LogError(
                    "[BusStopScene3] Missing Resources/Prototype/Art/" +
                    "bus-map-03-tactile-layout-v1.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = "Scene 3 Tactile Bus Stop Map";

            var background = new GameObject("Bus Stop Map");
            background.transform.SetParent(parent, false);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = -100;
        }

        private static void CreateStreetFurniture(Transform parent)
        {
            CreateProp(
                parent,
                "Bus Info",
                "Prototype/Art/BusStopProps/bus-stop-sign-transparent-v1",
                new Vector3(-2.6f, 1.08f, 0f),
                2.02f,
                0.07f);
            CreateProp(
                parent,
                "Bus Stop Shelter",
                "Prototype/Art/BusStopProps/bus-shelter-seating-transparent-v1",
                new Vector3(0.65f, 1.05f, 0f),
                1.82f,
                0.14f);
            CreateProp(
                parent,
                "Left Planter",
                "Prototype/Art/BusStopProps/bus-planter-transparent-v1",
                new Vector3(-8.25f, 1.15f, 0f),
                1.25f,
                0.5f);
            CreateProp(
                parent,
                "Right Planter",
                "Prototype/Art/BusStopProps/bus-planter-transparent-v1",
                new Vector3(8.25f, 1.15f, 0f),
                1.25f,
                0.5f);
        }

        private static void CreateProp(
            Transform parent,
            string name,
            string resourcePath,
            Vector3 position,
            float worldHeight,
            float worldBottomY)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[BusStopScene3] Missing Resources/{resourcePath}.png");
                return;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = name;

            var prop = new GameObject(name);
            prop.transform.SetParent(parent, false);
            prop.transform.position = position;
            var nativeHeight = texture.height / 100f;
            var uniformScale = nativeHeight > 0f ? worldHeight / nativeHeight : 1f;
            prop.transform.localScale = Vector3.one * uniformScale;
            var renderer = prop.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = Scene3DepthSorting.FromBottomY(worldBottomY);
        }
    }

    /// <summary>
    /// Scene 3 uses a single painter's-order contract: the lower an object's
    /// ground-contact edge is on screen, the farther in front it renders.
    /// </summary>
    internal static class Scene3DepthSorting
    {
        private const float OrdersPerWorldUnit = 10f;

        public static int FromBottomY(float worldBottomY)
        {
            return Mathf.Clamp(
                -Mathf.RoundToInt(worldBottomY * OrdersPerWorldUnit),
                -80,
                80);
        }
    }
}
