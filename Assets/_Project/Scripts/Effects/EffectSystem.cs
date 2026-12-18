using System.Collections.Generic;
using UnityEngine;

public class EffectSystem
{
    private List<ActiveEffect> activeEffects =
        new List<ActiveEffect>();

    public IReadOnlyList<ActiveEffect> ActiveEffects => activeEffects;

    public ActiveEffect AddEffect(EffectConfig config)
    {
        if (config == null)
        {
            return null;
        }

        foreach (ActiveEffect effect in activeEffects)
        {
            if (effect.Config == config)
            {
                if (config.StackingType == EffectStackingType.Unique)
                {
                    return effect;
                }

                effect.AddStack();
                return effect;
            }
        }

        ActiveEffect newEffect = new ActiveEffect(config);
        activeEffects.Add(newEffect);

        return newEffect;
    }

    public void ClearEffects()
    {
        activeEffects.Clear();
    }

    public bool HasEffectAction(EffectAction action)
    {
        foreach (ActiveEffect effect in activeEffects)
        {
            if (effect.Config.Action == action)
            {
                return true;
            }
        }

        return false;
    }

    public float GetCleaningTimeMultiplier()
    {
        float multiplier = 1f;

        foreach (ActiveEffect effect in activeEffects)
        {
            multiplier *= Mathf.Pow(
                effect.Config.CleaningTimeMultiplier,
                effect.StackCount
            );
        }

        return multiplier;
    }
}
