using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace InterviewTasks.Advanced.Save
{
    [Serializable]
    public sealed class SaveData
    {
        public int Level;
        public List<int> CompletedLevels = new List<int>();
        public Dictionary<string, int> Boosters = new Dictionary<string, int>();
        public DateTime LastLogin;
    }

    public sealed class SaveStorage
    {
        private readonly string _path;

        public SaveStorage()
        {
            _path = Application.persistentDataPath + "/save.json";
        }

        public SaveData Load()
        {
            bool hasFile = File.Exists(_path);

            if (hasFile == false)
            {
                return new SaveData();
            }

            string json = File.ReadAllText(_path);

            return JsonUtility.FromJson<SaveData>(json);
        }

        public void Save(SaveData data)
        {
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(_path, json);
        }
    }

    public sealed class SaveRunner : MonoBehaviour
    {
        private SaveStorage _storage;
        private SaveData _data;

        public void AddBooster(string id)
        {
            _data.Boosters.TryGetValue(id, out int count);
            _data.Boosters[id] = count + 1;
        }

        private void Awake()
        {
            _storage = new SaveStorage();
            _data = _storage.Load();
            _data.LastLogin = DateTime.Now;
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused == true)
            {
                _storage.Save(_data);
            }
        }

        private void OnApplicationQuit()
        {
            _storage.Save(_data);
        }
    }
}
