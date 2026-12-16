using TMPro;
using UnityEngine;

public class ActSizeInventoryView : MonoBehaviour
{
    [SerializeField] private TMP_Text actSizeInventoryText;
    private void Start()
    {
        Update();
    }

    private void Update()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();
        PlayerProfile profile = gameRoot.Profile;
        Inventory inventory = profile.Inventory;
        actSizeInventoryText.text = inventory.CurrentWeight.ToString();
    }
}
