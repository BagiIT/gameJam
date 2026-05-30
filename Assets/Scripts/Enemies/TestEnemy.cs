using UnityEngine;

public class TestEnemy : EnemyBase
{
    [Header("Side Target Detection")]
    [SerializeField] private LayerMask sideTargetLayer;
    [SerializeField] private float sideTargetDetectionRange = 2f;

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
            return;

        FindTarget();
    }
    
    protected override void FindTarget()
    {
        if (HasSideTarget())
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            sideTargetDetectionRange,
            sideTargetLayer
        );

        float closestDistance = float.MaxValue;
        Transform bestTarget = null;

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
                continue;

            IDamageable damageable = hits[i].GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive)
                continue;

            Transform candidate = hits[i].transform;

            float distance = Vector2.Distance(rb.position, candidate.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestTarget = candidate;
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

        Vector2 destination;

        if (currentTarget == currentPathPoint)
        {
            destination = currentTarget.position;
        }
        else if (currentTargetCollider != null)
        {
            destination = currentTargetCollider.ClosestPoint(rb.position);
        }
        else
        {
            destination = currentTarget.position;
        }

        Vector2 newPosition = Vector2.MoveTowards(
            rb.position,
            destination,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);
    }

    protected override void Attack()
    {
        if (!CanAttack())
            return;

        float distance = GetDistanceToTarget();
        if (distance > attackRange)
            return;

        IDamageable damageable = currentTarget.GetComponentInParent<IDamageable>();
        if (damageable == null || !damageable.IsAlive)
            return;

        damageable.TakeDamage(attackDamage);
        ResetAttackCooldown();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sideTargetDetectionRange);
    }
}