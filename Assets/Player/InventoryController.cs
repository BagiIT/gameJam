using UnityEngine;
using System.Collections.Generic;

public class InventoryController : MonoBehaviour
{

    [Header("Resources")]
    public List<ResourceEntry> resources = new List<ResourceEntry>();
    /*
    void Awake()
    {
        if (resources.Count > 0) return;

        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
        {
            resources.Add(new ResourceEntry
            {
                type = type,
                amount = 0
            });
        }
    }
    */
    public int Get(ResourceType type)
    {
        ResourceEntry entry = resources.Find(x => x.type == type);
        return entry != null ? entry.amount : 0;
    }

    public void Add(ResourceType type, int amount)
    {
        ResourceEntry entry = resources.Find(x => x.type == type);

        if (entry == null)
        {
            entry = new ResourceEntry { type = type, amount = 0 };
            resources.Add(entry);
        }

        entry.amount += amount;
    }

    public bool Remove(ResourceType type, int amount)
    {
        ResourceEntry entry = resources.Find(x => x.type == type);

        if (entry == null || entry.amount < amount)
            return false;

        entry.amount -= amount;
        return true;
    }
}
