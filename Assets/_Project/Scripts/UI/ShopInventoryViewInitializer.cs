using UnityEngine;

public class ShopInventoryViewInitializer : MonoBehaviour
{
    [SerializeField] private InventoryView inventoryView;

    private void Start()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();

        if (gameRoot == null)
        {
            Debug.LogError("GameRoot не найден!");
            return;
        }

        Inventory inventory = gameRoot.Profile.Inventory;

        inventoryView.Initialize(inventory);
    }
}
