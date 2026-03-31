using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class GuardPrompt : SkillPrompt
{
    public Action<PromptHitType> callback;
    public bool resolved;

    public RectTransform rect;
    float hitTime;

    public Vector2 spawnPosition; 
    public Vector2 targetPosition;  // target circle position


    public void Initialize(Vector2 startPos, Vector2 targetPos, float time, Action<PromptHitType> onHit)
    {
        rect = GetComponent<RectTransform>();

        spawnPosition = startPos;
        targetPosition = targetPos;

        rect.anchoredPosition = spawnPosition;  // initialize prompt circle position

        duration = time;
        callback = onHit;

        timer = 0f;
        resolved = false;

        hitTime = duration * 0.75f;
    }

    public float GetDeltaToHit()
    {
        return Mathf.Abs(timer - hitTime);
    }

    public bool IsWithinInputWindow(float windowMultiplier)
    {
        return GetDeltaToHit() <= duration * windowMultiplier;
    }

    void Update()
    {
        if (resolved)  // do not proceed if the prompt pattern is resolved
        {
            return; 
        }

        timer += Time.deltaTime;  // increment time for timer

        // lerp the prompt circle position to target circle
        float totalTravelTime = duration * 1.5f;  // passes through target

        float t = Mathf.Clamp01(timer / totalTravelTime);

        Vector2 endPosition = targetPosition + (targetPosition - spawnPosition);  // past the target, mirror the end position 

        rect.anchoredPosition = Vector2.Lerp(spawnPosition, endPosition, t);

        if (timer >= duration * 1.5f)  // if timer expires and circle is out of screen, it's a miss
        {
            Resolve(PromptHitType.MISS);
        }
    }

    public void Resolve(PromptHitType hit)
    {
        if (resolved) 
        {
            return;
        }

        resolved = true;
        callback?.Invoke(hit);
        Destroy(gameObject);
    }
}