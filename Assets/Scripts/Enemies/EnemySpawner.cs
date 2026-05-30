using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private int pathId;

    [Header("Spawn Area")]
    [SerializeField] private float spawnRadius = 0f;

    public EnemyBase SpawnOne(EnemyDefinition definition)
    {
        if (definition == null)
        {
            Debug.LogWarning("EnemySpawner: EnemyDefinition is null.");
            return null;
        }

        if (EnemyManager.Instance == null)
        {
            Debug.LogWarning("EnemySpawner: EnemyManager.Instance is null.");
            return null;
        }

        if (PathService.instance == null)
        {
            Debug.LogWarning("EnemySpawner: PathService.instance is null.");
            return null;
        }

        if (PathService.instance.paths == null || PathService.instance.paths.Length == 0)
        {
            Debug.LogWarning("EnemySpawner: No paths configured in PathService.");
            return null;
        }

        if (pathId < 0 || pathId >= PathService.instance.paths.Length)
        {
            Debug.LogWarning($"EnemySpawner: pathId {pathId} is out of range.");
            return null;
        }

        if (PathService.instance.paths[pathId] == null)
        {
            Debug.LogWarning($"EnemySpawner: Path at index {pathId} is null.");
            return null;
        }

        Vector3 spawnPosition = transform.position;

        if (spawnRadius > 0f)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            spawnPosition += new Vector3(offset.x, offset.y, 0f);
        }

        return EnemyManager.Instance.SpawnEnemy(definition, spawnPosition, pathId);
    }

    public void SetPathId(int newPathId)
    {
        pathId = newPathId;
    }

    public int GetPathId()
    {
        return pathId;
    }

    public float GetSpawnRadius()
    {
        return spawnRadius;
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnRadius <= 0f)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}