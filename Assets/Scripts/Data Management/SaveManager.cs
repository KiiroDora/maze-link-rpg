using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public SaveSystem saveSystem;
    private readonly string saveFileName = "saveData.sav";
    private readonly string battleSaveFileName = "battleSaveData.sav";
    public static SaveManager instance;
    

    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void Save()
    {
        if (saveSystem.SaveToFile(saveFileName))
        {
            // TODO: save scene name
            Debug.Log("Saved Succesfully");
        }
        else
        {
            Debug.Log("Something wrong happened during saving.");
        }
    }

    public void Load()
    {
        if (saveSystem.LoadFromFile(saveFileName)) 
        {
            Debug.Log("Loaded Succesfully");
        }
        else
        {
            Debug.Log("Something wrong happened during loading.");
        }
    }

    public void SaveBattle()
    {
        if (saveSystem.SaveToFile(battleSaveFileName))
        {
            // TODO: save scene name
            Debug.Log("Saved Battle Succesfully");
        }
        else
        {
            Debug.Log("Something wrong happened during saving.");
        }
    }

    public void LoadBattle()
    {
        if (saveSystem.LoadFromFile(battleSaveFileName)) 
        {
            Debug.Log("Loaded Battle Succesfully");
        }
        else
        {
            Debug.Log("Something wrong happened during loading.");
        }
    }

    public void Reset()
    {
        if (saveSystem.ResetSaveFile(saveFileName)) 
        {
            Debug.Log("Reset successfully");
        }
        else
        {
            Debug.Log("Something wrong happened during resetting.");
        }
    }

    public bool CheckSaveFileExists()
    {
        return saveSystem.SaveFileExists(saveFileName);
    }
}
