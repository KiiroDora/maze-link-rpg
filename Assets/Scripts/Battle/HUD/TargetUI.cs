using UnityEngine;
using TMPro;

public class TargetUI : MonoBehaviour
{    
    public GameObject normalVisual;
    public GameObject hoverVisual;
    public TMP_Text nameText;

    bool isActive;

    Transform worldAnchor;


    public void Initialize(BaseBattleUnit unit, Transform anchor)
    {
        worldAnchor = anchor;

        if (nameText != null)
        {
            nameText.text = unit.unitName;          
        }
    }

    void Update()
    {
        if (worldAnchor == null) 
        {
            return;
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldAnchor.position);
        transform.position = screenPos;
    }

    public void SetActiveState(bool state)
    {
        isActive = state;

        if (!state)
        {
            if (normalVisual != null) 
            {
                normalVisual.SetActive(false);
            }
            if (hoverVisual != null) 
            {
                hoverVisual.SetActive(false);
            }
            if (nameText != null) 
            {
                nameText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (normalVisual != null) 
            {
                normalVisual.SetActive(true);
            }
        }
    }

    public void SetHover(bool state)  // set target visuals depending on whether the mouse is hovering on enemy or not
    {
        if (!isActive) 
        {
            return;
        }

        if (normalVisual != null) 
        {
            normalVisual.SetActive(!state);
        }
        if (hoverVisual != null) 
        {
            hoverVisual.SetActive(state);
        }

        if (nameText != null) 
        {
            nameText.gameObject.SetActive(state);
        }
    }
}