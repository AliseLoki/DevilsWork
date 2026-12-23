using Assets.MyLearnProject.Scripts.DataPersistence;
using System;
using System.IO;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.DataPersistance
{
    public class SaveService
    {

        private string GetPath(Enum difficulty)
        {
            return Path.Combine(Application.persistentDataPath, $"Save_{difficulty}.json");
        }

        public void Save(SaveData data)
        {
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(GetPath(data.Difficulty), json);
        }

        public SaveData Load(Enum difficulty)
        {
            string path = GetPath(difficulty);

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<SaveData>(json);
            }

            return null;
        }

        public bool HasSave(Enum difficulty)
        {
            return File.Exists(GetPath(difficulty));
        }

        public void DeleteSave(Enum difficulty)
        {
            File.Delete(GetPath(difficulty));
        }
    }
}
