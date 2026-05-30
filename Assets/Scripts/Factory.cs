using UnityEngine;

public class Factory : MonoBehaviour
{
    [SerializeField] private RecipeDefinition recipe;
    public int BuildingId;
    
    [SerializeField] private int queuedAmount = 0;
    [SerializeField] private int progressTicks = 0;
    [SerializeField] private bool isProcessing = false;
    
    [Header("Visuals")]
    [SerializeField] private TickSquashStretch2D completePulse;

    private void OnEnable()
    {
        GameManager.OnTick += Tick;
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
        }

        progressTicks++;

        if (progressTicks < recipe.processingTimeinTicks)
        {
            if (completePulse != null)
                completePulse.PlaySmallPulse();

            return;
        }

        MainBase.Instance.PlayerInventory.Add(recipe.outputItem, recipe.outputAmount);

        if (completePulse != null)
            completePulse.PlayBigPulse();
/*
        if (EffectsManager.Instance != null)
        {
            Vector3 position = effectPoint != null ? effectPoint.position : transform.position;
            EffectsManager.Instance.PlayProductionComplete(position);
        }*/

        queuedAmount--;
        isProcessing = false;
        progressTicks = 0;
    }
}
