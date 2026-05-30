using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public abstract class EnemyBase : MonoBehaviour, IPoolableDeath
{
    [Header("Stats")]
    [SerializeField] protected float moveSpeed = 2f;
    [SerializeField] protected int attackDamage = 1;
    [SerializeField] protected float attackRange = 1f;
    [SerializeField] protected float attackCooldown = 1f;
    [SerializeField] protected AttackType attackType;
    [SerializeField] protected TargetPriority targetPriority;

    [Header("Pathing")]
    [SerializeField] protected float waypointReachDistance = 0.2f;
    
    protected Transform currentTarget;
    protected Transform mainTarget;
    protected Collider2D currentTargetCollider;
    protected float attackCooldownTimer;
    
    protected int pathId = -1;
    protected int currentPathIndex;
    protected PathData currentPath;
    protected Transform currentPathPoint;
    protected Transform sideTarget;
    
    private IObjectPool<EnemyBase> pool;
    protected Health health;
    protected Rigidbody2D rb;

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
/*
        if (sideTarget == null)
        {
            FindTarget();
        }*/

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

        if (currentTargetCollider == null)
        {
            currentTargetCollider = currentTarget.GetComponentInChildren<Collider2D>();
        }

        float distance = GetDistanceToTarget();

        if (distance <= attackRange)
        {
            Attack();
        }
        else
        {
            Move();
        }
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
        attackCooldownTimer = attackCooldown;
    }

    public void SetPool(IObjectPool<EnemyBase> enemyPool)
    {
        pool = enemyPool;
    }
    
    protected virtual bool IsCurrentTargetValid()
    {
        if (currentTarget == null)
            return false;

        if (currentTarget == currentPathPoint)
            return currentPathPoint != null;

        Health targetHealth = currentTarget.GetComponentInParent<Health>();
        if (targetHealth == null)
            targetHealth = currentTarget.GetComponentInChildren<Health>();

        return targetHealth != null && targetHealth.IsAlive;
    }

    public virtual void Initialize(Transform target, int newpathId)
    {
        mainTarget = target;
        pathId = newpathId;
        //currentTarget = target;
        //currentTargetCollider = target.GetComponentInChildren<Collider2D>();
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
    protected virtual void SetSideTarget(Transform target)
    {
        if (target == null)
            return;

        sideTarget = target;
        currentTarget = sideTarget;
        currentTargetCollider = sideTarget.GetComponentInChildren<Collider2D>();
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
    
    protected virtual bool IsTargetAlive()
    {
        if (currentTarget == null)
            return false;

        Health targetHealth = currentTarget.GetComponent<Health>();
        return targetHealth != null && targetHealth.IsAlive;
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

        if (distanceToWaypoint <= waypointReachDistance)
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
    protected virtual void ClearSideTarget()
    {
        sideTarget = null;
        currentTarget = null;
        currentTargetCollider = null;
        ResumePathTarget();
    }

    protected virtual void ResumePathTarget()
    {
        if (sideTarget != null)
        {
            currentTarget = sideTarget;
            currentTargetCollider = sideTarget != null ? sideTarget.GetComponentInChildren<Collider2D>() : null;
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
    
    public Transform GetMainTarget() => mainTarget;
    public Transform GetCurrentTarget() => currentTarget;
    public Transform GetCurrentPathPoint() => currentPathPoint;
    public Transform GetSideTarget() => sideTarget;
    public int GetPathId() => pathId;
    public int GetCurrentPathIndex() => currentPathIndex;
    public bool HasSideTarget() => sideTarget != null;
    
    protected virtual bool CanSearchForSideTarget()
    {
        if (!gameObject.activeInHierarchy)
            return false;

        if (HasSideTarget())
            return false;

        return true;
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
