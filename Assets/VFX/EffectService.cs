using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public sealed class EffectService : MonoBehaviour
{
    public static EffectService Instance { get; private set; }

    [SerializeField] private List<EffectDefinition> definitions = new();
    [SerializeField] private Transform poolRoot;

    private readonly Dictionary<EffectDefinition, IObjectPool<GameObject>> _pools = new();
    private readonly Dictionary<string, EffectDefinition> _byId = new(StringComparer.Ordinal);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (poolRoot == null)
        {
            var root = new GameObject("[Effect Pools]");
            root.transform.SetParent(transform, false);
            poolRoot = root.transform;
        }

        BuildLookup();
        WarmPools();
    }

    private void BuildLookup()
    {
        _byId.Clear();

        foreach (var definition in definitions)
        {
            if (definition == null || definition.prefab == null || string.IsNullOrWhiteSpace(definition.effectId))
                continue;

            if (_byId.ContainsKey(definition.effectId))
            {
                Debug.LogWarning($"Duplicate effect id detected: {definition.effectId}", definition);
                continue;
            }

            _byId.Add(definition.effectId, definition);
        }
    }

    private void WarmPools()
    {
        foreach (var definition in definitions)
        {
            if (definition == null || definition.prefab == null)
                continue;

            var pool = GetOrCreatePool(definition);
            var warmList = new List<GameObject>(definition.defaultPoolSize);

            for (int i = 0; i < definition.defaultPoolSize; i++)
            {
                warmList.Add(pool.Get());
            }

            for (int i = 0; i < warmList.Count; i++)
            {
                pool.Release(warmList[i]);
            }
        }
    }

    public void RequestBurst(EffectDefinition definition, BurstEffectRequest request)
    {
        if (!TryValidate(definition))
            return;

        var instance = GetInstance(definition);
        instance.transform.SetParent(request.Parent, false);
        instance.transform.SetPositionAndRotation(request.Position, request.Rotation);

        Play(instance, request.ReturnDelay ?? definition.fallbackReturnDelay,
            playable => playable.PlayBurst(request));
    }

    public void RequestAttached(EffectDefinition definition, AttachedEffectRequest request)
    {
        if (!TryValidate(definition) || request.Parent == null)
            return;

        var instance = GetInstance(definition);
        instance.transform.SetParent(request.Parent, false);
        instance.transform.localPosition = request.LocalPosition;
        instance.transform.localRotation = request.LocalRotation;

        Play(instance, -1f,
            playable => playable.PlayAttached(request));
    }

    public void RequestLine(EffectDefinition definition, LineEffectRequest request)
    {
        if (!TryValidate(definition))
            return;

        var instance = GetInstance(definition);
        instance.transform.SetParent(request.Parent, false);
        instance.transform.position = request.Start;
        instance.transform.rotation = Quaternion.identity;

        Play(instance, request.ReturnDelay ?? definition.fallbackReturnDelay,
            playable => playable.PlayLine(request));
    }

    public void RequestBurst(string effectId, Vector3 position, Quaternion rotation, Transform parent = null, float? returnDelay = null)
    {
        if (TryGetDefinition(effectId, out var definition))
        {
            RequestBurst(definition, new BurstEffectRequest(position, rotation, parent, returnDelay));
        }
    }

    public void RequestLine(string effectId, Vector3 start, Vector3 end, Transform parent = null, float? returnDelay = null)
    {
        if (TryGetDefinition(effectId, out var definition))
        {
            RequestLine(definition, new LineEffectRequest(start, end, parent, returnDelay));
        }
    }

    public GameObject RequestAttached(string effectId, Transform parent, Vector3 localPosition, Quaternion localRotation)
    {
        if (!TryGetDefinition(effectId, out var definition) || parent == null)
            return null;

        var instance = GetInstance(definition);
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPosition;
        instance.transform.localRotation = localRotation;

        Play(instance, -1f,
            playable => playable.PlayAttached(new AttachedEffectRequest(parent, localPosition, localRotation)));

        return instance;
    }

    public void StopAttached(EffectDefinition definition, GameObject instance)
    {
        if (definition == null || instance == null)
            return;

        Release(definition, instance);
    }

    public void StopAttached(string effectId, GameObject instance)
    {
        if (instance == null)
            return;

        if (TryGetDefinition(effectId, out var definition))
        {
            Release(definition, instance);
        }
    }

    public void Release(EffectDefinition definition, GameObject instance)
    {
        if (definition == null || instance == null)
            return;

        if (_pools.TryGetValue(definition, out var pool))
        {
            pool.Release(instance);
        }
    }

    private void Play(GameObject instance, float autoReturnDelay, Action<IEffectPlayable> invoke)
    {
        instance.SetActive(true);

        var autoReturn = instance.GetComponent<PooledEffectAutoReturn>();
        if (autoReturn != null)
        {
            autoReturn.CancelScheduledReturn();
        }

        var playable = instance.GetComponent<IEffectPlayable>();
        invoke?.Invoke(playable);

        if (autoReturnDelay >= 0f && autoReturn != null)
        {
            autoReturn.ScheduleReturn(autoReturnDelay);
        }
    }

    private GameObject GetInstance(EffectDefinition definition)
    {
        return GetOrCreatePool(definition).Get();
    }

    private IObjectPool<GameObject> GetOrCreatePool(EffectDefinition definition)
    {
        if (_pools.TryGetValue(definition, out var existing))
            return existing;

        var parent = new GameObject($"Pool_{definition.effectId}").transform;
        parent.SetParent(poolRoot, false);

        var pool = new ObjectPool<GameObject>(
            createFunc: () => CreateInstance(definition, parent),
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: Destroy,
            collectionCheck: definition.collectionCheck,
            defaultCapacity: definition.defaultPoolSize,
            maxSize: definition.expandable ? 10000 : definition.defaultPoolSize
        );

        _pools.Add(definition, pool);
        return pool;
    }

    private GameObject CreateInstance(EffectDefinition definition, Transform parent)
    {
        var instance = Instantiate(definition.prefab, parent);
        instance.name = $"{definition.prefab.name}_Pooled";
        instance.SetActive(false);

        var autoReturn = instance.GetComponent<PooledEffectAutoReturn>();
        if (autoReturn == null)
        {
            autoReturn = instance.AddComponent<PooledEffectAutoReturn>();
        }

        autoReturn.Initialize(this, definition, instance);
        return instance;
    }

    private void OnGet(GameObject instance)
    {
        instance.SetActive(true);
    }

    private void OnRelease(GameObject instance)
    {
        if (instance == null)
            return;

        var autoReturn = instance.GetComponent<PooledEffectAutoReturn>();
        if (autoReturn != null)
        {
            autoReturn.CancelScheduledReturn();
        }

        var t = instance.transform;
        t.SetParent(poolRoot, false);
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;
        instance.SetActive(false);
    }

    private bool TryGetDefinition(string effectId, out EffectDefinition definition)
    {
        if (string.IsNullOrWhiteSpace(effectId))
        {
            definition = null;
            return false;
        }

        return _byId.TryGetValue(effectId, out definition);
    }

    private bool TryValidate(EffectDefinition definition)
    {
        return definition != null && definition.prefab != null;
    }
}