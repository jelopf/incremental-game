using UnityEngine;
using System.Collections.Generic;
using System;

public class DungeonLevelController : MonoBehaviour
{
    [SerializeField] private DungeonGridView dungeonGridView;
    [SerializeField] private Pile[] pilePrefabs;
    [SerializeField] private CleaningSystem cleaningSystem;

    private List<Pile> spawnedPiles = new List<Pile>();
    private bool isLevelCleared;

    public int RemainingPiles => spawnedPiles.Count;
    public event Action LevelCleared;

    private void Start()
    {
        SpawnPiles();
    }

    private void SpawnPiles()
    {
        SpawnPile(pilePrefabs[0], new Vector2Int(2, 2));
        SpawnPile(pilePrefabs[1], new Vector2Int(6, 3));
        SpawnPile(pilePrefabs[2], new Vector2Int(7, 7));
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
        spawnedPiles.Remove(pile);

        dungeonGridView.SetCellOccupied(pile.GridPosition, false);

        Destroy(pile.gameObject);

        if (RemainingPiles == 0 && !isLevelCleared)
        {
            isLevelCleared = true;
            LevelCleared?.Invoke();
        }
    }
}
