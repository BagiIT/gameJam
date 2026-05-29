using UnityEngine;


[CreateAssetMenu(fileName = "", menuName = "Factory/Item/ItemDefinition")]
public class ItemDefinition : BaseDefinition
{
    public int StackSize = 100;
}

[System.Serializable]
public struct ItemStack
{
    public int itemId;
    public int amount;
}
