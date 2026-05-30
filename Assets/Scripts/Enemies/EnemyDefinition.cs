using UnityEngine;

[CreateAssetMenu(fileName = "", menuName = "Factory/Enemy/EnemyDefinition")]
public class EnemyDefinition : ScriptableObject
{
    [Header("Identity")]
    public int Id;
    public string EnemyName;
    public GameObject Prefab;

    [Header("Stats")]
    public int MaxHealth = 10;
    public float MoveSpeed = 2f;
    public int AttackDamage = 1;
    public float AttackRange = 1f;
    public float AttackCooldown = 1f;
    public AttackType AttackType;
    public TargetPriority TargetPriority;

    [Header("Pathing")]
    public float WaypointReachDistance = 0.2f;

    [Header("Wave")]
    public float DifficultyValue = 1f;
    public int UnlockAtWave = 1;
    public float UnlockAtDifficulty = 0f;
    [Range(0f, 100f)] public float SpawnWeight = 100f;
    public int MaxPerWave = -1;
}
