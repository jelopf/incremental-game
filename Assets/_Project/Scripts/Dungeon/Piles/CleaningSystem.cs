using System;
using System.Collections;
using UnityEngine;

public class CleaningSystem : MonoBehaviour
{
    public event Action<Pile> CleaningCompleted;

    public bool IsCleaning { get; private set; }

    private Coroutine cleaningCoroutine;
    private Pile currentPile;

    public void StartCleaning(Pile pile)
    {
        if (IsCleaning || pile == null)
        {
            return;
        }

        currentPile = pile;
        cleaningCoroutine = StartCoroutine(CleanPile(pile));
    }

    public void CancelCleaning()
    {
        if (!IsCleaning)
        {
            return;
        }

        StopCoroutine(cleaningCoroutine);

        cleaningCoroutine = null;
        currentPile = null;
        IsCleaning = false;
    }

    private IEnumerator CleanPile(Pile pile)
    {
        IsCleaning = true;

        yield return new WaitForSeconds(pile.Config.CleaningDuration);

        IsCleaning = false;
        cleaningCoroutine = null;
        currentPile = null;

        CleaningCompleted?.Invoke(pile);
    }
}
