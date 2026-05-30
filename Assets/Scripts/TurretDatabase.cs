using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class TurretDatabase : MonoBehaviour
{
    public TurretDefinition[] Turrets;

    public static TurretDatabase Instance { get; private set; }

    private void Awake()
    {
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
        if (Turrets == null || Turrets.Length == 0)
        {
            Debug.LogWarning("TurretDatabase: No TurretDefinitions assigned.");
            return;
        }

        var foundTurrets = Turrets.OrderBy(i => i.Id).ToList();

        var hasIdInRange = foundTurrets
            .Where(i => i.Id != -1 && i.Id < foundTurrets.Count)
            .OrderBy(i => i.Id)
            .ToList();

        var hasIdNotInRange = foundTurrets
            .Where(i => i.Id != -1 && i.Id >= foundTurrets.Count)
            .OrderBy(i => i.Id)
            .ToList();

        var noId = foundTurrets
            .Where(i => i.Id <= -1)
            .ToList();

        var newList = new List<TurretDefinition>();

        int tempIndex = 0;
        int total = foundTurrets.Count;

        for (int i = 0; i < total; i++)
        {
            TurretDefinition itemToAdd = hasIdInRange.Find(d => d.Id == i);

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

        Turrets = newList.ToArray();

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
}
