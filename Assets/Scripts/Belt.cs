using System.Collections.Generic;
using UnityEngine;

public class Belt : MonoBehaviour
{
    [SerializeField] private GameObject startGO;
    [SerializeField] private GameObject endGO;
    [SerializeField] private int maxItemsOnBelt = 5;

    private readonly List<ItemStack> itemsOnBelt = new();

    private IFactoryInterface startFactory;
    private IFactoryInterface endFactory;

    private void Awake()
    {
        Debug.Log($"[Belt] Awake on {name}", this);
        ResolveEndpoints();
    }

    private void OnEnable()
    {
        Debug.Log($"[Belt] OnEnable -> subscribing Tick on {name}", this);
        GameManager.OnTick += Tick;
    }

    private void OnDisable()
    {
        Debug.Log($"[Belt] OnDisable -> unsubscribing Tick on {name}", this);
        GameManager.OnTick -= Tick;
    }

    private void Tick(int tick)
    {
        Debug.Log($"[Belt] Tick {tick} | itemsOnBelt={itemsOnBelt.Count} | start={GetGOName(startGO)} | end={GetGOName(endGO)}", this);

        TryPull();
        TryPush();
    }

    private void TryPull()
    {
        if (startFactory == null)
        {
            Debug.LogWarning($"[Belt] TryPull failed: startFactory is null. startGO={GetGOName(startGO)}", this);
            return;
        }

        if (itemsOnBelt.Count >= maxItemsOnBelt)
        {
            Debug.Log($"[Belt] TryPull skipped: belt full ({itemsOnBelt.Count}/{maxItemsOnBelt})", this);
            return;
        }

        if (startFactory.TryExtract(out ItemStack item))
        {
            itemsOnBelt.Add(item);
            Debug.Log($"[Belt] Pulled item onto belt | itemId={item.itemId} amount={item.amount} | now on belt={itemsOnBelt.Count}", this);
        }
        else
        {
            Debug.Log($"[Belt] TryPull: source had no item available", this);
        }
    }

    private void TryPush()
    {
        if (endFactory == null)
        {
            Debug.LogWarning($"[Belt] TryPush failed: endFactory is null. endGO={GetGOName(endGO)}", this);
            return;
        }

        if (itemsOnBelt.Count == 0)
        {
            Debug.Log($"[Belt] TryPush skipped: no items on belt", this);
            return;
        }

        ItemStack firstItem = itemsOnBelt[0];

        if (endFactory.TryInsert(firstItem))
        {
            itemsOnBelt.RemoveAt(0);
            Debug.Log($"[Belt] Pushed item off belt | itemId={firstItem.itemId} amount={firstItem.amount} | remaining on belt={itemsOnBelt.Count}", this);
        }
        else
        {
            Debug.Log($"[Belt] TryPush: destination rejected item | itemId={firstItem.itemId} amount={firstItem.amount}", this);
        }
    }

    public void SetEndpoints(GameObject startMachine, GameObject endMachine)
    {
        startGO = startMachine;
        endGO = endMachine;

        Debug.Log($"[Belt] SetEndpoints called | start={GetGOName(startGO)} | end={GetGOName(endGO)}", this);

        ResolveEndpoints();
    }

    private void ResolveEndpoints()
    {
        startFactory = FindFactoryInterface(startGO);
        endFactory = FindFactoryInterface(endGO);

        Debug.Log(
            $"[Belt] ResolveEndpoints | startGO={GetGOName(startGO)} startFactory={(startFactory != null)} | endGO={GetGOName(endGO)} endFactory={(endFactory != null)}",
            this
        );
    }

    private IFactoryInterface FindFactoryInterface(GameObject go)
    {
        if (go == null)
        {
            Debug.LogWarning("[Belt] FindFactoryInterface failed: GameObject is null", this);
            return null;
        }

        MonoBehaviour[] components = go.GetComponents<MonoBehaviour>();
        foreach (var component in components)
        {
            if (component is IFactoryInterface factory)
            {
                Debug.Log($"[Belt] Found IFactoryInterface on {go.name} via component {component.GetType().Name}", go);
                return factory;
            }
        }

        Debug.LogWarning($"[Belt] No IFactoryInterface found on {go.name}", go);
        return null;
    }

    private string GetGOName(GameObject go)
    {
        return go != null ? go.name : "null";
    }
}