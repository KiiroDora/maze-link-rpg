using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class ItemUIManager : MonoBehaviour
{
    public static ItemUIManager instance;

    public GameObject panel;
    public Transform content;
    public GameObject itemButtonPrefab;

    public Button itemMenuButton;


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

        Hide();
    }

    public void ShowItems(List<InventorySlot> inventory)
    {
        panel.SetActive(true);
        itemMenuButton.interactable = false;

        Clear();

        foreach (var slot in inventory)
        {
            GameObject obj = Instantiate(itemButtonPrefab, content);

            ItemButtonUI ui = obj.GetComponent<ItemButtonUI>();
            ui.Initialize(slot.item, slot.quantity);
            ui.button.interactable = slot.quantity > 0;  // items with no quantity are not interactable

            ui.button.onClick.AddListener(() =>
            {
                BattleManager.instance.OnItemSelected(slot.item);
            });
        }
    }

    public void OnCancelPressed()
    {
        BattleManager.instance.playerPhaseState = PlayerPhaseState.COMMAND;  // return to command state
        Hide();
    }

    public void Hide()
    {
        itemMenuButton.interactable = true;
        panel.SetActive(false);
    }

    void Clear()
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
}