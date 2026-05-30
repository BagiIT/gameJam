using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 200;

    [SerializeField] private Transform activeParent;
    [SerializeField] private Transform pooledParent;
    [SerializeField] private Transform mainTarget;

    private readonly Dictionary<EnemyDefinition, IObjectPool<EnemyBase>> pools = new();
    private readonly Dictionary<EnemyBase, EnemyDefinition> instanceToDefinition = new();
    private readonly List<EnemyBase> activeEnemies = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private IObjectPool<EnemyBase> GetOrCreatePool(EnemyDefinition definition)
    {
        if (definition == null || definition.Prefab == null)
        {
            Debug.LogError("EnemyManager: Missing EnemyDefinition or Prefab.");
            return null;
        }

        if (pools.TryGetValue(definition, out var existingPool))
            return existingPool;

        IObjectPool<EnemyBase> newPool = null;

        newPool = new ObjectPool<EnemyBase>(
            () =>
            {
                Transform parent = pooledParent != null ? pooledParent : transform;
                GameObject go = Instantiate(definition.Prefab, parent);
                EnemyBase enemy = go.GetComponent<EnemyBase>();

                if (enemy == null)
                {
                    Debug.LogError($"EnemyManager: Prefab {definition.Prefab.name} has no EnemyBase component.");
                    Destroy(go);
                    return null;
                }

                enemy.SetDefinition(definition);
                enemy.SetPool(newPool);
                enemy.gameObject.SetActive(false);

                instanceToDefinition[enemy] = definition;
                return enemy;
            },
            enemy =>
            {
                if (enemy == null)
                    return;

                enemy.transform.SetParent(activeParent != null ? activeParent : transform);
                activeEnemies.Add(enemy);
                enemy.gameObject.SetActive(true);
            },
            enemy =>
            {
                if (enemy == null)
                    return;

                activeEnemies.Remove(enemy);
                enemy.gameObject.SetActive(false);
                enemy.transform.SetParent(pooledParent != null ? pooledParent : transform);
            },
            enemy =>
            {
                if (enemy == null)
                    return;

                activeEnemies.Remove(enemy);
                instanceToDefinition.Remove(enemy);
                Destroy(enemy.gameObject);
            },
            true,
            defaultCapacity,
            maxSize
        );

        pools.Add(definition, newPool);
        return newPool;
    }

    public EnemyBase SpawnEnemy(EnemyDefinition definition, Vector3 position, int pathId)
    {
        var pool = GetOrCreatePool(definition);
        if (pool == null)
            return null;

        EnemyBase enemy = pool.Get();
        if (enemy == null)
            return null;

        enemy.transform.position = position;
        enemy.transform.rotation = Quaternion.identity;
        enemy.Initialize(definition, mainTarget, pathId);

        return enemy;
    }

    public void ReleaseEnemy(EnemyBase enemy)
    {
        if (enemy == null)
            return;

        if (!instanceToDefinition.TryGetValue(enemy, out var definition))
        {
            enemy.gameObject.SetActive(false);
            return;
        }

        if (!pools.TryGetValue(definition, out var pool))
        {
            enemy.gameObject.SetActive(false);
            return;
        }

        pool.Release(enemy);
    }

    public void Prewarm(EnemyDefinition definition, int amount)
    {
        var pool = GetOrCreatePool(definition);
        if (pool == null)
            return;

        List<EnemyBase> temp = new();

        for (int i = 0; i < amount; i++)
        {
            EnemyBase enemy = pool.Get();
            if (enemy != null)
                temp.Add(enemy);
        }

        for (int i = 0; i < temp.Count; i++)
        {
            pool.Release(temp[i]);
        }
    }

    public IReadOnlyList<EnemyBase> GetActiveEnemies()
    {
        return activeEnemies;
    }

    public int GetAliveEnemyCount()
    {
        int count = 0;

        for (int i = 0; i < activeEnemies.Count; i++)
        {
            if (activeEnemies[i] != null && activeEnemies[i].gameObject.activeInHierarchy)
                count++;
        }

        return count;
    }

    public Transform GetMainTarget()
    {
        return mainTarget;
    }

    public void SetMainTarget(Transform target)
    {
        mainTarget = target;
    }
}