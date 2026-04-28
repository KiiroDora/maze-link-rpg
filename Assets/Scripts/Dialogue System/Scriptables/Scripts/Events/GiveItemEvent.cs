using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue Events/Give Item")]
public class GiveItemEvent : DialogueEvent
{
    public Item item;
    public int amount = 1;

    public override void Execute()
    {
        InventoryManager.instance.AddItem(item, amount);
    }
}