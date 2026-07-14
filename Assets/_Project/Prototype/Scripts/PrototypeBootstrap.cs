using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    public static class PrototypeBootstrap
    {
        private const string PrototypeSceneName = "CoreLoopPrototype";

        private static readonly Vector3 TargetAPosition = new(-3.2f, 1.25f, 0f);
        private static readonly Vector3 FriendBPosition = new(2.15f, 0.12f, 0f);
        private static readonly Vector3 TargetBPosition = new(3.45f, 0.05f, 0f);
        private static readonly Vector3 FriendCPosition = new(2.15f, -2.35f, 0f);
        private static readonly Vector3 TargetCPosition = new(3.45f, -2.42f, 0f);
        private static readonly Vector3 ThiefPosition = new(-1.25f, -2.85f, 0f);
        private static readonly Vector3 DancingPasserbyStartPosition = new(-3.9f, 0.3f, 0f);
        private static readonly Vector3 DancingPasserbyPosition = new(-5.5f, 0.3f, 0f);
        private static readonly Vector3 StreetPerformerEntryPosition = new(-0.75f, 1.85f, 0f);
        private static readonly Vector3 StreetPerformerPosition = new(-0.75f, -0.55f, 0f);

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
            var thief = CreateThief(root.transform);

            var targetAIdle = LoadSprite(
                "Prototype/Art/Target01/PhoneUseSouth/Loop/phone_loop_00",
                80f,
                new Vector2(0.5f, 0f));
            var targetAObject = new GameObject("Target A — Target01 Phone User (Alert)");
            targetAObject.transform.SetParent(root.transform, false);
            targetAObject.transform.position = TargetAPosition;
            var targetA = targetAObject.AddComponent<TargetRiskController>();
            var targetAPhoneDown = LoadSprite(
                "Prototype/Art/Target01/PhoneUseSouth/Stop/phone_stop_20",
                80f,
                new Vector2(0.5f, 0f));
            targetA.Initialize(targetAIdle, targetAPhoneDown, Rect.zero);
            var targetAPerformer = targetAObject.AddComponent<PrototypeTarget01TutorialPerformer>();
            targetAPerformer.Initialize(
                targetA,
                LoadIndexedFrames("Prototype/Art/Target01/PhoneUseSouth", "Start", "phone_start", 19),
                LoadIndexedFrames("Prototype/Art/Target01/PhoneUseSouth", "Loop", "phone_loop", 6),
                LoadIndexedFrames("Prototype/Art/Target01/PhoneUseSouth", "Stop", "phone_stop", 21),
                12f);

            var targetBObject = new GameObject("Target B — Target02 Success Pair");
            targetBObject.transform.SetParent(root.transform, false);
            var targetB = targetBObject.AddComponent<TargetRiskController>();
            var targetBIdle = LoadSprite(
                "Prototype/Art/Target02/WalkingWest/Stop/walk_stop_16",
                80f,
                new Vector2(0.5f, 0f));
            targetB.Initialize(targetBIdle, targetBIdle, Rect.zero);
            ConfigureTarget02Phone(targetB);
            var targetBPerformer = targetBObject.AddComponent<PrototypeTarget02TutorialPerformer>();
            targetBPerformer.Initialize(
                targetB,
                LoadIndexedFrames("Prototype/Art/Target02/WalkingWest", "Start", "walk_start", 11),
                LoadIndexedFrames("Prototype/Art/Target02/WalkingWest", "Loop", "walk_loop", 13),
                LoadIndexedFrames("Prototype/Art/Target02/WalkingWest", "Stop", "walk_stop", 17),
                LoadIndexedFrames("Prototype/Art/Target02/GreetingWest", "Greeting", "greeting", 25),
                LoadIndexedFrames("Prototype/Art/Target02/TalkingWest", "Loop", "talk_loop", 13),
                TargetBPosition + Vector3.right * 1.2f,
                TargetBPosition,
                0.55f,
                12f);

            var friendBObject = CreateTarget03Friend(
                root.transform,
                "Attention Source B — Target03 Success Pair",
                FriendBPosition,
                out var friendBPerformer);

            var targetCObject = new GameObject("Target C — Target02 Failure Pair");
            targetCObject.transform.SetParent(root.transform, false);
            var targetC = targetCObject.AddComponent<TargetRiskController>();
            var targetCIdle = LoadSprite(
                "Prototype/Art/Target02/WalkingWest/Stop/walk_stop_16",
                80f,
                new Vector2(0.5f, 0f));
            targetC.Initialize(targetCIdle, targetCIdle, Rect.zero);
            ConfigureTarget02Phone(targetC);
            var targetCPerformer = targetCObject.AddComponent<PrototypeTarget02TutorialPerformer>();
            targetCPerformer.Initialize(
                targetC,
                LoadIndexedFrames("Prototype/Art/Target02/WalkingWest", "Start", "walk_start", 11),
                LoadIndexedFrames("Prototype/Art/Target02/WalkingWest", "Loop", "walk_loop", 13),
                LoadIndexedFrames("Prototype/Art/Target02/WalkingWest", "Stop", "walk_stop", 17),
                LoadIndexedFrames("Prototype/Art/Target02/GreetingWest", "Greeting", "greeting", 25),
                LoadIndexedFrames("Prototype/Art/Target02/TalkingWest", "Loop", "talk_loop", 13),
                TargetCPosition + Vector3.right * 1.2f,
                TargetCPosition,
                0.55f,
                12f);

            var friendCObject = CreateTarget03Friend(
                root.transform,
                "Attention Source C — Target03 Failure Pair",
                FriendCPosition,
                out var friendCPerformer);

            var targets = new[]
            {
                targetA,
                targetB,
                targetC
            };
            var targetBaselines = new[]
            {
                new RiskSnapshot(false, false, Vector2.down),
                new RiskSnapshot(true, true, (Vector2)(friendBObject.transform.position - targetB.transform.position)),
                new RiskSnapshot(true, true, (Vector2)(friendCObject.transform.position - targetC.transform.position))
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

            var encounter = root.AddComponent<PrototypeEncounterController>();
            var tutorial = root.AddComponent<PrototypeTutorialController>();
            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.transform.SetParent(root.transform, false);

            var hud = canvas.gameObject.AddComponent<PrototypeHUD>();
            hud.Initialize(
                canvas,
                encounter.Send,
                encounter.UnselectTarget,
                encounter.Abort,
                tutorial.RestartCurrent,
                tutorial.ContinueTutorial);

            var debugPanel = canvas.gameObject.AddComponent<PrototypeDebugPanel>();
            debugPanel.Initialize(canvas, encounter, tutorial);

            encounter.Initialize(
                targetB,
                targets,
                targetBaselines,
                thief,
                friendBObject.transform,
                friendBPerformer,
                hud,
                debugPanel,
                ThiefPosition);

            tutorial.Initialize(
                encounter,
                hud,
                targetA,
                targetAPerformer,
                targetB,
                targetC,
                friendBObject.transform,
                targetBPerformer,
                friendBPerformer,
                friendCObject.transform,
                targetCPerformer,
                friendCPerformer);
            tutorial.StartTutorial();

            Debug.Log("[Mine Now Prototype] Two-stage tutorial ready. Press F1 for debug controls.");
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

        private static Sprite[] LoadIndexedFrames(
            string resourceRoot,
            string folderName,
            string filePrefix,
            int frameCount)
        {
            var frames = new Sprite[frameCount];
            for (var i = 0; i < frameCount; i++)
            {
                frames[i] = LoadSprite(
                    $"{resourceRoot}/{folderName}/{filePrefix}_{i:00}",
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

        private static void ConfigureTarget02Phone(TargetRiskController target)
        {
            target.ConfigurePhoneOverlay(
                LoadSpriteRegion(
                    "Prototype/Art/backpack_visible_left",
                    new Rect(91f, 98f, 13f, 11f),
                    80f,
                    new Vector2(0.5f, 0.5f)),
                new Vector3(0.2f, 1.1f, 0f));
        }

        private static GameObject CreateTarget03Friend(
            Transform parent,
            string name,
            Vector3 conversationPosition,
            out PrototypeFriendPerformer performer)
        {
            var friendObject = new GameObject(name);
            friendObject.transform.SetParent(parent, false);
            friendObject.transform.position = conversationPosition;

            var character = new GameObject("Character");
            character.transform.SetParent(friendObject.transform, false);
            var renderer = character.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 29;

            performer = friendObject.AddComponent<PrototypeFriendPerformer>();
            performer.Initialize(
                renderer,
                LoadIndexedFrames("Prototype/Art/Target03/WalkingEast", "Start", "walk_start", 5),
                LoadIndexedFrames("Prototype/Art/Target03/WalkingEast", "Loop", "walk_loop", 16),
                LoadIndexedFrames("Prototype/Art/Target03/WalkingEast", "Stop", "walk_stop", 15),
                LoadIndexedFrames("Prototype/Art/Target03/GreetingWest", "Greeting", "greeting", 25),
                LoadIndexedFrames("Prototype/Art/Target03/TalkingEast", "Loop", "talk_loop", 16),
                conversationPosition + Vector3.left * 0.8f,
                conversationPosition,
                0.55f,
                12f);
            return friendObject;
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

        private static void CreateStreetPerformer(Transform parent)
        {
            var performerObject = new GameObject("Street Performer — Guitar");
            performerObject.transform.SetParent(parent, false);

            var character = new GameObject("Character");
            character.transform.SetParent(performerObject.transform, false);
            var renderer = character.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 29;

            var performer = performerObject.AddComponent<PrototypeGuitarPerformer>();
            performer.Initialize(
                renderer,
                LoadIndexedFrames(
                    "Prototype/Art/StreetPerformer01/WalkingSouth",
                    "Loop",
                    "walking_loop",
                    12),
                LoadIndexedFrames(
                    "Prototype/Art/StreetPerformer01/PlayingGuitarSouth",
                    "Start",
                    "playing_guitar_start",
                    31),
                LoadIndexedFrames(
                    "Prototype/Art/StreetPerformer01/PlayingGuitarSouth",
                    "Loop",
                    "playing_guitar_loop",
                    7),
                LoadIndexedFrames(
                    "Prototype/Art/StreetPerformer01/PlayingGuitarSouth",
                    "Stop",
                    "playing_guitar_stop",
                    23),
                StreetPerformerEntryPosition,
                StreetPerformerPosition,
                0.6f,
                12f);
        }

        private static ThiefController CreateThief(Transform parent)
        {
            var thiefObject = new GameObject("Thief");
            thiefObject.transform.SetParent(parent, false);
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
            return thief;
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

        private static Sprite LoadSpriteRegion(
            string resourcePath,
            Rect textureRect,
            float pixelsPerUnit,
            Vector2 pivot)
        {
            var texture = Resources.Load<Texture2D>(resourcePath);
            if (texture == null)
            {
                Debug.LogError($"[Mine Now Prototype] Missing texture at Resources/{resourcePath}");
                return null;
            }

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            var sprite = Sprite.Create(texture, textureRect, pivot, pixelsPerUnit);
            sprite.name = $"{resourcePath[(resourcePath.LastIndexOf('/') + 1)..]}_region";
            return sprite;
        }
    }
}
