using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyDefinition[] allEnemyDefinitions;
    [SerializeField] private EnemySpawner[] spawners;

    [Header("Wave Timing")]
    [SerializeField] private float timeBetweenWaves = 8f;
    [SerializeField] private float spawnInterval = 0.35f;
    [SerializeField] private bool autoStart = false;
    [SerializeField] private bool waitForAllEnemiesDeadBeforeNextWave = true;

    [Header("Base Scaling")]
    [SerializeField] private int startingEnemyAmount = 6;
    [SerializeField] private float startingWaveDifficulty = 6f;

    [Header("Curves")]
    [SerializeField] private AnimationCurve enemyCountCurve = AnimationCurve.Linear(1f, 1f, 20f, 3f);
    [SerializeField] private AnimationCurve difficultyCurve = AnimationCurve.Linear(1f, 1f, 20f, 6f);

    [Header("Wave State")]
    [SerializeField] private int currentWave = 0;
    [SerializeField] private float currentWaveDifficulty = 0f;
    [SerializeField] private int currentWaveEnemyTarget = 0;
    [SerializeField] private bool waveRunning = false;

    private Coroutine waveLoopRoutine;

    public int CurrentWave => currentWave;
    public float CurrentWaveDifficulty => currentWaveDifficulty;
    public int CurrentWaveEnemyTarget => currentWaveEnemyTarget;
    public bool IsWaveRunning => waveRunning;

    private void Start()
    {
        if (autoStart && MainBase.Instance != null && MainBase.Instance.CurrentState == State.Playing)
        {
            StartWaveLoop();
        }
    }

    public void StartWaveLoop()
    {
        if (waveLoopRoutine != null)
            return;

        waveLoopRoutine = StartCoroutine(WaveLoopRoutine());
    }

    public void StopWaveLoop()
    {
        if (waveLoopRoutine == null)
            return;

        StopCoroutine(waveLoopRoutine);
        waveLoopRoutine = null;
        waveRunning = false;
    }

    private IEnumerator WaveLoopRoutine()
    {
        while (true)
        {
            yield return StartCoroutine(RunNextWaveRoutine());

            if (waitForAllEnemiesDeadBeforeNextWave)
            {
                yield return new WaitUntil(() => EnemyManager.Instance == null || EnemyManager.Instance.GetAliveEnemyCount() == 0);
            }

            if (timeBetweenWaves > 0f)
                yield return new WaitForSeconds(timeBetweenWaves);
            else
                yield return null;
        }
    }

    private IEnumerator RunNextWaveRoutine()
    {
        waveRunning = true;
        currentWave++;

        currentWaveEnemyTarget = CalculateEnemyCount(currentWave);
        currentWaveDifficulty = CalculateWaveDifficulty(currentWave);

        List<EnemyDefinition> wavePlan = BuildWavePlan(currentWaveEnemyTarget, currentWaveDifficulty);
        EnemySpawner selectedSpawner = GetRandomSpawner();

        if (selectedSpawner == null)
        {
            Debug.LogWarning("WaveManager: No valid spawner found for this wave.");
            waveRunning = false;
            yield break;
        }

        for (int i = 0; i < wavePlan.Count; i++)
        {
            selectedSpawner.SpawnOne(wavePlan[i]);

            if (spawnInterval > 0f)
                yield return new WaitForSeconds(spawnInterval);
            else
                yield return null;
        }

        waveRunning = false;
    }

    public int CalculateEnemyCount(int wave)
    {
        float multiplier = enemyCountCurve.Evaluate(wave);
        return Mathf.Max(1, Mathf.RoundToInt(startingEnemyAmount * multiplier));
    }

    public float CalculateWaveDifficulty(int wave)
    {
        float multiplier = difficultyCurve.Evaluate(wave);
        return Mathf.Max(1f, startingWaveDifficulty * multiplier);
    }

    public List<EnemyDefinition> BuildWavePlan(int targetCount, float budget)
    {
        List<EnemyDefinition> result = new();

        List<EnemyDefinition> allowed = allEnemyDefinitions
            .Where(e => e != null && e.Prefab != null)
            .Where(e => e.UnlockAtWave <= currentWave)
            .Where(e => e.UnlockAtDifficulty <= budget)
            .Where(e => e.SpawnWeight > 0f)
            .ToList();

        if (allowed.Count == 0)
        {
            Debug.LogWarning("WaveManager: No enemy definitions are unlocked for this wave.");
            return result;
        }

        Dictionary<EnemyDefinition, int> pickedCounts = new();
        for (int i = 0; i < allowed.Count; i++)
        {
            pickedCounts[allowed[i]] = 0;
        }

        float remainingBudget = budget;

        for (int i = 0; i < targetCount; i++)
        {
            List<EnemyDefinition> candidates = allowed
                .Where(e => e.DifficultyValue <= remainingBudget)
                .Where(e => e.MaxPerWave < 0 || pickedCounts[e] < e.MaxPerWave)
                .ToList();

            if (candidates.Count == 0)
                break;

            EnemyDefinition picked = GetWeightedPick(candidates);
            if (picked == null)
                break;

            result.Add(picked);
            pickedCounts[picked]++;
            remainingBudget -= picked.DifficultyValue;

            if (remainingBudget < 0f)
                remainingBudget = 0f;
        }

        return result;
    }

    private EnemyDefinition GetWeightedPick(List<EnemyDefinition> candidates)
    {
        float totalWeight = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            totalWeight += Mathf.Max(0f, candidates[i].SpawnWeight);
        }

        if (totalWeight <= 0f)
            return null;

        float roll = Random.Range(0f, totalWeight);

        for (int i = 0; i < candidates.Count; i++)
        {
            roll -= Mathf.Max(0f, candidates[i].SpawnWeight);
            if (roll <= 0f)
                return candidates[i];
        }

        return candidates[candidates.Count - 1];
    }

    private void SpawnFromRandomSpawner(EnemyDefinition definition)
    {
        if (spawners == null || spawners.Length == 0)
        {
            Debug.LogWarning("WaveManager: No spawners assigned.");
            return;
        }

        EnemySpawner spawner = spawners[Random.Range(0, spawners.Length)];
        if (spawner == null)
            return;

        spawner.SpawnOne(definition);
    }

    public void StartNextWaveNow()
    {
        if (waveLoopRoutine != null)
            return;

        waveLoopRoutine = StartCoroutine(SingleWaveRoutine());
    }

    private IEnumerator SingleWaveRoutine()
    {
        yield return StartCoroutine(RunNextWaveRoutine());
        waveLoopRoutine = null;
    }
    private EnemySpawner GetRandomSpawner()
    {
        if (spawners == null || spawners.Length == 0)
            return null;

        List<EnemySpawner> validSpawners = spawners
            .Where(s => s != null)
            .ToList();

        if (validSpawners.Count == 0)
            return null;

        return validSpawners[Random.Range(0, validSpawners.Count)];
    }
}