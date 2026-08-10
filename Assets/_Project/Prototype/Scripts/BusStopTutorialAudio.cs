using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Owns the tutorial's restrained audio mix. The tutorial controller reports
    /// learning and gameplay events; this component owns clip choice and levels.
    /// </summary>
    public sealed class BusStopTutorialAudio : MonoBehaviour
    {
        private const string CommonAudioRoot = "Prototype/Audio/Common/";
        private const string StreetAudioRoot = "Prototype/Audio/Scene3/";
        private const float AmbienceVolume = 0.34f;
        private const float TutorialMusicVolume = 0.06f;
        private const float FinalTestMusicVolume = 0.09f;
        private const float MusicFadeDuration = 1.2f;

        private AudioSource _ambienceSource;
        private AudioSource _musicSource;
        private AudioSource _movementSource;
        private AudioSource _interactionSource;
        private AudioSource _gameplaySource;
        private AudioSource _uiSource;

        private AudioClip _ambience;
        private AudioClip _music;
        private AudioClip _footsteps;
        private AudioClip _fabricRustle;
        private AudioClip _phoneHandling;
        private AudioClip _gasp;
        private AudioClip _uiSelect;
        private AudioClip _uiConfirm;
        private AudioClip _uiCancel;
        private AudioClip _uiError;
        private AudioClip _sceneClear;

        private Coroutine _interactionStopRoutine;
        private Coroutine _musicFadeRoutine;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _ambienceSource = CreateSource(
                "Tutorial Bus Stop Ambience",
                true,
                AmbienceVolume);
            _musicSource = CreateSource("Tutorial Music", true, 0f);
            _movementSource = CreateSource("Tutorial Movement", true, 0.16f);
            _interactionSource = CreateSource(
                "Tutorial Theft Interaction",
                false,
                0.26f);
            _gameplaySource = CreateSource("Tutorial Gameplay SFX", false, 0.34f);
            _uiSource = CreateSource("Tutorial UI SFX", false, 0.46f);

            // The tutorial and Scene 3 are the same bus-stop soundscape.
            _ambience = LoadClip(StreetAudioRoot, "urban_traffic_loop_CC0");
            _music = LoadClip(CommonAudioRoot, "intervention_no_melody_CC_BY_4_0");
            _footsteps = LoadClip(CommonAudioRoot, "footsteps_concrete_CC0");
            _fabricRustle = LoadClip(CommonAudioRoot, "fabric_rustle_CC0");
            _phoneHandling = LoadClip(CommonAudioRoot, "phone_handling_CC0");
            _gasp = LoadClip(CommonAudioRoot, "gasp_CC0");
            _uiSelect = LoadClip(CommonAudioRoot, "ui_select_CC0");
            _uiConfirm = LoadClip(CommonAudioRoot, "ui_confirm_CC0");
            _uiCancel = LoadClip(CommonAudioRoot, "ui_cancel_CC0");
            _uiError = LoadClip(CommonAudioRoot, "ui_error_CC0");
            _sceneClear = LoadClip(CommonAudioRoot, "scene_clear_two_note_CC0");

            _ambienceSource.clip = _ambience;
            _musicSource.clip = _music;
            ResetForTutorial();
        }

        public void ResetForTutorial()
        {
            if (!_initialized)
            {
                return;
            }

            StopAllCoroutines();
            _interactionStopRoutine = null;
            _musicFadeRoutine = null;
            StopMovement();
            StopInteraction();
            _gameplaySource.Stop();
            _musicSource.volume = 0f;
            _ambienceSource.volume = AmbienceVolume;
            EnsureLoopPlaying(_ambienceSource);
            EnsureLoopPlaying(_musicSource);
            StartMusicFade(TutorialMusicVolume);
        }

        public void PlayContinue() =>
            PlayOneShot(_uiSource, _uiConfirm, 0.68f);

        public void PlaySelection() =>
            PlayOneShot(_uiSource, _uiSelect, 0.76f);

        public void PlayCancel() =>
            PlayOneShot(_uiSource, _uiCancel, 0.82f);

        public void PlaySend() =>
            PlayOneShot(_uiSource, _uiConfirm, 0.82f);

        public void PlayInvalid() =>
            PlayOneShot(_uiSource, _uiError, 0.48f);

        public void PlayRestart()
        {
            StopMovement();
            StopInteraction();
            PlayOneShot(_uiSource, _uiSelect, 0.68f);
        }

        public void StartMovement()
        {
            if (_footsteps == null || _movementSource.isPlaying)
            {
                return;
            }

            _movementSource.clip = _footsteps;
            _movementSource.time = 0f;
            _movementSource.Play();
        }

        public void StopMovement()
        {
            if (_movementSource != null)
            {
                _movementSource.Stop();
            }
        }

        public void StartTheft()
        {
            StopMovement();
            PlayInteraction(_fabricRustle, 0.22f, 0f);
        }

        public void PlayPhoneSecured()
        {
            StopInteraction();
            PlayInteraction(_phoneHandling, 0.24f, 1.1f);
            PlayOneShot(_uiSource, _uiConfirm, 0.82f);
        }

        public void PlayAbort()
        {
            StopMovement();
            StopInteraction();
            PlayOneShot(_uiSource, _uiCancel, 0.86f);
        }

        public void PlayCaught()
        {
            StopMovement();
            StopInteraction();
            PlayOneShot(_gameplaySource, _gasp, 0.42f);
            PlayOneShot(_uiSource, _uiError, 0.78f);
        }

        public void PlayNoPhone()
        {
            StopMovement();
            StopInteraction();
            PlayOneShot(_uiSource, _uiError, 0.58f);
        }

        public void EnterFinalTest()
        {
            if (_musicSource.clip == null)
            {
                return;
            }

            EnsureLoopPlaying(_musicSource);
            StartMusicFade(FinalTestMusicVolume);
        }

        public void PlayFinalSuccess()
        {
            StopMovement();
            StopInteraction();
            PlayInteraction(_phoneHandling, 0.24f, 1.1f);
            PlayOneShot(_uiSource, _sceneClear, 0.78f);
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

        private static AudioClip LoadClip(string root, string fileName)
        {
            var path = root + fileName;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogError(
                    $"[BusStopTutorialAudio] Missing Resources/{path} audio clip.");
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

            StopInteraction();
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

        private void StartMusicFade(float targetVolume)
        {
            if (_musicFadeRoutine != null)
            {
                StopCoroutine(_musicFadeRoutine);
            }

            _musicFadeRoutine = StartCoroutine(FadeMusicTo(targetVolume));
        }

        private IEnumerator FadeMusicTo(float targetVolume)
        {
            var startVolume = _musicSource.volume;
            var elapsed = 0f;
            while (elapsed < MusicFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicSource.volume = Mathf.Lerp(
                    startVolume,
                    targetVolume,
                    Mathf.Clamp01(elapsed / MusicFadeDuration));
                yield return null;
            }

            _musicSource.volume = targetVolume;
            _musicFadeRoutine = null;
        }
    }
}
