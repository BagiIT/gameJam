using System;
using UnityEngine;

public enum State
{
    None,
    Building
}
public class MainBase : MonoBehaviour
{
    public PlayerInventory PlayerInventory;
    public static MainBase Instance;
    public State CurrentState = State.None;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    
    

    public void AddOreInventory(int amount)
    {
        PlayerInventory.Add(ItemDatabase.Instance.Buildings[0], amount);
    }
    public void AddAmmoToInventory(int amount)
    {
        PlayerInventory.Add(ItemDatabase.Instance.Buildings[2], amount);
    }
    public void AddBuildingBlocksInventory(int amount)
    {
        PlayerInventory.Add(ItemDatabase.Instance.Buildings[1], amount);
    }
}
