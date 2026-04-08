using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager instance;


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

    public void EnterBattle(EncounterData encounter, Vector3 playerPosition)
    {
        GameManager.instance.returnSceneName = SceneManager.GetActiveScene().name;
        GameManager.instance.pendingEncounter = encounter;

        GameManager.instance.returnPosition = playerPosition;
        GameManager.instance.hasReturnPosition = true;

        SceneManager.LoadScene("BattleScene");
    }
}
