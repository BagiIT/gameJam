using UnityEngine;

public abstract class TurretBase : MonoBehaviour
{
    [Header("Combat")]
    [SerializeField] protected float range = 5f;
    [SerializeField] protected int damage = 1;
    [SerializeField] protected float fireCooldown = 1f;
    [SerializeField] protected float rotateSpeed = 360f;

    [Header("Ammo")]
    [SerializeField] protected ItemDefinition ammoItem;
    [SerializeField] protected int ammoPerShot = 1;
    [SerializeField] protected int loadedAmmo = 0;
    [SerializeField] protected int maxLoadedAmmo = 20;
    [SerializeField] protected bool autoRefill = true;
    [SerializeField] protected int refillAmountPerCycle = 5;
    [SerializeField] protected float refillCooldown = 1f;
    [SerializeField] protected int turretPriority = 0;

    [Header("Setup")]
    [SerializeField] protected LayerMask enemyLayer;
    [SerializeField] protected Transform gunPivot;

    protected EnemyBase currentTarget;
    protected float fireCooldownTimer;
    protected float refillCooldownTimer;

    protected virtual void OnEnable()
    {
        fireCooldownTimer = 0f;
        refillCooldownTimer = 0f;
        currentTarget = null;
    }

    protected virtual void Update()
    {
        TickTimers();

        if (currentTarget == null || !IsTargetValid(currentTarget))
        {
            currentTarget = FindTarget();
        }

        if (currentTarget != null)
        {
            RotateGunTowardsTarget();

            if (IsTargetInRange(currentTarget) && CanAttack())
            {
                Attack();
            }
        }

        if (autoRefill)
        {
            TryAutoRefill();
        }
    }

    protected virtual void TickTimers()
    {
        if (fireCooldownTimer > 0f)
            fireCooldownTimer -= Time.deltaTime;

        if (refillCooldownTimer > 0f)
            refillCooldownTimer -= Time.deltaTime;
    }

    protected virtual bool CanAttack()
    {
        return currentTarget != null && fireCooldownTimer <= 0f && loadedAmmo >= ammoPerShot;
    }

    protected virtual void ResetFireCooldown()
    {
        fireCooldownTimer = fireCooldown;
    }

    protected virtual bool IsTargetValid(EnemyBase target)
    {
        if (target == null)
            return false;

        Health targetHealth = target.GetComponent<Health>();
        if (targetHealth == null || !targetHealth.IsAlive)
            return false;

        return IsTargetInRange(target);
    }

    protected virtual bool IsTargetInRange(EnemyBase target)
    {
        return Vector2.Distance(transform.position, target.transform.position) <= range;
    }

    protected virtual EnemyBase FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);

        EnemyBase bestTarget = null;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            EnemyBase enemy = hits[i].GetComponentInParent<EnemyBase>();
            if (enemy == null)
                continue;

            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth == null || !enemyHealth.IsAlive)
                continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTarget = enemy;
            }
        }

        return bestTarget;
    }

    protected virtual void RotateGunTowardsTarget()
    {
        if (gunPivot == null || currentTarget == null)
            return;

        Vector2 direction = (currentTarget.transform.position - gunPivot.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        gunPivot.rotation = Quaternion.RotateTowards(
            gunPivot.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );
    }

    protected virtual void TryAutoRefill()
    {
        if (ammoItem == null)
            return;

        if (loadedAmmo >= maxLoadedAmmo)
            return;

        if (refillCooldownTimer > 0f)
            return;

        if (MainBase.Instance == null || MainBase.Instance.PlayerInventory == null)
            return;

        int missingAmmo = maxLoadedAmmo - loadedAmmo;
        int amountToPull = Mathf.Min(refillAmountPerCycle, missingAmmo);

        int available = MainBase.Instance.PlayerInventory.Get(ammoItem);
        int amountTaken = Mathf.Min(available, amountToPull);

        if (amountTaken <= 0)
            return;

        bool removed = MainBase.Instance.PlayerInventory.Remove(ammoItem, amountTaken);
        if (!removed)
            return;

        loadedAmmo += amountTaken;
        refillCooldownTimer = refillCooldown;
    }

    protected virtual bool TryConsumeLoadedAmmo()
    {
        if (loadedAmmo < ammoPerShot)
            return false;

        loadedAmmo -= ammoPerShot;
        return true;
    }

    public int GetLoadedAmmo() => loadedAmmo;
    public int GetMaxLoadedAmmo() => maxLoadedAmmo;
    public int GetPriority() => turretPriority;

    protected abstract void Attack();

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}

public enum TurretTargetPriority
{
    Closest,
    FirstSpawned,
    Strongest
}