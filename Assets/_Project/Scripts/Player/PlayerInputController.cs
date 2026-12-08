using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DungeonGridView dungeonGridView;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleClick();
        }
    }

    private void HandleClick()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        if (hit != null)
        {
            Pile pile = hit.GetComponentInParent<Pile>();

            if (pile != null)
            {
                MoveToPile(pile);
                return;
            }
        }

        if (dungeonGridView.CanMoveTo(worldPosition))
        {
            playerMovement.MoveTo(worldPosition);
        }
    }

    private void MoveToPile(Pile pile)
    {
        if (dungeonGridView.TryGetNearestFreeCell(
            pile.GridPosition,
            playerMovement.transform.position,
            out Vector3 targetPosition))
        {
            playerMovement.MoveTo(targetPosition);
        }
    }
}
