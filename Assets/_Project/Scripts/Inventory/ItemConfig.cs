using UnityEngine;

[CreateAssetMenu(
    fileName = "ItemConfig",
    menuName = "Game/Item Config"
)]
public class ItemConfig : ScriptableObject
{
    public string ItemName;
    
    [TextArea]
    public string Description;

    public Sprite Icon;

    public float Weight = 1f;

    public int SellPrice;
}
