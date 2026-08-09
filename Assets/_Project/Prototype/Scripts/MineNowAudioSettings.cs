using System;
using UnityEngine;

namespace MineNow.Prototype
{
    /// <summary>
    /// Persistent player audio preferences. Existing prototype scenes author their
    /// own relative source volumes; the runtime binder preserves those mixes and
    /// applies the player's Music / SFX multipliers on top.
    /// </summary>
    public static class MineNowAudioSettings
    {
        private const string MasterKey = "MineNow.Audio.Master";
        private const string MusicKey = "MineNow.Audio.Music";
        private const string SoundEffectsKey = "MineNow.Audio.SoundEffects";
        private const string RuntimeObjectName = "[MINE NOW] Player Settings";

        private const float DefaultMaster = 0.8f;
        private const float DefaultMusic = 0.65f;
        private const float DefaultSoundEffects = 0.85f;

        private static bool _loaded;
        private static float _master;
        private static float _music;
        private static float _soundEffects;

        public static float Master
        {
            get
            {
                EnsureLoaded();
                return _master;
            }
        }

        public static float Music
        {
            get
            {
                EnsureLoaded();
                return _music;
            }
        }

        public static float SoundEffects
        {
            get
            {
                EnsureLoaded();
                return _soundEffects;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeRuntime()
        {
            EnsureLoaded();
            AudioListener.volume = _master;

            if (GameObject.Find(RuntimeObjectName) != null)
            {
                return;
            }

            var settingsObject = new GameObject(RuntimeObjectName);
            UnityEngine.Object.DontDestroyOnLoad(settingsObject);
            settingsObject.AddComponent<MineNowAudioSettingsRuntime>();
        }

        public static void SetMaster(float value)
        {
            EnsureLoaded();
            _master = Mathf.Clamp01(value);
            AudioListener.volume = _master;
            PlayerPrefs.SetFloat(MasterKey, _master);
            PlayerPrefs.Save();
        }

        public static void SetMusic(float value)
        {
            EnsureLoaded();
            _music = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicKey, _music);
            PlayerPrefs.Save();
        }

        public static void SetSoundEffects(float value)
        {
            EnsureLoaded();
            _soundEffects = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SoundEffectsKey, _soundEffects);
            PlayerPrefs.Save();
        }

        private static void EnsureLoaded()
        {
            if (_loaded)
            {
                return;
            }

            _loaded = true;
            _master = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, DefaultMaster));
            _music = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, DefaultMusic));
            _soundEffects = Mathf.Clamp01(
                PlayerPrefs.GetFloat(SoundEffectsKey, DefaultSoundEffects));
        }
    }

    internal enum MineNowAudioCategory
    {
        Music,
        SoundEffects
    }

    internal sealed class MineNowAudioSettingsRuntime : MonoBehaviour
    {
        private float _nextScanAt;

        private void Update()
        {
            if (Time.unscaledTime < _nextScanAt)
            {
                return;
            }

            _nextScanAt = Time.unscaledTime + 0.25f;
            var sources = FindObjectsByType<AudioSource>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            foreach (var source in sources)
            {
                if (source == null ||
                    source.GetComponent<MineNowAudioSourceVolumeBinding>() != null)
                {
                    continue;
                }

                var binding = source.gameObject.AddComponent<
                    MineNowAudioSourceVolumeBinding>();
                binding.Initialize(source, GetCategory(source.gameObject.name));
            }
        }

        private static MineNowAudioCategory GetCategory(string sourceName)
        {
            if (sourceName.IndexOf("music", StringComparison.OrdinalIgnoreCase) >= 0 ||
                sourceName.IndexOf("busker", StringComparison.OrdinalIgnoreCase) >= 0 ||
                sourceName.IndexOf("guitar", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return MineNowAudioCategory.Music;
            }

            return MineNowAudioCategory.SoundEffects;
        }
    }

    internal sealed class MineNowAudioSourceVolumeBinding : MonoBehaviour
    {
        private const float VolumeEpsilon = 0.0001f;

        private AudioSource _source;
        private MineNowAudioCategory _category;
        private float _authoredVolume;
        private float _lastAppliedVolume;
        private bool _initialized;

        public void Initialize(AudioSource source, MineNowAudioCategory category)
        {
            _source = source;
            _category = category;
            _authoredVolume = source.volume;
            _lastAppliedVolume = source.volume;
            _initialized = true;
            ApplyPlayerVolume();
        }

        private void LateUpdate()
        {
            if (!_initialized || _source == null)
            {
                return;
            }

            // Scene audio controllers are free to keep animating source.volume.
            // A difference from our previous output means they supplied a new
            // authored value, which becomes the next value to scale.
            if (Mathf.Abs(_source.volume - _lastAppliedVolume) > VolumeEpsilon)
            {
                _authoredVolume = Mathf.Clamp01(_source.volume);
            }

            ApplyPlayerVolume();
        }

        private void ApplyPlayerVolume()
        {
            var playerVolume = _category == MineNowAudioCategory.Music
                ? MineNowAudioSettings.Music
                : MineNowAudioSettings.SoundEffects;
            _lastAppliedVolume = _authoredVolume * playerVolume;
            _source.volume = _lastAppliedVolume;
        }
    }
}
