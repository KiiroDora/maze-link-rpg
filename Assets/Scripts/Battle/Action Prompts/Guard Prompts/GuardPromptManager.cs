using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuardPromptManager : MonoBehaviour
{
    public GuardPrompt guardPrefab;
    public RectTransform container;

    GuardResult result;

    public static GuardPromptManager instance;

    void Awake()
    {
        if (instance != null && instance != this)
            Destroy(gameObject);
        else
            instance = this;
    }

    public IEnumerator PlayPattern(GuardPromptData pattern, System.Action<GuardResult> onComplete)
    {
        result = new GuardResult();

        float startTime = Time.time;

        foreach (var node in pattern.nodes)
        {
            float wait = startTime + node.spawnTime - Time.time;

            if (wait > 0)
                yield return new WaitForSeconds(wait);

            SpawnPrompt(node);
        }

        GuardNode last = pattern.nodes[pattern.nodes.Count - 1];

        yield return new WaitForSeconds(last.spawnTime + last.interactionTime);

        onComplete?.Invoke(result);
    }

    void SpawnPrompt(GuardNode node)
    {
        Debug.Log("Spawning guard prompt");
        GuardPrompt prompt = Instantiate(guardPrefab, container);

        RectTransform rect = prompt.GetComponent<RectTransform>();
        rect.anchoredPosition = node.position;

        prompt.Initialize(node.interactionTime, RegisterHit);
    }

    void RegisterHit(SkillPrompt.PromptHitType hit)
    {
        switch (hit)
        {
            case SkillPrompt.PromptHitType.PERFECT:
                result.perfect++;
                break;

            case SkillPrompt.PromptHitType.GOOD:
                result.good++;
                break;

            case SkillPrompt.PromptHitType.MISS:
                result.miss++;
                break;
        }
    }
}