using UnityEngine;

public class TankEnemy : EnemyBase
{
    protected override void FindTarget()
    {
    }

    protected override void Move()
    {
        if (currentTarget == null)
            return;

        Vector2 destination;

        if (currentTargetCollider != null && currentTarget == mainTarget)
        {
            destination = currentTargetCollider.ClosestPoint(rb.position);
        }
        else
        {
            destination = currentTarget.position;
        }

        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            destination,
            MoveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);
    }

    protected override void Attack()
    {
        if (currentTarget != mainTarget)
            return;

        if (!CanAttack())
            return;

        float distance = GetDistanceToTarget();
        if (distance > AttackRange)
            return;

        IDamageable damageable = mainTarget.GetComponentInParent<IDamageable>();
        if (damageable == null)
            damageable = mainTarget.GetComponentInChildren<IDamageable>();

        if (damageable == null || !damageable.IsAlive)
            return;

        damageable.TakeDamage(AttackDamage);
        ResetAttackCooldown();
    }
}