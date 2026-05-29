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
    
    public ItemDefinition outputItem;
    public int outputAmount = 1;
    [Tooltip("Items per minute to produce ")]
    
    public int processingTimeinTicks;
    
}


