using UnityEngine;

public class InventoryViewInitializer : MonoBehaviour
{
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private HotbarView hotbarView;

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
        hotbarView.Initialize(inventory);
    }
}
