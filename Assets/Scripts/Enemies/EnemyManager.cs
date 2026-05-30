using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyManager : MonoBehaviour
{
   public static EnemyManager Instance;

    [SerializeField] private EnemyBase enemyPrefab;
    [SerializeField] private int defaultCapacity = 50;
    [SerializeField] private int maxSize = 100;
    
    [SerializeField] private Transform activeParent;
    [SerializeField] private Transform pooledParent;
    
    [SerializeField] private Transform mainTarget;
    
    private IObjectPool<EnemyBase> pool;
    private readonly List<EnemyBase> activeEnemies = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        pool = new ObjectPool<EnemyBase>(
            CreateEnemy,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyPoolObject,
            true,
            defaultCapacity,
            maxSize
        );
    }

    private EnemyBase CreateEnemy()
    {
        Transform parent = pooledParent != null ? pooledParent : transform;

        EnemyBase enemy = Instantiate(enemyPrefab, parent);
        enemy.SetPool(pool);
        enemy.gameObject.SetActive(false);

        return enemy;
    }

    private void OnTakeFromPool(EnemyBase enemy)
    {
        enemy.transform.SetParent(activeParent);
        activeEnemies.Add(enemy);
    }

    private void OnReturnedToPool(EnemyBase enemy)
    {
        activeEnemies.Remove(enemy);
        enemy.gameObject.SetActive(false);
        enemy.transform.SetParent(pooledParent);
    }

    private void OnDestroyPoolObject(EnemyBase enemy)
    {
        if (enemy == null)
            return;
        Destroy(enemy.gameObject);
    }

    public EnemyBase SpawnEnemy(Vector3 position, int pathId)
    {
        EnemyBase enemy = pool.Get();

        enemy.transform.position = position;
        enemy.transform.rotation = Quaternion.identity;
        
        enemy.gameObject.SetActive(true);
        enemy.Initialize(mainTarget, pathId);

        return enemy;
    }

    public void ReleaseEnemy(EnemyBase enemy)
    {
        pool.Release(enemy);
    }

    public void FillPool(int amount)
    {
        List<EnemyBase> temp = new();

        for (int i = 0; i < amount; i++)
        {
            EnemyBase enemy = pool.Get();
            temp.Add(enemy);
        }

        for (int i = 0; i < temp.Count; i++)
        {
            pool.Release(temp[i]);
        }
    }

    public List<EnemyBase> GetActiveEnemies()
    {
        return activeEnemies;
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