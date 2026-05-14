using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemUIManager : MonoBehaviour
{
    public static ItemUIManager instance;

    public GameObject panel;
    public Transform content;
    public GameObject itemButtonPrefab;
    public TMP_Text descriptionText;

    Button currentButton;
    InventorySlot currentSlot;

    public Button itemMenuButton;  // Battle only

    public Button useButton; // Overworld only
    public Button discardButton; // Overworld only
    
    public bool IsBattle => BattleManager.instance != null;


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        if (IsBattle)
        {
            Hide();
        }
    }

    #region BATTLE
    public void ShowItemsBattle()
    {
        panel.SetActive(true);
        itemMenuButton.interactable = false;

        Clear();

        foreach (var slot in InventoryManager.instance.inventory)
        {
            GameObject obj = Instantiate(itemButtonPrefab, content);

            ItemButtonUI ui = obj.GetComponent<ItemButtonUI>();
            ui.Initialize(slot.item, slot.quantity);
            // items with no quantity or overworld only are not interactable
            ui.button.interactable = slot.quantity > 0 && slot.item.restriction != Item.ItemUseRestriction.OVERWORLD_ONLY;  

            ui.button.onClick.AddListener(() =>
            {
                BattleManager.instance.OnItemSelected(slot.item);
            });
        }
    }

    public void OnCancelPressed()  // Battle only
    {
        BattleManager.instance.playerPhaseState = PlayerPhaseState.COMMAND;  // return to command state
        Hide();
    }

    public void Hide()
    {
        itemMenuButton.interactable = true;
        panel.SetActive(false);
    }
    #endregion

    #region OVERWORLD
    public void ShowItemsOverworld()
    {
        Clear();

        if (currentSlot == null)
            {
                if (InventoryManager.instance.inventory.Count > 0) 
                {
                    descriptionText.text = InventoryManager.instance.inventory[0].item.description;
                    currentSlot = InventoryManager.instance.inventory[0];
                }
                else
                {
                    descriptionText.text = "The inventory is empty.";
                }
            }
        else if (currentSlot != null)
            {
                descriptionText.text = currentSlot.item.description;
            }

        foreach (var slot in InventoryManager.instance.inventory)
        {
            GameObject obj = Instantiate(itemButtonPrefab, content);

            ItemButtonUI ui = obj.GetComponent<ItemButtonUI>();
            ui.Initialize(slot.item, slot.quantity);
            ui.button.interactable = slot.quantity > 0;  // items with no quantity are not interactable if they aren't removed

            ui.button.onClick.AddListener(() =>
            {
                if (currentButton == ui.button)
                {
                    if (slot.item.restriction == Item.ItemUseRestriction.BATTLE_ONLY)
                    {
                        return;
                    }

                    UseItemOverWorld(slot);
                }
                else
                {
                    if (descriptionText != null)
                    {
                        descriptionText.text = slot.item.description;
                    }
                    // TODO: highlight button
                    currentButton = ui.button;
                    currentSlot = slot;
                    useButton.interactable = slot.item.restriction != Item.ItemUseRestriction.BATTLE_ONLY;
                    discardButton.interactable = true;
                }
            });
        }
    }

    public void UseItemOverWorld(InventorySlot slot)
    {
        if (InventoryManager.instance.UseItem(slot.item))
        {
            if (currentSlot.quantity <= 0)
            {
                useButton.interactable = false;
                discardButton.interactable = false;
                currentButton = null;
                currentSlot = null;
            }
            ShowItemsOverworld();
        }
        else
        {
            Debug.Log("Failed item usage.");
        }
    }

    public void OnClickUseItem()
    {
        if (currentSlot == null || currentSlot.quantity <= 0 || currentSlot.item.restriction == Item.ItemUseRestriction.BATTLE_ONLY)
        {
            return;
        }

        UseItemOverWorld(currentSlot);
    }

    public void OnClickDiscardItem()
    {
        if (currentSlot == null || currentSlot.quantity <= 0)
        {
            return;
        }

        if (InventoryManager.instance.RemoveItem(currentSlot.item))
        {
            if (currentSlot.quantity <= 0)
            {
                useButton.interactable = false;
                discardButton.interactable = false;
                currentButton = null;
                currentSlot = null;
            }
            ShowItemsOverworld();
        }
        else
        {
            Debug.Log("Failed item deletion.");
        }
    }
    #endregion

    void Clear()
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
}