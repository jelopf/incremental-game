using UnityEngine;

public class HotbarView : MonoBehaviour
{
    [SerializeField] private HotbarItemView[] slots;

    private Inventory inventory;

    public void Initialize(Inventory inventory)
    {
        if (this.inventory != null)
        {
            this.inventory.OnInventoryChanged -= Refresh;
        }

        this.inventory = inventory;

        if (this.inventory != null)
        {
            this.inventory.OnInventoryChanged += Refresh;
        }

        Refresh();
    }

    private void Refresh()
    {
        if (inventory == null)
            return;

        int startIndex = Mathf.Max(0, inventory.Items.Count - slots.Length);

        for (int i = 0; i < slots.Length; i++)
        {
            int itemIndex = startIndex + i;

            if (itemIndex < inventory.Items.Count)
            {
                slots[i].SetItem(inventory.Items[itemIndex]);
            }
            else
            {
                slots[i].Clear();
            }
        }
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= Refresh;
        }
    }
}
