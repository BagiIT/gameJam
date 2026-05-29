using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buillder : MonoBehaviour
{

     private enum BuildState
    {
        None,
        Building,
        BeltSelectStart,
        BeltSelectEnd
    }

    [Header("Factory Placement")]
    [SerializeField] private BaseDefinition_Factory placment;
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask minerMask;

    [Header("Belt Placement")]
    [SerializeField] private GameObject beltPrefab;
    [SerializeField] private LayerMask machineMask;

    private GameObject hologram;
    private Camera mainCamera;

    private BuildState currentState = BuildState.None;

    private GameObject firstMachine;
    private GameObject secondMachine;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        HandleHotkeys();

        if (currentState == BuildState.Building)
        {
            HandleBuildingMode();
        }
        else if (currentState == BuildState.BeltSelectStart || currentState == BuildState.BeltSelectEnd)
        {
            HandleBeltMode();
        }
    }

    private void HandleHotkeys()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            EnterBuildingMode(0);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            EnterBuildingMode(2);
        }

        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            EnterBeltMode();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelCurrentMode();
        }
    }

    private void EnterBuildingMode(int buildingId)
    {
        CancelCurrentMode();
        SpawnHologram(buildingId);

        if (hologram != null)
        {
            currentState = BuildState.Building;
        }
    }

    private void EnterBeltMode()
    {
        CancelCurrentMode();
        currentState = BuildState.BeltSelectStart;
        Debug.Log("Belt mode: select first machine");
    }

    private void CancelCurrentMode()
    {
        ClearHologram();
        firstMachine = null;
        secondMachine = null;
        currentState = BuildState.None;
    }

    private void HandleBuildingMode()
    {
        if (!hologram)
            return;

        if (TryGetPoint(out var position))
        {
            hologram.transform.position = position;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (TryPlace())
            {
                var building = Instantiate(placment.BuildingPrefab, hologram.transform.position, Quaternion.identity);

                if (placment.BuildingSubCategory == SubCategory.Miner)
                {
                    Miner miner = building.GetComponent<Miner>();
                    if (miner != null)
                    {
                        miner.SetRecipeId(0);
                    }
                }
            }
        }
    }

    private void HandleBeltMode()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (!TryGetMachineUnderMouse(out GameObject clickedMachine))
            return;

        if (currentState == BuildState.BeltSelectStart)
        {
            firstMachine = clickedMachine;
            currentState = BuildState.BeltSelectEnd;
            Debug.Log($"Belt start selected: {firstMachine.name}");
            return;
        }

        if (currentState == BuildState.BeltSelectEnd)
        {
            secondMachine = clickedMachine;

            if (secondMachine == firstMachine)
            {
                Debug.Log("Cannot connect machine to itself");
                return;
            }

            CreateBelt(firstMachine, secondMachine);

            firstMachine = null;
            secondMachine = null;
            currentState = BuildState.BeltSelectStart;
            Debug.Log("Belt created. Select first machine for next belt.");
        }
    }

    private void CreateBelt(GameObject startMachine, GameObject endMachine)
    {
        if (beltPrefab == null)
        {
            Debug.LogWarning("No belt prefab assigned");
            return;
        }

        Vector3 beltPosition = (startMachine.transform.position + endMachine.transform.position) * 0.5f;
        GameObject belt = Instantiate(beltPrefab, beltPosition, Quaternion.identity);

        Belt beltComponent = belt.GetComponent<Belt>();
        if (beltComponent == null)
        {
            Debug.LogWarning("Belt prefab has no Belt component");
            return;
        }

        beltComponent.SetEndpoints(startMachine, endMachine);
    }

    private bool TryGetMachineUnderMouse(out GameObject machine)
    {
        machine = null;

        if (!RaycastOnLayer(Mouse.current.position.ReadValue(), machineMask, out RaycastHit2D hit))
            return false;

        Transform current = hit.collider.transform;

        while (current != null)
        {
            foreach (var mb in current.GetComponents<MonoBehaviour>())
            {
                if (mb is IFactoryInterface)
                {
                    machine = current.gameObject;
                    return true;
                }
            }

            current = current.parent;
        }

        return false;
    }
    private bool TryPlace()
    {
        Collider2D minerHit = Physics2D.OverlapPoint(hologram.transform.position, minerMask);

        if (placment.BuildingSubCategory == SubCategory.Miner)
        {
            if (minerHit != null)
            {
                Debug.Log("Placing miner");
                return true;
            }

            Debug.Log("No miner place");
            return false;
        }

        if (minerHit != null)
        {
            Debug.Log("Hit ore patch for miner when no miner place");
            return false;
        }

        return true;
    }

    private bool TryGetPoint(out Vector3 position)
    {
        position = Vector3.zero;

        if (!RaycastOnLayer(Mouse.current.position.ReadValue(), targetMask, out var hit))
            return false;

        position = hit.point;
        position.z = 0f;
        return true;
    }

    private void SpawnHologram(int i)
    {
        placment = null;

        for (int j = 0; j < FactoryDatabase.Instance.Buildings.Length; j++)
        {
            if (FactoryDatabase.Instance.Buildings[j].Id == i)
            {
                placment = FactoryDatabase.Instance.Buildings[j] as BaseDefinition_Factory;
                break;
            }
        }

        if (placment != null)
        {
            hologram = Instantiate(placment.BuildingPrefab, Vector3.zero, Quaternion.identity);
        }
    }

    private bool RaycastOnLayer(Vector2 origin, LayerMask mask, out RaycastHit2D hit)
    {
        Ray ray = mainCamera.ScreenPointToRay(origin);
        hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, mask);
        return hit.collider != null;
    }

    private void ClearHologram()
    {
        placment = null;

        if (hologram != null)
        {
            Destroy(hologram);
            hologram = null;
        }
    }
}
