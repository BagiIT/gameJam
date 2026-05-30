using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buillder : MonoBehaviour
{
     [Header("Factory Placement")]
    [SerializeField] private BaseDefinition_Factory placment;
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask minerMask;

    [Header("Turret Placement")]
    [SerializeField] private TurretDefinition turretPlacement;

    [Header("Belt Placement")]
    [SerializeField] private GameObject beltPrefab;
    [SerializeField] private LayerMask machineMask;
    [SerializeField] private float beltWidth = 0.5f;

    private GameObject hologram;
    private Camera mainCamera;

    private GameObject firstMachine;
    private GameObject secondMachine;
    private IItemOutput firstOutput;

    private void Start()
    {
        mainCamera = Camera.main;
        PlayerUISync.OnBuildingSelected += EnterBuildingMode;
        PlayerUISync.OnTurretSelected += EnterTurretMode;
    }

    private void OnDestroy()
    {
        PlayerUISync.OnBuildingSelected -= EnterBuildingMode;
        PlayerUISync.OnTurretSelected -= EnterTurretMode;
    }

    private void Update()
    {
        HandleHotkeys();

        if (MainBase.Instance.CurrentState == State.Building)
        {
            HandleBuildingMode();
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

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelCurrentMode();
        }
    }

    private void EnterBuildingMode(int buildingId)
    {
        CancelCurrentMode();
        SpawnFactoryHologram(buildingId);

        if (hologram != null)
        {
            MainBase.Instance.CurrentState = State.Building;
        }
    }

    private void EnterTurretMode(int turretId)
    {
        CancelCurrentMode();
        SpawnTurretHologram(turretId);

        if (hologram != null)
        {
            MainBase.Instance.CurrentState = State.Building;
        }
    }

    private void CancelCurrentMode()
    {
        ClearHologram();
        placment = null;
        turretPlacement = null;
        firstMachine = null;
        secondMachine = null;
        firstOutput = null;
        MainBase.Instance.CurrentState = State.None;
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
            if (!TryPlace())
                return;

            GameObject selectedPrefab = GetSelectedPrefab();
            int cost = GetSelectedCost();

            if (selectedPrefab == null)
                return;

            ItemDefinition buildingBlockItem = ItemDatabase.Instance.Buildings[1];

            int currentBlocks = MainBase.Instance.PlayerInventory.Get(buildingBlockItem);
            if (currentBlocks < cost)
            {
                Debug.Log("Not enough building blocks");
                return;
            }

            bool removed = MainBase.Instance.PlayerInventory.Remove(buildingBlockItem, cost);
            if (!removed)
            {
                Debug.Log("Failed to remove building cost");
                return;
            }

            GameObject placedObject = Instantiate(selectedPrefab, hologram.transform.position, Quaternion.identity);

            if (turretPlacement != null)
            {
                Physics2D.SyncTransforms();

                TurretBase turret = placedObject.GetComponent<TurretBase>();
                if (turret != null)
                {
                    turret.Initialize(turretPlacement);
                }
            }

            if (placment != null && placment.BuildingSubCategory == SubCategory.Miner)
            {
                Miner miner = placedObject.GetComponent<Miner>();
                if (miner != null)
                {
                    miner.SetRecipeId(0);
                }
            }
        }
    }

    private bool TryPlace()
    {
        if (placment != null)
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

    private void SpawnFactoryHologram(int id)
    {
        placment = null;
        turretPlacement = null;

        for (int j = 0; j < FactoryDatabase.Instance.Buildings.Length; j++)
        {
            if (FactoryDatabase.Instance.Buildings[j].Id == id)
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

    private void SpawnTurretHologram(int id)
    {
        placment = null;
        turretPlacement = null;

        for (int j = 0; j < TurretDatabase.Instance.Turrets.Length; j++)
        {
            if (TurretDatabase.Instance.Turrets[j].Id == id)
            {
                turretPlacement = TurretDatabase.Instance.Turrets[j];
                break;
            }
        }

        if (turretPlacement != null)
        {
            hologram = Instantiate(turretPlacement.BuildingPrefab, Vector3.zero, Quaternion.identity);
        }
    }

    private GameObject GetSelectedPrefab()
    {
        if (placment != null)
            return placment.BuildingPrefab;

        if (turretPlacement != null)
            return turretPlacement.BuildingPrefab;

        return null;
    }

    private int GetSelectedCost()
    {
        if (placment != null)
            return placment.CostToBuild;

        if (turretPlacement != null)
            return turretPlacement.CostToBuild;

        return 0;
    }

    private bool RaycastOnLayer(Vector2 origin, LayerMask mask, out RaycastHit2D hit)
    {
        Ray ray = mainCamera.ScreenPointToRay(origin);
        hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, mask);
        return hit.collider != null;
    }

    private void ClearHologram()
    {
        if (hologram != null)
        {
            Destroy(hologram);
            hologram = null;
        }
    }

    private bool HasEnoughBuildingBlocks()
    {
        int current = MainBase.Instance.PlayerInventory.Get(ItemDatabase.Instance.Buildings[1]);
        return current >= GetSelectedCost();
    }
}