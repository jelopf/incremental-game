using UnityEngine;

public class LootSystem
{
    public LootRewardType GenerateRewardType()
    {
        int roll = Random.Range(0, 100);

        if (roll < 33)
        {
            return LootRewardType.SellableItem;
        }

        if (roll < 66)
        {
            return LootRewardType.Buff;
        }

        return LootRewardType.Debuff;
    }

    public ItemConfig GenerateItem(LootConfig config)
    {
        if (config == null || config.SellableItems.Count == 0)
        {
            return null;
        }

        int index = Random.Range(0, config.SellableItems.Count);

        return config.SellableItems[index];
    }

    public EffectConfig GenerateEffect(LootConfig config, LootRewardType rewardType)
    {
        if (config == null)
        {
            return null;
        }

        if (rewardType == LootRewardType.Buff)
        {
            if (config.BuffEffects.Count == 0)
                return null;

            int index = Random.Range(0, config.BuffEffects.Count);
            return config.BuffEffects[index];
        }

        if (rewardType == LootRewardType.Debuff)
        {
            if (config.DebuffEffects.Count == 0)
                return null;

            int index = Random.Range(0, config.DebuffEffects.Count);
            return config.DebuffEffects[index];
        }

        return null;
    }
}
