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
        private static readonly Vector3 DancingPasserbyStartPosition = new(-3.9f, 0.3f, 0f);
        private static readonly Vector3 DancingPasserbyPosition = new(-5.5f, 0.3f, 0f);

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
            CreateDancingPasserby(root.transform);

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
            var friendCharacter = new GameObject("Character");
            friendCharacter.transform.SetParent(friendObject.transform, false);
            var friendRenderer = friendCharacter.AddComponent<SpriteRenderer>();
            friendRenderer.sortingOrder = 29;
            var friendPerformer = friendObject.AddComponent<PrototypeFriendPerformer>();
            friendPerformer.Initialize(
                friendRenderer,
                LoadSprite("Prototype/Art/friend_idle_left", 80f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/friend_idle_front", 80f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/friend_idle_right", 80f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/friend_walk_right", 80f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/friend_idle_back", 80f, new Vector2(0.5f, 0f)),
                LoadSprite("Prototype/Art/friend_walk_back", 80f, new Vector2(0.5f, 0f)));

            var phoneTarget = CreateTarget(
                root.transform,
                "Target — Phone In Hand (Alert)",
                new Vector3(-3.2f, 1.25f, 0f),
                "Prototype/Art/npc_phone_exposed",
                "Prototype/Art/npc_phone_hidden",
                new Rect(47f, 86f, 11f, 22f));
            var backpackTarget = CreateTarget(
                root.transform,
                "Target C — Backpack Phone (Distracted)",
                new Vector3(4.75f, -0.48f, 0f),
                "Prototype/Art/backpack_visible_left",
                "Prototype/Art/backpack_empty_left",
                new Rect(91f, 88f, 13f, 21f));
            backpackTarget.ConfigureAttentionReturnPoses(
                LoadSprite("Prototype/Art/backpack_visible_front", 80f, new Vector2(0.5f, 0f)),
                new Rect(75f, 82f, 15f, 20f),
                LoadSprite("Prototype/Art/backpack_visible_right", 80f, new Vector2(0.5f, 0f)),
                new Rect(58f, 87f, 11f, 20f));
            var purpleTarget = CreateTarget(
                root.transform,
                "Target — Purple Coat (Alert)",
                new Vector3(-4.4f, -1.35f, 0f),
                "Prototype/Art/npc_purple_coat",
                "Prototype/Art/npc_purple_coat",
                Rect.zero);
            var blueTarget = CreateTarget(
                root.transform,
                "Target — Blue Puffer (Distracted)",
                new Vector3(-0.15f, -1.65f, 0f),
                "Prototype/Art/npc_blue_puffer",
                "Prototype/Art/npc_blue_puffer",
                Rect.zero);
            var businessTarget = CreateTarget(
                root.transform,
                "Target — Walking Boy (Alert)",
                new Vector3(4.45f, 1.45f, 0f),
                "Prototype/Art/WalkingBoyClean/Stop/walk_stop_10",
                "Prototype/Art/WalkingBoyClean/Stop/walk_stop_10",
                Rect.zero);
            var hijabTarget = CreateTarget(
                root.transform,
                "Target — Hijab Coat (Distracted)",
                new Vector3(5.65f, -2.05f, 0f),
                "Prototype/Art/npc_hijab",
                "Prototype/Art/npc_hijab",
                Rect.zero);

            var targets = new[]
            {
                target,
                phoneTarget,
                backpackTarget,
                purpleTarget,
                blueTarget,
                businessTarget,
                hijabTarget
            };
            var targetBaselines = new[]
            {
                new RiskSnapshot(true, true, (Vector2)(friendObject.transform.position - target.transform.position)),
                new RiskSnapshot(true, false, Vector2.left),
                new RiskSnapshot(true, true, Vector2.left),
                new RiskSnapshot(false, false, Vector2.right),
                new RiskSnapshot(false, true, Vector2.left),
                new RiskSnapshot(false, false, Vector2.down),
                new RiskSnapshot(false, true, Vector2.left)
            };
            for (var i = 0; i < targets.Length; i++)
            {
                var baseline = targetBaselines[i];
                targets[i].SetRiskState(
                    baseline.PhoneExposed,
                    baseline.AttentionNarrowed,
                    baseline.AttentionDirection,
                    true);
            }

            ConfigureAmbientWalkers(
                purpleTarget,
                blueTarget,
                businessTarget,
                hijabTarget);

            var thiefObject = new GameObject("Thief");
            thiefObject.transform.SetParent(root.transform, false);
            var thief = thiefObject.AddComponent<ThiefController>();
            var northWalk = LoadThiefWalkClip("North", 9, 9, 9);
            var southWalk = LoadThiefWalkClip("South", 5, 13, 11);
            var westWalk = LoadThiefWalkClip("West", 3, 13, 11);
            var northSteal = LoadThiefStealFrames("North", ThiefController.StealFrameCount);
            var southSteal = LoadThiefStealFrames("South", ThiefController.StealFrameCount);
            var westSteal = LoadThiefStealFrames("West", ThiefController.StealFrameCount);
            thief.Initialize(
                new DirectionalWalkAnimationSet(
                    northWalk,
                    southWalk,
                    westWalk,
                    westWalk),
                new DirectionalSpriteAnimationSet(
                    northSteal,
                    southSteal,
                    westSteal,
                    westSteal),
                ThiefPosition);

            var encounter = root.AddComponent<PrototypeEncounterController>();
            var tutorial = root.AddComponent<PrototypeTutorialController>();
            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root.transform, false);
            CreateThiefMovementPreviewHint(canvas);

            var hud = canvas.gameObject.AddComponent<PrototypeHUD>();
            hud.Initialize(
                canvas,
                encounter.Send,
                encounter.UnselectTarget,
                encounter.Abort,
                encounter.RestartCurrentScenario);

            var debugPanel = canvas.gameObject.AddComponent<PrototypeDebugPanel>();
            debugPanel.Initialize(canvas, encounter, tutorial);

            encounter.Initialize(
                target,
                targets,
                targetBaselines,
                thief,
                friendObject.transform,
                friendPerformer,
                hud,
                debugPanel,
                ThiefPosition);

            tutorial.Initialize(
                encounter,
                hud,
                phoneTarget,
                target,
                backpackTarget,
                friendObject.transform);
            tutorial.StartTutorial();

            Debug.Log(
                "[Mine Now Prototype] Tutorial ready. Press F1 for tutorial/free-play controls; " +
                "press F2 for the thief four-direction walk preview.");
        }

        private static void ConfigureAmbientWalkers(
            TargetRiskController purpleTarget,
            TargetRiskController blueTarget,
            TargetRiskController businessTarget,
            TargetRiskController hijabTarget)
        {
            AddAmbientWalker(
                purpleTarget,
                "Prototype/Art/ambient_pedestrian_01_purple_coat_idle_right",
                "Prototype/Art/ambient_pedestrian_01_purple_coat_walk_right",
                "Prototype/Art/ambient_pedestrian_01_purple_coat_idle_left",
                "Prototype/Art/ambient_pedestrian_01_purple_coat_walk_left",
                new Vector3(-4.4f, -1.35f, 0f),
                new Vector3(-2.8f, -1.35f, 0f),
                0.48f,
                0.08f);
            AddAmbientWalker(
                blueTarget,
                "Prototype/Art/ambient_pedestrian_02_blue_puffer_idle_back",
                "Prototype/Art/ambient_pedestrian_02_blue_puffer_walk_back",
                "Prototype/Art/ambient_pedestrian_02_blue_puffer_idle_front",
                "Prototype/Art/ambient_pedestrian_02_blue_puffer_walk_front",
                new Vector3(-0.15f, -1.65f, 0f),
                new Vector3(-0.15f, 0.15f, 0f),
                0.4f,
                0.31f);
            AddDetailedSideWalker(
                businessTarget,
                new Vector3(3.75f, 1.45f, 0f),
                new Vector3(5.2f, 1.45f, 0f),
                0.44f,
                0.57f);
            AddAmbientWalker(
                hijabTarget,
                "Prototype/Art/ambient_pedestrian_05_hijab_coat_idle_back",
                "Prototype/Art/ambient_pedestrian_05_hijab_coat_walk_back",
                "Prototype/Art/ambient_pedestrian_05_hijab_coat_idle_front",
                "Prototype/Art/ambient_pedestrian_05_hijab_coat_walk_front",
                new Vector3(5.65f, -2.35f, 0f),
                new Vector3(5.65f, -1.05f, 0f),
                0.36f,
                0.79f);
        }

        private static void AddAmbientWalker(
            TargetRiskController target,
            string idleForward,
            string stepForward,
            string idleBackward,
            string stepBackward,
            Vector3 pointA,
            Vector3 pointB,
            float speed,
            float phase)
        {
            var walker = target.gameObject.AddComponent<PrototypeAmbientWalker>();
            walker.Initialize(
                target,
                LoadSprite(idleForward, 80f, new Vector2(0.5f, 0f)),
                LoadSprite(stepForward, 80f, new Vector2(0.5f, 0f)),
                LoadSprite(idleBackward, 80f, new Vector2(0.5f, 0f)),
                LoadSprite(stepBackward, 80f, new Vector2(0.5f, 0f)),
                pointA,
                pointB,
                speed,
                phase);
        }

        private static void AddDetailedSideWalker(
            TargetRiskController target,
            Vector3 pointA,
            Vector3 pointB,
            float speed,
            float phase)
        {
            var startFrames = LoadAnimationFrames(
                "Prototype/Art/WalkingBoyClean",
                "Start",
                "start",
                10);
            var loopFrames = LoadAnimationFrames(
                "Prototype/Art/WalkingBoyClean",
                "Loop",
                "loop",
                10);
            var stopFrames = LoadAnimationFrames(
                "Prototype/Art/WalkingBoyClean",
                "Stop",
                "stop",
                11);

            var walker = target.gameObject.AddComponent<PrototypeAmbientWalker>();
            walker.InitializePhasedSequence(
                target,
                startFrames,
                loopFrames,
                stopFrames,
                true,
                false,
                pointA,
                pointB,
                speed,
                phase,
                12f);
        }

        private static Sprite[] LoadAnimationFrames(
            string resourceRoot,
            string folderName,
            string fileStem,
            int frameCount)
        {
            var frames = new Sprite[frameCount];
            for (var i = 0; i < frameCount; i++)
            {
                frames[i] = LoadSprite(
                    $"{resourceRoot}/{folderName}/walk_{fileStem}_{i:00}",
                    80f,
                    new Vector2(0.5f, 0f));
            }

            return frames;
        }

        private static ThiefWalkClip LoadThiefWalkClip(
            string direction,
            int startFrameCount,
            int loopFrameCount,
            int stopFrameCount)
        {
            var resourceRoot = $"Prototype/Art/Thief01Walking/{direction}";
            return new ThiefWalkClip(
                LoadAnimationFrames(resourceRoot, "Start", "start", startFrameCount),
                LoadAnimationFrames(resourceRoot, "Loop", "loop", loopFrameCount),
                LoadAnimationFrames(resourceRoot, "Stop", "stop", stopFrameCount));
        }

        private static Sprite[] LoadThiefStealFrames(string direction, int frameCount)
        {
            var frames = new Sprite[frameCount];
            var directionName = direction.ToLowerInvariant();
            for (var i = 0; i < frameCount; i++)
            {
                frames[i] = LoadSprite(
                    $"Prototype/Art/Thief01Stealing/{direction}/Action/steal_{directionName}_{i:00}",
                    80f,
                    new Vector2(0.5f, 0f));
            }

            return frames;
        }

        private static void CreateThiefMovementPreviewHint(Canvas canvas)
        {
            PrototypeUIFactory.CreateText(
                canvas.transform,
                "Thief Movement Preview Hint",
                "F2  小偷四方向預覽",
                21,
                TextAnchor.MiddleRight,
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-18f, -55f),
                new Vector2(300f, 30f),
                new Color(1f, 0.82f, 0.38f, 0.96f));
        }

        private static TargetRiskController CreateTarget(
            Transform parent,
            string name,
            Vector3 position,
            string visibleSpritePath,
            string emptySpritePath,
            Rect phoneRect)
        {
            var targetObject = new GameObject(name);
            targetObject.transform.SetParent(parent, false);
            targetObject.transform.position = position;
            var target = targetObject.AddComponent<TargetRiskController>();
            target.Initialize(
                LoadSprite(visibleSpritePath, 80f, new Vector2(0.5f, 0f)),
                LoadSprite(emptySpritePath, 80f, new Vector2(0.5f, 0f)),
                phoneRect);
            return target;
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

        private static void CreateDancingPasserby(Transform parent)
        {
            var passerbyObject = new GameObject("Passerby — Walk West Then Dance");
            passerbyObject.transform.SetParent(parent, false);

            var character = new GameObject("Character");
            character.transform.SetParent(passerbyObject.transform, false);
            var renderer = character.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 28;

            var startFrames = LoadAnimationFrames(
                "Prototype/Art/PasserbyNPC01WalkWest",
                "Start",
                "start",
                10);
            var walkFrames = LoadAnimationFrames(
                "Prototype/Art/PasserbyNPC01WalkWest",
                "Loop",
                "loop",
                10);
            var stopFrames = LoadAnimationFrames(
                "Prototype/Art/PasserbyNPC01WalkWest",
                "Stop",
                "stop",
                11);
            var danceFrames = new Sprite[16];
            for (var i = 0; i < danceFrames.Length; i++)
            {
                danceFrames[i] = LoadSprite(
                    $"Prototype/Art/PasserbyNPC01DanceWest/Loop/dance_loop_{i:00}",
                    80f,
                    new Vector2(0.5f, 0f));
            }

            var performer = passerbyObject.AddComponent<PrototypeWalkThenDancePerformer>();
            performer.Initialize(
                renderer,
                startFrames,
                walkFrames,
                stopFrames,
                danceFrames,
                DancingPasserbyStartPosition,
                DancingPasserbyPosition,
                0.55f,
                12f);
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
