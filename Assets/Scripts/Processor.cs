using UnityEngine;

public class Processor : MonoBehaviour, IFactoryInterface
{
    [SerializeField] private int acceptedItemId = -1;
    [SerializeField] private int storedAmount = 0;
    [SerializeField] private int maxStored = 100;

    public bool CanExtract()
    {
        return false;
    }

    public bool TryExtract(out ItemStack item)
    {
        item = default;
        return false;
    }

    public bool CanInsert(ItemStack item)
    {
        bool itemMatches = acceptedItemId == -1 || acceptedItemId == item.itemId;
        return itemMatches && storedAmount + item.amount <= maxStored;
    }

    public bool TryInsert(ItemStack item)
    {
        if (!CanInsert(item))
            return false;

        storedAmount += item.amount;
        return true;
    }
}
