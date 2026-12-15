using UnityEngine;
using UnityEngine.UI;

public class HotbarItemView : MonoBehaviour
{
    [SerializeField] private Image itemIcon;

    public void SetItem(ItemConfig item)
    {
        itemIcon.sprite = item != null ? item.Icon : null;
        itemIcon.enabled = item != null && item.Icon != null;
    }

    public void Clear()
    {
        SetItem(null);
    }
}
