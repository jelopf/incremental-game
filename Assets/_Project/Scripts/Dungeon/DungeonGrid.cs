using UnityEngine;

public class DungeonGrid
{
    private GridCell[,] cells;

    public int Width { get; }
    public int Height { get; }

    public DungeonGrid(int width, int height)
    {
        Width = width;
        Height = height;

        cells = new GridCell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);
                cells[x, y] = new GridCell(position);
            }
        }
    }

    public GridCell GetCell(Vector2Int position)
    {
        if (position.x < 0 || position.x >= Width ||
            position.y < 0 || position.y >= Height)
        {
            return null;
        }

        return cells[position.x, position.y];
    }

    public void SetCellWalkable(Vector2Int position, bool isWalkable)
    {
        GridCell cell = GetCell(position);

        if (cell != null)
        {
            cell.IsWalkable = isWalkable;
        }
    }

    public void SetCellOccupied(Vector2Int position, bool isOccupied)
    {
        GridCell cell = GetCell(position);

        if (cell != null)
        {
            cell.IsOccupied = isOccupied;
        }
    }

    public bool CanMoveTo(Vector2Int position)
    {
        GridCell cell = GetCell(position);

        return cell != null &&
               cell.IsWalkable &&
               !cell.IsOccupied;
    }

    public bool HasLineOfSight(Vector2Int start, Vector2Int end)
    {
        int x = start.x;
        int y = start.y;

        int dx = Mathf.Abs(end.x - start.x);
        int dy = Mathf.Abs(end.y - start.y);

        int stepX = start.x < end.x ? 1 : -1;
        int stepY = start.y < end.y ? 1 : -1;

        int error = dx - dy;

        while (true)
        {
            if (!CanMoveTo(new Vector2Int(x, y)))
            {
                return false;
            }

            if (x == end.x && y == end.y)
            {
                return true;
            }

            int doubleError = error * 2;

            bool moveX = doubleError > -dy;
            bool moveY = doubleError < dx;

            if (moveX && moveY)
            {
                Vector2Int horizontal = new Vector2Int(x + stepX, y);
                Vector2Int vertical = new Vector2Int(x, y + stepY);

                if (!CanMoveTo(horizontal) || !CanMoveTo(vertical))
                {
                    return false;
                }
            }

            if (moveX)
            {
                error -= dy;
                x += stepX;
            }

            if (moveY)
            {
                error += dx;
                y += stepY;
            }
        }
    }
}
