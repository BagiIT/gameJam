using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buillder : MonoBehaviour
{

    [SerializeField] private BaseDefinition_Factory placment;
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask minerMask;
    
    private GameObject hologram;
    private Camera mainCamera;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            if (hologram != null)
            {
                ClearHologram();
            }
            SpawnHologram(0);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            if (hologram != null)
            {
                ClearHologram();
            }
            SpawnHologram(1);
        }
        if(!hologram)
            return;
        
        if (TryGetPoint(out var position))
        {
            hologram.transform.position = position;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (TryPlace())
            {
                Instantiate(placment.BuildingPrefab, hologram.transform.position, Quaternion.identity);
            }
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if(hologram != null && placment != null)
                ClearHologram();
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
        RaycastOnLayer(Mouse.current.position.ReadValue(), targetMask,out var hit);
        position = hit.point;
        return true;
    }

    private void SpawnHologram(int i)
    {
        placment = null;
        for (int j = 0; j < FactoryDatabase.Instance.Buildings.Length; j++)
        {
            if (FactoryDatabase.Instance.Buildings[i].Id == i)
            {
                placment = FactoryDatabase.Instance.Buildings[i] as BaseDefinition_Factory;
            }
        }

        if (placment != null)
        {
            hologram = Instantiate(placment.BuildingPrefab, Vector3.zero, Quaternion.identity);
        }
    }

    private bool RaycastOnLayer(Vector2 origin, LayerMask mask, out RaycastHit2D hit)
    {
        Ray ray = Camera.main.ScreenPointToRay(origin);
        hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, mask);
        return hit.collider != null;
    }

    private void CleanUp()
    {
        
        ClearHologram();
    }

    private void ClearHologram()
    {
        if(placment != null)
            placment = null;
        
        if (hologram != null)
        {
            Destroy(hologram);
        }
    }
}
