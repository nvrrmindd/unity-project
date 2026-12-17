using UnityEngine;

namespace Echoes
{
    /// <summary>
    /// Показывает или прячет объект в зависимости от флагов сюжета.
    /// Например: монета исчезает после "got_coin", комната краснеет после "portrait_open".
    /// </summary>
    public class FlagVisibility : MonoBehaviour
    {
        [SerializeField] private string showWhenFlag;  // виден только если флаг есть (пусто = всегда)
        [SerializeField] private string hideWhenFlag;  // скрыт, если флаг есть (пусто = никогда)

        private void OnEnable()
        {
            GameState.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            GameState.Changed -= Refresh;
        }

        private void Refresh()
        {
            bool visible = (string.IsNullOrEmpty(showWhenFlag) || GameState.HasFlag(showWhenFlag))
                           && !GameState.HasFlag(hideWhenFlag);

            // Выключаем отрисовку и коллайдеры, а не сам объект — так компонент продолжает слушать события
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true)) c.enabled = visible;
        }
    }
}
