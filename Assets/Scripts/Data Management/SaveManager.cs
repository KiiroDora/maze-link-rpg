using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public SaveSystem saveSystem;
    private readonly string saveFileName = "saveData.sav";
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

    public void LoadInScene(string scenename)
    {
        StartCoroutine(LoadSceneCoroutine(scenename));
    }

    public IEnumerator LoadSceneCoroutine(string scenename)
    {
        var loading = SceneManager.LoadSceneAsync(scenename);  // TODO: will receive scenename from load
        yield return loading;
        Load();
    }

    public bool CheckSaveFileExists()
    {
        return saveSystem.SaveFileExists(saveFileName);
    }
}
