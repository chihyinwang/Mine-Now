using System.Collections.Generic;
using MineNow.Navigation;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.NpcWander
{
    public static class NpcWanderBusMapBootstrap
    {
        private const string SceneName = "NpcWanderBusMap";
        private const float CharacterPixelsPerUnit = 80f;
        private const float MapPixelsPerUnit = 100f;

        private static readonly Rect WalkBounds = new(-5.15f, -4.25f, 12.9f, 6.6f);
        private static readonly NoGoMap MapNoGoZones = new(
            // Bus shelter, building frontage, planter and bench. Bounds include
            // a small character-width margin so feet never cross the artwork.
            new NoGoZone(
                "BUS SHELTER",
                new Rect(-5.6f, -2.65f, 2.55f, 5.05f)),
            new NoGoZone(
                "BUILDING FRONTAGE",
                new Rect(1f, 2.45f, 7.5f, 2.3f)),
            new NoGoZone(
                "PLANTER",
                new Rect(5f, -0.35f, 2.1f, 2.25f)),
            new NoGoZone(
                "BENCH",
                new Rect(1.5f, -3.75f, 2.8f, 1.55f)));

        private static readonly Dictionary<string, Sprite> SpriteCache = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BuildScene()
        {
            if (SceneManager.GetActiveScene().name != SceneName ||
                GameObject.Find("[NPC WANDER] Bus Map") != null)
            {
                return;
            }

            var root = new GameObject("[NPC WANDER] Bus Map");
            CreateCamera(root.transform);
            CreateBackground(root.transform);
            CreateNpcPopulation(root.transform);
            Debug.Log("[Mine Now] NPC Wander Bus Map ready with 11 roaming characters.");
        }

        private static void CreateCamera(Transform parent)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(parent, false);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.705f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.05f, 0.06f, 1f);
            cameraObject.AddComponent<AudioListener>();
        }

        private static void CreateBackground(Transform parent)
        {
            var texture = Resources.Load<Texture2D>("NpcWander/bus-map-01");
            if (texture == null)
            {
                Debug.LogError("[Mine Now] Missing Resources/NpcWander/bus-map-01.png");
                return;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                MapPixelsPerUnit);
            sprite.name = "bus-map-01";

            var background = new GameObject("Bus Map Background");
            background.transform.SetParent(parent, false);
            var renderer = background.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = -1000;
        }

        private static void CreateNpcPopulation(Transform parent)
        {
            Spawn(
                parent,
                "NPC 01 — Purple Coat",
                new Vector3(-2.6f, 2f, 0f),
                0.46f,
                101,
                new WanderAnimationSet(
                    default,
                    default,
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_01_purple_coat_idle_right",
                        "Prototype/Art/ambient_pedestrian_01_purple_coat_walk_right"),
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_01_purple_coat_idle_left",
                        "Prototype/Art/ambient_pedestrian_01_purple_coat_walk_left")));

            Spawn(
                parent,
                "NPC 02 — Blue Puffer",
                new Vector3(-0.8f, 1.8f, 0f),
                0.42f,
                202,
                new WanderAnimationSet(
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_02_blue_puffer_idle_back",
                        "Prototype/Art/ambient_pedestrian_02_blue_puffer_walk_back"),
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_02_blue_puffer_idle_front",
                        "Prototype/Art/ambient_pedestrian_02_blue_puffer_walk_front"),
                    default,
                    default));

            Spawn(
                parent,
                "NPC 03 — Business Coat",
                new Vector3(0.8f, 1.25f, 0f),
                0.44f,
                303,
                new WanderAnimationSet(
                    default,
                    default,
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_03_business_idle_right",
                        "Prototype/Art/ambient_pedestrian_03_business_walk_right"),
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_03_business_idle_left",
                        "Prototype/Art/ambient_pedestrian_03_business_walk_left")));

            Spawn(
                parent,
                "NPC 04 — Hijab Coat",
                new Vector3(3.4f, 1.2f, 0f),
                0.4f,
                404,
                new WanderAnimationSet(
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_05_hijab_coat_idle_back",
                        "Prototype/Art/ambient_pedestrian_05_hijab_coat_walk_back"),
                    PairClip(
                        "Prototype/Art/ambient_pedestrian_05_hijab_coat_idle_front",
                        "Prototype/Art/ambient_pedestrian_05_hijab_coat_walk_front"),
                    default,
                    default));

            var target01West = LoopClip(
                "Prototype/Art/Target01/WalkingWest/Loop",
                "walk_loop",
                18);
            Spawn(
                parent,
                "Target 01 — Red Jacket",
                new Vector3(7.3f, 0.8f, 0f),
                0.5f,
                501,
                new WanderAnimationSet(
                    default,
                    default,
                    Mirror(target01West),
                    target01West));

            Spawn(
                parent,
                "Target 02 — Tote Bag",
                new Vector3(-2.8f, 0f, 0f),
                0.48f,
                602,
                new WanderAnimationSet(
                    default,
                    default,
                    LoopClip(
                        "Prototype/Art/Target02/WalkingEast/Loop",
                        "walk_loop",
                        16),
                    LoopClip(
                        "Prototype/Art/Target02/WalkingWest/Loop",
                        "walk_loop",
                        13)));

            var target03East = LoopClip(
                "Prototype/Art/Target03/WalkingEast/Loop",
                "walk_loop",
                16);
            Spawn(
                parent,
                "Target 03 — Tan Coat",
                new Vector3(-0.8f, -0.2f, 0f),
                0.45f,
                703,
                new WanderAnimationSet(
                    default,
                    default,
                    target03East,
                    Mirror(target03East)));

            var passerbyWest = LoopClip(
                "Prototype/Art/PasserbyNPC01WalkWest/Loop",
                "walk_loop",
                10);
            Spawn(
                parent,
                "Passerby — Navy Jacket",
                new Vector3(2.2f, -0.8f, 0f),
                0.52f,
                804,
                new WanderAnimationSet(
                    default,
                    default,
                    Mirror(passerbyWest),
                    passerbyWest));

            var performerSouth = LoopClip(
                "Prototype/Art/StreetPerformer01/WalkingSouth/Loop",
                "walking_loop",
                12);
            Spawn(
                parent,
                "Street Performer",
                new Vector3(4.5f, -1f, 0f),
                0.46f,
                905,
                new WanderAnimationSet(
                    performerSouth,
                    performerSouth,
                    default,
                    default));

            var walkingBoyWest = LoopClip(
                "Prototype/Art/WalkingBoyClean/Loop",
                "walk_loop",
                10);
            Spawn(
                parent,
                "Walking Boy",
                new Vector3(-3.5f, -3.2f, 0f),
                0.5f,
                1006,
                new WanderAnimationSet(
                    default,
                    default,
                    Mirror(walkingBoyWest),
                    walkingBoyWest));

            var thiefWest = LoopClip(
                "Prototype/Art/Thief01Walking/West/Loop",
                "walk_loop",
                13);
            Spawn(
                parent,
                "Thief 01",
                new Vector3(5.5f, -3.4f, 0f),
                0.56f,
                1107,
                new WanderAnimationSet(
                    LoopClip(
                        "Prototype/Art/Thief01Walking/North/Loop",
                        "walk_loop",
                        9),
                    LoopClip(
                        "Prototype/Art/Thief01Walking/South/Loop",
                        "walk_loop",
                        13),
                    Mirror(thiefWest),
                    thiefWest));
        }

        private static void Spawn(
            Transform parent,
            string name,
            Vector3 startPosition,
            float speed,
            int seed,
            WanderAnimationSet animations)
        {
            var npc = new GameObject(name);
            npc.transform.SetParent(parent, false);

            var character = new GameObject("Character");
            character.transform.SetParent(npc.transform, false);
            var renderer = character.AddComponent<SpriteRenderer>();

            var walker = npc.AddComponent<NpcRandomWalker>();
            walker.Initialize(
                renderer,
                animations,
                WalkBounds,
                MapNoGoZones,
                startPosition,
                speed,
                seed);
        }

        private static WanderClip PairClip(
            string idleResourcePath,
            string stepResourcePath,
            bool flipX = false)
        {
            var idle = LoadSprite(idleResourcePath);
            var step = LoadSprite(stepResourcePath);
            return new WanderClip(new[] { idle, step }, idle, flipX);
        }

        private static WanderClip LoopClip(
            string resourceRoot,
            string filePrefix,
            int frameCount,
            bool flipX = false)
        {
            var frames = new Sprite[frameCount];
            for (var frameIndex = 0; frameIndex < frameCount; frameIndex++)
            {
                frames[frameIndex] = LoadSprite(
                    $"{resourceRoot}/{filePrefix}_{frameIndex:00}");
            }

            return new WanderClip(frames, frames.Length > 0 ? frames[0] : null, flipX);
        }

        private static WanderClip Mirror(WanderClip clip)
        {
            return new WanderClip(clip.Frames, clip.Idle, !clip.FlipX);
        }

        private static Sprite LoadSprite(string resourcePath)
        {
            if (SpriteCache.TryGetValue(resourcePath, out var cached))
            {
                return cached;
            }

            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[Mine Now] Missing texture at Resources/{resourcePath}");
                return null;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0f),
                CharacterPixelsPerUnit);
            sprite.name = resourcePath[(resourcePath.LastIndexOf('/') + 1)..];
            SpriteCache[resourcePath] = sprite;
            return sprite;
        }
    }
}
