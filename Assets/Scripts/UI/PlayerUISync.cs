using System;
using TMPro;
using UnityEngine;

public class PlayerUISync : MonoBehaviour
{
    [SerializeField] private TMP_Text oreamount;
    [SerializeField] private TMP_Text blockamount;
    [SerializeField] private TMP_Text ammoamount;

    [SerializeField] private ItemDefinition oreItem;
    [SerializeField] private ItemDefinition blockItem;
    [SerializeField] private ItemDefinition ammoItem;

    [Header("Start Game UI")]
    [SerializeField] private GameObject startGamePanel;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private PlayerController playerController;
    
    public static Action<int> OnBuildingSelected;
    public static Action<int> OnTurretSelected;
    public static Action<ItemDefinition, int> OnProductionRequested;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Refresh();
        if (MainBase.Instance != null && MainBase.Instance.CurrentState == State.StartMenu)
        {
            if (startGamePanel != null)
                startGamePanel.SetActive(true);
        }
    }

    void OnEnable()
    {
        PlayerInventory.OnInventoryChanged += Refresh;
    }

    private void OnDestroy()
    {
        PlayerInventory.OnInventoryChanged -= Refresh;
    }

    private void Refresh()
    {
        var inv = MainBase.Instance.PlayerInventory;
        oreamount.text = inv.Get(oreItem).ToString();
        blockamount.text = inv.Get(blockItem).ToString();
        ammoamount.text = inv.Get(ammoItem).ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
        
        
    }

    public void SelectBuilding(BaseDefinition_Factory definitionFactory)
    {
        OnBuildingSelected?.Invoke(definitionFactory.Id);
        
    }
    public void SelectTurret(TurretDefinition item)
    {
        OnTurretSelected?.Invoke(item.Id);
    }
    
    public void RequestProduction(ItemDefinition item, int amount)
    {
        OnProductionRequested?.Invoke(item, amount);
    }
    
    public void StartGame()
    {
        if (MainBase.Instance == null)
            return;

        MainBase.Instance.StartGame();

        if (startGamePanel != null)
            startGamePanel.SetActive(false);

        if (playerController != null)
            playerController.SetInputEnabled(true);

        if (waveManager != null)
            waveManager.StartWaveLoop();
    }
}
