using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class GuardPrompt : MonoBehaviour, IPointerDownHandler
{
    float lifetime;  // how long the prompt will last
    float timer;  // basic timer

    bool resolved;  // bool to prevent double clicking

    Action<PromptHitType> callback;

    public void Initialize(float time, Action<PromptHitType> onHit)
    {
        lifetime = time;
        callback = onHit;
    }

    void Update()
    {
        if (resolved)  // do not proceed if the prompt pattern is resolved
        {
            return; 
        }

        timer += Time.deltaTime;  // increment time for timer

        if (timer >= lifetime)  // if timer expires, it's a miss
        {
            resolved = true;
            callback?.Invoke(PromptHitType.MISS);
            Destroy(gameObject);
        }
    }

    public void OnPointerDown(PointerEventData eventData)  // when the circle is clicked on
    {
        if (resolved)  // blocks double clicking
        {
            return; 
        }
        resolved = true;

        if (timer < lifetime * 0.4f)  // perfect criteria
        {
            callback?.Invoke(PromptHitType.PERFECT); 
        }

        else
        {
            callback?.Invoke(PromptHitType.GOOD);
        }

        Destroy(gameObject);
    }
}