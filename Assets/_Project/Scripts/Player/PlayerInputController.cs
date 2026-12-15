using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DungeonGridView dungeonGridView;
    [SerializeField] private PileInteractionController pileInteractionController;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleClick();
        }
    }

    private void HandleClick()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        if (pileInteractionController.IsCleaning)
        {
            return;
        }

        if (hit != null)
        {
            Pile pile = hit.GetComponentInParent<Pile>();

            if (pile != null)
            {
                pileInteractionController.InteractWithPile(pile);
                return;
            }
        }

        if (dungeonGridView.CanMoveTo(worldPosition))
        {
            pileInteractionController.ClearCurrentPile();
            playerMovement.MoveTo(worldPosition);
        }
    }
}
