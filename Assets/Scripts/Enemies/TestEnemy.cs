using UnityEngine;

public class TestEnemy : EnemyBase
{
    protected override void FindTarget()
    {
        currentTarget = mainTarget;
        currentTargetCollider = mainTarget != null ? mainTarget.GetComponentInChildren<Collider2D>() : null;
    }

    protected override void Move()
    {
        if (currentTarget == null)
            return;

        Vector2 destination;

        if (currentTargetCollider != null)
            destination = currentTargetCollider.ClosestPoint(rb.position);
        else
            destination = currentTarget.position;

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
}