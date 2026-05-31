using UnityEngine;

public class TestTurrer : TurretBase
{
    [SerializeField] private ParticleSystem muzzleFlashCore;
    [SerializeField] private ParticleSystem muzzleFlashSparks;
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
        if (muzzleFlashCore != null)
            muzzleFlashCore.Play();

        if (muzzleFlashSparks != null)
            muzzleFlashSparks.Play();
        ResetFireCooldown();
    }
}