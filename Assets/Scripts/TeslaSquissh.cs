using System.Collections;
using UnityEngine;

public class ChargeSquashStretch2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform visual;

    [Header("Charge Compression")]
    [SerializeField] private Vector2 minChargeScale = new Vector2(0.82f, 1.08f);
    [SerializeField] private bool affectPositionWhileCharging = true;
    [SerializeField] private Vector2 chargeOffset = new Vector2(0f, -0.04f);
    [SerializeField] private float chargeLerpSpeed = 10f;

    [Header("Release Pulse")]
    [SerializeField] private Vector2 releaseOvershootScale = new Vector2(1.30f, 0.82f);
    [SerializeField] private Vector2 releaseReboundScale = new Vector2(0.94f, 1.06f);
    [SerializeField] private float releaseStretchTime = 0.06f;
    [SerializeField] private float releaseReboundTime = 0.05f;
    [SerializeField] private float releaseRecoverTime = 0.10f;
    [SerializeField] private bool wiggleOnRelease = true;
    [SerializeField] private Vector2 releaseOffset = new Vector2(0f, 0.05f);

    private Vector3 baseScale;
    private Vector3 basePosition;
    private Coroutine pulseRoutine;
    private float targetChargeNormalized;

    private void Awake()
    {
        if (visual == null)
            visual = transform;

        CacheBaseState();
        ApplyChargeImmediate(0f);
    }

    private void OnEnable()
    {
        CacheBaseState();
        ApplyChargeImmediate(targetChargeNormalized);
    }

    private void Update()
    {
        if (pulseRoutine != null || visual == null)
            return;

        Vector3 targetScale = Vector3.Lerp(baseScale, Multiply(baseScale, minChargeScale), targetChargeNormalized);
        Vector3 targetPosition = affectPositionWhileCharging
            ? Vector3.Lerp(basePosition, basePosition + (Vector3)chargeOffset, targetChargeNormalized)
            : basePosition;

        visual.localScale = Vector3.Lerp(visual.localScale, targetScale, chargeLerpSpeed * Time.deltaTime);
        visual.localPosition = Vector3.Lerp(visual.localPosition, targetPosition, chargeLerpSpeed * Time.deltaTime);
    }

    public void SetChargeNormalized(float value)
    {
        targetChargeNormalized = Mathf.Clamp01(value);
    }

    public void PlayReleasePulse()
    {
        if (!gameObject.activeInHierarchy || visual == null)
            return;

        if (pulseRoutine != null)
            StopCoroutine(pulseRoutine);

        pulseRoutine = StartCoroutine(ReleasePulseRoutine());
    }

    private IEnumerator ReleasePulseRoutine()
    {
        Vector3 overshootTarget = Multiply(baseScale, releaseOvershootScale);
        Vector3 reboundTarget = Multiply(baseScale, releaseReboundScale);
        Vector3 liftedPosition = wiggleOnRelease ? basePosition + (Vector3)releaseOffset : basePosition;

        yield return AnimateTo(overshootTarget, liftedPosition, releaseStretchTime);
        yield return AnimateTo(reboundTarget, basePosition, releaseReboundTime);
        yield return AnimateTo(baseScale, basePosition, releaseRecoverTime);

        pulseRoutine = null;
    }

    private void ApplyChargeImmediate(float normalized)
    {
        if (visual == null)
            return;

        Vector3 targetScale = Vector3.Lerp(baseScale, Multiply(baseScale, minChargeScale), normalized);
        Vector3 targetPosition = affectPositionWhileCharging
            ? Vector3.Lerp(basePosition, basePosition + (Vector3)chargeOffset, normalized)
            : basePosition;

        visual.localScale = targetScale;
        visual.localPosition = targetPosition;
    }

    private IEnumerator AnimateTo(Vector3 targetScale, Vector3 targetPosition, float duration)
    {
        Vector3 startScale = visual.localScale;
        Vector3 startPosition = visual.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

            visual.localScale = Vector3.Lerp(startScale, targetScale, t);
            visual.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        visual.localScale = targetScale;
        visual.localPosition = targetPosition;
    }

    private void CacheBaseState()
    {
        if (visual == null)
            return;

        baseScale = visual.localScale;
        basePosition = visual.localPosition;
    }

    private Vector3 Multiply(Vector3 baseValue, Vector2 factor)
    {
        return new Vector3(
            baseValue.x * factor.x,
            baseValue.y * factor.y,
            baseValue.z
        );
    }
}
