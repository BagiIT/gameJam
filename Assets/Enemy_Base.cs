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

    protected Transform currentTarget;
    protected Transform mainTarget;
    protected Collider2D currentTargetCollider;
    protected float attackCooldownTimer;
    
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
        currentTargetCollider = null;
    }

    protected virtual void Update()
    {
        TickCooldown();

        if (!IsTargetAlive())
        {
            currentTarget = null;
            currentTargetCollider = null;
        }
        
        if (currentTarget == null)
        {
            FindTarget();
        }
    }

    protected virtual void FixedUpdate()
    {
        if (!IsTargetAlive())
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
        return attackCooldownTimer <= 0f && IsTargetAlive();
    }

    protected virtual void ResetAttackCooldown()
    {
        attackCooldownTimer = attackCooldown;
    }

    public void SetPool(IObjectPool<EnemyBase> enemyPool)
    {
        pool = enemyPool;
    }

    public virtual void Initialize(Transform target, int pathId)
    {
        mainTarget = target;
        currentTarget = target;
        currentTargetCollider = target.GetComponentInChildren<Collider2D>();
        attackCooldownTimer = 0f;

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

    protected abstract void FindTarget();
    protected abstract void Move();
    protected abstract void Attack();

    protected virtual void Die()
    {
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
