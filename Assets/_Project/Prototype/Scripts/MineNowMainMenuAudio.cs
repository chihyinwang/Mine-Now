using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MineNow.Prototype
{
    /// <summary>
    /// Small, menu-specific audio surface. It reuses the shared UI language and
    /// keeps input feedback out of the menu presentation/controller code.
    /// </summary>
    internal sealed class MineNowMainMenuAudio : MonoBehaviour
    {
        private const string CommonAudioPath = "Prototype/Audio/Common/";
        private const string MenuMusicPath =
            "Prototype/Audio/MainMenu/nighttime_solitude_CC0";
        private const float MusicVolume = 0.11f;
        private const float MusicFadeInDuration = 1.25f;
        private const float AdjustStepSize = 0.05f;
        private const float MinimumAdjustInterval = 0.055f;

        private AudioSource _musicSource;
        private AudioSource _uiSource;
        private AudioClip _selectClip;
        private AudioClip _confirmClip;
        private AudioClip _cancelClip;
        private GameObject _lastSelection;
        private int _lastAdjustStep = -1;
        private float _lastAdjustAt = float.NegativeInfinity;
        private float _musicAuthoredVolume;
        private Coroutine _musicFade;
        private bool _selectionFeedbackEnabled;

        public void Initialize()
        {
            _selectClip = LoadClip("ui_select_CC0");
            _confirmClip = LoadClip("ui_confirm_CC0");
            _cancelClip = LoadClip("ui_cancel_CC0");

            var musicClip = Resources.Load<AudioClip>(MenuMusicPath);
            if (musicClip == null)
            {
                Debug.LogWarning(
                    "[MINE NOW] Missing main-menu music: " + MenuMusicPath);
            }
            else
            {
                var musicObject = new GameObject("Main Menu Music");
                musicObject.transform.SetParent(transform, false);
                _musicSource = musicObject.AddComponent<AudioSource>();
                _musicSource.clip = musicClip;
                _musicSource.playOnAwake = false;
                _musicSource.loop = true;
                _musicSource.spatialBlend = 0f;
                _musicSource.volume = 0f;
                _musicSource.Play();
                _musicFade = StartCoroutine(FadeMusic(
                    MusicVolume,
                    MusicFadeInDuration,
                    false));
            }

            var sourceObject = new GameObject("Main Menu UI SFX");
            sourceObject.transform.SetParent(transform, false);
            _uiSource = sourceObject.AddComponent<AudioSource>();
            _uiSource.playOnAwake = false;
            _uiSource.loop = false;
            _uiSource.spatialBlend = 0f;
        }

        private void LateUpdate()
        {
            if (!_selectionFeedbackEnabled || EventSystem.current == null)
            {
                return;
            }

            var selected = EventSystem.current.currentSelectedGameObject;
            if (selected == _lastSelection)
            {
                return;
            }

            _lastSelection = selected;
            _lastAdjustStep = -1;
            if (selected != null)
            {
                PlayOneShot(_selectClip, 0.32f);
            }
        }

        public void EnableSelectionFeedback()
        {
            _selectionFeedbackEnabled = true;
            SynchronizeSelection();
        }

        public void SynchronizeSelection()
        {
            _lastSelection = EventSystem.current != null
                ? EventSystem.current.currentSelectedGameObject
                : null;
            _lastAdjustStep = -1;
        }

        public void PlayConfirm() => PlayOneShot(_confirmClip, 0.58f);

        public void PlayCancel() => PlayOneShot(_cancelClip, 0.48f);

        public void PlayStart() => PlayOneShot(_confirmClip, 0.72f);

        public void FadeOutMusic(float duration)
        {
            if (_musicSource == null)
            {
                return;
            }

            if (_musicFade != null)
            {
                StopCoroutine(_musicFade);
            }

            _musicFade = StartCoroutine(FadeMusic(0f, duration, true));
        }

        public void FadeMusicAcrossSceneTransition(float duration)
        {
            if (_musicSource == null)
            {
                return;
            }

            if (_musicFade != null)
            {
                StopCoroutine(_musicFade);
                _musicFade = null;
            }

            var musicObject = _musicSource.gameObject;
            musicObject.transform.SetParent(null, true);
            DontDestroyOnLoad(musicObject);
            musicObject.AddComponent<MineNowMenuMusicTail>().Begin(
                _musicSource,
                _musicAuthoredVolume,
                duration);
            _musicSource = null;
        }

        public void PlayAdjust(float value)
        {
            var step = Mathf.RoundToInt(
                Mathf.Clamp01(value) / AdjustStepSize);
            if (step == _lastAdjustStep)
            {
                return;
            }

            _lastAdjustStep = step;
            if (Time.unscaledTime - _lastAdjustAt < MinimumAdjustInterval)
            {
                return;
            }

            _lastAdjustAt = Time.unscaledTime;
            PlayOneShot(_selectClip, 0.22f);
        }

        private void PlayOneShot(AudioClip clip, float volumeScale)
        {
            if (_uiSource != null && clip != null)
            {
                _uiSource.PlayOneShot(clip, volumeScale);
            }
        }

        private IEnumerator FadeMusic(
            float targetVolume,
            float duration,
            bool stopAtEnd)
        {
            var startVolume = _musicAuthoredVolume;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _musicAuthoredVolume = Mathf.Lerp(
                    startVolume,
                    targetVolume,
                    Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                _musicSource.volume = _musicAuthoredVolume;
                yield return null;
            }

            _musicAuthoredVolume = targetVolume;
            _musicSource.volume = targetVolume;
            if (stopAtEnd)
            {
                _musicSource.Stop();
            }

            _musicFade = null;
        }

        private static AudioClip LoadClip(string clipName)
        {
            var clip = Resources.Load<AudioClip>(CommonAudioPath + clipName);
            if (clip == null)
            {
                Debug.LogWarning(
                    $"[MINE NOW] Missing main-menu audio clip: {clipName}");
            }

            return clip;
        }
    }

    /// <summary>
    /// Keeps only the outgoing music source alive long enough to overlap the
    /// next scene's ambience, then cleans itself up.
    /// </summary>
    internal sealed class MineNowMenuMusicTail : MonoBehaviour
    {
        private AudioSource _source;
        private float _startVolume;
        private float _duration;

        public void Begin(
            AudioSource source,
            float startVolume,
            float duration)
        {
            _source = source;
            _startVolume = startVolume;
            _duration = Mathf.Max(0.05f, duration);
            StartCoroutine(FadeAndDispose());
        }

        private IEnumerator FadeAndDispose()
        {
            var elapsed = 0f;
            while (elapsed < _duration && _source != null)
            {
                elapsed += Time.unscaledDeltaTime;
                _source.volume = Mathf.Lerp(
                    _startVolume,
                    0f,
                    Mathf.Clamp01(elapsed / _duration));
                yield return null;
            }

            if (_source != null)
            {
                _source.volume = 0f;
                _source.Stop();
            }

            Destroy(gameObject);
        }
    }
}
