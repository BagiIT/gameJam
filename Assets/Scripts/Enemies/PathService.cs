using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class PathService : MonoBehaviour
{
    [Header("Paths")]
    [SerializeField] public PathData[] paths;

    public static PathService instance { get;  private set; }

    private void Awake()
    {
        if (instance == null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }
    
    
    
    [ContextMenu("SetIDs")]
    public void SetIndex()
    {
        if (paths == null || paths.Length == 0)
        {
            Debug.LogWarning("ItemDatabase: No ItemDefinitions assigned.");
            return;
        }

        var foundItems = paths.OrderBy(i => i.Id).ToList();

        var hasIdInRange = foundItems.Where(i => i.Id != -1 && i.Id < foundItems.Count).OrderBy(i => i.Id).ToList();
        var hasIdNotInRange = foundItems.Where(i => i.Id != -1 && i.Id >= foundItems.Count).OrderBy(i => i.Id).ToList();
        var noId = foundItems.Where(i => i.Id <= -1).ToList();

        var newList = new List<PathData>();

        var tempIndex = 0;
        int total = foundItems.Count;
        for (int i = 0; i < total; i++)
        {
            PathData itemToAdd = hasIdInRange.Find(d => d.Id == i);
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
        }

        foreach (var item in hasIdNotInRange)
        {
            newList.Add(item);
        }

        paths = newList.ToArray();

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
}
[Serializable]
public class PathData
{
    public int Id;
    public Transform[] points;
}
