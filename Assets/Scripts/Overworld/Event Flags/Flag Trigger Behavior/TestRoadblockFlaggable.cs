using UnityEngine;

public class TestRoadblockFlaggable : BaseRoadblockFlaggable
{
    public override void OnTrigger(int flagID)
    {
        if (flagID == 7)
        {
            gameObject.transform.localScale *= 0.5f;
        }
        base.OnTrigger(flagID);
    }
}
