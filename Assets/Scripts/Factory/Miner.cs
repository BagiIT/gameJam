using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class Miner : MonoBehaviour, IFactoryInterface
{
    [SerializeField] private BaseDefinition_Factory definition;

    private RecipeDefinition recipe = null;
    
    [SerializeField]private int tickCounter = 0;
    
    [SerializeField]private int itemAmount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
       
    }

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
                GameManager.OnTick += Tick;
                return;
            }
        }
        Debug.Log($"No recipe found with id {id}");
    }


    private void Tick(int tick)
    {
        if (tickCounter < recipe.processingTimeinTicks)
        {
            tickCounter++;
        }
        else
        {
            tickCounter = 0;
            itemAmount += recipe.outputAmount;
        }
    }

    public bool CanExtract()
    {
        return recipe != null && itemAmount > 0;
    }

    public bool TryExtract(out ItemStack item)
    {
        item = default;

        if (!CanExtract())
            return false;

        item = new ItemStack
        {
            itemId = recipe.outputItem.Id,
            amount = 1
        };

        itemAmount -= 1;
        return true;
    }

    public bool CanInsert(ItemStack item)
    {
        return false;
    }

    public bool TryInsert(ItemStack item)
    {
        return false;
    }
}
