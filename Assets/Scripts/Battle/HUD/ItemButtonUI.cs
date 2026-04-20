using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButtonUI : MonoBehaviour
{
    public TMP_Text itemNameText;
    public TMP_Text quantityText;
    public Button button;

    public void Initialize(Item item, int quantity)
    {
        itemNameText.text = item.itemName;
        quantityText.text = "x" + quantity;
        // TODO: add icon (also to skills)
    }
}