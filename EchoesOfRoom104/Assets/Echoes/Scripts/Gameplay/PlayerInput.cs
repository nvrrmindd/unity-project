using UnityEngine;
using UnityEngine.EventSystems;

namespace Echoes
{
    /// <summary>
    /// Ввод игрока в игровых сценах:
    /// наведение (подсветка, подсказка, курсор), клик по объекту,
    /// клик по предмету (осмотр) и перетаскивание предмета на объект или на другой предмет.
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        private const float DragThreshold = 12f; // пикселей: меньше — клик, больше — перетаскивание

        private Camera mainCamera;
        private Hotspot hovered;
        private string pressedItem;
        private int pressedSlot = -1;
        private Vector2 pressPosition;
        private bool isDragging;

        private void Start()
        {
            mainCamera = Camera.main;
        }

        private void Update()
        {
            GameUI ui = GameUI.Instance;
            Vector2 pointer = PointerInput.Position;

            if (ui.IsBusy)
            {
                ResetState(pointer);
                return;
            }

            int slot = ui.Inventory.GetSlotAt(pointer);
            bool overButton = slot < 0 && IsPointerOverUI();
            Hotspot target = slot < 0 && !overButton ? FindHotspot(pointer) : null;

            SetHovered(target);
            ui.Inventory.SetHoveredSlot(slot);
            ui.Dialogue.ShowHint(GetHint(slot, target), pointer);

            bool canInteract = target != null || ui.Inventory.ItemAt(slot) != null || isDragging;
            GameCursor.Set(canInteract ? CursorStyle.Inspect : CursorStyle.Default);

            if (PointerInput.PressedThisFrame) OnPress(pointer, slot, target, overButton);
            if (pressedItem != null) UpdateDrag(pointer);
            if (PointerInput.ReleasedThisFrame) OnRelease(slot, target);
        }

        private void OnPress(Vector2 pointer, int slot, Hotspot target, bool overButton)
        {
            GameUI ui = GameUI.Instance;

            // Нажали на предмет: дальше станет ясно, клик это или перетаскивание
            string item = ui.Inventory.ItemAt(slot);
            if (item != null)
            {
                pressedItem = item;
                pressedSlot = slot;
                pressPosition = pointer;
                return;
            }

            if (overButton) return;

            if (ui.Dialogue.IsTyping) ui.Dialogue.CompleteTyping(); // клик пропускает анимацию текста
            else if (target != null) target.OnClick();
            else ui.Dialogue.Hide();
        }

        private void UpdateDrag(Vector2 pointer)
        {
            if (!isDragging && Vector2.Distance(pointer, pressPosition) > DragThreshold)
            {
                isDragging = true;
                GameUI.Instance.Inventory.BeginDrag(pressedItem, pressedSlot);
            }

            if (isDragging) GameUI.Instance.Inventory.MoveDrag(pointer);
        }

        private void OnRelease(int slot, Hotspot target)
        {
            if (pressedItem == null) return;
            GameUI ui = GameUI.Instance;

            if (isDragging)
            {
                ui.Inventory.EndDrag();
                string otherItem = slot != pressedSlot ? ui.Inventory.ItemAt(slot) : null;

                if (target != null) target.OnItemUsed(pressedItem);
                else if (otherItem != null) ui.TryCombine(pressedItem, otherItem);
            }
            else
            {
                ui.InspectItem(pressedItem);
            }

            pressedItem = null;
            pressedSlot = -1;
            isDragging = false;
        }

        private string GetHint(int slot, Hotspot target)
        {
            ItemDatabase items = ItemDatabase.Instance;

            if (isDragging)
            {
                string dragged = items.Get(pressedItem)?.DisplayName;
                string otherItem = slot != pressedSlot ? GameUI.Instance.Inventory.ItemAt(slot) : null;

                if (target != null) return $"Use {dragged} on {target.DisplayName}";
                if (otherItem != null) return $"Combine with {items.Get(otherItem)?.DisplayName}";
                return null;
            }

            if (target != null) return target.DisplayName;

            string item = GameUI.Instance.Inventory.ItemAt(slot);
            return item != null ? items.Get(item)?.DisplayName : null;
        }

        /// <summary>Объект под курсором. Если их несколько — тот, что нарисован выше.</summary>
        private Hotspot FindHotspot(Vector2 screenPosition)
        {
            Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
            Hotspot top = null;

            foreach (Collider2D hit in Physics2D.OverlapPointAll(worldPosition))
            {
                var hotspot = hit.GetComponent<Hotspot>();
                if (hotspot != null && (top == null || hotspot.SortingOrder > top.SortingOrder)) top = hotspot;
            }
            return top;
        }

        private void SetHovered(Hotspot target)
        {
            if (target == hovered) return;
            if (hovered != null) hovered.SetHighlighted(false);
            if (target != null) target.SetHighlighted(true);
            hovered = target;
        }

        private void ResetState(Vector2 pointer)
        {
            SetHovered(null);
            GameCursor.Set(CursorStyle.Default);
            GameUI.Instance.Inventory.SetHoveredSlot(-1);
            GameUI.Instance.Dialogue.ShowHint(null, pointer);

            if (isDragging) GameUI.Instance.Inventory.EndDrag();
            pressedItem = null;
            pressedSlot = -1;
            isDragging = false;
        }

        private static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
