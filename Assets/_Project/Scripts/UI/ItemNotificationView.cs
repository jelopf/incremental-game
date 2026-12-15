using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemNotificationView : MonoBehaviour
{
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private Image itemIcon;

    public void Initialize(ItemConfig item)
    {
        if (item == null)
        {
            return;
        }

        itemNameText.text = item.ItemName;
        itemIcon.sprite = item.Icon;
    }
}
