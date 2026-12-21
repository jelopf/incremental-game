using System.Collections.Generic;
using System;
using UnityEngine;

public class Inventory
{
    private readonly List<ItemConfig> items = new List<ItemConfig>();
    private readonly List<float> itemWeights = new List<float>();

    public IReadOnlyList<ItemConfig> Items => items;

    public float MaxWeight { get; private set; }
    public float BaseMaxWeight { get; }

    public event Action OnInventoryChanged;

    public float CurrentWeight
    {
        get
        {
            float totalWeight = 0f;

            foreach (float weight in itemWeights)
            {
                totalWeight += weight;
            }

            return totalWeight;
        }
    }

    public Inventory(float maxWeight = 10f)
    {
        BaseMaxWeight = maxWeight;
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
        itemWeights.Add(item.Weight);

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
        itemWeights.RemoveAt(index);

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool SetItemWeight(int index, float weight)
    {
        if (index < 0 || index >= items.Count || weight < 0f)
            return false;

        itemWeights[index] = weight;

        OnInventoryChanged?.Invoke();
        return true;
    }

    public void SetMaxWeight(float maxWeight)
    {
        if (maxWeight < 0f)
            return;

        if (Mathf.Approximately(MaxWeight, maxWeight))
            return;

        MaxWeight = maxWeight;
        OnInventoryChanged?.Invoke();
    }

    public bool RemoveWeightFromRandomItem()
    {
        if (items.Count == 0)
            return false;

        int index = UnityEngine.Random.Range(0, items.Count);

        itemWeights[index] = 0f;

        OnInventoryChanged?.Invoke();

        return true;
    }
}
