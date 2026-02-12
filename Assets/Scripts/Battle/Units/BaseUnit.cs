using UnityEngine;

public class BaseUnit : ScriptableObject
{
    public string unitName;
    public int level;
    public int maxhp, hp, atk, def, intel, res;


    public void TakeDamage(int damage)  // Take damage, if hp drops down to 0 trigger death
    {
        hp -= Mathf.Max(0, damage);
        if (hp <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        Debug.Log(name + " has died.");  // default, player or enemy will override it
    }

    public int CalculateDamage(BaseUnit target)
    {
        int damage = Mathf.Max(1, atk - target.def);  // substract target def from atk, minimum of 1 damage
        float randomVariation = Random.Range(0.8f, 1.2f);  // random scale for damage variation

        // scale the damage according to level difference and variation and turn it to an integer
        damage = Mathf.CeilToInt(damage * ((1 + (level - 1) * 0.1f) * randomVariation));  

        return damage;
    }
}
