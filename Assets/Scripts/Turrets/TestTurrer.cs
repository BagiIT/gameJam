using UnityEngine;

public class TestTurrer : TurretBase
{
    protected override void Attack()
    {
        if(!isActive)
            return;
        
        if (currentTarget == null)
            return;

        if (!TryConsumeLoadedAmmo())
            return;

        Health health = currentTarget.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        ResetFireCooldown();
    }
}