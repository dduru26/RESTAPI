using TMPro;
using UnityEngine;

/// <summary>
/// UI LAYER - one row of the inventory list.
///
/// Attach this to the InventoryItemView PREFAB (not to anything in the scene).
/// One instance is spawned per InventoryItem at runtime.
/// </summary>
public class InventoryItemView : MonoBehaviour
{
    [Header("Text fields on this row")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text weightText;

    /// <summary>
    /// Fill this row with the values from a single inventory item.
    /// Called by PlayerDataView immediately after Instantiate().
    /// </summary>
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