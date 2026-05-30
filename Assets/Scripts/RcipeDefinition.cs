using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "", menuName = "Factory/Recipe/RecipeDefinition")]
public class RecipeDefinition : ScriptableObject
{
    public int Id;
    public string Recipe_Name;
    
    public ItemDefinition inputItem;
    public int inputAmount = 1;
    
    public ItemDefinition outputItem;
    public int outputAmount = 1;
    [Tooltip("Items per minute to produce ")]
    
    public int processingTimeinTicks;
    
}


