using System;
using UnityEngine;

public abstract class TurretBase : MonoBehaviour, IHoverSelectable, IAggroTarget
{
   [Header("Definition")]
    [SerializeField] public TurretDefinition definition;

    [Header("State")]
    [SerializeField] protected bool isActive = false;
   
    [Header("Runtime Stats")]
    [SerializeField] protected float range;
    [SerializeField] protected int damage;
    [SerializeField] protected float fireCooldown;
    [SerializeField] protected float rotateSpeed;

    [Header("Runtime Ammo")]
    [SerializeField] protected ItemDefinition ammoItem;
    [SerializeField] protected int ammoPerShot;
    [SerializeField] protected int loadedAmmo;
    [SerializeField] protected int maxLoadedAmmo;
    [SerializeField] protected bool autoRefill;
    [SerializeField] protected int refillAmountPerCycle;
    [SerializeField] protected float refillCooldown;
    [SerializeField] protected int turretPriority;

    [Header("Setup")]
    [SerializeField] protected LayerMask enemyLayer;
    [SerializeField] protected Transform gunPivot;

    [Header("Visuals")]
    [SerializeField] protected SpriteRenderer rangeVisual;
    [SerializeField] protected float rangeFadeSpeed = 6f;
    [SerializeField] protected float visibleAlpha = 0.25f;

    protected bool isHovered;
    protected bool isSelected;


    protected EnemyBase currentTarget;
    protected float fireCooldownTimer;
    protected float refillCooldownTimer;

    protected float currentRangeAlpha;
    protected float targetRangeAlpha;

    protected virtual void Awake()
    {
        RefreshRangeVisual();
        SetRangeVisualAlphaImmediate(0f);
    }

    protected virtual void OnEnable()
    {
        fireCooldownTimer = 0f;
        refillCooldownTimer = 0f;
        currentTarget = null;
        isActive = false;
        
        RefreshRangeVisual();
        targetRangeAlpha = (isHovered || isSelected) ? visibleAlpha : 0f;
        SetRangeVisualAlphaImmediate(targetRangeAlpha);
    }

    public virtual void Initialize(TurretDefinition turretDefinition)
    {
        definition = turretDefinition;

        if (definition == null)
            return;

        range = definition.Range;
        damage = definition.Damage;
        fireCooldown = definition.FireCooldown;
        rotateSpeed = definition.RotateSpeed;

        ammoItem = definition.AmmoItem;
        ammoPerShot = definition.AmmoPerShot;
        loadedAmmo = definition.DefaultLoadedAmmo;
        maxLoadedAmmo = definition.MaxLoadedAmmo;
        autoRefill = definition.AutoRefill;
        refillAmountPerCycle = definition.RefillAmountPerCycle;
        refillCooldown = definition.RefillCooldown;
        turretPriority = definition.TurretPriority;

        fireCooldownTimer = 0f;
        refillCooldownTimer = 0f;
        currentTarget = null;
        isActive = true;

        RefreshRangeVisual();

        currentTarget = FindTarget();
    }

#if UNITY_EDITOR
    protected virtual void OnValidate()
    {
        if (definition != null && !Application.isPlaying)
        {
            range = definition.Range;
            damage = definition.Damage;
            fireCooldown = definition.FireCooldown;
            rotateSpeed = definition.RotateSpeed;

            ammoItem = definition.AmmoItem;
            ammoPerShot = definition.AmmoPerShot;
            loadedAmmo = definition.DefaultLoadedAmmo;
            maxLoadedAmmo = definition.MaxLoadedAmmo;
            autoRefill = definition.AutoRefill;
            refillAmountPerCycle = definition.RefillAmountPerCycle;
            refillCooldown = definition.RefillCooldown;
            turretPriority = definition.TurretPriority;
        }

        RefreshRangeVisual();
    }
#endif

    protected virtual void Update()
    {
        UpdateRangeVisualFade();
        if(!isActive)
            return;
        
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

    protected virtual void UpdateRangeVisualFade()
    {
        if (rangeVisual == null)
            return;

        currentRangeAlpha = Mathf.MoveTowards(
            currentRangeAlpha,
            targetRangeAlpha,
            rangeFadeSpeed * Time.deltaTime
        );

        Color color = rangeVisual.color;
        color.a = currentRangeAlpha;
        rangeVisual.color = color;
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
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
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

    protected virtual void RefreshRangeVisual()
    {
        if (rangeVisual == null || rangeVisual.sprite == null)
            return;

        float diameter = range * 2f;
        Vector2 spriteSize = rangeVisual.sprite.bounds.size;

        if (spriteSize.x <= 0f || spriteSize.y <= 0f)
            return;

        float scaleX = diameter / spriteSize.x;
        float scaleY = diameter / spriteSize.y;

        rangeVisual.transform.localScale = new Vector3(scaleX, scaleY, 1f);
    }

    protected virtual void SetRangeVisualAlphaImmediate(float alpha)
    {
        if (rangeVisual == null)
            return;

        currentRangeAlpha = alpha;
        targetRangeAlpha = alpha;

        Color color = rangeVisual.color;
        color.a = alpha;
        rangeVisual.color = color;
    }

    public virtual void SetHovered(bool value)
    {
        isHovered = value;
        RefreshRangeVisual();
        targetRangeAlpha = (isHovered || isSelected) ? visibleAlpha : 0f;
    }

    public virtual void SetSelected(bool value)
    {
        isSelected = value;
        RefreshRangeVisual();
        targetRangeAlpha = (isHovered || isSelected) ? visibleAlpha : 0f;
    }

    public int GetLoadedAmmo() => loadedAmmo;
    public int GetMaxLoadedAmmo() => maxLoadedAmmo;
    public int GetPriority() => turretPriority;
    public TurretDefinition GetDefinition() => definition;

    protected abstract void Attack();

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
    
    public void ForceRetarget()
    {
        if (!isActive)
            return;

        currentTarget = FindTarget();
    }

    public virtual Transform GetAggroTargetTransform()
    {
        return transform;
    }

    public virtual bool IsAggroTargetAlive()
    {
        if (!gameObject.activeInHierarchy)
            return false;

        Health health = GetComponentInParent<Health>();
        if (health == null)
            health = GetComponentInChildren<Health>();

        return health == null || health.IsAlive;
    }

    public virtual bool CanBeAggroTargeted()
    {
        return gameObject.activeInHierarchy && isActive;
    }

    public virtual bool IsBuildingActive()
    {
        return isActive;
    }
}

public enum TurretTargetPriority
{
    Closest,
    FirstSpawned,
    Strongest
}