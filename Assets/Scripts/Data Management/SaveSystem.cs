using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public bool SaveToFile(string fileName)
    {
        SaveFile saveFile = new SaveFile();

        try 
        {
            foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(sortMode: FindObjectsSortMode.None))
            {
                if (mb is ISaveable saveable) 
                {
                    saveFile.saveEntries.Add(
                        new SaveEntry(saveable.UID, JsonUtility.ToJson(saveable.CaptureState()))
                    );
                }
            }

            string json = JsonUtility.ToJson(saveFile, true);
            string path = Application.persistentDataPath + "/" + fileName;
            
            File.WriteAllText(path, json);
            return true;
        }
        catch(System.Exception e)
        {
            Debug.LogError("Error while Writing JSON file: " + e);
            return false;
        }
    }

    public bool LoadFromFile(string fileName)
    {
        SaveFile saveFile = new SaveFile();

        try 
        {
            string path = Application.persistentDataPath + "/" + fileName;

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                JsonUtility.FromJsonOverwrite(json, saveFile);
            }

            foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(sortMode: FindObjectsSortMode.None))
            {
                if (mb is ISaveable saveable) 
                {
                    SaveEntry entry = saveFile.saveEntries.Find(entry => entry.UID == saveable.UID);
                    if (entry.jsonData != null) 
                    {
                        saveable.LoadState(entry.jsonData); 
                    }
                }
            }

            return true;
        }
        catch(System.Exception e)
        {
            Debug.LogError("Error while Reading JSON file: " + e);
            return false;
        }
    }

    public bool SaveBattleDataToFile(string fileName)
    {
        SaveFile saveFile = new SaveFile();

        try 
        {
            ISaveable saveable = BattleManager.instance.GetComponent<ISaveable>();

            saveFile.saveEntries.Add(
                new SaveEntry(saveable.UID, JsonUtility.ToJson(saveable.CaptureState()))
            );
            
            string json = JsonUtility.ToJson(saveFile, true);
            string path = Application.persistentDataPath + "/" + fileName;
            
            File.WriteAllText(path, json);
            return true;
        }
        catch(System.Exception e)
        {
            Debug.LogError("Error while Writing JSON file: " + e);
            return false;
        }
    }

    public bool LoadBattleDataFromFile(string fileName)
    {
        SaveFile saveFile = new SaveFile();

        try 
        {
            string path = Application.persistentDataPath + "/" + fileName;

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                JsonUtility.FromJsonOverwrite(json, saveFile);
            }

            ISaveable saveable = BattleManager.instance.GetComponent<ISaveable>();
            SaveEntry entry = saveFile.saveEntries.Find(entry => entry.UID == saveable.UID);
            if (entry.jsonData != null) 
            {
                saveable.LoadState(entry.jsonData); 
            }

            return true;
        }
        catch(System.Exception e)
        {
            Debug.LogError("Error while Reading JSON file: " + e);
            return false;
        }
    }

    public bool ResetSaveFile(string fileName)
    {
        SaveFile saveFile = new SaveFile();

        try 
        {
            string json = JsonUtility.ToJson(saveFile, true);
            string path = Application.persistentDataPath + "/" + fileName;
            
            File.WriteAllText(path, json);
            return true;
        }
        catch(System.Exception e)
        {
            Debug.LogError("Error while Writing JSON file: " + e);
            return false;
        }
    }

    public bool SaveFileExists(string fileName)
    {
        string path = Application.persistentDataPath + "/" + fileName;
        return File.Exists(path);
    }
}
