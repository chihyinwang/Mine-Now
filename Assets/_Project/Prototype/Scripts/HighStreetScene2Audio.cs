using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Owns Scene 2's audio presentation. The controller reports semantic
    /// events; this component owns clip choice, source overlap, and mix.
    /// </summary>
    public sealed class HighStreetScene2Audio : MonoBehaviour
    {
        private const string CommonAudioRoot = "Prototype/Audio/Common/";
        private const string SceneAudioRoot = "Prototype/Audio/Scene2/";
        private const float MusicVolume = 0.09f;
        private const float MusicDuringBuskerVolume = 0.06f;
        private const float AmbienceVolume = 0.61f;
        private const float BuskerVolume = 0.11f;
        private const float SummaryMusicVolume = 0.045f;
        private const float SummaryAmbienceVolume = 0.305f;
        private const float SummaryBuskerVolume = 0.055f;
        private const float BuskerFadeDuration = 0.65f;

        private AudioSource _musicSource;
        private AudioSource _ambienceSource;
        private AudioSource _buskerSource;
        private AudioSource _movementSource;
        private AudioSource _interactionSource;
        private AudioSource _worldSource;
        private AudioSource _gameplaySource;
        private AudioSource _uiSource;
        private AudioSource _summaryAccentSource;

        private AudioClip _music;
        private AudioClip _ambience;
        private AudioClip _busker;
        private AudioClip _chairMovement;
        private AudioClip _phoneOnTable;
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
        private Coroutine _buskerFadeRoutine;
        private bool _buskerPlaying;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _musicSource = CreateSource(
                "Scene 2 Tension Music",
                true,
                MusicVolume);
            _ambienceSource = CreateSource(
                "Scene 2 Distant City Walla Ambience",
                true,
                AmbienceVolume);
            _buskerSource = CreateSource(
                "Scene 2 Street Performer Guitar",
                true,
                0f);
            _movementSource = CreateSource(
                "Scene 2 Thief Footsteps",
                true,
                0.17f);
            _interactionSource = CreateSource(
                "Scene 2 Theft Interaction",
                false,
                0.28f);
            _worldSource = CreateSource(
                "Scene 2 Cafe Foley",
                false,
                0.34f);
            _gameplaySource = CreateSource(
                "Scene 2 Gameplay SFX",
                false,
                0.38f);
            _uiSource = CreateSource(
                "Scene 2 UI SFX",
                false,
                0.48f);
            _summaryAccentSource = CreateSource(
                "Scene 2 Summary Accent",
                false,
                0.36f);

            _music = LoadCommonClip("intervention_no_melody_CC_BY_4_0");
            _ambience = LoadSceneClip("glasgow_city_walla_loop_CC0");
            _busker = LoadSceneClip("folk_guitar_busker_CC0");
            _chairMovement = LoadSceneClip("cafe_chair_movement_CC0");
            _phoneOnTable = LoadSceneClip("phone_on_table_CC0");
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
            _buskerSource.clip = _busker;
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
            _buskerFadeRoutine = null;
            StopFootsteps();
            StopInteraction();
            _worldSource.Stop();
            _gameplaySource.Stop();
            _summaryAccentSource.Stop();
            _summaryAccentSource.pitch = 1f;
            _musicSource.volume = MusicVolume;
            _ambienceSource.volume = AmbienceVolume;
            _buskerSource.Stop();
            _buskerSource.volume = 0f;
            _buskerPlaying = false;
            EnsureLoopPlaying(_musicSource);
            EnsureLoopPlaying(_ambienceSource);
        }

        public void SetBuskerPlaying(
            bool playing,
            float playbackOffset,
            bool immediate)
        {
            if (!_initialized || _busker == null)
            {
                return;
            }

            if (playing == _buskerPlaying)
            {
                if (immediate)
                {
                    if (playing)
                    {
                        StartBuskerAt(playbackOffset);
                        _buskerSource.volume = BuskerVolume;
                    }
                    else
                    {
                        _buskerSource.Stop();
                        _buskerSource.volume = 0f;
                    }

                    _musicSource.volume = playing
                        ? MusicDuringBuskerVolume
                        : MusicVolume;
                }
                return;
            }

            _buskerPlaying = playing;
            if (_buskerFadeRoutine != null)
            {
                StopCoroutine(_buskerFadeRoutine);
                _buskerFadeRoutine = null;
            }

            if (playing)
            {
                StartBuskerAt(playbackOffset);
            }

            if (immediate)
            {
                _buskerSource.volume = playing ? BuskerVolume : 0f;
                _musicSource.volume = playing
                    ? MusicDuringBuskerVolume
                    : MusicVolume;
                if (!playing)
                {
                    _buskerSource.Stop();
                }
                return;
            }

            _buskerFadeRoutine = StartCoroutine(FadeBusker(
                playing ? BuskerVolume : 0f,
                !playing,
                playing ? MusicDuringBuskerVolume : MusicVolume));
        }

        public void PlayStart() =>
            PlayOneShot(_uiSource, _uiConfirm, 0.78f);

        public void PlaySelection() =>
            PlayOneShot(_uiSource, _uiSelect, 0.78f);

        public void PlayConfirm() =>
            PlayOneShot(_uiSource, _uiConfirm, 0.82f);

        public void PlayCancel() =>
            PlayOneShot(_uiSource, _uiCancel, 0.84f);

        public void PlayRestart() =>
            PlayOneShot(_uiSource, _uiSelect, 0.7f);

        public void PlayChairMovement() =>
            PlayOneShot(_worldSource, _chairMovement, 0.46f);

        public void PlayPhonePlacedOnTable() =>
            PlayOneShot(_worldSource, _phoneOnTable, 0.58f);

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
            StopFootsteps();
            StopInteraction();
            PlayOneShot(_gameplaySource, _gasp, 0.44f);
            PlayOneShot(_uiSource, _uiError, 0.82f);
        }

        public void EnterSummary(int stars)
        {
            StopFootsteps();
            StopInteraction();
            if (_buskerFadeRoutine != null)
            {
                StopCoroutine(_buskerFadeRoutine);
                _buskerFadeRoutine = null;
            }

            _musicSource.volume = SummaryMusicVolume;
            _ambienceSource.volume = SummaryAmbienceVolume;
            _buskerSource.volume = _buskerSource.isPlaying
                ? SummaryBuskerVolume
                : 0f;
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

        private void StartBuskerAt(float playbackOffset)
        {
            var duration = Mathf.Max(0.01f, _busker.length);
            _buskerSource.time = Mathf.Repeat(
                Mathf.Max(0f, playbackOffset),
                duration);
            if (!_buskerSource.isPlaying)
            {
                _buskerSource.Play();
            }
        }

        private IEnumerator FadeBusker(
            float targetVolume,
            bool stopAtEnd,
            float targetMusicVolume)
        {
            var startVolume = _buskerSource.volume;
            var startMusicVolume = _musicSource.volume;
            var elapsed = 0f;
            while (elapsed < BuskerFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(
                    elapsed / BuskerFadeDuration);
                _buskerSource.volume = Mathf.Lerp(
                    startVolume,
                    targetVolume,
                    progress);
                _musicSource.volume = Mathf.Lerp(
                    startMusicVolume,
                    targetMusicVolume,
                    progress);
                yield return null;
            }

            _buskerSource.volume = targetVolume;
            _musicSource.volume = targetMusicVolume;
            if (stopAtEnd)
            {
                _buskerSource.Stop();
            }
            _buskerFadeRoutine = null;
        }

        private void PlayInteraction(
            AudioClip clip,
            float volume,
            float stopAfter)
        {
            StopInteraction();
            if (clip == null)
            {
                return;
            }

            _interactionSource.clip = clip;
            _interactionSource.volume = volume;
            _interactionSource.Play();
            if (stopAfter > 0f)
            {
                _interactionStopRoutine = StartCoroutine(
                    StopInteractionAfter(stopAfter));
            }
        }

        private IEnumerator StopInteractionAfter(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            _interactionSource.Stop();
            _interactionStopRoutine = null;
        }

        private AudioClip LoadCommonClip(string clipName) =>
            LoadClip(CommonAudioRoot, clipName);

        private AudioClip LoadSceneClip(string clipName) =>
            LoadClip(SceneAudioRoot, clipName);

        private static AudioClip LoadClip(string root, string clipName)
        {
            var clip = Resources.Load<AudioClip>(root + clipName);
            if (clip == null)
            {
                Debug.LogWarning(
                    $"[HighStreetScene2Audio] Missing clip {root}{clipName}.");
            }
            return clip;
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

        private static void EnsureLoopPlaying(AudioSource source)
        {
            if (source != null && source.clip != null && !source.isPlaying)
            {
                source.time = 0f;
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
    }
}
