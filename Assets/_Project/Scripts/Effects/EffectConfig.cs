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
    public int ItemCount;

    [Header("Параметры уборки")]
    public float CleaningTimeMultiplier;

    [Header("Параметры валюты")]
    public int CurrencyAmount;

    [Header("Параметры штрафа")]
    public float CurrencyLossPercent;
    public int DurationLevels;

    [Header("Параметры принудительного выхода")]
    public float ExitDelay;
}
