using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuardPromptManager : MonoBehaviour
{
    public GuardPrompt guardPrefab;
    public GameObject guardElements;
    public RectTransform container;

    public RectTransform promptSpawnPoint;   // right side of the screen
    public RectTransform targetPoint;  // the target circle on the left

    List<GuardPrompt> activePrompts = new List<GuardPrompt>();

    public static GuardPromptManager instance;


    void Awake()
    {
        if (instance != null && instance != this)
            Destroy(gameObject);
        else
            instance = this;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleInput();
        }
    }

    void HandleInput()
    {
        if (activePrompts.Count == 0)  // failsafe
        {
            return; 
        }

        GuardPrompt closestCircle = null;
        float closestDelta = float.MaxValue;

        foreach (var prompt in activePrompts)  // find the prompt circle closest to the target circle
        {
            float delta = prompt.GetDeltaToHit();

            float inputWindow = prompt.duration * 0.18f;  // time window where the prompt is interactable

            if (delta > inputWindow)
            {
                continue;
            }

            if (delta < closestDelta)
            {
                closestDelta = delta;  // current prompt duration absolute difference with timer
                closestCircle = prompt;
            }
        }

        if (closestCircle == null)  // another failsafe
        {
            return; 
        }

        float perfectWindow = closestCircle.duration * 0.05f;
        float goodWindow = closestCircle.duration * 0.12f;

        if (closestDelta < perfectWindow)
        {
            Debug.Log("PERFECT");
            BattleManager.instance.playerUnit.GainSP(1);
            closestCircle.Resolve(SkillPrompt.PromptHitType.PERFECT);
        }
        else if (closestDelta < goodWindow)
        {
            Debug.Log("GOOD");
            closestCircle.Resolve(SkillPrompt.PromptHitType.GOOD);
        }
        else
        {
            Debug.Log("MISS");
            closestCircle.Resolve(SkillPrompt.PromptHitType.MISS);
        }
    }

    public IEnumerator PlayPattern(GuardPromptData pattern, System.Action<SkillPrompt.PromptHitType> onNodeResolved, System.Action onComplete)
    {
        guardElements.SetActive(true);

        if (pattern.nodes.Count == 0)  // safeguard for empty patterns
        {
            onComplete?.Invoke();
            yield break;
        }

        float startTime = Time.time;  // record the time of the pattern starting

        foreach (var node in pattern.nodes)
        {
            pattern.currentNode = node;
            float waitTime = startTime + node.spawnTime - Time.time;  // calculate the time needed to resolve the node

            if (waitTime > 0) 
            {
                yield return new WaitForSeconds(waitTime); 
            }

            SpawnPrompt(node, onNodeResolved);
        }

        GuardNode lastNode = pattern.nodes[pattern.nodes.Count - 1];
        float patternEndTime = startTime + lastNode.spawnTime + lastNode.duration;  // the pattern ends after the last node resolves
        float remainingTime = patternEndTime - Time.time;

        if (remainingTime > 0)  // wait for pattern to end if there's still time left
        {
            yield return new WaitForSeconds(remainingTime);
        }

        onComplete?.Invoke();

        yield return new WaitForSeconds(0.5f);

        guardElements.SetActive(false);
    }

    void SpawnPrompt(GuardNode node, System.Action<SkillPrompt.PromptHitType> onNodeResolved)
    {
        GuardPrompt prompt = Instantiate(guardPrefab, container);

        Vector2 startPos = promptSpawnPoint.anchoredPosition;  // rightmost side of screen
        Vector2 targetPos = targetPoint.anchoredPosition; // target circle position

        prompt.Initialize(startPos, targetPos, node.duration, (hit) =>
        {
            activePrompts.Remove(prompt);  // remove the prompt from list of active prompts when hit
            onNodeResolved?.Invoke(hit);  // invoke the prompt resolution with hit result
        });

        activePrompts.Add(prompt);
    }
}