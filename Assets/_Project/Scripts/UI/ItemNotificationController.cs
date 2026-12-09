using UnityEngine;

public class ItemNotificationController : MonoBehaviour
{
    [SerializeField] private GameSession gameSession;
    [SerializeField] private Transform notificationParent;
    [SerializeField] private ItemNotificationView notificationPrefab;

    private void OnEnable()
    {
        if (gameSession != null)
        {
            gameSession.ItemGenerated += ShowNotification;
        }
    }

    private void OnDisable()
    {
        if (gameSession != null)
        {
            gameSession.ItemGenerated -= ShowNotification;
        }
    }

    private void ShowNotification(ItemConfig item)
    {
        if (item == null || notificationPrefab == null ||
            notificationParent == null)
        {
            return;
        }

        ItemNotificationView notification =
            Instantiate(notificationPrefab, notificationParent);

        notification.Initialize(item);

        Destroy(notification.gameObject, 10f);
    }
}
