using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Owns Scene 3's audio presentation. The controller reports semantic
    /// gameplay events; this component owns clip choice, source setup, and mix.
    /// </summary>
    public sealed class BusStopScene3Audio : MonoBehaviour
    {
        private const string CommonAudioRoot = "Prototype/Audio/Common/";
        private const string SceneAudioRoot = "Prototype/Audio/Scene3/";
        private const float AmbienceVolume = 0.26f;
        private const float SummaryAmbienceVolume = 0.14f;

        private static readonly float[] BusDepartureTimes = { 24f, 62f, 116f };

        private AudioSource _ambienceSource;
        private AudioSource _busSource;
        private AudioSource _busDepartureSource;
        private AudioSource _movementSource;
        private AudioSource _interactionSource;
        private AudioSource _gameplaySource;
        private AudioSource _uiSource;
        private AudioSource _summaryAccentSource;

        private AudioClip _ambience;
        private AudioClip _busIdle;
        private AudioClip _busDeparture;
        private AudioClip _footsteps;
        private AudioClip _fabricRustle;
        private AudioClip _phoneHandling;
        private AudioClip _gasp;
        private AudioClip _uiSelect;
        private AudioClip _uiConfirm;
        private AudioClip _uiCancel;
        private AudioClip _uiError;
        private AudioClip _fullMastery;
        private AudioClip _sceneClear;

        private Coroutine _interactionStopRoutine;
        private float _previousSceneTime;
        private bool _busWasActive;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _ambienceSource = CreateSource("Scene 3 Road Ambience", true, AmbienceVolume);
            _busSource = CreateSource("Scene 3 Bus Engine", true, 0.13f);
            _busDepartureSource = CreateSource("Scene 3 Bus Departure", false, 0.24f);
            _movementSource = CreateSource("Scene 3 Footsteps", true, 0.17f);
            _interactionSource = CreateSource("Scene 3 Theft Interaction", false, 0.28f);
            _gameplaySource = CreateSource("Scene 3 Gameplay SFX", false, 0.38f);
            _uiSource = CreateSource("Scene 3 UI SFX", false, 0.48f);
            _summaryAccentSource = CreateSource("Scene 3 Summary Accent", false, 0.36f);

            _ambience = LoadSceneClip("london_quiet_road_CC0");
            _busIdle = LoadSceneClip("bus_idle_depart_CC0");
            _busDeparture = LoadSceneClip("bus_air_brake_depart_CC0");
            _footsteps = LoadCommonClip("footsteps_concrete_CC0");
            _fabricRustle = LoadCommonClip("fabric_rustle_CC0");
            _phoneHandling = LoadCommonClip("phone_handling_CC0");
            _gasp = LoadCommonClip("gasp_CC0");
            _uiSelect = LoadCommonClip("ui_select_CC0");
            _uiConfirm = LoadCommonClip("ui_confirm_CC0");
            _uiCancel = LoadCommonClip("ui_cancel_CC0");
            _uiError = LoadCommonClip("ui_error_CC0");
            _fullMastery = LoadCommonClip("full_mastery_sting_CC0");
            _sceneClear = LoadCommonClip("scene_clear_two_note_CC0");

            _ambienceSource.clip = _ambience;
            _busSource.clip = _busIdle;
            ResetForGameplay();
        }

        public void ResetForGameplay()
        {
            if (!_initialized)
            {
                return;
            }

            StopAllCoroutines();
            _interactionStopRoutine = null;
            StopFootsteps();
            StopInteraction();
            _busSource.Stop();
            _busDepartureSource.Stop();
            _gameplaySource.Stop();
            _summaryAccentSource.Stop();
            _summaryAccentSource.pitch = 1f;
            _ambienceSource.volume = AmbienceVolume;
            _previousSceneTime = 0f;
            _busWasActive = false;
            EnsureLoopPlaying(_ambienceSource);
        }

        public void UpdateWorld(float sceneTime, bool busActive)
        {
            if (!_initialized)
            {
                return;
            }

            if (busActive != _busWasActive)
            {
                if (busActive)
                {
                    _busSource.time = 0f;
                    _busSource.Play();
                }
                else
                {
                    _busSource.Stop();
                }
                _busWasActive = busActive;
            }

            if (sceneTime >= _previousSceneTime)
            {
                foreach (var departureTime in BusDepartureTimes)
                {
                    if (_previousSceneTime < departureTime &&
                        sceneTime >= departureTime)
                    {
                        PlayOneShot(_busDepartureSource, _busDeparture, 0.88f);
                    }
                }
            }

            _previousSceneTime = sceneTime;
        }

        public void PlayStart() => PlayOneShot(_uiSource, _uiConfirm, 0.82f);

        public void PlaySelection() => PlayOneShot(_uiSource, _uiSelect, 0.78f);

        public void PlayCancel() => PlayOneShot(_uiSource, _uiCancel, 0.84f);

        public void PlayRestart() => PlayOneShot(_uiSource, _uiSelect, 0.7f);

        public void PlayConfirm() => PlayOneShot(_uiSource, _uiConfirm, 0.82f);

        public void StartFootsteps()
        {
            if (_footsteps == null || _movementSource.isPlaying)
            {
                return;
            }

            _movementSource.clip = _footsteps;
            _movementSource.time = 0f;
            _movementSource.Play();
        }

        public void StopFootsteps()
        {
            if (_movementSource != null)
            {
                _movementSource.Stop();
            }
        }

        public void StartTheft()
        {
            StopFootsteps();
            PlayInteraction(_fabricRustle, 0.24f, 0f);
        }

        public void PlayPhoneSecured()
        {
            StopInteraction();
            PlayInteraction(_phoneHandling, 0.25f, 1.1f);
            PlayOneShot(_uiSource, _uiConfirm, 0.88f);
        }

        public void PlayNoPhone()
        {
            StopInteraction();
            PlayOneShot(_uiSource, _uiError, 0.64f);
        }

        public void PlayCaught()
        {
            StopInteraction();
            PlayOneShot(_gameplaySource, _gasp, 0.44f);
            PlayOneShot(_uiSource, _uiError, 0.82f);
        }

        public void EnterSummary(int stars)
        {
            StopFootsteps();
            StopInteraction();
            _busSource.Stop();
            _ambienceSource.volume = SummaryAmbienceVolume;
            if (stars <= 0)
            {
                PlayOneShot(_uiSource, _uiError, 0.44f);
                _summaryAccentSource.pitch = 0.62f;
                PlayOneShot(_summaryAccentSource, _uiError, 0.38f);
                return;
            }

            PlayOneShot(
                _summaryAccentSource,
                stars >= 3 ? _fullMastery : _sceneClear,
                stars >= 3 ? 0.8f : 0.76f);
        }

        public void StopInteraction()
        {
            if (_interactionStopRoutine != null)
            {
                StopCoroutine(_interactionStopRoutine);
                _interactionStopRoutine = null;
            }

            if (_interactionSource != null)
            {
                _interactionSource.Stop();
            }
        }

        private AudioSource CreateSource(string sourceName, bool loop, float volume)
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

        private static AudioClip LoadCommonClip(string fileName) =>
            LoadClip(CommonAudioRoot, fileName);

        private static AudioClip LoadSceneClip(string fileName) =>
            LoadClip(SceneAudioRoot, fileName);

        private static AudioClip LoadClip(string root, string fileName)
        {
            var path = root + fileName;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogError($"[BusStopScene3Audio] Missing Resources/{path} audio clip.");
            }
            return clip;
        }

        private static void EnsureLoopPlaying(AudioSource source)
        {
            if (source != null && source.clip != null && !source.isPlaying)
            {
                source.Play();
            }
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

        private void PlayInteraction(
            AudioClip clip,
            float volume,
            float maximumSeconds)
        {
            if (_interactionSource == null || clip == null)
            {
                return;
            }

            _interactionSource.Stop();
            _interactionSource.clip = clip;
            _interactionSource.volume = volume;
            _interactionSource.time = 0f;
            _interactionSource.Play();
            if (maximumSeconds > 0f)
            {
                _interactionStopRoutine = StartCoroutine(
                    StopInteractionAfter(maximumSeconds));
            }
        }

        private IEnumerator StopInteractionAfter(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            _interactionSource.Stop();
            _interactionStopRoutine = null;
        }
    }
}
