using UnityEngine;

public enum State
{
    None,
    StartMenu,
    Playing,
    Building,
    Deconstructing,
    GameOver
}

public class MainBase : MonoBehaviour
{
    public PlayerInventory PlayerInventory;
    public static MainBase Instance;
    public State CurrentState = State.StartMenu;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (CurrentState == State.StartMenu)
        {
            Time.timeScale = 0f;
        }
    }

    public void StartGame()
    {
        CurrentState = State.Playing;
        Time.timeScale = 1f;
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