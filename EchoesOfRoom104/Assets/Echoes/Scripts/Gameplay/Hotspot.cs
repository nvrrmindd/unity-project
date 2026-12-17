using System;
using UnityEngine;

namespace Echoes
{
    /// <summary>Что делает объект при взаимодействии.</summary>
    public enum HotspotAction
    {
        Inspect,   // просто показать описание
        Pickup,    // по клику дать предмет (один раз)
        UseItem,   // нужно перетащить на объект определённый предмет
        CodeLock,  // по клику открыть кодовый замок
        Finish,    // последний объект игры: показать текст и концовку
    }

    /// <summary>
    /// Главный компонент игры: любой кликабельный объект (кровать, дверь, автомат...).
    /// Всё настраивается в Inspector — новый объект или головоломку можно добавить без кода.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Hotspot : MonoBehaviour
    {
        /// <summary>Событие клика по любому объекту (его слушает SequencePuzzle).</summary>
        public static event Action<Hotspot> Clicked;

        [Header("Info")]
        [SerializeField] private string displayName = "Object";
        [SerializeField, TextArea(2, 4)] private string[] lines = { "..." };

        [Header("Action")]
        [SerializeField] private HotspotAction action = HotspotAction.Inspect;
        [SerializeField] private string requiredItem;   // для UseItem
        [SerializeField] private string code;           // для CodeLock
        [SerializeField] private string rewardItem;     // что получит игрок после действия
        [SerializeField] private string doneFlag;       // флаг "действие выполнено"
        [SerializeField, TextArea(2, 4)] private string actionText;   // текст в момент успеха
        [SerializeField, TextArea(2, 4)] private string lockedText;   // подсказка, пока действие не выполнено
        [SerializeField, TextArea(2, 4)] private string[] doneLines;  // описание после выполнения

        [Header("Condition")]
        [SerializeField] private string requiredFlag;   // объект «работает» только после этого флага
        [SerializeField, TextArea(2, 4)] private string notReadyText;

        [Header("Go to scene")]
        [SerializeField] private string targetScene;    // после выполнения действия клик ведёт в эту сцену

        [Header("Sound")]
        [SerializeField] private string clickSound = Sounds.Click;

        private SpriteRenderer spriteRenderer;
        private int lineIndex;

        public string DisplayName => displayName;
        public int SortingOrder => spriteRenderer.sortingOrder;

        /// <summary>Inspect и Finish не нужно «выполнять», остальным нужен флаг.</summary>
        private bool IsDone => action == HotspotAction.Inspect || action == HotspotAction.Finish || GameState.HasFlag(doneFlag);

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            SetHighlighted(false);
        }

        public void SetHighlighted(bool highlighted)
        {
            float brightness = highlighted ? 1f : 0.85f;
            spriteRenderer.color = new Color(brightness, brightness, brightness, 1f);
        }

        /// <summary>Игрок кликнул по объекту.</summary>
        public void OnClick()
        {
            GameUI ui = GameUI.Instance;
            AudioManager.Instance.PlaySfx(clickSound);

            if (!string.IsNullOrEmpty(requiredFlag) && !GameState.HasFlag(requiredFlag))
            {
                ui.Say(displayName, notReadyText);
            }
            else if (action == HotspotAction.Finish)
            {
                ui.FinishGame(displayName, actionText);
            }
            else if (!IsDone && action == HotspotAction.Pickup)
            {
                CompleteAction();
            }
            else if (!IsDone && action == HotspotAction.CodeLock)
            {
                ui.Keypad.Open(displayName, TryCode);
            }
            else if (!IsDone && action == HotspotAction.UseItem)
            {
                ui.Say(displayName, lockedText);
            }
            else if (!string.IsNullOrEmpty(targetScene))
            {
                ui.GoToScene(targetScene);
            }
            else
            {
                ui.Say(displayName, NextLine());
            }

            Clicked?.Invoke(this);
        }

        /// <summary>Игрок перетащил на объект предмет из инвентаря.</summary>
        public void OnItemUsed(string itemId)
        {
            bool fits = action == HotspotAction.UseItem && !IsDone && itemId == requiredItem
                        && (string.IsNullOrEmpty(requiredFlag) || GameState.HasFlag(requiredFlag));

            if (fits)
            {
                GameState.RemoveItem(itemId);
                CompleteAction();
            }
            else
            {
                AudioManager.Instance.PlaySfx(Sounds.Error);
                GameUI.Instance.Say(displayName, "That doesn't work here.");
            }
        }

        private bool TryCode(string enteredCode)
        {
            if (enteredCode != code) return false;

            GameUI.Instance.Keypad.Close();
            CompleteAction();
            return true;
        }

        private void CompleteAction()
        {
            GameState.SetFlag(doneFlag);
            GameState.AddItem(rewardItem);

            AudioManager.Instance.PlaySfx(action == HotspotAction.Pickup ? Sounds.Pickup : Sounds.Unlock);
            GameUI.Instance.Say(displayName, actionText);
        }

        /// <summary>Описания по кругу. После выполнения действия — другие (doneLines).</summary>
        private string NextLine()
        {
            string[] current = !IsDone || doneLines == null || doneLines.Length == 0 || action == HotspotAction.Inspect
                ? lines
                : doneLines;

            if (current == null || current.Length == 0) return "...";
            string line = current[lineIndex % current.Length];
            lineIndex++;
            return line;
        }
    }
}
