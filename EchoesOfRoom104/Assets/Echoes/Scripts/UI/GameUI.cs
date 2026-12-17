using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Echoes
{
    /// <summary>
    /// Главный объект интерфейса в каждой игровой сцене (префаб GameUI).
    /// Через него остальные скрипты показывают текст, открывают замок, переходят между сценами.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        public const string MainMenuScene = "MainMenu";

        [SerializeField] private DialogueBox dialogue;
        [SerializeField] private InventoryBar inventory;
        [SerializeField] private Keypad keypad;
        [SerializeField] private ScreenFader fader;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField, TextArea(2, 4)] private string endingTitle = "Day 104.\n<size=40>Alya's finger moved.</size>";

        private bool isTransitioning;

        public static GameUI Instance { get; private set; }

        public DialogueBox Dialogue => dialogue;
        public InventoryBar Inventory => inventory;
        public Keypad Keypad => keypad;

        /// <summary>Пока идёт переход, открыто меню или замок — клики по сцене не работают.</summary>
        public bool IsBusy => isTransitioning || fader.IsBlocking || keypad.IsOpen || pauseMenu.IsOpen;

        private void Awake()
        {
            Instance = this;
            EnsureEventSystem();
        }

        public void Say(string title, string text)
        {
            if (!string.IsNullOrEmpty(text)) dialogue.Show(title, text);
        }

        public void InspectItem(string itemId)
        {
            ItemData item = ItemDatabase.Instance.Get(itemId);
            if (item == null) return;

            AudioManager.Instance.PlaySfx(Sounds.Click);
            Say(item.DisplayName, item.Description);
        }

        /// <summary>Комбинирование: работает в обе стороны (A на B или B на A).</summary>
        public void TryCombine(string firstId, string secondId)
        {
            ItemData first = ItemDatabase.Instance.Get(firstId);
            ItemData second = ItemDatabase.Instance.Get(secondId);

            ItemData recipe = first != null && first.CombineWith == secondId ? first
                            : second != null && second.CombineWith == firstId ? second
                            : null;

            if (recipe == null)
            {
                AudioManager.Instance.PlaySfx(Sounds.Error);
                Say("Inventory", "These two don't go together.");
                return;
            }

            GameState.RemoveItem(firstId);
            GameState.RemoveItem(secondId);
            GameState.AddItem(recipe.CombineResult);
            AudioManager.Instance.PlaySfx(Sounds.Success);
            Say(ItemDatabase.Instance.Get(recipe.CombineResult)?.DisplayName, recipe.CombineText);
        }

        public void GoToScene(string sceneName)
        {
            if (!isTransitioning) StartCoroutine(GoToSceneRoutine(sceneName));
        }

        public void PlayIntro(string sceneName, string title, string thought)
        {
            StartCoroutine(IntroRoutine(sceneName, title, thought));
        }

        public void FinishGame(string title, string text)
        {
            if (!isTransitioning) StartCoroutine(FinishRoutine(title, text));
        }

        public void QuitToMainMenu()
        {
            SceneManager.LoadScene(MainMenuScene);
        }

        private IEnumerator GoToSceneRoutine(string sceneName)
        {
            isTransitioning = true;
            AudioManager.Instance.PlaySfx(Sounds.Transition);
            yield return fader.FadeTo(1f, 0.8f);
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>При входе в сцену: из темноты, при первом визите — титр и мысль героини.</summary>
        private IEnumerator IntroRoutine(string sceneName, string title, string thought)
        {
            isTransitioning = true;
            fader.SetOpaque();

            string visitedFlag = "visited_" + sceneName;
            bool firstVisit = !GameState.HasFlag(visitedFlag);

            if (firstVisit && !string.IsNullOrEmpty(title)) yield return fader.ShowTitle(title, 1.5f);
            GameState.SetFlag(visitedFlag);

            yield return fader.FadeTo(0f, 0.8f);
            isTransitioning = false;

            if (firstVisit) Say("", thought);
        }

        private IEnumerator FinishRoutine(string title, string text)
        {
            isTransitioning = true;
            Say(title, text);

            while (dialogue.IsTyping) yield return null;
            yield return new WaitForSeconds(4f);

            AudioManager.Instance.PlaySfx(Sounds.Success);
            yield return fader.FadeTo(1f, 1.5f);
            yield return fader.ShowTitle(endingTitle, 3f);
            yield return fader.ShowTitle("THE END\n<size=36>Thank you for playing</size>", 2.5f);

            GameState.DeleteSave(); // игра пройдена — следующая начнётся заново
            SceneManager.LoadScene(MainMenuScene);
        }

        /// <summary>EventSystem нужен, чтобы работали кнопки. Модуль зависит от системы ввода в проекте.</summary>
        public static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;

            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }
    }
}
