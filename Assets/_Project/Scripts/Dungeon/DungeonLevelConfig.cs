using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PilePlacement
{
    public Pile Prefab;
    public Vector2Int Position;
}

[CreateAssetMenu(
    fileName = "DungeonLevelConfig",
    menuName = "Game/Dungeon Level Config"
)]
public class DungeonLevelConfig : ScriptableObject
{
    public int Width = 10;
    public int Height = 10;

    public List<Vector2Int> BlockedCells = new List<Vector2Int>();

    public Vector2Int PlayerSpawnPosition;

    public List<PilePlacement> PilePlacements =
        new List<PilePlacement>();
}
