using System;
using UnityEngine;

public enum State
{
    None,
    Building,
    Deconstructing,
    GameOver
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
    
    
    public void SetGameOver()
    {
        CurrentState = State.GameOver;
        // optionally also stop time:
        // Time.timeScale = 0f;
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
