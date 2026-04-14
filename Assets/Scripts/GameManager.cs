using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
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
}
