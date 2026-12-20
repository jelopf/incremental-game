using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "LootConfig",
    menuName = "Game/Loot Config"
)]
public class LootConfig : ScriptableObject
{
    [Header("Предметы")]
    public List<ItemConfig> SellableItems =
        new List<ItemConfig>();

    [Header("Положительные эффекты")]
    public List<EffectConfig> BuffEffects =
        new List<EffectConfig>();

    [Header("Отрицательные эффекты")]
    public List<EffectConfig> DebuffEffects =
        new List<EffectConfig>();
}
