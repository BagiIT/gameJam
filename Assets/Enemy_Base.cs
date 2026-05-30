using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public abstract class EnemyBase : MonoBehaviour, IPoolableDeath
{
    [Header("Definition")]
    [SerializeField] protected EnemyDefinition definition;

    protected Transform currentTarget;
    protected Transform mainTarget;
    protected Collider2D currentTargetCollider;
    protected float attackCooldownTimer;

    public int pathId = -1;
    protected int currentPathIndex;
    protected PathData currentPath;
    protected Transform currentPathPoint;
    protected Transform sideTarget;

    private IObjectPool<EnemyBase> pool;

    protected Health health;
    protected Rigidbody2D rb;

    public EnemyDefinition Definition => definition;

    public float MoveSpeed => definition != null ? definition.MoveSpeed : 0f;
    public int AttackDamage => definition != null ? definition.AttackDamage : 0;
    public float AttackRange => definition != null ? definition.AttackRange : 0f;
    public float AttackCooldown => definition != null ? definition.AttackCooldown : 0f;
    public AttackType AttackType => definition != null ? definition.AttackType : AttackType.Melee;
    public TargetPriority TargetPriority => definition != null ? definition.TargetPriority : TargetPriority.Closest;
    public float WaypointReachDistance => definition != null ? definition.WaypointReachDistance : 0.2f;

    public bool IsAlive => health != null && health.IsAlive;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
    }

    protected virtual void OnEnable()
    {
        attackCooldownTimer = 0f;
        currentTarget = null;
        mainTarget = null;
        currentTargetCollider = null;

        pathId = -1;
        currentPathIndex = 0;
        currentPath = null;
        currentPathPoint = null;
        sideTarget = null;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    public virtual void SetDefinition(EnemyDefinition newDefinition)
    {
        definition = newDefinition;
    }

    protected virtual void Update()
    {
        TickCooldown();

        if (!IsCurrentTargetValid())
        {
            if (currentTarget == sideTarget)
            {
                sideTarget = null;
            }

            currentTarget = null;
            currentTargetCollider = null;
        }

        UpdatePathProgress();

        if (currentTarget == null)
        {
            ResumePathTarget();
        }
    }

    protected virtual void FixedUpdate()
    {
        if (!IsCurrentTargetValid())
            return;

        if (currentTarget == null)
            return;

        if (currentTarget == currentPathPoint)
        {
            Move();
            return;
        }

        if (currentTargetCollider == null)
        {
            currentTargetCollider = currentTarget.GetComponentInChildren<Collider2D>();
        }

        float distance = GetDistanceToTarget();

        if (distance <= AttackRange)
        {
            Attack();
        }
        else
        {
            if (sideTarget != null && AttackType == AttackType.Ranged)
                return;

            Move();
        }
    }

    public virtual void Initialize(EnemyDefinition newDefinition, Transform target, int newPathId)
    {
        definition = newDefinition;
        mainTarget = target;
        pathId = newPathId;
        attackCooldownTimer = 0f;

        currentPathIndex = 0;
        sideTarget = null;
        currentTarget = null;
        currentTargetCollider = null;

        if (PathService.instance != null &&
            PathService.instance.paths != null &&
            pathId >= 0 &&
            pathId < PathService.instance.paths.Length)
        {
            currentPath = PathService.instance.paths[pathId];
        }
        else
        {
            currentPath = null;
        }

        if (currentPath != null && currentPath.points != null && currentPath.points.Length > 0)
        {
            currentPathPoint = currentPath.points[0];
            currentTarget = currentPathPoint;
            currentTargetCollider = null;
        }
        else
        {
            currentPathPoint = null;
            currentTarget = mainTarget;
            currentTargetCollider = mainTarget != null ? mainTarget.GetComponentInChildren<Collider2D>() : null;
        }

        if (health != null)
        {
            health.ResetHealth();
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    public virtual void TakeDamage(int amount)
    {
        if (health == null || !health.IsAlive)
            return;

        health.TakeDamage(amount);
    }

    public virtual void TakeDamage(int amount, Component source)
    {
        if (health == null || !health.IsAlive)
            return;

        health.TakeDamage(amount);

        if (source == null)
            return;

        IAggroTarget aggroSource = source.GetComponentInParent<IAggroTarget>();
        if (aggroSource == null)
            return;

        if (!aggroSource.IsAggroTargetAlive())
            return;

        if (!aggroSource.CanBeAggroTargeted())
            return;

        Transform aggroTransform = aggroSource.GetAggroTargetTransform();
        if (aggroTransform == null)
            return;

        SetSideTarget(aggroTransform);
    }

    protected virtual void UpdatePathProgress()
    {
        if (sideTarget != null)
            return;

        if (currentPath == null || currentPath.points == null || currentPath.points.Length == 0)
        {
            if (mainTarget != null && currentTarget != mainTarget)
            {
                currentPathPoint = null;
                currentTarget = mainTarget;
                currentTargetCollider = mainTarget.GetComponentInChildren<Collider2D>();
            }

            return;
        }

        if (currentPathIndex >= currentPath.points.Length)
        {
            currentPathPoint = null;
            currentTarget = mainTarget;
            currentTargetCollider = mainTarget != null ? mainTarget.GetComponentInChildren<Collider2D>() : null;
            return;
        }

        currentPathPoint = currentPath.points[currentPathIndex];

        if (currentPathPoint == null)
            return;

        float distanceToWaypoint = Vector2.Distance(rb.position, currentPathPoint.position);
        if (distanceToWaypoint <= WaypointReachDistance)
        {
            currentPathIndex++;

            if (currentPathIndex >= currentPath.points.Length)
            {
                currentPathPoint = null;
                currentTarget = mainTarget;
                currentTargetCollider = mainTarget != null ? mainTarget.GetComponentInChildren<Collider2D>() : null;
            }
            else
            {
                currentPathPoint = currentPath.points[currentPathIndex];
                currentTarget = currentPathPoint;
                currentTargetCollider = null;
            }
        }
    }

    protected virtual void ResumePathTarget()
    {
        if (sideTarget != null)
        {
            currentTarget = sideTarget;
            currentTargetCollider = sideTarget.GetComponentInChildren<Collider2D>();
            return;
        }

        if (currentPath != null &&
            currentPath.points != null &&
            currentPathIndex >= 0 &&
            currentPathIndex < currentPath.points.Length)
        {
            currentPathPoint = currentPath.points[currentPathIndex];
            currentTarget = currentPathPoint;
            currentTargetCollider = null;
            return;
        }

        currentPathPoint = null;
        currentTarget = mainTarget;
        currentTargetCollider = mainTarget != null ? mainTarget.GetComponentInChildren<Collider2D>() : null;
    }

    protected virtual float GetDistanceToTarget()
    {
        if (currentTarget == null)
            return float.MaxValue;

        if (currentTarget == currentPathPoint)
        {
            return Vector2.Distance(rb.position, currentTarget.position);
        }

        if (currentTargetCollider != null)
        {
            Vector2 closestPoint = currentTargetCollider.ClosestPoint(rb.position);
            return Vector2.Distance(rb.position, closestPoint);
        }

        return Vector2.Distance(rb.position, currentTarget.position);
    }

    protected virtual void TickCooldown()
    {
        if (attackCooldownTimer > 0f)
            attackCooldownTimer -= Time.deltaTime;
    }

    protected virtual bool CanAttack()
    {
        if (currentTarget == null)
            return false;

        if (currentTarget == currentPathPoint)
            return false;

        return attackCooldownTimer <= 0f && IsCurrentTargetValid();
    }

    protected virtual void ResetAttackCooldown()
    {
        attackCooldownTimer = AttackCooldown;
    }

    protected virtual bool IsCurrentTargetValid()
    {
        if (currentTarget == null)
            return false;

        if (!currentTarget.gameObject.activeInHierarchy)
            return false;

        if (currentTarget == currentPathPoint)
            return currentPathPoint != null && currentPathPoint.gameObject.activeInHierarchy;

        IAggroTarget aggroTarget = currentTarget.GetComponentInParent<IAggroTarget>();
        if (aggroTarget != null)
        {
            return aggroTarget.IsAggroTargetAlive() && aggroTarget.CanBeAggroTargeted();
        }

        IDamageable damageable = currentTarget.GetComponentInParent<IDamageable>();
        if (damageable == null)
            damageable = currentTarget.GetComponentInChildren<IDamageable>();

        if (damageable != null)
            return damageable.IsAlive;

        Health targetHealth = currentTarget.GetComponentInParent<Health>();
        if (targetHealth == null)
            targetHealth = currentTarget.GetComponentInChildren<Health>();

        return targetHealth != null && targetHealth.IsAlive;
    }

    protected virtual void SetSideTarget(Transform target)
    {
        if (target == null)
            return;

        sideTarget = target;
        currentTarget = sideTarget;
        currentTargetCollider = sideTarget.GetComponentInChildren<Collider2D>();
    }

    protected virtual void ClearSideTarget()
    {
        sideTarget = null;
        currentTarget = null;
        currentTargetCollider = null;
        ResumePathTarget();
    }

    public bool HasSideTarget()
    {
        return sideTarget != null;
    }

    protected abstract void FindTarget();
    protected abstract void Move();
    protected abstract void Attack();

    protected virtual void Die()
    {
        currentTarget = null;
        currentTargetCollider = null;
        currentPath = null;
        currentPathPoint = null;
        sideTarget = null;
        mainTarget = null;
        currentPathIndex = 0;
        pathId = -1;

        if (pool != null)
        {
            pool.Release(this);
            return;
        }

        gameObject.SetActive(false);
    }

    public virtual void HandleDeath()
    {
        Die();
    }

    public void SetPool(IObjectPool<EnemyBase> enemyPool)
    {
        pool = enemyPool;
    }
}

public enum AttackType
{
    Melee,
    Ranged,
    Suicide
}

public enum TargetPriority
{
    Closest,
    TurretFirst,
    CoreFirst,
    WallFirst
}