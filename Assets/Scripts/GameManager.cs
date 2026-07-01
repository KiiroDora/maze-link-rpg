using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveable
{
    // overworld reload data
    public string returnSceneName;
    public Vector3 returnPosition;
    public bool hasReturnPosition = false;

    // player movement and interaction scripts
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    // overworld pause menu
    public GameObject pauseMenu;

    public bool isLocked = false;
    public bool isMenuMode = false;

    // battle data
    public ScriptablePlayerUnit playerScriptableObject;
    public PlayerUnitData playerData;
    public Encounter pendingEncounter;

    // set of defeated enemies on the overworld
    public HashSet<string> defeatedSpawners = new();

    // invincibility frames after player triggers a battle
    public float encounterInvincibilityTime = 2f;
    private float invincibilityTimer = 0f;
    public bool IsInvincible => invincibilityTimer > 0f;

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

    void Start()
    {
        if (playerData == null)  // create new data from scriptable object if null
        {
            Debug.Log("Making new player");
            playerData = new PlayerUnitData(playerScriptableObject);
        }

        playerMovement = FindFirstObjectByType<PlayerMovement>();
        playerInteraction = FindFirstObjectByType<PlayerInteraction>();
        // TODO: there should be a simpler and cheaper way to find a ref to pause menu each time
        pauseMenu = FindObjectsByType<GameObject>(  
                FindObjectsInactive.Include, FindObjectsSortMode.None).ToList().Find(obj => obj.name == "Menu Canvas"
        );

        SceneTransitionManager.instance.OnSceneLoaded += () => {
            playerMovement = FindFirstObjectByType<PlayerMovement>();
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();
            pauseMenu = FindObjectsByType<GameObject>( 
                FindObjectsInactive.Include, FindObjectsSortMode.None).ToList().Find(obj => obj.name == "Menu Canvas"
            );
            // any other necessary initializations per scene load
        };
    }

    void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }

        // TODO: debug, remove later
        if(Input.GetKeyDown(KeyCode.K)) { SaveManager.instance.Save(); }
        if(Input.GetKeyDown(KeyCode.L)) { SaveManager.instance.Load(); }

        // TODO: debug, rework into new input system later
        if(OverworldPromptManager.instance != null && Input.GetKeyDown(KeyCode.I) && (!isMenuMode || pauseMenu.activeSelf)) 
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            // TODO: bit of a brute force method, tweak this to be less expensive when beautifying UI code and assets
            foreach (Transform child in pauseMenu.transform)
            {
                if (child.name == "Shadow" || child.name == "Pause Menu")
                {
                    child.gameObject.SetActive(pauseMenu.activeSelf);
                }
                else
                {
                    child.gameObject.SetActive(false);
                }
            }
            ToggleMenuMode();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isLocked = true;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isLocked = false;
    }

    public void ToggleCursor()
    {
        if (isLocked) 
        { 
            UnlockCursor(); 
        } 
        else 
        { 
            LockCursor(); 
        }
    }

    public void EnterMenuMode()
    {
        if (isMenuMode) 
        {
            return; 
        }

        isMenuMode = true;
        Time.timeScale = 0f;
        UnlockCursor();

        // stop player movement and interactions
        if (playerMovement != null) 
        {
            playerMovement.enabled = false;
        }
        else
        {
            Debug.Log("player movement is null");
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = false;
        }
        else
        {
            Debug.Log("player interaction is null");
        }
    }

    public void ExitMenuMode()
    {
        if (!isMenuMode) 
        {
            return; 
        }

        // restore player movement and interactions
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = true;
        }

        LockCursor();
        Time.timeScale = 1f;
        isMenuMode = false;
    }

    public void ToggleMenuMode()
    {
        if (isMenuMode) 
        { 
            ExitMenuMode(); 
        } 
        else 
        { 
            EnterMenuMode(); 
        }
    }

    public void StartInvincibility()
    {
        invincibilityTimer = encounterInvincibilityTime;
    }

    public void ResetEnemySpawn()
    { 
        foreach (EnemySpawner spawner in FindObjectsByType<EnemySpawner>(sortMode: FindObjectsSortMode.None))
        {
            if (defeatedSpawners.Contains(spawner.spawnerID))
            {
               spawner.instance.SpawnEnemy(); 
            }

            spawner.canSpawn = true;
        }
        
        defeatedSpawners.Clear();
    }


    #region SAVE
    public struct PlayerSaveData
    {
        public string name;
        public int level;
        public int maxhp, hp, maxsp, sp, str, con, intel, res;
        public List<SkillData> knownSkills;
        public List<SkillData> equippedSkills;
        public int maxEquippableSkills;

        // exclusive to PlayerSaveData
        public string currentSceneName;
    }

    string ISaveable.UID => "Player";

    object ISaveable.CaptureState()
    {
        return new PlayerSaveData
        {
            name = playerData.name,

            level = playerData.level,
            maxhp = playerData.maxhp,
            hp = playerData.hp,
            maxsp = playerData.maxsp,
            sp = playerData.sp,
            str = playerData.str,
            con = playerData.con,
            intel = playerData.intel,
            res = playerData.res,

            knownSkills = playerData.knownSkills,
            equippedSkills = playerData.equippedSkills,
            maxEquippableSkills = playerData.maxEquippableSkills,

            currentSceneName = SceneManager.GetActiveScene().name,
        };
    }

    void ISaveable.LoadState(string state)
    {
        PlayerSaveData save = JsonUtility.FromJson<PlayerSaveData>(state);

        if (playerData == null)  // create new data from save if null
        {
            playerData = new PlayerUnitData(save);
        }
        else 
        {
            playerData.name = save.name;

            playerData.level = save.level;
            playerData.maxhp = save.maxhp;
            playerData.hp = save.hp;
            playerData.maxsp = save.maxsp;
            playerData.sp = save.sp;
            playerData.str = save.str;
            playerData.con = save.con;
            playerData.intel = save.intel;
            playerData.res = save.res;
            
            playerData.knownSkills = save.knownSkills;
            playerData.equippedSkills = save.equippedSkills;
            playerData.maxEquippableSkills = save.maxEquippableSkills;

            SceneTransitionManager.sceneNameToLoad = save.currentSceneName;
        }
    }
    #endregion
}
