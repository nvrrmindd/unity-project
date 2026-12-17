using UnityEngine;

namespace Echoes
{
    /// <summary>Меню паузы: продолжить, настройки, выход в главное меню (кнопки настроены в OnClick).</summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject window;
        [SerializeField] private SettingsMenu settings;

        public bool IsOpen => window.activeSelf || settings.IsOpen;

        public void Open() => window.SetActive(true);

        public void Resume() => window.SetActive(false);

        public void OpenSettings()
        {
            window.SetActive(false);
            settings.Show();
        }

        public void QuitToMainMenu()
        {
            window.SetActive(false);
            GameUI.Instance.QuitToMainMenu(); // прогресс уже сохранён
        }
    }
}
