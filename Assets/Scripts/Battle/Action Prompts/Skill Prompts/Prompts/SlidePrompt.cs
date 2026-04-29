using UnityEngine;
using System;
using UnityEngine.EventSystems;

public class SlidePrompt : SkillPrompt, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform startCircle;
    public RectTransform endCircle;
    public RectTransform movingCircle;

    public RectTransform trackingLine;
    public float lineThickness = 10f;

    bool holding;
    bool resolved = false;

    public Action<PromptHitType, int> callback;

    Vector2 startPos;
    Vector2 endPos;
    

    public void Initialize(Vector2 start, Vector2 end, float time, Action<PromptHitType, int> onHit)
    {
        startPos = start;
        endPos = end;

        startCircle.anchoredPosition = start;
        endCircle.anchoredPosition = end;
        movingCircle.anchoredPosition = start;

        duration = time;
        callback = onHit;
    }

    void UpdateLine()
    {
        Vector2 start = startCircle.anchoredPosition;
        Vector2 end = endCircle.anchoredPosition;

        Vector2 direction = end - start;
        float distance = direction.magnitude;

        trackingLine.anchoredPosition = start + direction * 0.5f;
        trackingLine.sizeDelta = new Vector2(distance, lineThickness);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        trackingLine.localRotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        if (resolved) 
        {
            return;
        }

        timer += Time.deltaTime;

        UpdateLine();

        if (holding)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                startCircle.parent as RectTransform,
                Input.mousePosition,
                null,
                out Vector2 mouse
            );

            Vector2 projected = ProjectPointOnLine(mouse, startPos, endPos);
            movingCircle.anchoredPosition = projected;

            float distanceToEnd = Vector2.Distance(projected, endPos);

            if (distanceToEnd < 40f)
            {
                Resolve(PromptHitType.PERFECT);
                return;
            }

            if (timer >= duration)
            {
                if (distanceToEnd < 100f)
                {
                    Resolve(PromptHitType.GOOD);
                }
                else
                {
                    Resolve(PromptHitType.MISS);
                }
            }
        }
        else if (timer >= duration)
        {
            Resolve(PromptHitType.MISS);
        }
    }

    Vector2 ProjectPointOnLine(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 ap = point - a;
        Vector2 ab = (b - a).normalized;

        float distance = Vector2.Dot(ap, ab);
        return a + ab * Mathf.Clamp(distance, 0f, Vector2.Distance(a, b));
    }

    protected void SpawnResultText(PromptHitType result, int value)
    {
        if (floatingTextPrefab == null) return;

        GameObject obj = Instantiate(floatingTextPrefab, transform.parent);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = ((RectTransform)transform).anchoredPosition;

        FloatingText ft = obj.GetComponent<FloatingText>();

        if (result == PromptHitType.MISS)
        {
            ft.Initialize("MISS");
        }
        else
        {
            ft.Initialize(value.ToString());
        }
    }

    void Resolve(PromptHitType result)
    {
        if (resolved) 
        {
            return;
        }

        resolved = true;

        int value = 0;

        if (result == PromptHitType.MISS)
        {
            value = 0;
        }
        else
        {
            value = CalculateValue(result);
        }

        callback?.Invoke(result, value);

        if (showResultText)
        {
            SpawnResultText(result, value);
        }

        Destroy(gameObject);
    }

    int CalculateValue(PromptHitType result)
    {
        switch (result)
        {
            case PromptHitType.PERFECT:
                return 100;

            case PromptHitType.GOOD:
                return 70;

            default:
                return 0;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        holding = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        holding = false;
    }
}