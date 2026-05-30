using UnityEngine;

public class TestTurrer : TurretBase
{
    protected override void Attack()
    {
        if (currentTarget == null)
            return;

        if (!TryConsumeLoadedAmmo())
            return;

        EnemyBase enemy = currentTarget.GetComponentInParent<EnemyBase>();
        if (enemy == null || !enemy.IsAlive)
            return;

        enemy.TakeDamage(damage, this);
        ResetFireCooldown();
    }
}