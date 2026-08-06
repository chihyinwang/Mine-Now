using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class SupermarketScene1Bootstrap
    {
        public const string LeftExitSlidingGateName =
            "Left Exit Sliding Gate";
        public const string RightEntranceSlidingGateName =
            "Right Entrance Sliding Gate";
        public const string RightEntranceElectricGateName =
            "Right Entrance Electric Gate";

        public const string SceneName = "Scene1Supermarket";
        private const string RuntimeRootName = "[PROTOTYPE] Scene 1 Supermarket";
        private const float ReferenceLayoutWidth = 3344f;
        private const float ReferenceLayoutHeight = 1888f;
        private const float MapWorldWidth = 16.72f;
        private const float MapWorldHeight = 9.44f;
        private const float WorldUnitsPerReferencePixel =
            MapWorldWidth / ReferenceLayoutWidth;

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
                UnityEngine.Object.Destroy(placeholder);
            }

            ConfigureCamera();

            var root = new GameObject(RuntimeRootName);
            CreateBackground(root.transform);
            CreateCheckoutLayout(root.transform);
            CreateAnimatedGates(root.transform);
            var audio = root.AddComponent<SupermarketScene1Audio>();
            audio.Initialize();
            root.AddComponent<SupermarketScene1Controller>().Initialize(
                root.transform,
                audio);
            Debug.Log("[SupermarketScene1] Runtime prototype built.");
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
            camera.orthographicSize = 4.7f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.backgroundColor = new Color(0.025f, 0.035f, 0.045f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
        }

        private static void CreateBackground(Transform parent)
        {
            var texture = Resources.Load<Texture2D>("Prototype/Art/supermarket-scene-01");
            if (texture == null)
            {
                Debug.LogError(
                    "[SupermarketScene1] Missing " +
                    "Resources/Prototype/Art/supermarket-scene-01.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = "Scene 1 Supermarket Map";

            var background = new GameObject("Supermarket Map");
            background.transform.SetParent(parent, false);
            background.transform.localScale = new Vector3(
                MapWorldWidth / sprite.bounds.size.x,
                MapWorldHeight / sprite.bounds.size.y,
                1f);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = -100;
        }

        private static void CreateCheckoutLayout(Transform parent)
        {
            CreateLayoutSprite(
                parent,
                "Queue Barrier",
                "Prototype/Art/queue-barrier",
                new Rect(134f, 1276f, 1590f, 540f),
                -90);
            CreateLayoutSprite(
                parent,
                "Self Checkout 2",
                "Prototype/Art/supermarket-self-service-checkout-v2",
                new Rect(560f, 1338f, 188f, 264f),
                -89);
            CreateLayoutSprite(
                parent,
                "Self Checkout 1",
                "Prototype/Art/supermarket-self-service-checkout-v2",
                new Rect(1113f, 1338f, 188f, 264f),
                -89);
        }

        private static void CreateAnimatedGates(Transform parent)
        {
            var slidingFrames = LoadAnimationFrames(
                "Prototype/Art/Scene1Gate/Loop");
            if (slidingFrames.Length > 0)
            {
                // Both 160 px sliding-door canvases are 480 reference pixels.
                // Moving their canvases down by 32 reference pixels puts the
                // foreground sill against the bottom map edge.
                CreateAnimatedGate(
                    parent,
                    LeftExitSlidingGateName,
                    slidingFrames,
                    new Rect(315f, 1462f, 480f, 480f),
                    12f,
                    10,
                    0.4f,
                    42);
                CreateAnimatedGate(
                    parent,
                    RightEntranceSlidingGateName,
                    slidingFrames,
                    new Rect(2425f, 1462f, 480f, 480f),
                    12f,
                    10,
                    0.4f,
                    42);
            }

            var electricFrames = LoadAnimationFrames(
                "Prototype/Art/Scene1ElectricGate/Loop");
            if (electricFrames.Length > 0)
            {
                // The electric-gate foreground in the complete layout spans
                // x=2507..2825 and y=1365..1666. This non-square reference
                // rectangle maps the runtime frame to that exact footprint.
                CreateAnimatedGate(
                    parent,
                    RightEntranceElectricGateName,
                    electricFrames,
                    new Rect(2488f, 1347f, 374f, 365f),
                    10f,
                    12,
                    1f,
                    43);
            }
        }

        private static Sprite[] LoadAnimationFrames(string resourcePath)
        {
            var textures = Resources.LoadAll<Texture2D>(resourcePath);
            if (textures == null || textures.Length == 0)
            {
                Debug.LogError(
                    "[SupermarketScene1] Missing animated gate frames at " +
                    $"Resources/{resourcePath}");
                return Array.Empty<Sprite>();
            }

            Array.Sort(
                textures,
                (left, right) => string.CompareOrdinal(left.name, right.name));
            var frames = new Sprite[textures.Length];
            for (var index = 0; index < textures.Length; index++)
            {
                var texture = textures[index];
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                frames[index] = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
                frames[index].name = texture.name;
            }

            return frames;
        }

        private static void CreateAnimatedGate(
            Transform parent,
            string objectName,
            Sprite[] frames,
            Rect referenceRect,
            float framesPerSecond,
            int openFrameIndex,
            float opacity,
            int sortingOrder)
        {
            var referenceCentre = referenceRect.center;
            var worldPosition = new Vector3(
                (referenceCentre.x - ReferenceLayoutWidth * 0.5f) *
                WorldUnitsPerReferencePixel,
                (ReferenceLayoutHeight * 0.5f - referenceCentre.y) *
                WorldUnitsPerReferencePixel,
                0f);
            var targetWorldSize = new Vector2(
                referenceRect.width * WorldUnitsPerReferencePixel,
                referenceRect.height * WorldUnitsPerReferencePixel);

            var gateObject = new GameObject(objectName);
            gateObject.transform.SetParent(parent, false);
            gateObject.transform.localPosition = worldPosition;
            gateObject.transform.localScale = new Vector3(
                targetWorldSize.x / frames[0].bounds.size.x,
                targetWorldSize.y / frames[0].bounds.size.y,
                1f);

            var renderer = gateObject.AddComponent<SpriteRenderer>();
            renderer.sprite = frames[0];
            renderer.color = new Color(1f, 1f, 1f, opacity);
            renderer.sortingOrder = sortingOrder;

            var gate = gateObject.AddComponent<Scene1GateAnimation>();
            gate.Initialize(
                renderer,
                frames,
                framesPerSecond,
                openFrameIndex);
        }

        private static void CreateLayoutSprite(
            Transform parent,
            string objectName,
            string resourcePath,
            Rect referenceRect,
            int sortingOrder)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError(
                    $"[SupermarketScene1] Missing Resources/{resourcePath}.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = objectName;

            var referenceCentre = referenceRect.center;
            var worldPosition = new Vector3(
                (referenceCentre.x - ReferenceLayoutWidth * 0.5f) *
                WorldUnitsPerReferencePixel,
                (ReferenceLayoutHeight * 0.5f - referenceCentre.y) *
                WorldUnitsPerReferencePixel,
                0f);
            var targetWorldSize = new Vector2(
                referenceRect.width * WorldUnitsPerReferencePixel,
                referenceRect.height * WorldUnitsPerReferencePixel);

            var prop = new GameObject(objectName);
            prop.transform.SetParent(parent, false);
            prop.transform.localPosition = worldPosition;
            prop.transform.localScale = new Vector3(
                targetWorldSize.x / sprite.bounds.size.x,
                targetWorldSize.y / sprite.bounds.size.y,
                1f);

            var renderer = prop.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
        }
    }

    public sealed class Scene1GateAnimation : MonoBehaviour
    {
        private enum GateState
        {
            Closed,
            Opening,
            Open,
            Closing
        }

        private SpriteRenderer _renderer;
        private Sprite[] _frames = Array.Empty<Sprite>();
        private float _framesPerSecond = 12f;
        private int _openFrameIndex;
        private int _frameIndex;
        private float _frameAccumulator;
        private float _holdRemaining;
        private GateState _state = GateState.Closed;

        public float OpeningDuration =>
            (_openFrameIndex + 1) / Mathf.Max(1f, _framesPerSecond);

        public void Initialize(
            SpriteRenderer renderer,
            Sprite[] frames,
            float framesPerSecond,
            int openFrameIndex)
        {
            _renderer = renderer;
            _frames = frames ?? Array.Empty<Sprite>();
            _framesPerSecond = Mathf.Max(1f, framesPerSecond);
            _openFrameIndex = Mathf.Clamp(
                openFrameIndex,
                0,
                Mathf.Max(0, _frames.Length - 1));
            ForceClosed();
        }

        public void RequestPass(float openHoldSeconds)
        {
            if (_renderer == null || _frames.Length == 0)
            {
                return;
            }

            _holdRemaining = Mathf.Max(
                _holdRemaining,
                Mathf.Max(0f, openHoldSeconds));
            if (_state == GateState.Open || _state == GateState.Opening)
            {
                return;
            }

            if (_state == GateState.Closing)
            {
                _frameIndex = Mathf.Clamp(
                    _frames.Length - 1 - _frameIndex,
                    0,
                    _openFrameIndex);
            }

            _state = GateState.Opening;
            _frameAccumulator = 0f;
            SetFrame(_frameIndex);
        }

        public void Tick(float deltaTime)
        {
            if (_renderer == null ||
                _frames.Length == 0 ||
                deltaTime <= 0f ||
                _state == GateState.Closed)
            {
                return;
            }

            if (_state == GateState.Open)
            {
                _holdRemaining -= deltaTime;
                if (_holdRemaining <= 0f)
                {
                    _holdRemaining = 0f;
                    _state = GateState.Closing;
                    _frameIndex = Mathf.Min(
                        _openFrameIndex + 1,
                        _frames.Length - 1);
                    SetFrame(_frameIndex);
                }
                return;
            }

            _frameAccumulator += deltaTime;
            var frameDuration = 1f / _framesPerSecond;
            while (_frameAccumulator >= frameDuration)
            {
                _frameAccumulator -= frameDuration;
                if (_state == GateState.Opening)
                {
                    if (_frameIndex < _openFrameIndex)
                    {
                        SetFrame(++_frameIndex);
                    }

                    if (_frameIndex >= _openFrameIndex)
                    {
                        _state = GateState.Open;
                        _frameAccumulator = 0f;
                        break;
                    }
                }
                else if (_state == GateState.Closing)
                {
                    if (_frameIndex < _frames.Length - 1)
                    {
                        SetFrame(++_frameIndex);
                    }
                    else
                    {
                        ForceClosed();
                        break;
                    }
                }
            }
        }

        public void ForceClosed()
        {
            _state = GateState.Closed;
            _frameIndex = 0;
            _frameAccumulator = 0f;
            _holdRemaining = 0f;
            SetFrame(0);
        }

        private void SetFrame(int index)
        {
            if (_renderer == null || _frames.Length == 0)
            {
                return;
            }

            _frameIndex = Mathf.Clamp(index, 0, _frames.Length - 1);
            _renderer.sprite = _frames[_frameIndex];
        }
    }
}
