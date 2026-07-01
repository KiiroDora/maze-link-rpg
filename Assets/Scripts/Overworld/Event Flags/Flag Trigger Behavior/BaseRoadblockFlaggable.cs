using System.Linq;
using UnityEngine;

public class BaseRoadblockFlaggable : BaseFlaggable
{
    void Start()
    {
        OnTrigger();
    }

    public override void OnTrigger()
    {
        if (EventFlagManager.instance.GetEventFlag(keyToUse))
        {
            gameObject.SetActive(false);
        }
    }
}
