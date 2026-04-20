using UnityEngine;

[CreateAssetMenu(menuName = "Items/SP Boost Item")]
public class SPBoostItem : Item
{
    public int spGainAmount;

    public override void Use()
    {
        Debug.Log("SP boosted for " + spGainAmount);

        if (BattleManager.instance != null)  // if in battle
        {
            BattleManager.instance.playerUnit.GainSP(spGainAmount);
        }
        else
        {
            Debug.Log("Cannot use in overworld");
        }
    }
}
