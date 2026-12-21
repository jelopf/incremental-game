using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    private static BackgroundController instance;

    private Camera mainCamera;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null || spriteRenderer.sprite == null)
        {
            return;
        }

        transform.position =
            mainCamera.transform.position +
            mainCamera.transform.forward * 5f;

        float screenHeight = mainCamera.orthographicSize * 2f;
        float screenWidth = screenHeight * mainCamera.aspect;

        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        float scale = Mathf.Max(
            screenWidth / spriteSize.x,
            screenHeight / spriteSize.y
        );

        transform.localScale = Vector3.one * scale;
    }
}
