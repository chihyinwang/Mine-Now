using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class BusStopScene3Bootstrap
    {
        private const string SceneName = "Scene3BusStop";
        private const string RuntimeRootName = "[PROTOTYPE] Scene 3 Bus Stop";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BuildScene()
        {
            if (SceneManager.GetActiveScene().name != SceneName ||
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
            root.AddComponent<BusStopScene3Controller>().Initialize(root.transform);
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
            var texture = Resources.Load<Texture2D>("Prototype/Art/bus-map-02");
            if (texture == null)
            {
                Debug.LogError(
                    "[BusStopScene3] Missing Resources/Prototype/Art/bus-map-02.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = "Scene 3 Bus Stop Map";

            var background = new GameObject("Bus Stop Map");
            background.transform.SetParent(parent, false);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = -100;
        }
    }
}
