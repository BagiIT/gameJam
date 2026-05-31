using UnityEngine;

public class TestTurrer : TurretBase
{
    [SerializeField] private ParticleSystem muzzleFlashCore;
    [SerializeField] private ParticleSystem muzzleFlashSparks;
    
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float bulletLineDuration = 0.08f;
    
    protected override void Attack()
    {
        if (currentTarget == null)
            return;

        if (!TryConsumeLoadedAmmo())
            return;

        EnemyBase enemy = currentTarget.GetComponentInParent<EnemyBase>();
        if (enemy == null || !enemy.IsAlive)
            return;
        Vector3 start = muzzlePoint != null ? muzzlePoint.position : (gunPivot != null ? gunPivot.position : transform.position);
        Vector3 end = currentTarget.transform.position;

        
        if (muzzleFlashCore != null)
            muzzleFlashCore.Play();

        if (muzzleFlashSparks != null)
            muzzleFlashSparks.Play();
        
        if (EffectService.Instance != null)
        {
            EffectService.Instance.RequestLine("bullet_line", start, end, null, bulletLineDuration);
            EffectService.Instance.RequestBurst("bullet_hit", end, Quaternion.identity, null, null);
        }
        
        enemy.TakeDamage(damage, this);
        ResetFireCooldown();
    }
}