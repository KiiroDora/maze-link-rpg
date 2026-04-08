using UnityEngine;
using System;
using UnityEngine.EventSystems;

public class SlidePrompt : SkillPrompt, IPointerDownHandler, IPointerUpHandler  // the latter two are needed for mouse interactions
{
    public RectTransform startCircle;  // circle to start holding
    public RectTransform endCircle;  // circle to release at

    bool holding;  // = true when holding down the circle
    bool resolved = false;  // bool to prevent stacking inputs

    public Action<PromptHitType> callback;

    Vector2 endPos;  // position to finish on


    public void Initialize(Vector2 start, Vector2 end, float time, Action<PromptHitType> onHit)
    {
        endPos = end;

        startCircle.anchoredPosition = start;
        endCircle.anchoredPosition = end;

        duration = time;
        callback = onHit;
    }

    void Update()
    {
        if (resolved)  // failsafe
        {
            return;
        }

        timer += Time.deltaTime;  // increment time for timer

        if (holding)  // if the player is holding the circle
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                startCircle.parent as RectTransform,  // parent transform of the start circle except it's RectTransform
                Input.mousePosition,  // take the mouse position
                null,  // no camera needed
                out Vector2 mouse  // Vector2 mouse is given the correlating position on the canvas according to mouse position
            );

            float distance = Vector2.Distance(mouse, endPos);  // calculate distance between mouse and end position

            if (distance < 40f)  // Perfect condition
            {
                resolved = true;  // set input as resolved
                callback?.Invoke(PromptHitType.PERFECT); 
                Destroy(gameObject); 
            }

            if (timer >= duration)  // if timer goes above the set duration
            {
                if (distance < 100f)  // Good conditions
                {
                    resolved = true;  // set input as resolved
                    callback?.Invoke(PromptHitType.GOOD);  // Perfect if distance is less than 40f
                    Destroy(gameObject);  
                }
        
                else  // miss otherwise
                {
                    callback?.Invoke(PromptHitType.MISS);
                    Destroy(gameObject);
                }
            }
        }
    }

    // set the holding bool depending on whether the mouse is held down on circle or not
    public void OnPointerDown(PointerEventData eventData)  
    {
        holding = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        holding = false;
    }
}