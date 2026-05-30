using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buillder : MonoBehaviour
{
    [Header("Factory Placement")]
    [SerializeField] private BaseDefinition_Factory placment;
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask minerMask;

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
    }

    private void OnDestroy()
    {
        PlayerUISync.OnBuildingSelected -= EnterBuildingMode;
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
        SpawnHologram(buildingId);

        if (hologram != null)
        {
            MainBase.Instance.CurrentState = State.Building;
        }
    }

    private void CancelCurrentMode()
    {
        ClearHologram();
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

            ItemDefinition buildingBlockItem = ItemDatabase.Instance.Buildings[1];

            int currentBlocks = MainBase.Instance.PlayerInventory.Get(buildingBlockItem);
            if (currentBlocks < placment.CostToBuild)
            {
                Debug.Log("Not enough building blocks");
                return;
            }

            bool removed = MainBase.Instance.PlayerInventory.Remove(buildingBlockItem, placment.CostToBuild);
            if (!removed)
            {
                Debug.Log("Failed to remove building cost");
                return;
            }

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
    
    private bool HasEnoughBuildingBlocks()
    {
        int current = MainBase.Instance.PlayerInventory.Get(ItemDatabase.Instance.Buildings[1]);
        return current >= placment.CostToBuild;
    }
}