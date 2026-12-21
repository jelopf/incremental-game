using UnityEngine;
using UnityEngine.UI;

public class SaleItem : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private InventoryView inventoryView;

    private PlayerProfile profile;

    private void Start()
    {

        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();

        if (gameRoot != null)
        {
            profile = gameRoot.Profile;
        }

        button.onClick.AddListener(SaleSelectedItem);
    }

    private void SaleSelectedItem()
    {
        if (inventoryView == null || profile == null)
            return;

        int index = inventoryView.SelectedItemIndex;
        Inventory inventory = profile.Inventory;

        if (index < 0 || index >= inventory.Items.Count)
            return;

        if (!inventory.TryRemoveItemAt(index, out ItemConfig soldItem))
            return;

        profile.AddCoins(soldItem.SellPrice);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(SaleSelectedItem);
        }
    }
}
