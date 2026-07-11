using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class PrototypeBootstrap
    {
        private const string PrototypeSceneName = "CoreLoopPrototype";

        private static readonly Vector3 TargetPosition = new(2.15f, -0.55f, 0f);
        private static readonly Vector3 FriendPosition = new(3.45f, -0.48f, 0f);
        private static readonly Vector3 ThiefPosition = new(-1.25f, -2.85f, 0f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BuildPrototype()
        {
            if (SceneManager.GetActiveScene().name != PrototypeSceneName)
            {
                return;
            }

            if (GameObject.Find("[PROTOTYPE] Core Loop") != null)
            {
                return;
            }

            var placeholder = GameObject.Find("Square");
            if (placeholder != null)
            {
                Object.Destroy(placeholder);
            }

            ConfigureCamera();

            var root = new GameObject("[PROTOTYPE] Core Loop");
            CreateBackground(root.transform);

            var targetObject = new GameObject("Target — Tote Phone");
            targetObject.transform.SetParent(root.transform, false);
            targetObject.transform.position = TargetPosition;
            var target = targetObject.AddComponent<TargetRiskController>();
            target.Initialize(
                LoadSprite("Prototype/Art/target_tote_visible", 80f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/target_tote_empty", 80f, new Vector2(0.5f, 0f)));

            var friendObject = new GameObject("Attention Source — Friend");
            friendObject.transform.SetParent(root.transform, false);
            friendObject.transform.position = FriendPosition;
            var friendRenderer = friendObject.AddComponent<SpriteRenderer>();
            friendRenderer.sprite = LoadSprite("Prototype/Art/friend", 80f, new Vector2(0.5f, 0f));
            friendRenderer.sortingOrder = 29;

            var thiefObject = new GameObject("Thief");
            thiefObject.transform.SetParent(root.transform, false);
            var thief = thiefObject.AddComponent<ThiefController>();
            thief.Initialize(
                LoadSprite("Prototype/Art/thief_idle", 200f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/thief_reach", 200f, new Vector2(0.5f, 0f)),
                ThiefPosition);

            var encounter = root.AddComponent<PrototypeEncounterController>();
            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root.transform, false);

            var hud = canvas.gameObject.AddComponent<PrototypeHUD>();
            hud.Initialize(canvas, encounter.Send, encounter.Abort, encounter.RestartCurrentScenario);

            var debugPanel = canvas.gameObject.AddComponent<PrototypeDebugPanel>();
            debugPanel.Initialize(canvas, encounter);

            encounter.Initialize(
                target,
                thief,
                friendObject.transform,
                friendRenderer,
                hud,
                debugPanel,
                ThiefPosition);

            Debug.Log(
                "[Mine Now Prototype] Ready. Click the target to Focus. Press F1 for scenario controls.");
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
            camera.backgroundColor = new Color(0.055f, 0.065f, 0.07f, 1f);
        }

        private static void CreateBackground(Transform parent)
        {
            var backgroundObject = new GameObject("Background — Riverside Underground");
            backgroundObject.transform.SetParent(parent, false);
            var renderer = backgroundObject.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite("Prototype/Art/background", 100f, new Vector2(0.5f, 0.5f));
            renderer.sortingOrder = -100;
        }

        private static Sprite LoadSprite(string resourcePath, float pixelsPerUnit, Vector2 pivot)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[Mine Now Prototype] Missing texture at Resources/{resourcePath}");
                return null;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                pivot,
                pixelsPerUnit);
            sprite.name = resourcePath[(resourcePath.LastIndexOf('/') + 1)..];
            return sprite;
        }
    }
}
