using UnityEngine;
using UnityEngine.UI;

public class InventoryPanelToggle : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Button toggleButton;

    private void Start()
    {
        inventoryPanel.SetActive(false);

        toggleButton.onClick.AddListener(TogglePanel);
    }

    private void TogglePanel()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    private void OnDestroy()
    {
        toggleButton.onClick.RemoveListener(TogglePanel);
    }
}
