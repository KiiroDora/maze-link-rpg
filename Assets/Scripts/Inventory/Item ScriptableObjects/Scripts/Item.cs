using UnityEngine;

public abstract class Item : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int maxStack = 99;
    public string description;
    public enum ItemUseRestriction { BATTLE_ONLY, OVERWORLD_ONLY, NONE };
    public ItemUseRestriction restriction = ItemUseRestriction.NONE;

    public virtual void Use()
    {
        Debug.Log("Used " + itemName);
    }
}