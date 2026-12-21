using System.Collections.Generic;
using System;

public class TalentSystem
{
    private readonly PlayerProfile profile;
    private readonly List<TalentConfig> talentConfigs;

    public event Action<TalentType> TalentPurchased;

    public TalentSystem(
        PlayerProfile profile,
        List<TalentConfig> talentConfigs)
    {
        this.profile = profile ??
            throw new ArgumentNullException(nameof(profile));

        this.talentConfigs = talentConfigs ??
            throw new ArgumentNullException(nameof(talentConfigs));

        RefreshPermanentBonuses();
    }

    public int GetCurrentLevel(TalentType type)
    {
        return profile.GetTalentLevel(type);
    }

    public TalentConfig GetTalentConfig(TalentType type)
    {
        foreach (TalentConfig config in talentConfigs)
        {
            if (config != null && config.Type == type)
                return config;
        }

        return null;
    }

    public bool CanPurchase(TalentType type, out int cost)
    {
        cost = 0;

        TalentConfig config = GetTalentConfig(type);

        if (config == null)
            return false;

        if (config.MaxLevel <= 0)
            return false;

        int currentLevel = profile.GetTalentLevel(type);

        if (currentLevel >= config.MaxLevel)
            return false;

        if (!IsUnlocked(type))
            return false;

        cost = config.GetCost(currentLevel);

        return profile.Coins >= cost && cost > 0;
    }

    public bool TryPurchase(TalentType type)
    {
        if (!CanPurchase(type, out int cost))
            return false;

        int currentLevel = profile.GetTalentLevel(type);

        if (!profile.TrySpendCoins(cost))
            return false;

        profile.SetTalentLevel(type, currentLevel + 1);

        RefreshPermanentBonuses();

        TalentPurchased?.Invoke(type);

        return true;
    }

    public void RefreshPermanentBonuses()
    {
        int inventoryTalentLevel =
            profile.GetTalentLevel(TalentType.InventoryWeight);

        float maxWeight =
            profile.Inventory.BaseMaxWeight + 5f * inventoryTalentLevel;

        profile.Inventory.SetMaxWeight(maxWeight);
    }

    public bool IsUnlocked(TalentType type)
    {
        TalentConfig config = GetTalentConfig(type);

        if (config == null)
            return false;

        foreach (TalentType requiredType in config.RequiredTalents)
        {
            if (profile.GetTalentLevel(requiredType) <= 0)
                return false;
        }

        return true;
    }
}
