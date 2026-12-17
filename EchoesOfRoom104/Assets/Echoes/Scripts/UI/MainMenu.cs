using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{
    /// <summary>Главное меню. Кнопки вызывают Continue / NewGame / OpenSettings / Quit (настроено в OnClick).</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private Text continueLabel;
        [SerializeField] private SettingsMenu settings;

        private void Start()
        {
            GameUI.EnsureEventSystem();
            GameSettings.Apply();
            GameState.Load();
            GameCursor.Set(CursorStyle.Default);
            AudioManager.Instance.PlayMusic(Sounds.Ambient, 0.9f);

            continueButton.interactable = GameState.HasSave;
            if (GameState.HasSave) continueLabel.text = "Continue - " + GameState.CurrentScene;
        }

        public void Continue()
        {
            SceneManager.LoadScene(GameState.CurrentScene);
        }

        public void NewGame()
        {
            GameState.NewGame();
            SceneManager.LoadScene(GameState.FirstScene);
        }

        public void OpenSettings() => settings.Show();

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
