using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDataView : MonoBehaviour
{
   
    private enum SortMode
    {
        NameAsc = 0,
        QuantityDesc = 1,
        WeightDesc = 2
    }

    [Header("Data source")]
    [Tooltip("Drag the GameManager here. It must have JsonBinPlayerDataService on it.")]
    [SerializeField] private MonoBehaviour dataServiceObject;

    [Header("Header panel")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthValueText;

    [Header("Position panel")]
    [SerializeField] private TMP_Text posXText;
    [SerializeField] private TMP_Text posYText;
    [SerializeField] private TMP_Text posZText;

    [Header("Inventory panel")]
    [Tooltip("Scroll View > Viewport > Content")]
    [SerializeField] private Transform inventoryContent;
    [SerializeField] private InventoryItemView inventoryItemPrefab;
    [SerializeField] private TMP_Text inventorySummaryText;

    [Header("Controls (optional / extra credit)")]
    [SerializeField] private Button refreshButton;
    [SerializeField] private TMP_Dropdown sortDropdown;
    [SerializeField] private TMP_InputField searchField;

    [Header("Status")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject contentRoot;   

        private IPlayerDataService dataService;

 
    private PlayerData currentPlayer;

    private SortMode currentSort = SortMode.NameAsc;
    private string currentSearch = string.Empty;

   

    private void Awake()
    {

        dataService = dataServiceObject as IPlayerDataService;

        if (dataService == null)
            Debug.LogError("[PlayerDataView] Data Service Object is missing or does not " +
                           "implement IPlayerDataService. Drag the GameManager into that slot.");
    }

    private void OnEnable()
    {
        if (dataService != null)
        {
            dataService.OnDataLoaded += HandleDataLoaded;
            dataService.OnLoadFailed += HandleLoadFailed;
        }

        // Wire the controls up in code so the Inspector cannot get out of sync.
        if (refreshButton != null) refreshButton.onClick.AddListener(Refresh);
        if (sortDropdown != null) sortDropdown.onValueChanged.AddListener(HandleSortChanged);
        if (searchField != null) searchField.onValueChanged.AddListener(HandleSearchChanged);
    }

    private void OnDisable()
    {
     
        if (dataService != null)
        {
            dataService.OnDataLoaded -= HandleDataLoaded;
            dataService.OnLoadFailed -= HandleLoadFailed;
        }

        if (refreshButton != null) refreshButton.onClick.RemoveListener(Refresh);
        if (sortDropdown != null) sortDropdown.onValueChanged.RemoveListener(HandleSortChanged);
        if (searchField != null) searchField.onValueChanged.RemoveListener(HandleSearchChanged);
    }

    private void Start()
    {
        SetupSortDropdown();
        Refresh();
    }

   
    public void Refresh()
    {
        if (dataService == null) return;

        SetLoadingState(true);
        dataService.FetchData();
    }

    private void HandleDataLoaded(PlayerData data)
    {
        SetLoadingState(false);

        currentPlayer = data;
        statusText.text = string.Empty;
        if (contentRoot != null) contentRoot.SetActive(true);

        DisplayHeader(data);
        DisplayPosition(data.position);
        DisplayInventory();   
    }

    private void HandleLoadFailed(string message)
    {
        SetLoadingState(false);

        statusText.text = $"{message}\n\nPress Refresh to try again.";

       
        if (contentRoot != null && currentPlayer == null) contentRoot.SetActive(false);
    }

    private void SetLoadingState(bool isLoading)
    {
        if (refreshButton != null) refreshButton.interactable = !isLoading;
        if (isLoading && statusText != null) statusText.text = "Loading player data...";
    }

    

    private void DisplayHeader(PlayerData data)
    {
        playerNameText.text = data.playerName;
        levelText.text = $"Level {data.level}";

        healthSlider.minValue = 0f;
        healthSlider.maxValue = 100f;
        healthSlider.value = data.health;

        if (healthValueText != null)
            healthValueText.text = $"{data.health} / 100 HP";
    }

    private void DisplayPosition(Vector3Data position)
    {
        if (position == null) return;

        posXText.text = $"X\n{position.x}";
        posYText.text = $"Y\n{position.y}";
        posZText.text = $"Z\n{position.z}";
    }

        private void DisplayInventory()
    {
        if (currentPlayer?.inventory == null) return;

      
        foreach (Transform child in inventoryContent)
            Destroy(child.gameObject);

        
        IEnumerable<InventoryItem> items = currentPlayer.inventory;

        if (!string.IsNullOrWhiteSpace(currentSearch))
        {
            items = items.Where(item =>
                item.itemName.ToLower().Contains(currentSearch.ToLower()));
        }

        items = currentSort switch
        {
            SortMode.QuantityDesc => items.OrderByDescending(item => item.quantity),
            SortMode.WeightDesc   => items.OrderByDescending(item => item.weight),
            _                     => items.OrderBy(item => item.itemName)
        };

        List<InventoryItem> visible = items.ToList();

        
        foreach (InventoryItem item in visible)
        {
            InventoryItemView row = Instantiate(inventoryItemPrefab, inventoryContent);
            row.Bind(item);
        }

        
        if (inventorySummaryText != null)
        {
            if (visible.Count == 0)
            {
                inventorySummaryText.text = "No items match your search.";
            }
            else
            {
                float totalWeight = visible.Sum(item => item.TotalWeight);
                inventorySummaryText.text =
                    $"{visible.Count} item type(s)  -  {totalWeight} kg carried";
            }
        }
    }

    

    private void SetupSortDropdown()
    {
        if (sortDropdown == null) return;

        sortDropdown.ClearOptions();
        sortDropdown.AddOptions(new List<string>
        {
            "Name (A-Z)",
            "Quantity (high to low)",
            "Weight (heavy to light)"
        });
        sortDropdown.SetValueWithoutNotify((int)currentSort);
    }

    private void HandleSortChanged(int index)
    {
        currentSort = (SortMode)index;
        DisplayInventory();
    }

    private void HandleSearchChanged(string query)
    {
        currentSearch = query;
        DisplayInventory();
    }
}