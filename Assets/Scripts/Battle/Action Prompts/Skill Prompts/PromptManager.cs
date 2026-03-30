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

    // executes a prompt pattern
    public IEnumerator PlayPattern(ActionPromptData pattern, System.Action<SkillPrompt.PromptHitType> onNodeResolved, System.Action onComplete)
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

        PromptNode lastNode = pattern.nodes[pattern.nodes.Count - 1];
        float patternEndTime = startTime + lastNode.spawnTime + lastNode.duration;  // the pattern ends after the last node resolves
        float remainingTime = patternEndTime - Time.time;

        if (remainingTime > 0)  // wait for pattern to end if there's still time left
        {
            yield return new WaitForSeconds(remainingTime);
        }

        onComplete?.Invoke();
    }

    void SpawnPrompt(PromptNode node, System.Action<SkillPrompt.PromptHitType> onNodeResolved)
    {
        switch(node.type)
        {
            case PromptNodeType.TAP:

                TapPrompt tap = Instantiate(tapPrefab, promptContainer);  // create gameobject for the prompt circle
                tap.Initialize(node.position, node.duration, onNodeResolved);  // initialize the prompt circle with position and timing
                break;

            case PromptNodeType.SLIDE:

                SlidePrompt slide = Instantiate(slidePrefab, promptContainer);
                slide.Initialize(node.position, node.endPosition, node.duration, onNodeResolved);  // also include end position for slide
                break;

            case PromptNodeType.SPIN:

                SpinPrompt spin = Instantiate(spinPrefab, promptContainer);
                spin.Initialize(node.position, node.requiredSpin, node.duration, onNodeResolved);  // include spin duration for spin
                break;
        }
    }
}