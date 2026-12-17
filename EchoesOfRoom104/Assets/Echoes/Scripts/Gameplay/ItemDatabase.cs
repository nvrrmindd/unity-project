using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{
    /// <summary>Список всех предметов. Лежит в Resources, чтобы найти предмет по id из любой сцены.</summary>
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Echoes/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public const string ResourcePath = "ItemDatabase";

        [SerializeField] private List<ItemData> items = new List<ItemData>();

        private static ItemDatabase instance;

        public static ItemDatabase Instance
        {
            get
            {
                if (instance == null) instance = Resources.Load<ItemDatabase>(ResourcePath);
                return instance;
            }
        }

        public ItemData Get(string id) => items.Find(item => item != null && item.Id == id);

        public void Setup(List<ItemData> allItems) => items = allItems;
    }
}
