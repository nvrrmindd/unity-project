using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{
    /// <summary>Имена звуков из папки Resources/Audio.</summary>
    public static class Sounds
    {
        public const string Ambient = "music_ambient";
        public const string Rain = "music_rain";
        public const string Click = "sfx_click";
        public const string Pickup = "sfx_pickup";
        public const string Success = "sfx_success";
        public const string Error = "sfx_error";
        public const string Transition = "sfx_transition";
        public const string Unlock = "sfx_unlock";
        public const string Heartbeat = "sfx_heartbeat";
    }

    /// <summary>
    /// Синглтон для музыки и звуков. Живёт между сценами (DontDestroyOnLoad),
    /// поэтому музыка не обрывается при переходе. Громкость берёт из GameSettings.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;

        private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        private AudioSource musicSource;
        private AudioSource sfxSource;

        public static AudioManager Instance
        {
            get
            {
                if (instance == null) new GameObject("Audio Manager").AddComponent<AudioManager>();
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            sfxSource = gameObject.AddComponent<AudioSource>();

            GameSettings.Changed += ApplyVolume;
            ApplyVolume();
        }

        private void OnDestroy()
        {
            if (instance == this) GameSettings.Changed -= ApplyVolume;
        }

        public void PlayMusic(string clipName, float pitch = 1f)
        {
            AudioClip clip = GetClip(clipName);
            if (clip == null) return;

            musicSource.pitch = pitch;
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.Play();
        }

        public void PlaySfx(string clipName)
        {
            AudioClip clip = GetClip(clipName);
            if (clip != null) sfxSource.PlayOneShot(clip);
        }

        private void ApplyVolume()
        {
            musicSource.volume = GameSettings.MusicVolume;
            sfxSource.volume = GameSettings.SfxVolume;
        }

        private AudioClip GetClip(string clipName)
        {
            if (string.IsNullOrEmpty(clipName)) return null;

            if (!cache.TryGetValue(clipName, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>("Audio/" + clipName);
                cache[clipName] = clip;
            }
            return clip;
        }
    }
}
