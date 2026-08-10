using System.Collections;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Owns Scene 1's complete audio presentation. The scene controller decides
    /// when semantic events happen; this module owns clip choice, source setup,
    /// overlap, and mix levels.
    /// </summary>
    public sealed class SupermarketScene1Audio : MonoBehaviour
    {
        private const string AudioRoot = "Prototype/Audio/Scene1/";
        private const float MusicVolume = 0.09f;
        private const float AmbienceVolume = 0.47f;
        private const float CheckoutVolume = 0.12f;
        private const float SummaryMusicVolume = 0.045f;
        private const float SummaryAmbienceVolume = 0.235f;
        private const float SummaryCheckoutVolume = 0.06f;

        private static readonly float[] CartIntervals = { 19f, 27f, 23f, 31f };

        private AudioSource _musicSource;
        private AudioSource _ambienceSource;
        private AudioSource _checkoutSource;
        private AudioSource _movementSource;
        private AudioSource _interactionSource;
        private AudioSource _gameplaySource;
        private AudioSource _uiSource;
        private AudioSource _summaryAccentSource;

        private AudioClip _music;
        private AudioClip _ambience;
        private AudioClip _checkout;
        private AudioClip _shoppingCart;
        private AudioClip _footsteps;
        private AudioClip _phoneHandling;
        private AudioClip _fabricRustle;
        private AudioClip _gasp;
        private AudioClip _uiSelect;
        private AudioClip _uiConfirm;
        private AudioClip _uiCancel;
        private AudioClip _uiError;
        private AudioClip _fullMastery;
        private AudioClip _sceneClear;

        private Coroutine _interactionStopRoutine;
        private float _cartElapsed;
        private int _cartIntervalIndex;
        private bool _initialized;

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _musicSource = CreateSource("Scene 1 Music", true, MusicVolume);
            _ambienceSource = CreateSource("Scene 1 Supermarket Ambience", true, AmbienceVolume);
            _checkoutSource = CreateSource("Scene 1 Checkout Ambience", true, CheckoutVolume);
            _movementSource = CreateSource("Scene 1 Movement", true, 0.2f);
            _interactionSource = CreateSource("Scene 1 Theft Interaction", false, 0.3f);
            _gameplaySource = CreateSource("Scene 1 Gameplay SFX", false, 0.42f);
            _uiSource = CreateSource("Scene 1 UI SFX", false, 0.52f);
            _summaryAccentSource = CreateSource("Scene 1 Summary Accent", false, 0.38f);

            _music = LoadClip("intervention_no_melody_CC_BY_4_0");
            _ambience = LoadClip("supermarket_ambience_CC0");
            _checkout = LoadClip("self_checkout_CC0");
            _shoppingCart = LoadClip("shopping_cart_CC0");
            _footsteps = LoadClip("footsteps_concrete_CC0");
            _phoneHandling = LoadClip("phone_handling_CC0");
            _fabricRustle = LoadClip("fabric_rustle_CC0");
            _gasp = LoadClip("gasp_CC0");
            _uiSelect = LoadClip("ui_select_CC0");
            _uiConfirm = LoadClip("ui_confirm_CC0");
            _uiCancel = LoadClip("ui_cancel_CC0");
            _uiError = LoadClip("ui_error_CC0");
            _fullMastery = LoadClip("full_mastery_sting_CC0");
            _sceneClear = LoadClip("scene_clear_two_note_CC0");

            _musicSource.clip = _music;
            _ambienceSource.clip = _ambience;
            _checkoutSource.clip = _checkout;
            ResetForGameplay();
        }

        public void ResetForGameplay()
        {
            if (!_initialized)
            {
                return;
            }

            StopFootsteps();
            StopInteraction();
            _summaryAccentSource.Stop();
            _summaryAccentSource.pitch = 1f;
            _musicSource.volume = MusicVolume;
            _ambienceSource.volume = AmbienceVolume;
            _checkoutSource.volume = CheckoutVolume;
            _cartElapsed = 0f;
            _cartIntervalIndex = 0;
            EnsureLoopPlaying(_musicSource);
            EnsureLoopPlaying(_ambienceSource);
            EnsureLoopPlaying(_checkoutSource);
        }

        public void PlaySelection() => PlayOneShot(_uiSource, _uiSelect, 0.82f);

        public void PlayConfirm() => PlayOneShot(_uiSource, _uiConfirm, 0.86f);

        public void PlayCancel() => PlayOneShot(_uiSource, _uiCancel, 0.9f);

        public void PlayRestart() => PlayOneShot(_uiSource, _uiSelect, 0.78f);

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
            PlayInteraction(_fabricRustle, 0.25f, 0f);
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
            PlayInteraction(_phoneHandling, 0.28f, 1.15f);
            PlayOneShot(_uiSource, _uiConfirm, 0.94f);
        }

        public void PlayNoPhone()
        {
            StopInteraction();
            PlayOneShot(_uiSource, _uiError, 0.72f);
        }

        public void PlayCaught()
        {
            StopInteraction();
            PlayOneShot(_gameplaySource, _gasp, 0.48f);
            PlayOneShot(_uiSource, _uiError, 0.9f);
        }

        public void PlayMissingPhoneReaction()
        {
            PlayOneShot(_gameplaySource, _gasp, 0.34f);
        }

        public void EnterSummary(int stars)
        {
            StopFootsteps();
            StopInteraction();
            _musicSource.volume = SummaryMusicVolume;
            _ambienceSource.volume = SummaryAmbienceVolume;
            _checkoutSource.volume = SummaryCheckoutVolume;
            if (stars <= 0)
            {
                PlayOneShot(_uiSource, _uiError, 0.48f);
                _summaryAccentSource.pitch = 0.62f;
                PlayOneShot(_summaryAccentSource, _uiError, 0.42f);
                return;
            }

            PlayOneShot(
                _uiSource,
                stars >= 3 ? _fullMastery : _sceneClear,
                stars >= 3 ? 0.85f : 0.82f);
        }

        public void EnterFailure()
        {
            StopFootsteps();
            StopInteraction();
            _musicSource.volume = SummaryMusicVolume;
            _ambienceSource.volume = SummaryAmbienceVolume;
            _checkoutSource.volume = SummaryCheckoutVolume;
            PlayOneShot(_uiSource, _uiError, 0.9f);
        }

        private void Update()
        {
            if (!_initialized || Time.timeScale <= 0f || _shoppingCart == null)
            {
                return;
            }

            _cartElapsed += Time.deltaTime;
            if (_cartElapsed < CartIntervals[_cartIntervalIndex])
            {
                return;
            }

            _cartElapsed = 0f;
            _cartIntervalIndex = (_cartIntervalIndex + 1) % CartIntervals.Length;
            PlayOneShot(_gameplaySource, _shoppingCart, 0.28f);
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

        private static AudioClip LoadClip(string fileName)
        {
            var path = AudioRoot + fileName;
            var clip = Resources.Load<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogError($"[SupermarketScene1Audio] Missing Resources/{path} audio clip.");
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

        private static void PlayOneShot(AudioSource source, AudioClip clip, float volumeScale)
        {
            if (source != null && clip != null)
            {
                source.PlayOneShot(clip, volumeScale);
            }
        }

        private void PlayInteraction(AudioClip clip, float volume, float maximumSeconds)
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
