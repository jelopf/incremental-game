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

    [Header("Параметры уборки")]
    public float CleaningTimeMultiplier = 1f;
}
