using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private BaseBattleUnit enemyUnit;
    public Transform targetAnchor;

    public void Initialize(BaseBattleUnit unit)
    {
        enemyUnit = unit;
    }

    public Transform GetTargetAnchor()
    {
        if (targetAnchor != null) 
        {
            return targetAnchor; 
        }
        else
        {
            return transform;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (BattleManager.instance.playerPhaseState != PlayerPhaseState.TARGET)
        {
            return;            
        }

        HUD_Manager.instance.GetTargetUI(enemyUnit)?.SetHover(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HUD_Manager.instance.GetTargetUI(enemyUnit)?.SetHover(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (BattleManager.instance.playerPhaseState != PlayerPhaseState.TARGET)
        {
            return;
        }

        BattleManager.instance.OnTargetSelected(enemyUnit);
    }
}