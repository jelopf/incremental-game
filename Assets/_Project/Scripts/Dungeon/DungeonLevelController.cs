using UnityEngine;
using System.Collections.Generic;

public class DungeonLevelController : MonoBehaviour
{
    [SerializeField] private DungeonGridView dungeonGridView;
    [SerializeField] private Pile[] pilePrefabs;

    private List<Pile> spawnedPiles = new List<Pile>();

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
            Debug.LogWarning("Нельзя разместить кучку в клетке: " + cellPosition);
            return;
        }

        Vector3 worldPosition = dungeonGridView.CellToWorld(cellPosition);

        Pile pile = Instantiate(prefab, worldPosition, Quaternion.identity);

        pile.Initialize(cellPosition);

        spawnedPiles.Add(pile);

        dungeonGridView.SetCellOccupied(cellPosition, true);
    }
}
