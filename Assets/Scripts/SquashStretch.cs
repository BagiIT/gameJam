using System.Collections;
using UnityEngine;

public class TickSquashStretch2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform visual;

    [Header("Small Pulse")]
    [SerializeField] private Vector2 smallStretchScale = new Vector2(0.96f, 1.04f);
    [SerializeField] private Vector2 smallReboundScale = new Vector2(1.02f, 0.98f);
    [SerializeField] private float smallStretchTime = 0.03f;
    [SerializeField] private float smallReboundTime = 0.03f;
    [SerializeField] private float smallRecoverTime = 0.05f;

    [Header("Big Pulse")]
    [SerializeField] private Vector2 bigStretchScale = new Vector2(0.85f, 1.2f);
    [SerializeField] private Vector2 bigReboundScale = new Vector2(1.08f, 0.94f);
    [SerializeField] private float bigStretchTime = 0.05f;
    [SerializeField] private float bigReboundTime = 0.04f;
    [SerializeField] private float bigRecoverTime = 0.08f;

    [Header("Optional Position Wiggle")]
    [SerializeField] private bool wigglePosition = false;
    [SerializeField] private Vector2 smallPositionOffset = new Vector2(0f, 0.01f);
    [SerializeField] private Vector2 bigPositionOffset = new Vector2(0f, 0.03f);

    private Vector3 baseScale;
    private Vector3 basePosition;
    private Coroutine pulseRoutine;

    private void Awake()
    {
        if (visual == null)
            visual = transform;

        baseScale = visual.localScale;
        basePosition = visual.localPosition;
    }

    private void OnEnable()
    {
        baseScale = visual.localScale;
        basePosition = visual.localPosition;
    }

    public void PlaySmallPulse()
    {
        PlayPulse(
            smallStretchScale,
            smallReboundScale,
            smallStretchTime,
            smallReboundTime,
            smallRecoverTime,
            smallPositionOffset
        );
    }

    public void PlayBigPulse()
    {
        PlayPulse(
            bigStretchScale,
            bigReboundScale,
            bigStretchTime,
            bigReboundTime,
            bigRecoverTime,
            bigPositionOffset
        );
    }

    private void PlayPulse(
        Vector2 stretchScale,
        Vector2 reboundScale,
        float stretchTime,
        float reboundTime,
        float recoverTime,
        Vector2 offset
    )
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (pulseRoutine != null)
            StopCoroutine(pulseRoutine);

        pulseRoutine = StartCoroutine(PulseRoutine(
            stretchScale,
            reboundScale,
            stretchTime,
            reboundTime,
            recoverTime,
            offset
        ));
    }

    private IEnumerator PulseRoutine(
        Vector2 stretchScale,
        Vector2 reboundScale,
        float stretchTime,
        float reboundTime,
        float recoverTime,
        Vector2 offset
    )
    {
        Vector3 stretchTarget = Multiply(baseScale, stretchScale);
        Vector3 reboundTarget = Multiply(baseScale, reboundScale);
        Vector3 offsetTarget = wigglePosition ? basePosition + (Vector3)offset : basePosition;

        yield return AnimateTo(stretchTarget, offsetTarget, stretchTime);
        yield return AnimateTo(reboundTarget, basePosition, reboundTime);
        yield return AnimateTo(baseScale, basePosition, recoverTime);

        pulseRoutine = null;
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

    private Vector3 Multiply(Vector3 baseValue, Vector2 factor)
    {
        return new Vector3(
            baseValue.x * factor.x,
            baseValue.y * factor.y,
            baseValue.z
        );
    }
}