using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echoes
{
    /// <summary>
    /// Настройки сцены-локации: название (титр при первом входе), мысль героини и музыка.
    /// При старте сцены запоминает её в сохранении, чтобы Continue вернул игрока сюда.
    /// </summary>
    public class SceneInfo : MonoBehaviour
    {
        [SerializeField, TextArea(2, 3)] private string title;
        [SerializeField, TextArea(2, 4)] private string firstThought;
        [SerializeField] private string music = Sounds.Ambient;
        [SerializeField] private float musicPitch = 1f;

        private void Start()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            GameState.SetScene(sceneName);
            GameCursor.Set(CursorStyle.Default);
            AudioManager.Instance.PlayMusic(music, musicPitch);
            GameUI.Instance.PlayIntro(sceneName, title, firstThought);
        }
    }
}
