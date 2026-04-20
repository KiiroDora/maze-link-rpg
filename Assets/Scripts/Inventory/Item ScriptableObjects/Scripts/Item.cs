using UnityEngine;

public abstract class Item : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int maxStack = 99;

    public virtual void Use()
    {
        Debug.Log("Used " + itemName);
    }
}