using System;
using UnityEngine;

namespace Echoes
{
    /// <summary>
    /// Головоломка "кликни объекты в правильном порядке" (сцена воспоминания).
    /// Слушает событие Hotspot.Clicked и сравнивает имя объекта с нужным порядком.
    /// </summary>
    public class SequencePuzzle : MonoBehaviour
    {
        [SerializeField] private string[] order;     // имена объектов по порядку
        [SerializeField] private string doneFlag;
        [SerializeField, TextArea(2, 4)] private string successText;
        [SerializeField, TextArea(2, 4)] private string failText;

        private int step;

        private void OnEnable() => Hotspot.Clicked += OnHotspotClicked;

        private void OnDisable() => Hotspot.Clicked -= OnHotspotClicked;

        private void OnHotspotClicked(Hotspot hotspot)
        {
            if (GameState.HasFlag(doneFlag)) return;
            if (Array.IndexOf(order, hotspot.name) < 0) return; // объект не из этой головоломки

            if (hotspot.name == order[step])
            {
                step++;
                if (step == order.Length)
                {
                    GameState.SetFlag(doneFlag);
                    AudioManager.Instance.PlaySfx(Sounds.Success);
                    GameUI.Instance.Say("", successText);
                }
                return;
            }

            // Ошибка: начинаем заново (если кликнули первый объект — он и есть начало)
            bool wasInProgress = step > 0;
            step = hotspot.name == order[0] ? 1 : 0;
            if (wasInProgress)
            {
                AudioManager.Instance.PlaySfx(Sounds.Error);
                GameUI.Instance.Say("", failText);
            }
        }
    }
}
