using UnityEngine;


public interface IFactoryInterface
{
    bool CanExtract();
    bool TryExtract(out ItemStack item);

    bool CanInsert(ItemStack item);
    bool TryInsert(ItemStack item);
}