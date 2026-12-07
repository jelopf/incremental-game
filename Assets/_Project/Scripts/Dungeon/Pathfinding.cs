using System.Collections.Generic;
using UnityEngine;

public class Pathfinding
{
    private readonly DungeonGrid grid;

    private readonly Vector2Int[] directions =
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

    public Pathfinding(DungeonGrid grid)
    {
        this.grid = grid;
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int target)
    {
        if (!grid.CanMoveTo(start) || !grid.CanMoveTo(target))
        {
            return null;
        }

        if (start == target)
        {
            return new List<Vector2Int>();
        }

        List<Vector2Int> openSet = new List<Vector2Int>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        Dictionary<Vector2Int, int> gCost =
            new Dictionary<Vector2Int, int>();

        Dictionary<Vector2Int, int> fCost =
            new Dictionary<Vector2Int, int>();

        Dictionary<Vector2Int, Vector2Int> previous =
            new Dictionary<Vector2Int, Vector2Int>();

        openSet.Add(start);
        gCost[start] = 0;
        fCost[start] = GetDistance(start, target);

        while (openSet.Count > 0)
        {
            Vector2Int current = openSet[0];

            foreach (Vector2Int position in openSet)
            {
                if (fCost[position] < fCost[current])
                {
                    current = position;
                }
            }

            if (current == target)
            {
                return ReconstructPath(previous, start, target);
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (Vector2Int direction in directions)
            {
                Vector2Int neighbor = current + direction;

                if (!grid.CanMoveTo(neighbor) || closedSet.Contains(neighbor))
                {
                    continue;
                }

                bool isDiagonal = direction.x != 0 && direction.y != 0;

                if (isDiagonal)
                {
                    Vector2Int horizontal =
                        current + new Vector2Int(direction.x, 0);

                    Vector2Int vertical =
                        current + new Vector2Int(0, direction.y);

                    if (!grid.CanMoveTo(horizontal) ||
                        !grid.CanMoveTo(vertical))
                    {
                        continue;
                    }
                }

                int moveCost = isDiagonal ? 14 : 10;
                int newGCost = gCost[current] + moveCost;

                if (!gCost.ContainsKey(neighbor) ||
                    newGCost < gCost[neighbor])
                {
                    previous[neighbor] = current;
                    gCost[neighbor] = newGCost;
                    fCost[neighbor] =
                        newGCost + GetDistance(neighbor, target);

                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                    }
                }
            }
        }

        return null;
    }

    private int GetDistance(Vector2Int a, Vector2Int b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs(a.y - b.y);

        int diagonal = Mathf.Min(xDistance, yDistance);
        int straight = Mathf.Abs(xDistance - yDistance);

        return diagonal * 14 + straight * 10;
    }

    private List<Vector2Int> ReconstructPath(
        Dictionary<Vector2Int, Vector2Int> previous,
        Vector2Int start,
        Vector2Int target)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = target;

        while (current != start)
        {
            path.Add(current);
            current = previous[current];
        }

        path.Reverse();

        return path;
    }

    public List<Vector2Int> SmoothPath(
        Vector2Int start,
        List<Vector2Int> path)
    {
        if (path == null || path.Count <= 1)
        {
            return path;
        }

        List<Vector2Int> smoothPath = new List<Vector2Int>();

        Vector2Int current = start;
        int nextIndex = 0;

        while (nextIndex < path.Count)
        {
            int farthestIndex = nextIndex;

            for (int i = nextIndex + 1; i < path.Count; i++)
            {
                if (!grid.HasLineOfSight(current, path[i]))
                {
                    break;
                }

                farthestIndex = i;
            }

            current = path[farthestIndex];
            smoothPath.Add(current);
            nextIndex = farthestIndex + 1;
        }

        return smoothPath;
    }
}
