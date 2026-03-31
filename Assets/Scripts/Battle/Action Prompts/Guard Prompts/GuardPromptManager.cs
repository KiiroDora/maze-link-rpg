using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuardPromptManager : MonoBehaviour
{
    public GuardPrompt guardPrefab;
    public RectTransform container;

    public static GuardPromptManager instance;


    void Awake()
    {
        if (instance != null && instance != this)
            Destroy(gameObject);
        else
            instance = this;
    }

    public IEnumerator PlayPattern(GuardPromptData pattern, System.Action<SkillPrompt.PromptHitType> onNodeResolved, System.Action onComplete)
    {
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
    }

    void SpawnPrompt(GuardNode node, System.Action<SkillPrompt.PromptHitType> onNodeResolved)
    {
        GuardPrompt prompt = Instantiate(guardPrefab, container);

        RectTransform rect = prompt.GetComponent<RectTransform>();
        rect.anchoredPosition = node.position;

        prompt.Initialize(node.duration, onNodeResolved);
    }
}