using UnityEngine;

public class Pile : MonoBehaviour
{
    [SerializeField] private PileConfig config;

    public PileConfig Config => config;
    public PileType Type => config.Type;
}
