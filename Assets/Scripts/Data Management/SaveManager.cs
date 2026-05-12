using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public SaveSystem saveSystem;
    private readonly string saveFileName = "saveData.sav";


    public void Save()
    {
        if (saveSystem.SaveToFile(saveFileName))
        {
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
}
