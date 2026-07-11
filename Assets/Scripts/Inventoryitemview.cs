using TMPro;
using UnityEngine;


public class InventoryItemView : MonoBehaviour
{
    [Header("Text fields on this row")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text weightText;

    
    public void Bind(InventoryItem item)
    {
        if (item == null) return;

        itemNameText.text = item.itemName;
        quantityText.text = $"x{item.quantity}";

        // Show unit weight and, when the stack is larger than one, the total too.
        weightText.text = item.quantity > 1
            ? $"{item.weight} kg  ({item.TotalWeight} kg total)"
            : $"{item.weight} kg";
    }
}