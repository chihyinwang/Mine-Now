using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.Prototype
{
    /// <summary>
    /// Builds the cinematic epilogue only when its dedicated scene is loaded.
    /// Scene 4 owns the final Job Report; this scene owns everything after FINISH.
    /// </summary>
    public static class MineNowEndingBootstrap
    {
        public const string SceneName = "EndingScene";
        private const string RuntimeRootName = "[MINE NOW] Cinematic Ending";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneLoadHandler()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            if (scene.name != SceneName ||
                GameObject.Find(RuntimeRootName) != null)
            {
                return;
            }

            Time.timeScale = 1f;
            ConfigureCamera();
            var root = new GameObject(RuntimeRootName);
            var audio = root.AddComponent<MineNowEndingAudio>();
            audio.Initialize();
            root.AddComponent<MineNowEndingSceneController>().Initialize(audio);
            Debug.Log("[MINE NOW Ending] Dedicated ending scene built.");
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

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            if (camera.GetComponent<AudioListener>() == null)
            {
                camera.gameObject.AddComponent<AudioListener>();
            }
        }
    }

    internal sealed class MineNowEndingSceneController : MonoBehaviour
    {
        private const float SceneTransitionDelay = 0.12f;

        private MineNowEndingAudio _audio;
        private bool _transitioning;

        public void Initialize(MineNowEndingAudio audio)
        {
            _audio = audio;
            var canvas = PrototypeUIFactory.CreateCanvas();
            canvas.name = "MINE NOW Ending Canvas";
            canvas.transform.SetParent(transform, false);

            var ending = canvas.gameObject.AddComponent<
                MineNowCinematicEnding>();
            ending.Initialize(canvas, PlayAgain, ReturnToMainMenu);
            ending.Show(audio);
        }

        private void PlayAgain()
        {
            BeginTransition(MineNowMainMenuBootstrap.TutorialSceneName);
        }

        private void ReturnToMainMenu()
        {
            BeginTransition(MineNowMainMenuBootstrap.SceneName);
        }

        private void BeginTransition(string sceneName)
        {
            if (_transitioning)
            {
                return;
            }

            _transitioning = true;
            _audio?.PlayConfirm();
            StartCoroutine(LoadSceneAfterFeedback(sceneName));
        }

        private static IEnumerator LoadSceneAfterFeedback(string sceneName)
        {
            yield return new WaitForSecondsRealtime(SceneTransitionDelay);
            Time.timeScale = 1f;
            InterventionSession.ResetRun();
            SceneManager.LoadScene(sceneName);
        }
    }

    /// <summary>
    /// Minimal audio surface for the epilogue. Keeping this separate prevents
    /// the ending scene from constructing Scene 4's gameplay audio graph.
    /// </summary>
    internal sealed class MineNowEndingAudio : MonoBehaviour
    {
        private const string CommonAudioRoot = "Prototype/Audio/Common/";
        private const string EndingAudioRoot = "Prototype/Audio/Ending/";
        private const string StreetAmbiencePath =
            "Prototype/Audio/Scene4/london_busy_street_CC0";
        private const float PocketFoleyDuration = 0.62f;

        private AudioSource _ambienceSource;
        private AudioSource _titleMusicSource;
        private AudioSource _movementSource;
        private AudioSource _foleySource;
        private AudioSource _reactionSource;
        private AudioSource _uiSource;
        private AudioClip _titleMusic;
        private AudioClip _runningFootsteps;
        private AudioClip _fabricRustle;
        private AudioClip _gasp;
        private AudioClip _confirm;
        private Coroutine _foleyStopRoutine;

        public void Initialize()
        {
            _ambienceSource = CreateSource(
                "Ending Street Ambience",
                true,
                0.34f);
            _titleMusicSource = CreateSource(
                "Ending Title Music",
                false,
                0.11f);
            _movementSource = CreateSource(
                "Ending Thief Running",
                false,
                0.18f);
            _foleySource = CreateSource(
                "Ending Victim Pocket Foley",
                false,
                0.12f);
            _reactionSource = CreateSource(
                "Ending Reaction SFX",
                false,
                0.34f);
            _uiSource = CreateSource("Ending UI SFX", false, 0.48f);

            _ambienceSource.clip = Resources.Load<AudioClip>(
                StreetAmbiencePath);
            _titleMusic = LoadEndingClip("spy_loop_CC0");
            _runningFootsteps = LoadEndingClip(
                "thief_running_pavement_CC0");
            _fabricRustle = LoadCommonClip("fabric_rustle_CC0");
            _gasp = LoadCommonClip("gasp_CC0");
            _confirm = LoadCommonClip("ui_confirm_CC0");

            if (_ambienceSource.clip == null)
            {
                Debug.LogWarning(
                    "[MINE NOW Ending] Missing street ambience: " +
                    StreetAmbiencePath);
            }
            else
            {
                _ambienceSource.Play();
            }
        }

        public void PlayEndingRealisation()
        {
            PlayOneShot(_reactionSource, _gasp, 0.3f);
        }

        public void PlayThiefRun()
        {
            PlayFromStart(_movementSource, _runningFootsteps, 0.18f);
        }

        public void StopThiefRun()
        {
            _movementSource?.Stop();
        }

        public void PlayPocketSearch()
        {
            StopPocketSearch();
            PlayFromStart(_foleySource, _fabricRustle, 0.12f);
            if (_foleySource != null && _foleySource.isPlaying)
            {
                _foleyStopRoutine = StartCoroutine(
                    StopPocketFoleyAfterDelay());
            }
        }

        public void StopPocketSearch()
        {
            if (_foleyStopRoutine != null)
            {
                StopCoroutine(_foleyStopRoutine);
                _foleyStopRoutine = null;
            }
            _foleySource?.Stop();
        }

        public void PlayEndingTitleMusic()
        {
            if (_titleMusicSource == null ||
                _titleMusic == null ||
                _titleMusicSource.isPlaying)
            {
                return;
            }

            PlayFromStart(_titleMusicSource, _titleMusic, 0.11f);
        }

        public void StopSequenceCues()
        {
            _titleMusicSource?.Stop();
            StopThiefRun();
            StopPocketSearch();
        }

        public void PlayConfirm()
        {
            PlayOneShot(_uiSource, _confirm, 0.82f);
        }

        private AudioSource CreateSource(
            string sourceName,
            bool loop,
            float volume)
        {
            var sourceObject = new GameObject(sourceName);
            sourceObject.transform.SetParent(transform, false);
            var source = sourceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.volume = volume;
            source.spatialBlend = 0f;
            source.dopplerLevel = 0f;
            return source;
        }

        private static AudioClip LoadCommonClip(string clipName)
        {
            var path = CommonAudioRoot + clipName;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogWarning(
                    "[MINE NOW Ending] Missing common audio clip: " + path);
            }

            return clip;
        }

        private static AudioClip LoadEndingClip(string clipName)
        {
            var path = EndingAudioRoot + clipName;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogWarning(
                    "[MINE NOW Ending] Missing ending audio clip: " + path);
            }

            return clip;
        }

        private IEnumerator StopPocketFoleyAfterDelay()
        {
            yield return new WaitForSecondsRealtime(PocketFoleyDuration);
            _foleySource?.Stop();
            _foleyStopRoutine = null;
        }

        private static void PlayFromStart(
            AudioSource source,
            AudioClip clip,
            float volume)
        {
            if (source == null || clip == null)
            {
                return;
            }

            source.Stop();
            source.clip = clip;
            source.volume = volume;
            source.time = 0f;
            source.Play();
        }

        private static void PlayOneShot(
            AudioSource source,
            AudioClip clip,
            float volumeScale)
        {
            if (source != null && clip != null)
            {
                source.PlayOneShot(clip, volumeScale);
            }
        }
    }
}
