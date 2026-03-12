using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PromptManager : MonoBehaviour
{
    // prefabs for prompts
    public TapPrompt tapPrefab;  
    public SlidePrompt slidePrefab;
    public SpinPrompt spinPrefab;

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
            StartCoroutine(SpawnPromptCoroutine(node, startTime));
        }

        float patternEndTime = 0f;

        foreach (var node in pattern.nodes)  // calculate the time the entire pattern would take
        {
            float endTime = node.spawnTime + node.duration;
            if (endTime > patternEndTime) 
            {
                patternEndTime = endTime; 
            }
        }

        yield return new WaitForSeconds(patternEndTime);  // wait for entire pattern to finish

        onComplete?.Invoke(result);
    }

    IEnumerator SpawnPromptCoroutine(PromptNode node, float startTime)
    {
        float waitTime = startTime + node.spawnTime - Time.time;  // time between spawning of each prompt circle

        if (waitTime > 0)  // wait
            {
                yield return new WaitForSeconds(waitTime); 
            }

        SpawnPrompt(node);
    }

    void SpawnPrompt(PromptNode node)
    {
        switch(node.type)
        {
            case PromptNodeType.TAP:

                TapPrompt tap = Instantiate(tapPrefab, promptContainer);  // create gameobject for the prompt circle
                tap.Initialize(node.position, node.duration, RegisterHit);  // initialize the prompt circle with position and timing

                break;

            case PromptNodeType.SLIDE:

                SlidePrompt slide = Instantiate(slidePrefab, promptContainer);
                slide.Initialize(node.position, node.endPosition, node.duration, RegisterHit);  // also include end position for slide

                break;

            case PromptNodeType.SPIN:

                SpinPrompt spin = Instantiate(spinPrefab, promptContainer);
                spin.Initialize(node.position, node.requiredSpin, node.duration, RegisterHit);  // include spin duration for spin

                break;
        }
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