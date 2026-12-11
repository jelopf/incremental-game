using UnityEngine;

public class InventoryViewInitializer : MonoBehaviour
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

        inventoryView.Initialize(gameRoot.Profile.Inventory);
    }
}
