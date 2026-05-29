using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public PathManager pathManager;
    public GameObject enemyPrefab;

    public void SpawnEnemy(int pathId)
    {
        Path path = pathManager.GetPath(pathId);
        Transform spawnPoint = pathManager.GetSpawnPoint(pathId);
        GameObject enemyObj = Instantiate(enemyPrefab, spawnPoint);

        EnemyController enemy = enemyObj.GetComponent<EnemyController>();
        enemy.Init(path);
    }
}
