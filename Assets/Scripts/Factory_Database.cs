using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class FactoryDatabase : MonoBehaviour
{
    public BaseDefinition_Factory[] Buildings;

    public static FactoryDatabase Instance { get; private set; }

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    [ContextMenu("SetIDs")]
    public void SetIndex()
    {
        if (Buildings == null || Buildings.Length == 0)
        {
            Debug.LogWarning("ItemDatabase: No ItemDefinitions assigned.");
            return;
        }

        var foundItems = Buildings.OrderBy(i => i.Id).ToList();

        var hasIdInRange = foundItems.Where(i => i.Id != -1 && i.Id < foundItems.Count).OrderBy(i => i.Id).ToList();
        var hasIdNotInRange = foundItems.Where(i => i.Id != -1 && i.Id >= foundItems.Count).OrderBy(i => i.Id).ToList();
        var noId = foundItems.Where(i => i.Id <= -1).ToList();

        var newList = new List<BaseDefinition_Factory>();

        var tempIndex = 0;
        int total = foundItems.Count;
        for (int i = 0; i < total; i++)
        {
            BaseDefinition_Factory itemToAdd = hasIdInRange.Find(d => d.Id == i);
            if (itemToAdd != null)
            {
                newList.Add(itemToAdd);
            }
            else if (tempIndex < noId.Count)
            {
                noId[tempIndex].Id = i;
                itemToAdd = noId[tempIndex];
                tempIndex++;
                newList.Add(itemToAdd);
            }
#if UNITY_EDITOR
            if (itemToAdd) EditorUtility.SetDirty(itemToAdd);
#endif
        }

        foreach (var item in hasIdNotInRange)
        {
            newList.Add(item);
#if UNITY_EDITOR
            if (item) EditorUtility.SetDirty(item);
#endif
        }

        Buildings = newList.ToArray();

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
}
