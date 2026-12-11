using UnityEngine;
using UnityEngine.UI;

public class InventoryItemSlotView : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private Button button;

    private ItemConfig item;

    public void Initialize(ItemConfig itemConfig, System.Action<ItemConfig> onClicked)
    {
        item = itemConfig;

        itemIcon.sprite = item.Icon;
        itemIcon.enabled = item.Icon != null;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClicked?.Invoke(item));
    }

    public void Clear()
    {
        item = null;
        itemIcon.sprite = null;
        itemIcon.enabled = false;

        button.onClick.RemoveAllListeners();
    }
}
