using System.Collections.Generic;
using UnityEngine;

public class DungeonGridView : MonoBehaviour
{
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Sprite defaultCellSprite;
    [SerializeField] private Sprite alternateCellSprite;

    [Range(0f, 1f)]
    [SerializeField] private float alternateChance = 0.1f;
    [SerializeField] private Sprite blockedCellSprite;

    private DungeonGrid grid;
    private Pathfinding pathfinding;

    private readonly List<GameObject> spawnedCellObjects =
    new List<GameObject>();

    public void Initialize(DungeonLevelConfig config)
    {
        grid = new DungeonGrid(config.Width, config.Height);

        foreach (Vector2Int blockedCell in config.BlockedCells)
        {
            grid.SetCellWalkable(blockedCell, false);
        }

        pathfinding = new Pathfinding(grid);

        CreateGridView();
    }

    private void CreateGridView()
    {
        foreach (GameObject cellObject in spawnedCellObjects)
        {
            if (cellObject != null)
            {
                Destroy(cellObject);
            }
        }

        spawnedCellObjects.Clear();

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                GridCell cell = grid.GetCell(new Vector2Int(x, y));

                Vector3 cellPosition = CellToWorld(cell.Position);

                GameObject cellObject = Instantiate(
                    cellPrefab,
                    cellPosition,
                    Quaternion.identity,
                    transform
                );

                spawnedCellObjects.Add(cellObject);

                cellObject.transform.localScale = new Vector3(
                    100f / 88f,
                    100f / 88f,
                    1f
                );

                SpriteRenderer spriteRenderer =
                    cellObject.GetComponent<SpriteRenderer>();

                if (cell.IsWalkable)
                {
                    spriteRenderer.sprite =
                        Random.value < alternateChance
                            ? alternateCellSprite
                            : defaultCellSprite;
                }

                if (!cell.IsWalkable)
                {
                    spriteRenderer.sprite = blockedCellSprite;
                    spriteRenderer.color = Color.white;
                }
            }
        }
    }

    public Vector2Int WorldToCell(Vector2 worldPosition)
    {
        int x = Mathf.RoundToInt(
            worldPosition.x + (grid.Width - 1) / 2f
        );

        int y = Mathf.RoundToInt(
            worldPosition.y + (grid.Height - 1) / 2f
        );

        return new Vector2Int(x, y);
    }

    public Vector3 CellToWorld(Vector2Int cellPosition)
    {
        float x = cellPosition.x - (grid.Width - 1) / 2f;
        float y = cellPosition.y - (grid.Height - 1) / 2f;

        return new Vector3(x, y, 0);
    }

    public List<Vector3> FindWorldPath(
        Vector2 startWorldPosition,
        Vector2 targetWorldPosition)
    {
        Vector2Int startCell = WorldToCell(startWorldPosition);
        Vector2Int targetCell = WorldToCell(targetWorldPosition);

        if (!grid.CanMoveTo(startCell) || !grid.CanMoveTo(targetCell))
        {
            return null;
        }

        if (startCell == targetCell)
        {
            return new List<Vector3>
            {
                targetWorldPosition
            };
        }

        List<Vector2Int> path =
            pathfinding.FindPath(startCell, targetCell);

        path = pathfinding.SmoothPath(startCell, path);

        if (path == null)
        {
            return null;
        }

        List<Vector3> worldPath = new List<Vector3>();

        foreach (Vector2Int cellPosition in path)
        {
            worldPath.Add(CellToWorld(cellPosition));
        }

        return worldPath;
    }

    public bool CanPlacePile(Vector2Int cellPosition)
    {
        return grid.CanMoveTo(cellPosition);
    }

    public bool CanMoveTo(Vector2 worldPosition)
    {
        Vector2Int cellPosition = WorldToCell(worldPosition);
        return grid.CanMoveTo(cellPosition);
    }

    public void SetCellOccupied(Vector2Int cellPosition, bool isOccupied)
    {
        grid.SetCellOccupied(cellPosition, isOccupied);
    }

    public bool TryGetNearestFreeCell(
        Vector2Int pilePosition,
        Vector2 playerWorldPosition,
        out Vector3 targetPosition)
    {
        Vector2Int[] directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, 1),
            new Vector2Int(-1, -1)
        };

        targetPosition = Vector3.zero;

        Vector2Int playerCell = WorldToCell(playerWorldPosition);

        float shortestDistance = float.MaxValue;
        bool found = false;

        foreach (Vector2Int direction in directions)
        {
            Vector2Int neighbor = pilePosition + direction;

            if (!grid.CanMoveTo(neighbor))
            {
                continue;
            }

            List<Vector2Int> path = pathfinding.FindPath(playerCell, neighbor);

            if (path == null)
            {
                continue;
            }

            Vector3 worldPosition = CellToWorld(neighbor);
            float distance = Vector2.Distance(playerWorldPosition, worldPosition);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                targetPosition = worldPosition;
                found = true;
            }
        }

        return found;
    }
}
