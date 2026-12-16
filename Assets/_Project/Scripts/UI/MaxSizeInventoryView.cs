using TMPro;
using UnityEngine;

public class SizeInventoryView : MonoBehaviour
{
    [SerializeField] private TMP_Text maxSizeInventoryText;
    private void Start()
    {
        Update();
    }

    private void Update()
    {
        GameRoot gameRoot = FindFirstObjectByType<GameRoot>();
        PlayerProfile profile = gameRoot.Profile;
        Inventory inventory = profile.Inventory;
        maxSizeInventoryText.text = "Max. " + inventory.MaxWeight.ToString();
    }
}
