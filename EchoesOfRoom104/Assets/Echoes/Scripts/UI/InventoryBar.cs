using UnityEngine;
using UnityEngine.UI;

namespace Echoes
{
    /// <summary>Слоты инвентаря сверху экрана + иконка, которая едет за курсором при перетаскивании.</summary>
    public class InventoryBar : MonoBehaviour
    {
        private static readonly Color SlotColor = new Color(0.2f, 0.16f, 0.13f, 0.95f);
        private static readonly Color HoverColor = new Color(0.45f, 0.35f, 0.18f, 0.95f);

        [SerializeField] private Image[] slots;
        [SerializeField] private Image[] icons;
        [SerializeField] private Image dragIcon;

        private int draggedSlot = -1;

        private void OnEnable()
        {
            GameState.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            GameState.Changed -= Refresh;
        }

        public void Refresh()
        {
            for (int i = 0; i < icons.Length; i++)
            {
                ItemData item = ItemDatabase.Instance.Get(ItemAt(i));
                icons[i].sprite = item != null ? item.Icon : null;
                icons[i].enabled = item != null;
                icons[i].color = i == draggedSlot ? new Color(1f, 1f, 1f, 0.3f) : Color.white;
            }
        }

        public string ItemAt(int slot)
        {
            return slot >= 0 && slot < GameState.Items.Count ? GameState.Items[slot] : null;
        }

        /// <summary>Номер слота под курсором или -1.</summary>
        public int GetSlotAt(Vector2 screenPosition)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(slots[i].rectTransform, screenPosition, null)) return i;
            }
            return -1;
        }

        public void SetHoveredSlot(int slot)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].color = i == slot && ItemAt(i) != null ? HoverColor : SlotColor;
            }
        }

        public void BeginDrag(string itemId, int slot)
        {
            dragIcon.sprite = ItemDatabase.Instance.Get(itemId)?.Icon;
            dragIcon.gameObject.SetActive(true);
            draggedSlot = slot;
            Refresh();
        }

        public void MoveDrag(Vector2 screenPosition)
        {
            dragIcon.rectTransform.position = screenPosition;
        }

        public void EndDrag()
        {
            dragIcon.gameObject.SetActive(false);
            draggedSlot = -1;
            Refresh();
        }
    }
}
