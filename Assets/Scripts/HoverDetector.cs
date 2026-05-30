using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class HoverDetector : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask hoverMask;
    [SerializeField] private MachinePanelUI machinePanel;
    [SerializeField] private GameObject turretPanel;

    private Selectable currentHovered;
    private Selectable currentSelected;

    private TurretBase currentHoveredTurret;
    private TurretBase currentSelectedTurret;

    private void Awake()
    {
        if (cam == null)
            cam = Camera.main;

        if (turretPanel != null)
            turretPanel.SetActive(false);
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

        Selectable newHoveredSelectable = null;
        TurretBase newHoveredTurret = null;

        if (hit != null)
        {
            newHoveredSelectable = hit.GetComponentInParent<Selectable>();

            if (newHoveredSelectable == null)
                newHoveredTurret = hit.GetComponentInParent<TurretBase>();
        }

        if (newHoveredSelectable != currentHovered || newHoveredTurret != currentHoveredTurret)
        {
            if (currentHovered != null)
                currentHovered.SetHovered(false);

            if (currentHoveredTurret != null)
                currentHoveredTurret.SetHovered(false);

            currentHovered = newHoveredSelectable;
            currentHoveredTurret = newHoveredTurret;

            if (currentHovered != null)
                currentHovered.SetHovered(true);

            if (currentHoveredTurret != null)
                currentHoveredTurret.SetHovered(true);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Select(currentHovered, currentHoveredTurret);
        }
    }

    private void Select(Selectable building, TurretBase turret)
    {
        if (currentSelected != null)
            currentSelected.SetSelected(false);

        if (currentSelectedTurret != null)
            currentSelectedTurret.SetSelected(false);

        currentSelected = building;
        currentSelectedTurret = turret;

        if (currentSelected != null)
        {
            currentSelected.SetSelected(true);

            machinePanel.Show(currentSelected.FactoryBuilding);

            if (turretPanel != null)
                turretPanel.SetActive(false);

            return;
        }

        if (currentSelectedTurret != null)
        {
            currentSelectedTurret.SetSelected(true);

            machinePanel.Hide();

            if (turretPanel != null)
                turretPanel.SetActive(true);

            return;
        }

        machinePanel.Hide();

        if (turretPanel != null)
            turretPanel.SetActive(false);
    }
}

public interface IHoverSelectable
{
    void SetHovered(bool value);
    void SetSelected(bool value);
}
