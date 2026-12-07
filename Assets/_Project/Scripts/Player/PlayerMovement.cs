using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private DungeonGridView dungeonGridView;

    private List<Vector3> path;
    private int currentWaypoint;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Vector2 targetPosition =
                Camera.main.ScreenToWorldPoint(mousePosition);

            path = dungeonGridView.FindWorldPath(
                transform.position,
                targetPosition
            );

            currentWaypoint = 0;
        }

        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        if (path == null || currentWaypoint >= path.Count)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            path[currentWaypoint],
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            path[currentWaypoint]) < 0.01f)
        {
            transform.position = path[currentWaypoint];
            currentWaypoint++;
        }
    }
}
