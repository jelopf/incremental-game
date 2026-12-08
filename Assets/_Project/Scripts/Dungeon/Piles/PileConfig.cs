using UnityEngine;

[CreateAssetMenu(
    fileName = "NewPileConfig",
    menuName = "Game/Piles/Pile Config"
)]
public class PileConfig : ScriptableObject
{
    [SerializeField] private PileType type;
    [SerializeField] private float cleaningDuration;
    [SerializeField] private int reward;
    [SerializeField] private Sprite sprite;

    public PileType Type => type;
    public float CleaningDuration => cleaningDuration;
    public int Reward => reward;
    public Sprite Sprite => sprite;
}
