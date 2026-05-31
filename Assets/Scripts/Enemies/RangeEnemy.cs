using UnityEngine;

public class RangedEnemy : EnemyBase
{
    protected override void OnEnable()
    {
        base.OnEnable();
        GameManager.OnTick2 += HandleRetargetTick;
    }

    protected virtual void OnDisable()
    {
        GameManager.OnTick2 -= HandleRetargetTick;
    }

    private void HandleRetargetTick(int tick)
    {
        if (!gameObject.activeInHierarchy)
            return;

        if ((GetInstanceID() & 1) != (tick & 1))
            return;

        if (HasSideTarget())
        {
            if (!IsCurrentTargetValid() || GetDistanceToTarget() > AttackRange)
            {
                ClearSideTarget();
            }
            return;
        }

        FindTarget();
    }

    protected override void FindTarget()
    {
        if (HasSideTarget())
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            AttackRange,
            Physics2D.AllLayers
        );

        float closestDistance = float.MaxValue;
        Transform bestTarget = null;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
                continue;

            IAggroTarget aggroTarget = hits[i].GetComponentInParent<IAggroTarget>();
            if (aggroTarget == null)
                continue;

            if (!aggroTarget.IsAggroTargetAlive())
                continue;

            if (!aggroTarget.CanBeAggroTargeted())
                continue;

            Transform aggroTransform = aggroTarget.GetAggroTargetTransform();
            if (aggroTransform == null)
                continue;

            float distance = Vector2.Distance(rb.position, aggroTransform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestTarget = aggroTransform;
            }
        }

        if (bestTarget != null)
        {
            SetSideTarget(bestTarget);
        }
    }

    protected override void Move()
    {
        if (currentTarget == null)
            return;

        if (currentTarget == currentPathPoint)
        {
            Vector2 nextPosition = Vector2.MoveTowards(
                rb.position,
                currentTarget.position,
                MoveSpeed * Time.fixedDeltaTime
            );

            rb.MovePosition(nextPosition);
            return;
        }

        float distance = GetDistanceToTarget();
        if (distance <= AttackRange)
            return;

        Vector2 destination = currentTargetCollider != null
            ? currentTargetCollider.ClosestPoint(rb.position)
            : (Vector2)currentTarget.position;

        Vector2 chasePosition = Vector2.MoveTowards(
            rb.position,
            destination,
            MoveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(chasePosition);
    }

    protected override void Attack()
    {
        if (!CanAttack())
            return;

        float distance = GetDistanceToTarget();
        if (distance > AttackRange)
        {
            ClearSideTarget();
            return;
        }

        IDamageable damageable = currentTarget.GetComponentInParent<IDamageable>();
        if (damageable == null)
            damageable = currentTarget.GetComponentInChildren<IDamageable>();

        if (damageable == null || !damageable.IsAlive)
        {
            ClearSideTarget();
            return;
        }
        
        Vector3 start = transform.position;
        Vector3 end = currentTarget.transform.position;
        
        if (EffectService.Instance != null)
        {
            EffectService.Instance.RequestBurst("machine_hit",end, Quaternion.identity,null, 0.08f);
        }

        damageable.TakeDamage(AttackDamage);
        ResetAttackCooldown();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}