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

    List<SkillPrompt> activePrompts = new List<SkillPrompt>();  // list to keep track of active patterns
    bool isCancelled;  // to cancel patterns prematurely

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
        isCancelled = false;

        if (pattern.nodes.Count == 0)  // safeguard for empty patterns
        {
            onComplete?.Invoke();
            yield break;
        }

        float startTime = Time.time;  // record the time of the pattern starting

        foreach (var node in pattern.nodes)
        {
            if (isCancelled)  // stop iterating if cancelled
            {
                yield break;
            }

            pattern.currentNode = node;
            float waitTime = startTime + node.spawnTime - Time.time;  // calculate the time needed to resolve the node

            if (waitTime > 0) 
            {
                yield return new WaitForSeconds(waitTime); 
            }

            if (isCancelled)  // stop iterating if cancelled
            {
                yield break;
            }

            SpawnPrompt(node, onNodeResolved);
        }

        PromptNode lastNode = pattern.nodes[pattern.nodes.Count - 1];
        float patternEndTime = startTime + lastNode.spawnTime + lastNode.duration;  // the pattern ends after the last node resolves
        float remainingTime = patternEndTime - Time.time;

        if (remainingTime > 0)  // wait for pattern to end if there's still time left
        {
            float timer = 0f;
            while (timer < remainingTime)  // if cancelled, will cut wait time to immediately end
            {
                if (isCancelled) 
                {
                    yield break;
                }

                timer += Time.deltaTime;
                yield return null;
            }
        }

        if (!isCancelled)
        {
            onComplete?.Invoke();
        }
    }

    void SpawnPrompt(PromptNode node, System.Action<SkillPrompt.PromptHitType> onNodeResolved)
    {
        switch(node.type)
        {
            case PromptNodeType.TAP:

                TapPrompt tap = Instantiate(tapPrefab, promptContainer);  // create gameobject for the prompt circle

                // initialize the prompt circle with position and timing
                tap.Initialize(node.position, node.duration, (hit) =>
                {
                    activePrompts.Remove(tap);  // remove finished prompts from the list
                    onNodeResolved?.Invoke(hit);
                });
                activePrompts.Add(tap);  // add the newly initialized prompt to the list
                break;

            case PromptNodeType.SLIDE:

                SlidePrompt slide = Instantiate(slidePrefab, promptContainer);

                // also include end position for slide
                slide.Initialize(node.position, node.endPosition, node.duration, (hit) =>
                {
                    activePrompts.Remove(slide);
                    onNodeResolved?.Invoke(hit);
                });
                activePrompts.Add(slide);
                break;

            case PromptNodeType.SPIN:

                SpinPrompt spin = Instantiate(spinPrefab, promptContainer);

                // include spin duration for spin
                spin.Initialize(node.position, node.requiredSpin, node.duration, (hit) =>
                {
                    activePrompts.Remove(spin);
                    onNodeResolved?.Invoke(hit);
                });
                activePrompts.Add(spin);
                break;
        }
    }

    public void CancelPattern()  // aborts pattern by wiping everything out
    {
        isCancelled = true;

        foreach (var prompt in activePrompts)
        {
            if (prompt != null)
            {
                Destroy(prompt.gameObject);
            }
        }

        activePrompts.Clear();
    }

    public void ResetState()
    {
        CancelPattern();
        isCancelled = false;
    }
}