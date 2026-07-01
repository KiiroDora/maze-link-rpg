using System.Collections;
using UnityEngine;
using System;

public class OverworldPromptManager : MonoBehaviour
{
    public static OverworldPromptManager instance;

    public GameObject promptUICanvas;
    public PromptManager promptManager;

    // to be able to lock player movement during patterns
    PlayerMovement playerMovement;
    PlayerInteraction playerInteraction;
    Rigidbody playerRb;

    private bool isRunning;


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject); 
        }
        else 
        {
            instance = this;
        }
    }

    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        playerInteraction = FindFirstObjectByType<PlayerInteraction>();
        if (playerMovement != null) 
        {
           playerRb = playerMovement.GetComponent<Rigidbody>();
        }
        else 
        {
           playerRb = null;
        }
    }

    public void StartPattern(ActionPromptData pattern, Action onSuccess, Action onFail)
    {
        if (isRunning)  // don't overlap patterns
        {
            return;
        }

        StartCoroutine(RunPattern(pattern, onSuccess, onFail));
    }

    IEnumerator RunPattern(ActionPromptData pattern, Action onSuccess, Action onFail)
    {
        promptManager.ResetState();  // to prevent leftover patterns from leaking in

        isRunning = true;

        promptUICanvas.SetActive(true);

        // lock player movement and interaction
        if (playerMovement != null) 
        {
            playerMovement.enabled = false;
        }
        if (playerInteraction != null) 
        {
            playerInteraction.enabled = false;
        }
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero;
        }

        GameManager.instance.UnlockCursor();  // makes mouse visible again

        bool failed = false;
        bool completed = false;

        yield return StartCoroutine(
            promptManager.PlayPattern(
                pattern,
                (hit) =>
                {
                    if (hit == SkillPrompt.PromptHitType.MISS)
                    {
                        failed = true;
                        promptManager.CancelPattern();  // abort entire pattern if miss
                        onFail?.Invoke();
                    }
                },
                () =>
                {
                    completed = true;
                }
            )
        );

        promptUICanvas.SetActive(false);

        // reverse restraints
        if (playerMovement != null) 
        {
            playerMovement.enabled = true;
        }
        if (playerInteraction != null) 
        {
            playerInteraction.enabled = true;
        }

        GameManager.instance.LockCursor();

        isRunning = false;

        if (!failed && completed)  // run the success event if the pattern is completed successfully
        {
            onSuccess?.Invoke();
        }
    }
}