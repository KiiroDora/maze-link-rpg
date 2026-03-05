using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PromptManager : MonoBehaviour
{
    public PromptObject promptPrefab;  // prefab for prompt circles
    public RectTransform promptContainer;  // empty container object for prompt circles

    private PromptResult result;  // the result to be fed into battle manager

    public static PromptManager instance;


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

    public IEnumerator PlayPattern(ActionPromptData pattern, System.Action<PromptResult> onComplete) // executes a prompt pattern
    {
        if (pattern.nodes.Count == 0)  // safeguard for empty patterns
        {
            onComplete?.Invoke(new PromptResult());
            yield break;
        }

        result = new PromptResult();  // create new result object

        float startTime = Time.time;  // record the time of the pattern starting

        foreach (var node in pattern.nodes)
        {
            float waitTime = startTime + node.spawnTime - Time.time;  // time between spawning of each prompt circle

            if (waitTime > 0)  // wait
            {
                yield return new WaitForSeconds(waitTime); 
            }

            SpawnPrompt(node, pattern.approachTime);
        }

        float lastNodeSpawnTime = pattern.nodes[pattern.nodes.Count - 1].spawnTime;  
        yield return new WaitForSeconds(lastNodeSpawnTime + pattern.approachTime);  // wait until the last circle finishes

        onComplete?.Invoke(result);
    }

    void SpawnPrompt(PromptNode node, float approachTime)
    {
        PromptObject obj = Instantiate(promptPrefab, promptContainer);  // create gameobject for the prompt circle

        obj.Initialize(node.position, approachTime, RegisterHit);  // initialize the prompt circle with position and timing
    }

    void RegisterHit(PromptHitType hit)  // increment results according to each hit's hit type 
    {
        switch(hit)
        {
            case PromptHitType.PERFECT:
                result.perfect++;
                break;

            case PromptHitType.GOOD:
                result.good++;
                break;

            case PromptHitType.MISS:
                result.miss++;
                break;
        }
    }
}