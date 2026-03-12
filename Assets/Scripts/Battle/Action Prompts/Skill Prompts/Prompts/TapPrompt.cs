using UnityEngine;
using UnityEngine.UI;
using System;

public class TapPrompt : MonoBehaviour
{
    public RectTransform circleRect;  // the actual clickable circle part
    public RectTransform approachCircle;  // the larger circle that shrinks onto the main circle

    bool resolved = false;  // bool to prevent double clicking

    float lifetime;  // how long the prompt will last
    float timer;  // basic timer

    Action<PromptHitType> callback;  


    void Awake()
    {
        circleRect = GetComponent<RectTransform>();
    }

    public void Initialize(Vector2 position, float time, Action<PromptHitType> onHit)
    {
        circleRect.anchoredPosition = position;  // set position of circle according to the data

        lifetime = time;  // set the prompt time of circle according to the data
        callback = onHit;  // the given PromptHitType will be used by the method put in here

        approachCircle.localScale = Vector3.one * 2f;  // initialize outer circle size
    }

    void Update()
    {
        if (resolved)  // do not proceed if the prompt pattern is resolved
        {
            return;
        }

        timer += Time.deltaTime;  // increment time for timer

        float t = Mathf.Clamp01(timer / lifetime);  // for lerping (clamped to avoid inverting the circle)

        approachCircle.localScale = Vector3.Lerp(Vector3.one * 2f, Vector3.one, t);  // lerp the size of the outer circle

        if (timer >= lifetime && !resolved)  // destroy the object and count as miss if it times out while still not resolved
        {
            callback?.Invoke(PromptHitType.MISS);
            Destroy(gameObject);
        }
    }

    // TODO: turn this into pointer event
    public void OnClick()  // when the circle is clicked on
    {
        if (resolved)  // blocks double clicking
        { 
            return; 
        }
        resolved = true;

        float delta = Mathf.Abs(timer - lifetime);  // taking absolute difference to account for both early and late clicks 

        if (delta < 0.1f)  // ideal click timing
        {
            callback(PromptHitType.PERFECT); 
            Debug.Log("PERFECT");
        }

        else if (delta < 0.35f)  // a bit slower
        {
            callback(PromptHitType.GOOD);
            Debug.Log("GOOD");
        }

        else  // missed timing
        {
            callback(PromptHitType.MISS);
            Debug.Log("MISS");
        }

        Destroy(gameObject);  // once the hit type is decided, we don't need this object anymore so they are destroyed
    }
}

public enum PromptHitType
{
    PERFECT,
    GOOD,
    MISS
}