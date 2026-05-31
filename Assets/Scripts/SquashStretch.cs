using System.Collections;
using UnityEngine;

public class TickSquashStretch2D : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform visual;

    [Header("Loop Pulse")]
    [SerializeField] private Vector2 loopScale = new Vector2(0.975f, 1.025f);
    [SerializeField] private float loopFrequency = 7f;
    [SerializeField] private float enterSpeed = 8f;
    [SerializeField] private float exitSpeed = 10f;
    [SerializeField] private float loopLerpSpeed = 12f;

    [Header("Big Pulse")]
    [SerializeField] private Vector2 bigStretchScale = new Vector2(0.9f, 1.1f);
    [SerializeField] private Vector2 bigReboundScale = new Vector2(1.035f, 0.965f);
    [SerializeField] private float bigStretchTime = 0.07f;
    [SerializeField] private float bigReboundTime = 0.06f;
    [SerializeField] private float bigRecoverTime = 0.1f;

    private Vector3 baseScale;

    private bool loopActive;
    private float loopWeight;
    private float loopTime;

    private bool bigPulseActive;
    private float bigPulseTimer;

    private void Awake()
    {
        if (visual == null)
            visual = transform;

        baseScale = visual.localScale;
    }

    private void OnEnable()
    {
        baseScale = visual.localScale;
        visual.localScale = baseScale;
    }

    private void Update()
    {
        UpdateLoopWeight();

        if (bigPulseActive)
        {
            UpdateBigPulse();
            return;
        }

        UpdateLoopVisual();
    }

    public void StartLoopingSmallPulse()
    {
        loopActive = true;
    }

    public void StopLoopingAndRecover()
    {
        loopActive = false;
    }

    public void PlayBigPulse()
    {
        bigPulseActive = true;
        bigPulseTimer = 0f;
    }

    private void UpdateLoopWeight()
    {
        float target = loopActive ? 1f : 0f;
        float speed = loopActive ? enterSpeed : exitSpeed;

        loopWeight = Mathf.Lerp(loopWeight, target, Time.deltaTime * speed);

        if (loopWeight > 0.001f)
            loopTime += Time.deltaTime * loopFrequency;
    }

    private void UpdateLoopVisual()
    {
        float sin = Mathf.Sin(loopTime);
        float pulse = (sin * 0.5f + 0.5f) * loopWeight;

        Vector3 targetScale = new Vector3(
            baseScale.x * Mathf.Lerp(1f, loopScale.x, pulse),
            baseScale.y * Mathf.Lerp(1f, loopScale.y, pulse),
            baseScale.z
        );

        visual.localScale = Vector3.Lerp(visual.localScale, targetScale, Time.deltaTime * loopLerpSpeed);
    }

    private void UpdateBigPulse()
    {
        bigPulseTimer += Time.deltaTime;

        float stretchEnd = bigStretchTime;
        float reboundEnd = stretchEnd + bigReboundTime;
        float recoverEnd = reboundEnd + bigRecoverTime;

        Vector3 stretchTarget = Multiply(baseScale, bigStretchScale);
        Vector3 reboundTarget = Multiply(baseScale, bigReboundScale);

        if (bigPulseTimer <= stretchEnd)
        {
            float t = Mathf.Clamp01(bigPulseTimer / bigStretchTime);
            visual.localScale = Vector3.Lerp(baseScale, stretchTarget, t);
            return;
        }

        if (bigPulseTimer <= reboundEnd)
        {
            float t = Mathf.Clamp01((bigPulseTimer - stretchEnd) / bigReboundTime);
            visual.localScale = Vector3.Lerp(stretchTarget, reboundTarget, t);
            return;
        }

        if (bigPulseTimer <= recoverEnd)
        {
            float t = Mathf.Clamp01((bigPulseTimer - reboundEnd) / bigRecoverTime);
            visual.localScale = Vector3.Lerp(reboundTarget, baseScale, t);
            return;
        }

        bigPulseActive = false;
        visual.localScale = baseScale;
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