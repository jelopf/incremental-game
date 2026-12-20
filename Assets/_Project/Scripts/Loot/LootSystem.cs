using UnityEngine;

public class LootSystem
{
    private const int BaseItemChance = 33;
    private const int BaseBuffChance = 33;
    private const int ChancePerTalentLevel = 5;

    public LootRewardType GenerateRewardType(TalentSystem talentSystem)
    {
        int itemChance = BaseItemChance;
        int buffChance = BaseBuffChance;

        if (talentSystem != null)
        {
            TalentConfig itemConfig =
                talentSystem.GetTalentConfig(TalentType.ItemChance);

            TalentConfig positiveEffectConfig =
                talentSystem.GetTalentConfig(TalentType.PositiveEffectChance);

            int itemLevel =
                talentSystem.GetCurrentLevel(TalentType.ItemChance);

            int positiveEffectLevel =
                talentSystem.GetCurrentLevel(TalentType.PositiveEffectChance);

            if (itemConfig != null)
                itemChance += itemLevel * itemConfig.ChanceBonusPerLevel;

            if (positiveEffectConfig != null)
                buffChance += positiveEffectLevel *
                    positiveEffectConfig.ChanceBonusPerLevel;
        }

        itemChance = Mathf.Clamp(itemChance, 0, 100);
        buffChance = Mathf.Clamp(buffChance, 0, 100 - itemChance);

        int roll = Random.Range(0, 100);

        if (roll < itemChance)
            return LootRewardType.SellableItem;

        if (roll < itemChance + buffChance)
            return LootRewardType.Buff;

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
