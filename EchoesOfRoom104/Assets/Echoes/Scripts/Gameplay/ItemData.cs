using UnityEngine;

namespace Echoes
{
    /// <summary>Предмет инвентаря (ScriptableObject-ассет): имя, описание, иконка и с чем комбинируется.</summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "Echoes/Item")]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField, TextArea(2, 4)] private string description;
        [SerializeField] private Sprite icon;

        [Header("Combine")]
        [SerializeField] private string combineWith;    // id второго предмета
        [SerializeField] private string combineResult;  // id результата
        [SerializeField, TextArea(2, 4)] private string combineText;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public string CombineWith => combineWith;
        public string CombineResult => combineResult;
        public string CombineText => combineText;

        public void Setup(string itemId, string itemName, string itemDescription, Sprite itemIcon,
            string withItem = null, string result = null, string text = null)
        {
            id = itemId;
            displayName = itemName;
            description = itemDescription;
            icon = itemIcon;
            combineWith = withItem;
            combineResult = result;
            combineText = text;
        }
    }
}
