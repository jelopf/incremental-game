using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CleaningSystem : MonoBehaviour
{
    public event Action<Pile> CleaningCompleted;

    private readonly HashSet<Pile> activePiles = new HashSet<Pile>();
    private EffectSystem effectSystem;
    private TalentSystem talentSystem;
    [SerializeField] private PileConfig ordinaryPileConfig;

    public bool IsCleaning => activePiles.Count > 0;

    public void Initialize(
        EffectSystem system,
        TalentSystem talents)
    {
        effectSystem = system;
        talentSystem = talents;
    }

    public void StartCleaning(Pile pile)
    {
        if (pile == null || activePiles.Contains(pile))
        {
            return;
        }

        activePiles.Add(pile);
        StartCoroutine(CleanPile(pile));
    }

    public void CancelCleaning()
    {
        if (!IsCleaning)
        {
            return;
        }

        StopAllCoroutines();
        activePiles.Clear();
    }

    private IEnumerator CleanPile(Pile pile)
    {
        float multiplier = effectSystem != null
            ? effectSystem.GetCleaningTimeMultiplier()
            : 1f;

        float talentMultiplier = talentSystem != null &&
            talentSystem.GetCurrentLevel(TalentType.CleaningTimeReduction) > 0
                ? 0.5f
                : 1f;

        float baseDuration = pile.Config.CleaningDuration;

        if (talentSystem != null &&
            talentSystem.GetCurrentLevel(TalentType.EqualCleaningTime) > 0 &&
            pile.Type != PileType.Ordinary)
        {
            baseDuration = ordinaryPileConfig.CleaningDuration;
        }

        float duration = baseDuration * multiplier * talentMultiplier;

        yield return new WaitForSeconds(duration);

        activePiles.Remove(pile);

        CleaningCompleted?.Invoke(pile);
    }
}
