using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static readonly string SaveFileName = "save.json";
    private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    public static void Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            string tempPath = SavePath + ".temp";
            
            // Запис у тимчасовий файл
            File.WriteAllText(tempPath, json);
            
            // Атомарне перейменування (заміна)
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
            File.Move(tempPath, SavePath);
            
            Debug.Log($"[SaveSystem] Game saved successfully to: {SavePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveSystem] Failed to save game: {e.Message}");
        }
    }

    public static SaveData Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("[SaveSystem] Save file not found. Creating new game data.");
            return new SaveData();
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("[SaveSystem] Game loaded successfully.");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveSystem] Failed to load game: {e.Message}");
            return new SaveData(); // Повертаємо новий екземпляр у разі помилки
        }
    }

    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("[SaveSystem] Save file deleted.");
        }
    }
}
