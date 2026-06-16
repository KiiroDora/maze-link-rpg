using System.Linq;
using UnityEngine;

public class BaseRoadblockFlaggable : BaseFlaggable
{
    void Start()
    {
        TriggerAll();
    }

    public override void OnTrigger(int flagID)
    {
        if (FlagIDs.IndexOf(flagID) == 0)  // RULE: first flagID in any roadblock flaggable is the one that triggers the object removal
        {
            gameObject.SetActive(false);
        }
    }
}
