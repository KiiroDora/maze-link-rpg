using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour, ISaveable
{
    public static InventoryManager instance;

    public List<InventorySlot> inventory = new List<InventorySlot>();


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);  // must be present both on overworld and battle scenes
        }
    }

    public void AddItem(Item item, int amount = 1)
    {
        InventorySlot slot = inventory.Find(s => s.item == item);

        if (slot != null)
        {
            if (slot.quantity > item.maxStack)
            {
                Debug.Log("Max amount reached. Can't get item.");  // placeholder
                // TODO: find a way to handle rejecting getting an item due to circumstances like this
                return;
            }

            slot.quantity += amount;  
        }
        else
        {
            inventory.Add(new InventorySlot(item, Mathf.Min(amount, item.maxStack)));
        }

        Debug.Log(item.itemName + " added. Total: " + GetItemCount(item));
    }

    public bool RemoveItem(Item item, int amount = 1)  // returns bool because UseItem needs its result 
    {
        InventorySlot slot = inventory.Find(s => s.item == item);

        if (slot == null || slot.quantity < amount)
        {
            Debug.Log("Not enough " + item.itemName);
            return false;
        }

        slot.quantity -= amount;

        if (slot.quantity <= 0)
        {
            inventory.Remove(slot);
        }

        return true;
    }

    public bool UseItem(Item item)
    {
        if (RemoveItem(item))
        {
            item.Use();
            return true;
        }

        return false;
    }

    public int GetItemCount(Item item)
    {
        InventorySlot slot = inventory.Find(s => s.item == item);

        if (slot != null)
        {
            return slot.quantity;
        }
        else
        {
            return 0;
        }
    }

    #region SAVE
    struct InventorySaveData
    {
        public List<InventorySlot> inventory;
    }

    string ISaveable.UID => "Inventory";
    
    object ISaveable.CaptureState()
    {
        return new InventorySaveData
        {
            inventory = inventory
        };
    }

    void ISaveable.LoadState(string state)
    {
        InventorySaveData save = JsonUtility.FromJson<InventorySaveData>(state);
        inventory.Clear();
        inventory = save.inventory;
    }
    #endregion
}