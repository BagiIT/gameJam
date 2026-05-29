using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "", menuName = "Factory/Recipe/RecipeDefinition")]
public class RecipeDefinition : ScriptableObject
{
    public int Id;
    [Serializable]
    public class Ingredient
    {
        public ItemDefinition item;
        public int amount;
    }
    public string Recipe_Name;
    
    public List<Ingredient> inputItems;
    public List<Ingredient> outputItems;
    
    public int outputAmount = 1;
    [Tooltip("Items per minute to produce ")]
    public int itemsPerMinute;
    
    public int processingTime;

    [ContextMenu("CalcTicks")]
    private void CalculateTicksPerItem()
    {
        if (itemsPerMinute <= 0)
            processingTime = int.MaxValue; // Avoid division by zero or negative input

        float ticksPerSecond = 1f / Time.fixedDeltaTime;          // 60 at 60 Hz
        float ticksPerCraft = (ticksPerSecond * 60f * outputAmount) / (float)itemsPerMinute;
        processingTime = Mathf.CeilToInt(ticksPerCraft);
    }

    public Dictionary<ItemDefinition, float> GetInputRatesPerMinute()
    {
        var dic =  new Dictionary<ItemDefinition, float>();
        if (outputAmount <= 0) return dic;
        for (int i = 0; i < inputItems.Count; i++)
        {
            float neededPerMin = (itemsPerMinute * (float)inputItems[i].amount) / outputAmount;
            dic[inputItems[i].item] = neededPerMin;
        }
        return dic;
    }
    
    public float GetItemsPerMinuteFromProcessingTime()
    {
        if (processingTime <= 0) return 0f;
        float secondsPerItem = processingTime * 0.01666667f;
        return 60f / secondsPerItem;
    }
}


