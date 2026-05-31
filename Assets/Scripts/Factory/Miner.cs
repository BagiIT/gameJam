using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class Miner : MonoBehaviour,IHoverSelectable
{
    [SerializeField] public BaseDefinition_Factory definition;

    private RecipeDefinition recipe = null;

    [SerializeField] private int tickCounter = 0;
    [SerializeField] private int itemAmount = 0;
    
    [Header("Visuals")]
    [SerializeField] private TickSquashStretch2D completePulse;
    [SerializeField] private Transform effectPoint;

    private void OnDisable()
    {
        GameManager.OnTick -= Tick;
    }

    public void SetRecipeId(int id)
    {
        Debug.Log($"SetRecipeId {id}");

        for (int i = 0; i < RecipeDatabase.Instance.Buildings.Length; i++)
        {
            if (RecipeDatabase.Instance.Buildings[i].Id == id)
            {
                recipe = RecipeDatabase.Instance.Buildings[i];
                tickCounter = 0;
                GameManager.OnTick += Tick;
                return;
            }
        }

        Debug.Log($"No recipe found with id {id}");
    }

    private void Tick(int tick)
    {
        if (recipe == null)
            return;

        if (tickCounter < recipe.processingTimeinTicks)
        {
            tickCounter++;

            if (completePulse != null)
                completePulse.StartLoopingSmallPulse();

            return;
        }

        tickCounter = 0;
        MainBase.Instance.AddOreInventory(recipe.outputAmount);

        if (completePulse != null)
            completePulse.PlayBigPulse();
        
        if (EffectService.Instance != null)
        {
            Vector3 position = effectPoint != null ? effectPoint.position : transform.position;
            EffectService.Instance.RequestBurst("miner_complete", position, Quaternion.identity);
        }
    }

    public void SetHovered(bool value)
    {
        throw new NotImplementedException();
    }

    public void SetSelected(bool value)
    {
        throw new NotImplementedException();
    }
}