using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private int spawnAmount = 10;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private bool autoStart = true;

    [Header("Target")] [SerializeField] private int pathId;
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

        if (PathService.instance == null)
        {
            Debug.LogWarning("EnemySpawner: PathService.instance is null.");
            return;
        }

        if (PathService.instance.paths == null || PathService.instance.paths.Length == 0)
        {
            Debug.LogWarning("EnemySpawner: No paths configured in PathService.");
            return;
        }

        if (pathId < 0 || pathId >= PathService.instance.paths.Length)
        {
            Debug.LogWarning($"EnemySpawner: pathId {pathId} is out of range.");
            return;
        }

        if (PathService.instance.paths[pathId] == null)
        {
            Debug.LogWarning($"EnemySpawner: Path at index {pathId} is null.");
            return;
        }

        Vector3 spawnPosition = transform.position;

        if (spawnRadius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            spawnPosition += new Vector3(offset.x, offset.y, 0f);
        }

        EnemyManager.Instance.SpawnEnemy(spawnPosition, pathId);
    }

    public void SetPathId(int newPathId)
    {
        pathId = newPathId;
    }

    public int GetPathId()
    {
        return pathId;
    }

    public bool IsSpawning()
    {
        return isSpawning;
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnRadius <= 0f)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}