using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class Miner : MonoBehaviour,IHoverSelectable
{
    [SerializeField] private BaseDefinition_Factory definition;

    private RecipeDefinition recipe = null;

    [SerializeField] private int tickCounter = 0;
    [SerializeField] private int itemAmount = 0;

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
        if (recipe == null)
            return;

        if (tickCounter < recipe.processingTimeinTicks)
        {
            tickCounter++;
        }
        else
        {
            tickCounter = 0;
            MainBase.Instance.AddOreInventory(recipe.outputAmount);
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