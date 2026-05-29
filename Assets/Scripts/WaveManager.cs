using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public PathManager pathManager;
    public GameObject enemyPrefab;

    public void SpawnEnemy(int pathId, Vector3 spawnPos)
    {
        Path path = pathManager.GetPath(pathId);

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        EnemyController enemy = enemyObj.GetComponent<EnemyController>();
        enemy.Init(path);
    }
}
