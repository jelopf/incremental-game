using System;
using UnityEngine;

public class Pile : MonoBehaviour
{
    [SerializeField] private PileConfig config;

    public event Action CleaningStarted;
    public event Action<float> CleaningProgressChanged;
    public event Action CleaningStopped;

    public PileConfig Config => config;
    public PileType Type => config.Type;

    public Vector2Int GridPosition { get; private set; }

    public void Initialize(Vector2Int gridPosition)
    {
        GridPosition = gridPosition;
    }

    public void NotifyCleaningStarted()
    {
        CleaningStarted?.Invoke();
    }

    public void NotifyCleaningProgress(float progress)
    {
        CleaningProgressChanged?.Invoke(progress);
    }

    public void NotifyCleaningStopped()
    {
        CleaningStopped?.Invoke();
    }
}
