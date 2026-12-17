using System;
using System.Collections.Generic;
using UnityEngine;

namespace Echoes
{
    /// <summary>
    /// Состояние игры: в какой сцене игрок, что у него в инвентаре и какие флаги (события сюжета) уже случились.
    /// Флаг — это просто строка, например "got_hairpin" или "portrait_open".
    /// После каждого изменения всё сохраняется в PlayerPrefs как JSON.
    /// </summary>
    public static class GameState
    {
        public const string FirstScene = "Room104";
        private const string SaveKey = "echoes.save.v3";

        [Serializable]
        private class SaveData
        {
            public string scene = FirstScene;
            public List<string> items = new List<string>();
            public List<string> flags = new List<string>();
        }

        private static SaveData data;

        /// <summary>Срабатывает при любом изменении (UI и объекты обновляются по нему).</summary>
        public static event Action Changed;

        private static SaveData Data
        {
            get
            {
                if (data == null) Load();
                return data;
            }
        }

        public static bool HasSave => PlayerPrefs.HasKey(SaveKey);
        public static string CurrentScene => Data.scene;
        public static IReadOnlyList<string> Items => Data.items;

        public static bool HasFlag(string flag) => !string.IsNullOrEmpty(flag) && Data.flags.Contains(flag);

        public static void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag) || HasFlag(flag)) return;
            Data.flags.Add(flag);
            Save();
        }

        public static bool HasItem(string itemId) => Data.items.Contains(itemId);

        public static void AddItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId) || HasItem(itemId)) return;
            Data.items.Add(itemId);
            Save();
        }

        public static void RemoveItem(string itemId)
        {
            if (Data.items.Remove(itemId)) Save();
        }

        public static void SetScene(string sceneName)
        {
            Data.scene = sceneName;
            Save();
        }

        public static void NewGame()
        {
            data = new SaveData();
            Save();
        }

        public static void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
            data = new SaveData();
        }

        public static void Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, "");
            data = string.IsNullOrEmpty(json) ? new SaveData() : JsonUtility.FromJson<SaveData>(json);
            if (data == null) data = new SaveData();
        }

        private static void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
