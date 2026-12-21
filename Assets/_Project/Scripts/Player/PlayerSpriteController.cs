using UnityEngine;

public class PlayerSpriteController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private Sprite leftSprite;

    public void UpdateDirection(Vector2 direction)
    {
        if (direction.x > 0)
        {
            spriteRenderer.sprite = rightSprite;
        }
        else if (direction.x < 0)
        {
            spriteRenderer.sprite = leftSprite;
        }
    }
}
