using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    internal enum BusMotionPhase
    {
        Absent,
        Approaching,
        Stopped,
        Departing
    }

    /// <summary>
    /// Owns Scene 3's audio presentation. The controller reports semantic
    /// gameplay events; this component owns clip choice, source setup, and mix.
    /// </summary>
    public sealed class BusStopScene3Audio : MonoBehaviour
    {
        private const string CommonAudioRoot = "Prototype/Audio/Common/";
        private const string SceneAudioRoot = "Prototype/Audio/Scene3/";
        private const float MusicVolume = 0.09f;
        private const float AmbienceVolume = 0.34f;
        private const float SummaryMusicVolume = 0.045f;
        private const float SummaryAmbienceVolume = 0.17f;
        private const float ArrivalDoorCueTime = 6f;

        private AudioSource _musicSource;
        private AudioSource _ambienceSource;
        private AudioSource _busArrivalSource;
        private AudioSource _busIdleSource;
        private AudioSource _busDepartureSource;
        private AudioSource _queueReactionSource;
        private AudioSource _movementSource;
        private AudioSource _interactionSource;
        private AudioSource _gameplaySource;
        private AudioSource _uiSource;
        private AudioSource _summaryAccentSource;

        private AudioClip _music;
        private AudioClip _ambience;
        private AudioClip _busArrival;
        private AudioClip _busIdle;
        private AudioClip _busDeparture;
        private AudioClip _queueAnnoyedNpc25;
        private AudioClip _queueAnnoyedNpc28;
        private AudioClip _queueAnnoyedNpc13;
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
        private BusMotionPhase _busPhase = BusMotionPhase.Absent;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _musicSource = CreateSource("Scene 3 Tension Music", true, MusicVolume);
            _ambienceSource = CreateSource("Scene 3 Road Ambience", true, AmbienceVolume);
            _busArrivalSource = CreateSource("Scene 3 Bus Arrival", false, 0.3f);
            _busIdleSource = CreateSource("Scene 3 Bus Idle", true, 0.23f);
            _busDepartureSource = CreateSource("Scene 3 Bus Departure", false, 0.28f);
            _queueReactionSource = CreateSource(
                "Scene 3 Queue Reactions",
                false,
                0.336f);
            _movementSource = CreateSource("Scene 3 Footsteps", true, 0.17f);
            _interactionSource = CreateSource("Scene 3 Theft Interaction", false, 0.28f);
            _gameplaySource = CreateSource("Scene 3 Gameplay SFX", false, 0.38f);
            _uiSource = CreateSource("Scene 3 UI SFX", false, 0.48f);
            _summaryAccentSource = CreateSource("Scene 3 Summary Accent", false, 0.36f);

            _music = LoadCommonClip("intervention_no_melody_CC_BY_4_0");
            _ambience = LoadSceneClip("urban_traffic_loop_CC0");
            _busArrival = LoadSceneClip("bus_arrival_door_CC0");
            _busIdle = LoadSceneClip("bus_idle_loop_CC0");
            _busDeparture = LoadSceneClip("bus_accelerate_depart_CC0");
            _queueAnnoyedNpc25 = LoadSceneClip("queue_annoyed_npc25_CC0");
            _queueAnnoyedNpc28 = LoadSceneClip("queue_annoyed_npc28_CC0");
            _queueAnnoyedNpc13 = LoadSceneClip("queue_annoyed_npc13_CC0");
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
            StopFootsteps();
            StopInteraction();
            StopBusSources();
            _queueReactionSource.Stop();
            _gameplaySource.Stop();
            _summaryAccentSource.Stop();
            _summaryAccentSource.pitch = 1f;
            _musicSource.volume = MusicVolume;
            _ambienceSource.volume = AmbienceVolume;
            _busPhase = BusMotionPhase.Absent;
            EnsureLoopPlaying(_musicSource);
            EnsureLoopPlaying(_ambienceSource);
        }

        internal void UpdateWorld(
            BusMotionPhase phase,
            float phaseElapsed,
            float phaseDuration,
            float busPositionX)
        {
            if (!_initialized)
            {
                return;
            }

            UpdateBusPan(phase, busPositionX);
            if (phase == _busPhase)
            {
                return;
            }

            _busPhase = phase;
            switch (phase)
            {
                case BusMotionPhase.Approaching:
                    StopBusSources();
                    var arrivalOffset = Mathf.Max(
                        0f,
                        ArrivalDoorCueTime - Mathf.Max(0f, phaseDuration));
                    PlayClipAt(
                        _busArrivalSource,
                        _busArrival,
                        arrivalOffset + Mathf.Max(0f, phaseElapsed),
                        false);
                    break;
                case BusMotionPhase.Stopped:
                    _busDepartureSource.Stop();
                    PlayClipAt(
                        _busIdleSource,
                        _busIdle,
                        Mathf.Max(0f, phaseElapsed),
                        true);
                    break;
                case BusMotionPhase.Departing:
                    _busArrivalSource.Stop();
                    _busIdleSource.Stop();
                    PlayClipAt(
                        _busDepartureSource,
                        _busDeparture,
                        Mathf.Max(0f, phaseElapsed),
                        false);
                    break;
                default:
                    StopBusSources();
                    break;
            }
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

        internal void PlayQueueAnnoyance(string spriteId, float worldX)
        {
            AudioClip clip;
            float volumeScale;
            switch (spriteId)
            {
                case "npc-25-jacket":
                    clip = _queueAnnoyedNpc25;
                    volumeScale = 0.7f;
                    break;
                case "npc-28-coat":
                    clip = _queueAnnoyedNpc28;
                    volumeScale = 0.68f;
                    break;
                case "npc-13":
                    clip = _queueAnnoyedNpc13;
                    volumeScale = 0.58f;
                    break;
                default:
                    return;
            }

            _queueReactionSource.panStereo = Mathf.Clamp(
                worldX / 10.5f,
                -1f,
                1f) * 0.3f;
            PlayOneShot(_queueReactionSource, clip, volumeScale);
        }

        public void EnterSummary(int stars)
        {
            StopFootsteps();
            StopInteraction();
            StopBusSources();
            _queueReactionSource.Stop();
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

        private void StopBusSources()
        {
            _busArrivalSource?.Stop();
            _busIdleSource?.Stop();
            _busDepartureSource?.Stop();
        }

        private void UpdateBusPan(BusMotionPhase phase, float busPositionX)
        {
            var pan = phase == BusMotionPhase.Absent
                ? 0f
                : Mathf.Clamp(busPositionX / 10.5f, -1f, 1f) * 0.35f;
            _busArrivalSource.panStereo = pan;
            _busIdleSource.panStereo = pan;
            _busDepartureSource.panStereo = pan;
        }

        private static void PlayClipAt(
            AudioSource source,
            AudioClip clip,
            float playbackOffset,
            bool loop)
        {
            if (source == null || clip == null)
            {
                return;
            }

            source.Stop();
            source.clip = clip;
            source.loop = loop;
            source.time = loop
                ? Mathf.Repeat(playbackOffset, Mathf.Max(0.01f, clip.length))
                : Mathf.Clamp(
                    playbackOffset,
                    0f,
                    Mathf.Max(0f, clip.length - 0.01f));
            source.Play();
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
