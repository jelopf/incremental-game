using UnityEngine;

public class GridCell
{
    public Vector2Int Position { get; }
    public bool IsWalkable { get; set; }
    public bool IsOccupied { get; set; }

    public GridCell(Vector2Int position, bool isWalkable = true)
    {
        Position = position;
        IsWalkable = isWalkable;
        IsOccupied = false;
    }
}
