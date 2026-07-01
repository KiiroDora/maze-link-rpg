using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButtonUI : MonoBehaviour
{
    public TMP_Text itemNameText;
    public TMP_Text quantityText;
    public TMP_Text descriptionText;
    public Button button;


    void Awake()
    {
        if (ItemUIManager.instance.descriptionText != null)
        {
            descriptionText = ItemUIManager.instance.descriptionText.GetComponent<TMP_Text>();
        }
    }

    public void Initialize(Item item, int quantity)
    {
        itemNameText.text = item.itemName;
        quantityText.text = "x" + quantity;
        // TODO: add icon (also to skills)
    }
}