using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class GuardPromptManager : MonoBehaviour
{
    public GuardPrompt guardPrefab;
    public GameObject guardElements;
    public RectTransform container;

    public RectTransform promptSpawnPoint;   // right side of the screen
    public RectTransform targetPoint;  // the target circle on the left
    public RectTransform disappearPoint;  // right outside the screen

    List<GuardPrompt> activePrompts = new List<GuardPrompt>();

    public Color leftColor;
    public Color rightColor;
    public Color balloonColor;

    public static GuardPromptManager instance;


    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }

        else 
        {
            instance = this;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleInput(true);
        }

        if (Input.GetMouseButtonDown(1))
        {
            HandleInput(false);
        }
    }

    void HandleInput(bool isLeftClick)
    {
        if (activePrompts.Count == 0)  // failsafe
        {
            return; 
        }

        foreach (var prompt in activePrompts)
        {
            if (prompt.node.type == GuardNodeType.BALLOON)  // check for balloon
            {
                if (prompt.HandleBalloonInput())  // handles input and returns
                {
                    return;  
                }
            }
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
                closestDelta = delta;
                closestCircle = prompt;
            }
        }

        if (closestCircle == null)  // another failsafe
        {
            return; 
        }

        if (!closestCircle.AcceptsInput(isLeftClick))  // if the wrong button is clicked
        {
            closestCircle.Resolve(SkillPrompt.PromptHitType.MISS);
        }

        float perfectWindow = closestCircle.duration * 0.05f;
        float goodWindow = closestCircle.duration * 0.12f;

        if (closestDelta < perfectWindow)
        {
            BattleManager.instance.playerUnit.GainSP(1);
            closestCircle.Resolve(SkillPrompt.PromptHitType.PERFECT);
        }
        else if (closestDelta < goodWindow)
        {
            closestCircle.Resolve(SkillPrompt.PromptHitType.GOOD);
        }
        else
        {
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
        
        // TODO: come up with a better solution to balloon nodes taking longer to register the hit
        if (lastNode.type == GuardNodeType.BALLOON)  // balloon nodes take more time to register the hit
        {
            patternEndTime += 0.5f;
        }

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
        Image image = prompt.GetComponentInChildren<Image>();

        switch (node.type)
        {
            case GuardNodeType.LEFT:
                image.color = leftColor;
                prompt.promptText.text = "L";
                break;
            case GuardNodeType.RIGHT:
                image.color = rightColor;
                prompt.promptText.text = "R";
                break;
            case GuardNodeType.BALLOON:
                image.color = balloonColor;
                prompt.promptText.text = node.requiredHits.ToString();
                prompt.transform.localScale *= 2;
                node.nodeTransform = prompt.transform;
                break;
            default:
                break;
        }


        Vector2 startPos;  // start position is different depending on type

        if (node.type == GuardNodeType.BALLOON)
        {
            startPos = targetPoint.anchoredPosition; // target circle position
        }
        else 
        {
            startPos = promptSpawnPoint.anchoredPosition;  // rightmost side of screen
        }

        Vector2 targetPos = targetPoint.anchoredPosition;  // target circle position
        Vector2 disPos = disappearPoint.anchoredPosition;  // target position where it must be resolved

        prompt.Initialize(startPos, targetPos, disPos, node, (hit, value) =>
        {
            activePrompts.Remove(prompt);  // remove the prompt from list of active prompts when prompt is over
            onNodeResolved?.Invoke(hit);  // invoke the prompt resolution with hit result
        });

        activePrompts.Add(prompt);
    }
}