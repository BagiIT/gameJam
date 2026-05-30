using UnityEngine;

public class TestTurrer : TurretBase
{
    protected override void Attack()
    {
        if (currentTarget == null)
            return;

        Health targetHealth = currentTarget.GetComponent<Health>();
        if (targetHealth == null || !targetHealth.IsAlive)
            return;

        if (!TryConsumeLoadedAmmo())
            return;

        targetHealth.TakeDamage(damage);

        //currentTarget.ApplyAggro(gunPivot != null ? gunPivot : transform);

        ResetFireCooldown();
    }
}