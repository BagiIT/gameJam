using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FactoryDefinition", menuName = "Factory/FactoryBuilding")]
public class BaseDefinition_Factory : BaseDefinition
{
    public List<RecipeDefinition> AvailableRecipes;
    public GameObject BuildingPrefab;
    [Range(0, 5)] public int InputPortAmount;
    [Range(0, 5)] public int OutputPortAmount;
    public Category BuildingMainCategory;
    public SubCategory BuildingSubCategory;

    public int CostToBuild;
}

public enum Category
{
   
    Producers,
    Logistics,
    Power
}

public enum SubCategory
{
    Miner,
    Processors,
    Belt,
    Splitter,
    Merger,
    Wall
}
