using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "TalentConfig",
    menuName = "Game/Progression/Talent Config"
)]
public class TalentConfig : ScriptableObject
{
    [Header("Основная информация")]
    public TalentType Type;
    public string TalentName;

    [TextArea]
    public string Description;

    public Sprite Icon;

    [Header("Стоимость")]
    public TalentCostType CostType;
    [Min(0)] public int BaseCost;
    [Min(0)] public int CostIncrease;

    [Header("Уровни")]
    [Min(1)] public int MaxLevel = 1;

    [Header("Эффект")]
    [Min(0)] public int ChanceBonusPerLevel;

    [Header("Разблокируемый предмет")]
    public ItemConfig UnlockedItem;

    [Header("Зависимости")]
    public List<TalentType> RequiredTalents =
        new List<TalentType>();

    public int GetCost(int currentLevel)
    {
        if (CostType == TalentCostType.Fixed)
            return BaseCost;

        return BaseCost + currentLevel * CostIncrease;
    }
}
