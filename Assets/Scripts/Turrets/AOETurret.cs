using UnityEngine;

public class AoeTurret : TurretBase
{
    [Header("AOE")]
    [SerializeField] private float aoeRadius = 2.5f;
    [SerializeField] private bool requirePrimaryTarget = true;

    [Header("Visuals")]
    [SerializeField] private ParticleSystem chargeupParticles;
    [SerializeField] private ParticleSystem blastParticles;
    [SerializeField] private Transform blastPoint;

    protected override void Attack()
    {
        if (requirePrimaryTarget && currentTarget == null)
            return;

        if (!TryConsumeLoadedAmmo())
            return;

        Vector3 center = blastPoint != null
            ? blastPoint.position
            : (currentTarget != null ? currentTarget.transform.position : transform.position);

        if (chargeupParticles != null)
            chargeupParticles.Play();

        if (blastParticles != null)
            blastParticles.Play();

        if (EffectService.Instance != null)
        {
            EffectService.Instance.RequestBurst("aoeBlast", center, Quaternion.identity, null, 0.3f);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, aoeRadius, enemyLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null)
                continue;

            EnemyBase enemy = hits[i].GetComponentInParent<EnemyBase>();
            if (enemy == null || !enemy.IsAlive)
                continue;

            enemy.TakeDamage(damage, this);

            if (EffectService.Instance != null)
            {
                Vector3 hitPos = hits[i].ClosestPoint(center);
                EffectService.Instance.RequestBurst("bullet_hit", hitPos, Quaternion.identity, null, 0.2f);
            }
        }

        ResetFireCooldown();
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        Gizmos.color = Color.yellow;
        Vector3 center = blastPoint != null ? blastPoint.position : transform.position;
        Gizmos.DrawWireSphere(center, aoeRadius);
    }
}