using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "LootConfig",
    menuName = "Game/Loot Config"
)]
public class LootConfig : ScriptableObject
{
    public List<ItemConfig> SellableItems =
        new List<ItemConfig>();
}
