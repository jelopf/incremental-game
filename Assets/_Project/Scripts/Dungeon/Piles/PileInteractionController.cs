using UnityEngine;

public class PileInteractionController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DungeonGridView dungeonGridView;
    [SerializeField] private CleaningSystem cleaningSystem;
    [SerializeField] private DungeonLevelController dungeonLevelController;

    private Pile currentPile;
    private EffectSystem effectSystem;
    public bool IsCleaning => cleaningSystem.IsCleaning;

    public void Initialize(EffectSystem system)
    {
        effectSystem = system;
    }

    private void OnEnable()
    {
        playerMovement.MovementCompleted += OnMovementCompleted;
        cleaningSystem.CleaningCompleted += OnCleaningCompleted;
    }

    private void OnDisable()
    {
        playerMovement.MovementCompleted -= OnMovementCompleted;
        cleaningSystem.CleaningCompleted -= OnCleaningCompleted;
    }

    public void InteractWithPile(Pile pile)
    {
        currentPile = pile;

        if (dungeonGridView.TryGetNearestFreeCell(
            pile.GridPosition,
            playerMovement.transform.position,
            out Vector3 targetPosition))
        {
            playerMovement.MoveTo(targetPosition);
        }
        else
        {
            currentPile = null;
        }
    }

    private void OnMovementCompleted()
    {
        if (currentPile == null)
        {
            return;
        }

        if (effectSystem != null &&
            effectSystem.HasEffectAction(EffectAction.CleanNearestPile))
        {
            Pile neighborPile =
                dungeonLevelController.FindNearestNeighborPile(currentPile);

            if (neighborPile != null)
            {
                cleaningSystem.StartCleaning(currentPile);
                cleaningSystem.StartCleaning(neighborPile);
                return;
            }
        }

        cleaningSystem.StartCleaning(currentPile);
    }

    public void ClearCurrentPile()
    {
        currentPile = null;
    }

    private void OnCleaningCompleted(Pile pile)
    {
        if (currentPile == pile)
        {
            currentPile = null;
        }
    }
}
