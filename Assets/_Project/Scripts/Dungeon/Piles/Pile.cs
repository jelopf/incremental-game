using UnityEngine;

public class Pile : MonoBehaviour
{
    [SerializeField] private PileConfig config;

    public PileConfig Config => config;
    public PileType Type => config.Type;

    public Vector2Int GridPosition { get; private set; }

    public void Initialize(Vector2Int gridPosition)
    {
        GridPosition = gridPosition;
    }
}
