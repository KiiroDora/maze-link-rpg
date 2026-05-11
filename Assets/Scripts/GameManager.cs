using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour, ISaveable
{
    // overworld reload data
    public string returnSceneName;
    public Vector3 returnPosition;
    public bool hasReturnPosition = false;

    public PlayerUnit playerData;
    public Encounter pendingEncounter;

    // set of defeated enemies on the overworld
    public HashSet<string> defeatedSpawners = new();

    public static GameManager instance;

    // invincibility frames after player triggers a battle
    public float encounterInvincibilityTime = 2f;
    private float invincibilityTimer = 0f;
    public bool IsInvincible => invincibilityTimer > 0f;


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

    void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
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

    public void StartInvincibility()
    {
        invincibilityTimer = encounterInvincibilityTime;
    }


    #region SAVE
    public struct PlayerSaveData
    {
        public int level;
        public int maxhp, hp, maxsp, sp, str, con, intel, res;
        public List<SkillData> knownSkills;
        public List<SkillData> equippedSkills;
    }

    string ISaveable.UID => "Player";

    object ISaveable.CaptureState()
    {
        return new PlayerSaveData
        {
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
            equippedSkills = playerData.equippedSkills
        };
    }

    void ISaveable.LoadState(string state)
    {
        PlayerSaveData save = JsonUtility.FromJson<PlayerSaveData>(state);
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
    }
    #endregion
}
