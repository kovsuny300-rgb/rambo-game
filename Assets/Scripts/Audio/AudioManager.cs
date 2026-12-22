using System.Collections.Generic;
using UnityEngine;
using RamboGame.Data;
using RamboGame.Systems;

namespace RamboGame.Audio
{
    /// <summary>
    /// Centralized AudioManager with Master, Music, and SFX volume controls and SFX polyphony throttling.
    /// Subscribes to GameEvents so gameplay never couples directly to AudioSources.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public float MasterVolume { get; private set; } = 0.85f;
        public float MusicVolume { get; private set; } = 0.55f;
        public float SfxVolume { get; private set; } = 0.85f;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private MusicTrack _currentTrack = MusicTrack.None;
        private readonly Dictionary<SfxType, float> _lastPlayTime = new Dictionary<SfxType, float>();

        public static AudioManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            AudioManager existing = FindFirstObjectByType<AudioManager>();
            if (existing != null)
            {
                Instance = existing;
                return Instance;
            }

            GameObject go = new GameObject("AudioManager");
            Instance = go.AddComponent<AudioManager>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            SaveData save = SaveSystem.Load();
            MasterVolume = save.MasterVolume;
            MusicVolume = save.MusicVolume;
            SfxVolume = save.SfxVolume;
            ApplyVolumes();
        }

        private void OnEnable()
        {
            GameEvents.OnPlaySfx += PlaySfx;
            GameEvents.OnPlayMusic += PlayMusic;
        }

        private void OnDisable()
        {
            GameEvents.OnPlaySfx -= PlaySfx;
            GameEvents.OnPlayMusic -= PlayMusic;
        }

        public void SetVolumes(float master, float music, float sfx)
        {
            MasterVolume = Mathf.Clamp01(master);
            MusicVolume = Mathf.Clamp01(music);
            SfxVolume = Mathf.Clamp01(sfx);
            ApplyVolumes();

            SaveData save = SaveSystem.Load();
            save.MasterVolume = MasterVolume;
            save.MusicVolume = MusicVolume;
            save.SfxVolume = SfxVolume;
            SaveSystem.Save(save);
        }

        private void ApplyVolumes()
        {
            if (_musicSource != null) _musicSource.volume = MasterVolume * MusicVolume;
            if (_sfxSource != null) _sfxSource.volume = MasterVolume * SfxVolume;
        }

        public void PlaySfx(SfxType type)
        {
            if (_sfxSource == null) return;

            float minGap = (type == SfxType.RifleShot || type == SfxType.HeavyMgShot) ? 0.045f : 0.03f;
            if (_lastPlayTime.TryGetValue(type, out float last) && Time.unscaledTime - last < minGap)
            {
                return;
            }
            _lastPlayTime[type] = Time.unscaledTime;

            AudioClip clip = KhmerAudioGenerator.GetSfx(type);
            if (clip != null)
            {
                _sfxSource.PlayOneShot(clip, MasterVolume * SfxVolume);
            }
        }

        public void PlayMusic(MusicTrack track)
        {
            if (_musicSource == null || _currentTrack == track) return;
            _currentTrack = track;

            if (track == MusicTrack.None)
            {
                _musicSource.Stop();
                return;
            }

            AudioClip clip = KhmerAudioGenerator.GetMusic(track);
            if (clip != null)
            {
                _musicSource.clip = clip;
                _musicSource.loop = track != MusicTrack.StageClear && track != MusicTrack.GameOver;
                _musicSource.volume = MasterVolume * MusicVolume;
                _musicSource.Play();
            }
        }
    }
}
