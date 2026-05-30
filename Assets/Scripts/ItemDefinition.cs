using UnityEngine;


[CreateAssetMenu(fileName = "", menuName = "Factory/Item/ItemDefinition")]
public class ItemDefinition : BaseDefinition
{
}

[System.Serializable]
public struct ItemStack
{
    public int itemId;
    public int amount;
}

[System.Serializable]
public struct BeltItem
{
    public ItemStack stack;
    public float Position;
}

