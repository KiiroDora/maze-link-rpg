using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class GuardPrompt : SkillPrompt, IPointerDownHandler
{
    bool resolved;  // bool to prevent double clicking

    Action<PromptHitType> callback;

    public void Initialize(float time, Action<PromptHitType> onHit)
    {
        duration = time;
        callback = onHit;
    }

    void Update()
    {
        if (resolved)  // do not proceed if the prompt pattern is resolved
        {
            return; 
        }

        timer += Time.deltaTime;  // increment time for timer

        if (timer >= duration)  // if timer expires, it's a miss
        {
            resolved = true;
            callback?.Invoke(PromptHitType.MISS);
            Destroy(gameObject);
        }
    }

    public void OnPointerDown(PointerEventData eventData)  // when the circle is clicked on
    {
        //TODO: finetune timing
        if (resolved)  // blocks double clicking
        {
            return; 
        }
        resolved = true;

        if (timer < duration * 0.3f)  // perfect criteria
        {
            callback?.Invoke(PromptHitType.PERFECT); 
        }

        else if (timer < duration * 0.6f)
        {
            callback?.Invoke(PromptHitType.GOOD);
        }

        else
        {
            callback?.Invoke(PromptHitType.MISS);
        }

        Destroy(gameObject);
    }
}