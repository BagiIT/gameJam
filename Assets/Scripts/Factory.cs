using UnityEngine;

public class Factory : MonoBehaviour
{
    [SerializeField] private RecipeDefinition recipe;
    public int BuildingId;
    
    [SerializeField] private int queuedAmount = 0;
    [SerializeField] private int progressTicks = 0;
    [SerializeField] private bool isProcessing = false;
    
    [SerializeField] private HealthBar healthBar;
    
    [Header("Visuals")]
    [SerializeField] private TickSquashStretch2D completePulse;

    private void OnEnable()
    {
        GameManager.OnTick += Tick;
        healthBar.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        GameManager.OnTick -= Tick;
    }

    public bool TryEnqueue(int amount)
    {
        Debug.Log("TryEnqueue");
        if (recipe == null)
            return false;

        if (amount <= 0)
            return false;

        queuedAmount += amount;
        Debug.Log("TryEnqueue true");
        return true;
    }

    public int GetMaxQueueAmount()
    {
        if (recipe == null)
            return 0;

        int currentInput = MainBase.Instance.PlayerInventory.Get(recipe.inputItem);

        if (recipe.inputAmount <= 0)
            return 0;

        return currentInput / recipe.inputAmount;
    }

    public int GetQueueAmount()
    {
        return queuedAmount;
    }

    private void Tick(int tick)
    {
        if (recipe == null)
            return;

        if (!isProcessing)
        {
            if (queuedAmount <= 0)
                return;

            bool removed = MainBase.Instance.PlayerInventory.Remove(recipe.inputItem, recipe.inputAmount);
            if (!removed)
                return;

            isProcessing = true;
            progressTicks = 0;
            healthBar.gameObject.SetActive(true);
            healthBar.SetSize(GetProgressNormalized());
        }
        
        progressTicks++;

        if (progressTicks < recipe.processingTimeinTicks)
        {
            if (completePulse != null)
                completePulse.StartLoopingSmallPulse();
            //add bar fill
            healthBar.SetSize(GetProgressNormalized());
            return;
        }

        MainBase.Instance.PlayerInventory.Add(recipe.outputItem, recipe.outputAmount);

        if (completePulse != null)
            completePulse.PlayBigPulse();
        
        if (EffectService.Instance != null)
        {
            Vector3 position = transform.position;
            EffectService.Instance.RequestBurst("miner_complete", position, Quaternion.identity);
        }

        queuedAmount--;
        isProcessing = false;
        progressTicks = 0;
        //reset bar to fill 0
        healthBar.SetSize(GetProgressNormalized());
        healthBar.SetSize(0f);
        if (queuedAmount <= 0)
        {
            healthBar.gameObject.SetActive(false);
        }
    }
    
    public float GetProgressNormalized()
    {
        if (recipe == null)
            return 0f;

        if (recipe.processingTimeinTicks <= 0)
            return 0f;

        return Mathf.Clamp01(progressTicks / (float)recipe.processingTimeinTicks);
    }
}
