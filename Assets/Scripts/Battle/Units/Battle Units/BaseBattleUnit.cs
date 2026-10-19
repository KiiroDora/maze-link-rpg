using UnityEngine;

public class BaseBattleUnit
{
    public object baseData;  // BaseUnit data to receive from

    public string unitName;
    public int level;
    public int maxhp, hp, str, con, intel, res;
    public int maxsp, sp;

    public System.Action OnHPChanged;  // event for when hp changes, mostly for HUD updates

    public bool IsPlayer => this is BasePlayerBattleUnit;  // whether the unit is Player or Enemy


    public void TakeDamage(int damage)  // Take damage, if hp drops down to 0 trigger death
    {
        hp -= Mathf.Max(0, damage);
        hp = Mathf.Max(0, hp);  // limit the hp value to prevent negative hp

        OnHPChanged?.Invoke();  // invoke the event when hp changes

        if (hp <= 0 && IsPlayer)
        {
            Die();
        }
    }

    public void HealDamage(int amount)  // Take damage, if hp drops down to 0 trigger death
    {
        hp += Mathf.Max(0, amount);
        hp = Mathf.Min(hp, maxhp); 

        OnHPChanged?.Invoke();  // invoke the event when hp changes
    }

    public int CalculateDamageMultiplier(BaseBattleUnit target, bool isMagic)
    {
        int damageMultiplier;
        if (isMagic) 
        {  
            damageMultiplier = Mathf.Max(0, intel / target.res);  // derive multiplier from magic attack / defense 
        }
        else 
        { 
            damageMultiplier = Mathf.Max(0, str / target.con);  // derive multiplier from attack / defense 
        }  
        
        return damageMultiplier;
    }

    public virtual void Die()
    {
    }
}
