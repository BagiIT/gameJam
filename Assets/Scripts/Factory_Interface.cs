using UnityEngine;


public interface IItemOutput
{
    bool CanExtract();
    bool TryExtract(out ItemStack item);
}

public interface IItemInput
{
    bool CanInsert(ItemStack item);
    bool TryInsert(ItemStack item);
}