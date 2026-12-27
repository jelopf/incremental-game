using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CursorController : MonoBehaviour
{
    [SerializeField] private Texture2D activeCursor;
    [SerializeField] private Vector2 hotspot = Vector2.zero;

    private readonly List<RaycastResult> raycastResults =
        new List<RaycastResult>();

    private void Update()
    {
        bool isOverUI = IsPointerOverUI();
        bool isOverPile = !isOverUI && IsOverPile();

        bool isOverInteractiveUI = IsOverInteractiveUI();

        Cursor.SetCursor(
            isOverInteractiveUI || isOverPile ? activeCursor : null,
            hotspot,
            CursorMode.Auto
        );
    }

    private bool IsOverInteractiveUI()
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current)
            {
                position = Mouse.current.position.ReadValue()
            };

        raycastResults.Clear();
        EventSystem.current.RaycastAll(pointerData, raycastResults);

        foreach (RaycastResult result in raycastResults)
        {
            Selectable selectable =
                result.gameObject.GetComponentInParent<Selectable>();

            if (selectable != null)
            {
                if (selectable.IsInteractable())
                {
                    return true;
                }

                continue;
            }

            if (result.gameObject
                .GetComponentInParent<IPointerClickHandler>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsOverPile()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            return false;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector2 worldPosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        return hit != null &&
            hit.GetComponentInParent<Pile>() != null;
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null || Mouse.current == null)
        {
            return false;
        }

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current)
            {
                position = Mouse.current.position.ReadValue()
            };

        raycastResults.Clear();
        EventSystem.current.RaycastAll(pointerData, raycastResults);

        return raycastResults.Count > 0;
    }

    private void OnDisable()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
