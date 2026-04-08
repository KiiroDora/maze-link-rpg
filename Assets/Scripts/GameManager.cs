using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // overworld reload data
    public string returnSceneName;
    public Vector3 returnPosition;
    public bool hasReturnPosition = false;

    public PlayerUnit playerData;
    public EncounterData pendingEncounter;

    public static GameManager instance;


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

    public void LockCursor()
    {
        // Locks cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        // Locks cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
