using UnityEngine;
using UnityEngine.UI;

public class SaleItem : MonoBehaviour
{
    [SerializeField] private Button button;

    private ItemConfig item;
    

    private void Start()
    {
        
    }
    private void Update()
    {
        InventoryView inventoryView = FindFirstObjectByType<InventoryView>();
        int index = inventoryView.SelectedItemIndex;
        if (index != -1)
            button.onClick.AddListener(() => SaleSelectedItem(index));
    }
    private void SaleSelectedItem(int index)
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();
        PlayerProfile profile = gameRoot.Profile;
        Inventory inventory = profile.Inventory;
        item = inventory.Items[index];
        profile.AddCoins(item.SellPrice);
        inventory.TryRemoveItemAt(index, out item);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveAllListeners();
    }
}
