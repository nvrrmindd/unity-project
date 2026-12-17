using UnityEngine;
using UnityEngine.UI;

namespace Echoes
{
    /// <summary>Окно настроек. Слайдеры и галочка вызывают SetMusic/SetSfx/SetFullscreen (настроено в Inspector).</summary>
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private GameObject window;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private GameObject returnTo; // какое окно открыть после "Back" (может быть пустым)

        public bool IsOpen => window.activeSelf;

        public void Show()
        {
            // WithoutNotify — чтобы не вызвать сохранение просто при открытии окна
            musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
            window.SetActive(true);
        }

        public void Back()
        {
            window.SetActive(false);
            if (returnTo != null) returnTo.SetActive(true);
        }

        public void SetMusic(float value) => GameSettings.MusicVolume = value;

        public void SetSfx(float value) => GameSettings.SfxVolume = value;

        public void SetFullscreen(bool value) => GameSettings.Fullscreen = value;
    }
}
