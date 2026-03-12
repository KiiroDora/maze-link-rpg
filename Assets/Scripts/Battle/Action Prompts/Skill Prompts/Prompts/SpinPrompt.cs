using UnityEngine;
using System;

public class SpinPrompt : MonoBehaviour
{
    public RectTransform spinner;  // spinner's transform

    float requiredSpin;  // how many degrees of spinning needed to complete input

    float accumulatedSpin;  // how many degrees of spinning obtained currently
    Vector2 lastMouse;
    Vector2 spinnerCenter;  // center position of spinner

    float duration;
    float timer;

    bool resolved;

    Action<PromptHitType> callback;

    public void Initialize(Vector2 pos, float requiredSpinDegrees, float approachTime, Action<PromptHitType> onHit)
    {
        // TODO: This most likely will end up being (0,0) always so could be removed
        spinner.anchoredPosition = pos;
        spinnerCenter = spinner.anchoredPosition;

        requiredSpin = requiredSpinDegrees;

        duration = approachTime;
        callback = onHit;

        lastMouse = Input.mousePosition;
    }

    void Update()
    {
        if (resolved)  // failsafe
        {
            return;
        }

        timer += Time.deltaTime;  // increment time for timer

        Vector2 currentMouse = Input.mousePosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(  // convert screen position of mouse to local position
            spinner.parent as RectTransform,
            currentMouse,
            null,
            out Vector2 currentMouseLocal
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(  // ditto for last mouse position
            spinner.parent as RectTransform,
            lastMouse,
            null,
            out Vector2 lastMouseLocal
        );

        float angle = Vector2.SignedAngle(  // take angle change between two mouse positions taking spinner's center as reference
            lastMouseLocal - spinnerCenter,
            currentMouseLocal - spinnerCenter
        );

        spinner.Rotate(0,0,angle);  // spin the spinner image
        accumulatedSpin += Mathf.Abs(angle);  // increase the accumulated spin by the calculated angle

        lastMouse = currentMouse;  // update last mouse position

        if (accumulatedSpin >= requiredSpin && !resolved)  // Perfect condition
        {
            resolved = true; // set input as resolved
            callback?.Invoke(PromptHitType.PERFECT);
            Destroy(gameObject);
        }

        if (timer >= duration)  // once timer exceeds the duration
        {
            resolved = true;  // set input as resolved

            if (accumulatedSpin > requiredSpin * 0.6f)  // Good condition
            {
                callback?.Invoke(PromptHitType.GOOD);
            }
            else  // misses otherwise
            {
                callback?.Invoke(PromptHitType.MISS); 
            }

            Destroy(gameObject);  
        }
    }
}