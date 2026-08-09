using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Owns Scene 4's street, operative, collision, reaction, UI, and result mix.
    /// </summary>
    public sealed class PhoneSnatchScene4Audio : MonoBehaviour
    {
        private const string CommonAudioRoot = "Prototype/Audio/Common/";
        private const string SceneAudioRoot = "Prototype/Audio/Scene4/";
        private const float MusicVolume = 0.045f;
        private const float AmbienceVolume = 0.42f;
        private const float SummaryMusicVolume = 0.025f;
        private const float SummaryAmbienceVolume = 0.21f;

        private AudioSource _musicSource;
        private AudioSource _ambienceSource;
        private AudioSource _movementSource;
        private AudioSource _interactionSource;
        private AudioSource _eventSource;
        private AudioSource _reactionSource;
        private AudioSource _uiSource;
        private AudioSource _summaryAccentSource;

        private AudioClip _music;
        private AudioClip _ambience;
        private AudioClip _mopedPass;
        private AudioClip _footsteps;
        private AudioClip _fabricRustle;
        private AudioClip _phoneHandling;
        private AudioClip _collision;
        private AudioClip _bodyFall;
        private AudioClip _gasp;
        private AudioClip _uiSelect;
        private AudioClip _uiConfirm;
        private AudioClip _uiCancel;
        private AudioClip _uiError;
        private AudioClip _fullMastery;
        private AudioClip _sceneClear;

        private Coroutine _interactionStopRoutine;
        private Coroutine _collisionReactionRoutine;
        private bool _incidentImpactPlayed;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _musicSource = CreateSource("Scene 4 Tension Music", true, MusicVolume);
            _ambienceSource = CreateSource("Scene 4 Busy Street Ambience", true, AmbienceVolume);
            _movementSource = CreateSource("Scene 4 Operative Movement", false, 0.18f);
            _interactionSource = CreateSource("Scene 4 Snatch Interaction", false, 0.28f);
            _eventSource = CreateSource("Scene 4 Traffic Events", false, 0.34f);
            _reactionSource = CreateSource("Scene 4 Reactions", false, 0.34f);
            _uiSource = CreateSource("Scene 4 UI SFX", false, 0.48f);
            _summaryAccentSource = CreateSource("Scene 4 Summary Accent", false, 0.36f);

            _music = LoadCommonClip("intervention_no_melody_CC_BY_4_0");
            _ambience = LoadSceneClip("london_busy_street_CC0");
            _mopedPass = LoadSceneClip("moped_pass_by_CC0");
            _collision = LoadSceneClip("traffic_collision_clank_CC0");
            _bodyFall = LoadSceneClip("light_body_fall_CC0");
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

            _musicSource.clip = _music;
            _ambienceSource.clip = _ambience;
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
            _collisionReactionRoutine = null;
            _incidentImpactPlayed = false;
            StopOperativeMovement();
            StopInteraction();
            _eventSource.Stop();
            _reactionSource.Stop();
            _summaryAccentSource.Stop();
            _summaryAccentSource.pitch = 1f;
            _musicSource.volume = MusicVolume;
            _ambienceSource.volume = AmbienceVolume;
            EnsureLoopPlaying(_musicSource);
            EnsureLoopPlaying(_ambienceSource);
        }

        public void PlayStart() => PlayOneShot(_uiSource, _uiConfirm, 0.82f);

        public void PlayConfirm() => PlayOneShot(_uiSource, _uiConfirm, 0.82f);

        public void PlaySelection() => PlayOneShot(_uiSource, _uiSelect, 0.78f);

        public void PlayCancel() => PlayOneShot(_uiSource, _uiCancel, 0.84f);

        public void PlayRestart() => PlayOneShot(_uiSource, _uiSelect, 0.7f);

        public void StartIntercept(bool rider)
        {
            StopOperativeMovement();
            _movementSource.loop = !rider;
            _movementSource.clip = rider ? _mopedPass : _footsteps;
            _movementSource.volume = rider ? 0.16f : 0.17f;
            if (_movementSource.clip != null)
            {
                _movementSource.time = 0f;
                _movementSource.Play();
            }
            PlayOneShot(_uiSource, _uiConfirm, 0.8f);
        }

        public void StopOperativeMovement()
        {
            if (_movementSource != null)
            {
                _movementSource.Stop();
                _movementSource.loop = false;
            }
        }

        public void StartRunnerEscape()
        {
            StopOperativeMovement();
            _movementSource.loop = true;
            _movementSource.clip = _footsteps;
            _movementSource.volume = 0.17f;
            if (_movementSource.clip != null)
            {
                _movementSource.time = 0f;
                _movementSource.Play();
            }
        }

        public void PlayAbort()
        {
            StopOperativeMovement();
            StopInteraction();
            PlayOneShot(_uiSource, _uiCancel, 0.88f);
        }

        public void PlaySuccess()
        {
            StartCoroutine(PlaySuccessFoley());
            PlayOneShot(_reactionSource, _gasp, 0.32f);
            PlayOneShot(_uiSource, _uiConfirm, 0.86f);
        }

        public void PlayCaught()
        {
            StopOperativeMovement();
            StopInteraction();
            PlayOneShot(_reactionSource, _gasp, 0.44f);
            PlayOneShot(_uiSource, _uiError, 0.84f);
        }

        public void PlayMissed()
        {
            StopOperativeMovement();
            StopInteraction();
            PlayOneShot(_uiSource, _uiError, 0.58f);
        }

        public void PlayNoPhone()
        {
            StopOperativeMovement();
            StopInteraction();
            PlayOneShot(_uiSource, _uiError, 0.64f);
        }

        public void UpdateTrafficIncident(
            bool active,
            float incidentTime,
            float impactTime)
        {
            if (!active || _incidentImpactPlayed || incidentTime < impactTime)
            {
                return;
            }

            _incidentImpactPlayed = true;
            PlayOneShot(_eventSource, _collision, 0.88f);
            _collisionReactionRoutine = StartCoroutine(PlayCollisionReaction());
        }

        public void PlayBodyFall()
        {
            PlayOneShot(_eventSource, _bodyFall, 0.68f);
        }

        public void EnterSummary(int stars)
        {
            StopOperativeMovement();
            StopInteraction();
            _musicSource.volume = SummaryMusicVolume;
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

        private void StopInteraction()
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
                Debug.LogError($"[PhoneSnatchScene4Audio] Missing Resources/{path} audio clip.");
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

        private IEnumerator PlaySuccessFoley()
        {
            PlayInteraction(_fabricRustle, 0.2f, 0f);
            yield return new WaitForSecondsRealtime(0.18f);
            PlayInteraction(_phoneHandling, 0.24f, 1.1f);
        }

        private IEnumerator PlayCollisionReaction()
        {
            yield return new WaitForSecondsRealtime(0.16f);
            PlayOneShot(_reactionSource, _gasp, 0.24f);
            _collisionReactionRoutine = null;
        }
    }
}
