using UnityEngine;
using System.Collections.Generic;
using System;

public class DungeonLevelController : MonoBehaviour
{
    [SerializeField] private DungeonGridView dungeonGridView;
    [SerializeField] private CleaningSystem cleaningSystem;
    [SerializeField] private DungeonLevelConfig levelConfig;
    [SerializeField] private PlayerMovement playerMovement;

    private List<Pile> spawnedPiles = new List<Pile>();
    private bool isLevelCleared;

    public int RemainingPiles => spawnedPiles.Count;

    public int TotalPiles { get; private set; }

    public int CleanedPiles => TotalPiles - RemainingPiles;

    public float CleaningProgress =>
        TotalPiles > 0
            ? (float)CleanedPiles / TotalPiles * 100f
            : 0f;
    public event Action LevelCleared;
    public event Action<Pile> PileCleaned;

    public void InitializeSystems(
        EffectSystem effectSystem,
        TalentSystem talentSystem)
    {
        cleaningSystem.Initialize(effectSystem, talentSystem);
    }

    public void LoadLevel(DungeonLevelConfig config)
    {
        ClearLevel();

        isLevelCleared = false;

        levelConfig = config;

        if (!ValidateLevelConfig())
        {
            return;
        }

        dungeonGridView.Initialize(levelConfig);
        SpawnPlayer();
        SpawnPiles();
    }

    private void SpawnPiles()
    {
        foreach (PilePlacement placement in levelConfig.PilePlacements)
        {
            SpawnPile(placement.Prefab, placement.Position);
        }

        TotalPiles = spawnedPiles.Count;
    }

    public Pile FindNearestNeighborPile(Pile targetPile)
    {
        if (targetPile == null)
            return null;

        Pile nearestPile = null;
        float shortestDistance = float.MaxValue;

        foreach (Pile pile in spawnedPiles)
        {
            if (pile == null || pile == targetPile)
                continue;

            Vector2Int offset = pile.GridPosition - targetPile.GridPosition;

            if (Mathf.Abs(offset.x) > 1 ||
                Mathf.Abs(offset.y) > 1)
            {
                continue;
            }

            float distance = offset.sqrMagnitude;

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestPile = pile;
            }
        }

        return nearestPile;
    }

    private void SpawnPile(Pile prefab, Vector2Int cellPosition)
    {
        if (!dungeonGridView.CanPlacePile(cellPosition))
        {
            return;
        }

        Vector3 worldPosition = dungeonGridView.CellToWorld(cellPosition);

        Pile pile = Instantiate(prefab, worldPosition, Quaternion.identity);

        pile.Initialize(cellPosition);

        spawnedPiles.Add(pile);

        dungeonGridView.SetCellOccupied(cellPosition, true);
    }

    private void OnEnable()
    {
        cleaningSystem.CleaningCompleted += OnCleaningCompleted;
    }

    private void OnDisable()
    {
        cleaningSystem.CleaningCompleted -= OnCleaningCompleted;
    }

    private void OnCleaningCompleted(Pile pile)
    {
        PileCleaned?.Invoke(pile);

        spawnedPiles.Remove(pile);

        dungeonGridView.SetCellOccupied(pile.GridPosition, false);

        Destroy(pile.gameObject);

        if (RemainingPiles == 0 && !isLevelCleared)
        {
            isLevelCleared = true;
            LevelCleared?.Invoke();
        }
    }

    private void SpawnPlayer()
    {
        Vector3 spawnPosition =
            dungeonGridView.CellToWorld(levelConfig.PlayerSpawnPosition);

        playerMovement.transform.position = spawnPosition;
    }

    private bool ValidateLevelConfig()
    {
        if (levelConfig == null)
        {
            Debug.LogError("Не назначена конфигурация уровня!");
            return false;
        }

        if (levelConfig.Width <= 0 || levelConfig.Height <= 0)
        {
            Debug.LogError("Некорректный размер карты!");
            return false;
        }

        foreach (Vector2Int cell in levelConfig.BlockedCells)
        {
            if (!IsInsideGrid(cell))
            {
                Debug.LogError($"Препятствие находится за пределами карты: {cell}");
                return false;
            }
        }

        Vector2Int spawnPosition = levelConfig.PlayerSpawnPosition;

        if (!IsInsideGrid(spawnPosition) ||
            levelConfig.BlockedCells.Contains(spawnPosition))
        {
            Debug.LogError("Некорректная точка появления персонажа!");
            return false;
        }

        HashSet<Vector2Int> pilePositions = new HashSet<Vector2Int>();

        foreach (PilePlacement placement in levelConfig.PilePlacements)
        {
            if (placement == null || placement.Prefab == null)
            {
                Debug.LogError("У кучки не назначен prefab!");
                return false;
            }

            Vector2Int position = placement.Position;

            if (!IsInsideGrid(position))
            {
                Debug.LogError($"Кучка находится за пределами карты: {position}");
                return false;
            }

            if (levelConfig.BlockedCells.Contains(position))
            {
                Debug.LogError($"Кучка расположена на препятствии: {position}");
                return false;
            }

            if (position == spawnPosition)
            {
                Debug.LogError("Кучка расположена в точке появления персонажа!");
                return false;
            }

            if (!pilePositions.Add(position))
            {
                Debug.LogError($"Несколько кучек расположены в одной клетке: {position}");
                return false;
            }
        }

        return true;
    }

    private bool IsInsideGrid(Vector2Int position)
    {
        return position.x >= 0 &&
            position.x < levelConfig.Width &&
            position.y >= 0 &&
            position.y < levelConfig.Height;
    }

    private void ClearLevel()
    {
        foreach (Pile pile in spawnedPiles)
        {
            if (pile != null)
            {
                Destroy(pile.gameObject);
            }
        }

        spawnedPiles.Clear();
    }

    public void CancelCleaning()
    {
        cleaningSystem.CancelCleaning();
    }
}
