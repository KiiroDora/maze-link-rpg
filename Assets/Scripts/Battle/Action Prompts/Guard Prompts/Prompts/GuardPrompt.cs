using UnityEngine;
using System;
using TMPro;

public class GuardPrompt : SkillPrompt
{
    public Action<PromptHitType, int> callback;
    public bool resolved;

    public RectTransform rect;
    public TMP_Text promptText;
    float hitTime;

    public Vector2 spawnPosition; 
    public Vector2 targetPosition;  // target circle position
    public Vector2 disappearPosition;  // where the circles disappear

    int currentHits = 0;
    bool balloonStarted = false;

    public GuardNode node;


    public void Initialize(Vector2 startPos, Vector2 targetPos, Vector2 disPos, GuardNode nodeData, Action<PromptHitType, int> onHit)
    {
        rect = GetComponent<RectTransform>();

        spawnPosition = startPos;
        targetPosition = targetPos;
        disappearPosition = disPos;

        rect.anchoredPosition = spawnPosition;

        node = nodeData;

        duration = node.duration;  // RULE: Balloon prompts' duration + spawn time cannot exceed those of following nodes
        callback = onHit;

        currentHits = 0;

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

        if (node.type == GuardNodeType.BALLOON)  // balloon prompts only
        {
            timer += Time.deltaTime;

            if (timer >= duration)
            {
                float ratio = (float)currentHits / node.requiredHits;

                if (ratio >= 0.5f)
                {
                    Resolve(PromptHitType.GOOD);
                }
                        
                else
                {
                    Resolve(PromptHitType.MISS);                    
                }
            }

            return;  // we skip the movement code if it's a balloon
        }

        timer += Time.deltaTime;  // increment time for timer

        // lerp the prompt circle position to target circle
        float totalTravelTime = duration * 1.5f;  // passes through target

        float t = Mathf.Clamp01(timer / totalTravelTime);

        Vector2 endPosition = targetPosition + (targetPosition - spawnPosition); 

        rect.anchoredPosition = Vector2.Lerp(spawnPosition, endPosition, t);

        if (rect.anchoredPosition.x < disappearPosition.x)  // if timer expires and circle is out of screen, it's a miss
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
        callback?.Invoke(hit, 0);
        Destroy(gameObject);
    }

    public bool HandleBalloonInput()
    {
        if (node.type != GuardNodeType.BALLOON || resolved)
        {
            return false;
        }

        if (!balloonStarted)
        {
            balloonStarted = true;
        }

        currentHits++;

        if (currentHits >= node.requiredHits)
        {
            Resolve(PromptHitType.PERFECT);
        }
                
        promptText.text = (node.requiredHits - currentHits).ToString();

        float ratio = Mathf.Clamp(1.5f * currentHits / node.requiredHits, 0, 3);
        node.nodeTransform.localScale = new Vector3(2 + ratio, 2 + ratio, 0);

        return true;
    }

    public bool AcceptsInput(bool isLeftClick)
    {
        switch (node.type)
        {
            case GuardNodeType.LEFT:
                return isLeftClick;

            case GuardNodeType.RIGHT:
                return !isLeftClick;

            case GuardNodeType.ANY:
                return true;

            case GuardNodeType.BALLOON:
                return true;
        }

        return false;
    }
}