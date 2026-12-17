using System;
using UnityEngine;

namespace Echoes
{
    /// <summary>Настройки игрока (громкость, полный экран). Сохраняются в PlayerPrefs сразу при изменении.</summary>
    public static class GameSettings
    {
        private const string MusicKey = "settings.music";
        private const string SfxKey = "settings.sfx";
        private const string FullscreenKey = "settings.fullscreen";

        public static event Action Changed;

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.6f);
            set => SetFloat(MusicKey, value);
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxKey, 0.8f);
            set => SetFloat(SfxKey, value);
        }

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Screen.fullScreen = value;
                Changed?.Invoke();
            }
        }

        public static void Apply()
        {
            Screen.fullScreen = Fullscreen;
            Changed?.Invoke();
        }

        private static void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
