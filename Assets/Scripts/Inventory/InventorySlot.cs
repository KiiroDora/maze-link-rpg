[System.Serializable]
public class InventorySlot
{
    public Item item;
    public int quantity;

    public InventorySlot(Item item, int amount)
    {
        this.item = item;
        quantity = amount;
    }
}