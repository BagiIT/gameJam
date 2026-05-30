using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private int spawnAmount = 10;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private bool autoStart = true;

    [Header("Target")] [SerializeField] private int pathId;
    [SerializeField] private Transform mainTarget;

    [Header("Spawn Area")]
    [SerializeField] private float spawnRadius = 0f;

    private Coroutine spawnRoutine;
    private bool isSpawning;

    private void Start()
    {
        if (autoStart)
        {
            StartSpawning();
        }
    }

    public void StartSpawning()
    {
        if (isSpawning)
            return;

        spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        if (!isSpawning)
            return;

        StopCoroutine(spawnRoutine);
        spawnRoutine = null;
        isSpawning = false;
    }

    private IEnumerator SpawnRoutine()
    {
        isSpawning = true;

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnOne();

            if (spawnInterval > 0f)
                yield return new WaitForSeconds(spawnInterval);
            else
                yield return null;
        }

        spawnRoutine = null;
        isSpawning = false;
    }

    private void SpawnOne()
    {
        if (EnemyManager.Instance == null)
        {
            Debug.LogWarning("EnemySpawner: EnemyManager.Instance is null.");
            return;
        }

        if (mainTarget == null)
        {
            Debug.LogWarning("EnemySpawner: mainTarget is null.");
            return;
        }

        Vector3 spawnPosition = transform.position;

        if (spawnRadius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            spawnPosition += new Vector3(offset.x, offset.y, 0f);
        }

        EnemyManager.Instance.SpawnEnemy(spawnPosition, PathService.instance.paths[0].Id);
    }

    public void SetMainTarget(Transform target)
    {
        mainTarget = target;
    }
}