using System;
using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [System.Serializable]
    public class ResourceEntry
    {
        public ItemDefinition item;
        public int amount;
    }

    public List<ResourceEntry> resources = new List<ResourceEntry>();
    public static Action OnInventoryChanged;
    public int Get(ItemDefinition item)
    {
        ResourceEntry entry = resources.Find(x => x.item == item);
        return entry != null ? entry.amount : 0;
    }

    public void Add(ItemDefinition item, int amount)
    {
        ResourceEntry entry = resources.Find(x => x.item == item);

        if (entry == null)
        {
            entry = new ResourceEntry { item = item, amount = 0 };
            resources.Add(entry);
        }

        entry.amount += amount;
        OnInventoryChanged?.Invoke();
    }

    public bool Remove(ItemDefinition item, int amount)
    {
        ResourceEntry entry = resources.Find(x => x.item == item);

        if (entry == null || entry.amount < amount)
            return false;

        entry.amount -= amount;
        OnInventoryChanged?.Invoke();
        return true;
    }
}
