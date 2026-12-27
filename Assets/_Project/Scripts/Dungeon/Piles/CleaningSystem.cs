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
        pile.NotifyCleaningStarted();

        StartCoroutine(CleanPile(pile));
    }

    public void CancelCleaning()
    {
        if (!IsCleaning)
        {
            return;
        }

        StopAllCoroutines();

        foreach (Pile pile in activePiles)
        {
            if (pile != null)
            {
                pile.NotifyCleaningStopped();
            }
        }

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

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / duration);
            pile.NotifyCleaningProgress(progress);

            yield return null;
        }

        pile.NotifyCleaningProgress(1f);
        pile.NotifyCleaningStopped();

        activePiles.Remove(pile);

        CleaningCompleted?.Invoke(pile);
    }
}
