using UnityEngine;

[CreateAssetMenu(menuName = "Items/SP Boost Item")]
public class SPBoostItem : Item
{
    public int spGainAmount;

    public override void Use()
    {
        if (BattleManager.instance != null)  // if in battle
        {
            Debug.Log("SP boosted for " + spGainAmount);
            BattleManager.instance.playerUnit.GainSP(spGainAmount);
        }
        else
        {
            Debug.Log("Cannot use in overworld");
            InventoryManager.instance.AddItem(this);
        }
    }
}
