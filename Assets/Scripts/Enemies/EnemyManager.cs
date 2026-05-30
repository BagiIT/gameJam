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
        EnemyBase enemy = Instantiate(enemyPrefab, pooledParent);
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
        Destroy(enemy.gameObject);
    }

    public EnemyBase SpawnEnemy(Vector3 position, Transform mainTarget)
    {
        EnemyBase enemy = pool.Get();

        enemy.transform.position = position;
        enemy.transform.rotation = Quaternion.identity;
        enemy.Initialize(mainTarget);
        enemy.gameObject.SetActive(true);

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
}