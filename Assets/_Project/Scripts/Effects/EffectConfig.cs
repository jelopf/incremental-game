using UnityEngine;

[CreateAssetMenu(
    fileName = "EffectConfig",
    menuName = "Game/Effect Config"
)]
public class EffectConfig : ScriptableObject
{
    public string EffectName;

    [TextArea]
    public string Description;

    public Sprite Icon;

    public EffectType Type;

    [Header("Правило накопления")]
    public EffectStackingType StackingType;

    [Header("Действие эффекта")]
    public EffectAction Action;

    [Header("Параметры предметов")]
    public ItemConfig Item;
    public int ItemCount = 1;

    [Header("Параметры уборки")]
    public float CleaningTimeMultiplier = 1f;

    [Header("Параметры валюты")]
    public int CurrencyAmount;
}
