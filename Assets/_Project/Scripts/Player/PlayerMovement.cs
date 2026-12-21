using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private DungeonGridView dungeonGridView;
    [SerializeField] private PlayerSpriteController spriteController;

    private List<Vector3> path;
    private int currentWaypoint;

    public event Action MovementCompleted;

    private void Update()
    {
        MoveAlongPath();
    }

    public void MoveTo(Vector2 targetPosition)
    {
        path = dungeonGridView.FindWorldPath(transform.position, targetPosition);
        currentWaypoint = 0;
    }

    private void MoveAlongPath()
    {
        if (path == null || currentWaypoint >= path.Count)
        {
            return;
        }

        Vector2 direction = path[currentWaypoint] - transform.position;
        spriteController.UpdateDirection(direction);

        transform.position = Vector3.MoveTowards(
            transform.position,
            path[currentWaypoint],
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, path[currentWaypoint]) < 0.01f)
        {
            transform.position = path[currentWaypoint];
            currentWaypoint++;

            if (currentWaypoint >= path.Count)
            {
                path = null;
                MovementCompleted?.Invoke();
            }
        }
    }
}
