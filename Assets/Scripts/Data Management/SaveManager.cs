using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public SaveSystem saveSystem;
    private string saveFileName = "saveData.sav";


    public void Save()
    {
        if (saveSystem.SaveToFile(saveFileName))
        {
            Debug.Log("Saved Succesfully");
        }
    }

    public void Load()
    {
        if (saveSystem.LoadFromFile(saveFileName)) 
        {
            Debug.Log("Loaded Succesfully");
        }
    }
}
