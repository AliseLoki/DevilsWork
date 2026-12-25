using Assets.MyLearnProject.Scripts.Data.Enums;
using System;
using System.IO;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.DataPersistence
{
    public class SaveService
    {
        public bool Save(SaveData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (!data.IsValid())
                throw new ArgumentException("Invalid save data.", nameof(data));

            try
            {
                string json = JsonUtility.ToJson(data);
                File.WriteAllText(GetPath(data.Difficulty), json);
                return true;
            }
            catch (IOException exception)
            {
                Debug.LogError($"Failed to save game: {exception.Message}");
                return false;
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogError($"Access denied: {exception.Message}");
                return false;
            }
        }

        public SaveData Load(Difficulty difficulty)
        {
            string path = GetPath(difficulty);

            if (!File.Exists(path))
                return null;

            try
            {
                string json = File.ReadAllText(path);
                SaveData data = JsonUtility.FromJson<SaveData>(json);

                if (data == null || !data.IsValid() || data.Difficulty != difficulty)
                {
                    Debug.LogError($"Invalid save data: {path}");
                    return null;
                }

                return data;
            }
            catch (IOException exception)
            {
                Debug.LogError($"Failed to load game: {exception.Message}");
                return null;
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogError($"Access denied: {exception.Message}");
                return null;
            }
            catch (ArgumentException exception)
            {
                Debug.LogError($"Failed to deserialize save data: {exception.Message}");
                return null;
            }
        }

        public bool HasSave(Difficulty difficulty) =>
            File.Exists(GetPath(difficulty));

        public bool DeleteSave(Difficulty difficulty)
        {
            try
            {
                File.Delete(GetPath(difficulty));
                return true;
            }
            catch (IOException exception)
            {
                Debug.LogError($"Failed to delete saved game: {exception.Message}");
                return false;
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogError($"Access denied: {exception.Message}");
                return false;
            }
        }

        private static string GetPath(Difficulty difficulty) =>
            Path.Combine(Application.persistentDataPath, $"Save_{difficulty}.json");
    }
}
