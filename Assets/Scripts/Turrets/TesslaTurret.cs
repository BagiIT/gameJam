using UnityEngine;

public class TeslaTurret : TurretBase
{
    [Header("Charge")]
    [SerializeField] private float chargeDuration = 1.25f;
    [SerializeField] private bool loseChargeIfNoTarget = false;
    [SerializeField] private float passiveChargeDecayPerSecond = 0.5f;

    [Header("Effects")]
    [SerializeField] private string boltEffectId = "tessla_line";
    [SerializeField] private string hitEffectId = "bullet_hit";
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private ParticleSystem chargeParticles;
    [SerializeField] private ParticleSystem dischargeParticles;
    [SerializeField] private float bulletLineDuration = 0.08f;

    [Header("Charge Visual")]
    [SerializeField] private ChargeSquashStretch2D chargeVisual;

    [Header("Debug")]
    [SerializeField, Range(0f, 1f)] private float chargeNormalized;

    private bool wasFullyCharged;

    protected override void OnEnable()
    {
        base.OnEnable();
        chargeNormalized = 0f;
        wasFullyCharged = false;
    }

    protected override void Update()
    {
        UpdateRangeVisualFade();
        if (!isActive)
            return;

        TickTimers();

        if (currentTarget == null || !IsTargetValid(currentTarget))
            currentTarget = FindTarget();

        if (currentTarget != null)
        {
            RotateGunTowardsTarget();

            if (IsTargetInRange(currentTarget) && loadedAmmo >= ammoPerShot)
                TickCharge();
            else
                TickChargeLoss();
        }
        else
        {
            TickChargeLoss();
        }

        if (autoRefill)
            TryAutoRefill();
    }

    protected override void Attack()
    {
        throw new System.NotImplementedException();
    }

    private void TickCharge()
    {
        if (chargeDuration <= 0.01f)
            chargeDuration = 0.01f;

        float previous = chargeNormalized;
        chargeNormalized += Time.deltaTime / chargeDuration;
        chargeNormalized = Mathf.Clamp01(chargeNormalized);

        if (chargeVisual != null)
            chargeVisual.SetChargeNormalized(chargeNormalized);

        if (chargeParticles != null && !chargeParticles.isPlaying)
            chargeParticles.Play();

        if (!wasFullyCharged && chargeNormalized >= 1f)
        {
            wasFullyCharged = true;
            FireChargedShot();
        }
        else if (previous < 0.999f && chargeNormalized < 1f && chargeVisual != null)
        {
            chargeVisual.SetChargeNormalized(chargeNormalized);
        }
    }

    private void TickChargeLoss()
    {
        if (!loseChargeIfNoTarget && currentTarget == null)
            return;

        if (chargeNormalized <= 0f)
            return;

        chargeNormalized -= passiveChargeDecayPerSecond * Time.deltaTime;
        chargeNormalized = Mathf.Clamp01(chargeNormalized);
        wasFullyCharged = false;

        if (chargeVisual != null)
            chargeVisual.SetChargeNormalized(chargeNormalized);

        if (chargeParticles != null && chargeNormalized <= 0.01f && chargeParticles.isPlaying)
            chargeParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void FireChargedShot()
    {
        if (currentTarget == null)
        {
            ResetChargeAfterShot();
            return;
        }

        if (!TryConsumeLoadedAmmo())
        {
            ResetChargeAfterShot();
            return;
        }

        EnemyBase enemy = currentTarget.GetComponentInParent<EnemyBase>();
        if (enemy == null || !enemy.IsAlive)
        {
            ResetChargeAfterShot();
            return;
        }

        Vector3 start = transform.position;
        Vector3 end = enemy.transform.position;

        if (EffectService.Instance != null)
        {
            EffectService.Instance.RequestLine(boltEffectId, start, end, null, 0.12f);
            EffectService.Instance.RequestBurst(hitEffectId, end, Quaternion.identity, null, 0.25f);
        }

        if (dischargeParticles != null)
            dischargeParticles.Play();

        if (chargeParticles != null && chargeParticles.isPlaying)
            chargeParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        if (chargeVisual != null)
            chargeVisual.PlayReleasePulse();

        enemy.TakeDamage(damage, this);
        ResetFireCooldown();
        ResetChargeAfterShot();
        currentTarget = FindTarget();
    }

    private void ResetChargeAfterShot()
    {
        chargeNormalized = 0f;
        wasFullyCharged = false;

        if (chargeVisual != null)
            chargeVisual.SetChargeNormalized(0f);
    }
}
