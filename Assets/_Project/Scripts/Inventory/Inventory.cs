using System.Collections.Generic;
using System;

public class Inventory
{
    private readonly List<ItemConfig> items = new List<ItemConfig>();

    public IReadOnlyList<ItemConfig> Items => items;

    public float MaxWeight { get; private set; }

    public event Action OnInventoryChanged;

    public float CurrentWeight
    {
        get
        {
            float totalWeight = 0f;

            foreach (ItemConfig item in items)
            {
                totalWeight += item.Weight;
            }

            return totalWeight;
        }
    }

    public Inventory(float maxWeight = 10f)
    {
        MaxWeight = maxWeight;
    }

    public bool CanAddItem(ItemConfig item)
    {
        if (item == null)
            return false;

        return CurrentWeight + item.Weight <= MaxWeight;
    }

    public bool TryAddItem(ItemConfig item)
    {
        if (!CanAddItem(item))
            return false;

        items.Add(item);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TryRemoveItemAt(int index, out ItemConfig removedItem)
    {
        removedItem = null;

        if (index < 0 || index >= items.Count)
            return false;

        removedItem = items[index];
        items.RemoveAt(index);
        OnInventoryChanged?.Invoke();

        return true;
    }

    public void SetMaxWeight(float maxWeight)
    {
        if (maxWeight < 0f)
            return;

        MaxWeight = maxWeight;
    }
}
