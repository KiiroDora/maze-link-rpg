using UnityEngine;

[CreateAssetMenu(menuName = "Items/Healing Item")]
public class HealingItem : Item
{
    public int healAmount;

    public override void Use()
    {
        Debug.Log("Healing for " + healAmount);

        if (BattleManager.instance != null)  // if in battle
        {
            BattleManager.instance.playerUnit.HealDamage(healAmount);
            HUD_Manager.instance.SpawnDamageText(BattleManager.instance.playerUnit, healAmount, isHeal:true);
        }
        else
        {
            int hp = GameManager.instance.playerData.hp;
            GameManager.instance.playerData.hp = Mathf.Min(hp + healAmount, GameManager.instance.playerData.maxhp);
        }
    }
}
