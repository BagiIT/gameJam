using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class HoverDetector : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask hoverMask;
    [SerializeField] private MachinePanelUI machinePanel;

    private Selectable currentHovered;
    private Selectable currentSelected;

    private void Awake()
    {
        if (cam == null)
            cam = Camera.main;
    }

    private void Update()
    {
        if (MainBase.Instance.CurrentState != State.None)
            return;

        if (Mouse.current == null || cam == null)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        mouseWorld.z = 0f;

        Collider2D hit = Physics2D.OverlapPoint(mouseWorld, hoverMask);
        Selectable newHovered = hit != null ? hit.GetComponentInParent<Selectable>() : null;

        if (newHovered != currentHovered)
        {
            if (currentHovered != null)
                currentHovered.SetHovered(false);

            currentHovered = newHovered;

            if (currentHovered != null)
                currentHovered.SetHovered(true);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Select(currentHovered);
        }
    }

    private void Select(Selectable building)
    {
        if (currentSelected != null)
            currentSelected.SetSelected(false);

        currentSelected = building;

        if (currentSelected != null)
        {
            currentSelected.SetSelected(true);
            machinePanel.Show(currentSelected.FactoryBuilding);
        }
        else
        {
            machinePanel.Hide();
        }
    }
}

public interface IHoverSelectable
{
    void SetHovered(bool value);
    void SetSelected(bool value);
}
