using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineEffectPlayer : MonoBehaviour, IEffectPlayable
{
   [Header("References")]
    [SerializeField] private LineRenderer lineRenderer;

    [Header("General")]
    [SerializeField] private bool useWorldSpace = true;
    [SerializeField] private float defaultDuration = 0.1f;

    [Header("Line Shape")]
    [SerializeField] private int segmentCount = 7;
    [SerializeField] private float startWidth = 0.05f;
    [SerializeField] private float endWidth = 0.12f;
    [SerializeField] private bool animateWidthOverLife = true;
    [SerializeField] private AnimationCurve widthOverLife = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    [Header("Noise / Electricity")]
    [SerializeField] private bool useNoise = true;
    [SerializeField] private float noiseAmplitude = 0.18f;
    [SerializeField] private float noiseFrequency = 14f;
    [SerializeField] private float redrawInterval = 0.02f;
    [SerializeField] private bool randomizeEveryRedraw = true;

    [Header("Color")]
    [SerializeField] private Gradient colorOverLife;

    private Coroutine _playRoutine;
    private float _lastRedrawTime;
    private Vector3[] _points;

    private void Reset()
    {
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();
    }

    private void Awake()
    {
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer != null)
        {
            lineRenderer.useWorldSpace = useWorldSpace;
            lineRenderer.enabled = false;
            lineRenderer.positionCount = Mathf.Max(2, segmentCount);
        }

        EnsureGradient();
        EnsurePointBuffer();
    }

    public void PlayBurst(BurstEffectRequest request)
    {
        Debug.LogWarning($"{name} uses LineEffectPlayer but received a burst request.", this);
    }

    public void PlayAttached(AttachedEffectRequest request)
    {
        Debug.LogWarning($"{name} uses LineEffectPlayer but received an attached request.", this);
    }

    public void PlayLine(LineEffectRequest request)
    {
        if (lineRenderer == null)
        {
            Debug.LogError($"{name} is missing a LineRenderer reference.", this);
            return;
        }

        if (_playRoutine != null)
            StopCoroutine(_playRoutine);

        _playRoutine = StartCoroutine(PlayLineRoutine(request));
    }

    private IEnumerator PlayLineRoutine(LineEffectRequest request)
    {
        float duration = request.ReturnDelay ?? defaultDuration;
        if (duration <= 0f)
            duration = defaultDuration;

        int count = Mathf.Max(2, segmentCount);
        EnsurePointBuffer();

        lineRenderer.useWorldSpace = useWorldSpace;
        lineRenderer.enabled = true;
        lineRenderer.positionCount = count;
        lineRenderer.colorGradient = colorOverLife;

        float elapsed = 0f;
        _lastRedrawTime = -999f;

        while (elapsed < duration)
        {
            if (!useNoise || elapsed - _lastRedrawTime >= redrawInterval)
            {
                BuildLinePoints(request.Start, request.End, elapsed);
                lineRenderer.SetPositions(_points);
                _lastRedrawTime = elapsed;
            }

            float lifeT = Mathf.Clamp01(elapsed / duration);
            float widthFactor = animateWidthOverLife ? widthOverLife.Evaluate(lifeT) : 1f;
            lineRenderer.startWidth = startWidth * widthFactor;
            lineRenderer.endWidth = endWidth * widthFactor;

            elapsed += Time.deltaTime;
            yield return null;
        }

        lineRenderer.enabled = false;
        _playRoutine = null;
    }

    private void BuildLinePoints(Vector3 start, Vector3 end, float elapsed)
    {
        int count = Mathf.Max(2, segmentCount);
        if (_points == null || _points.Length != count)
            _points = new Vector3[count];

        Vector3 direction = end - start;
        Vector3 side = GetPerpendicular(direction.normalized);
        float distanceFactor = Mathf.Max(1f, direction.magnitude);

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            Vector3 point = Vector3.Lerp(start, end, t);

            if (i != 0 && i != count - 1 && useNoise)
            {
                float offset = SampleNoise(i, elapsed) * noiseAmplitude * distanceFactor * 0.2f;
                point += side * offset;
            }

            _points[i] = point;
        }
    }

    private float SampleNoise(int index, float elapsed)
    {
        if (randomizeEveryRedraw)
            return Random.Range(-1f, 1f);

        float noise = Mathf.PerlinNoise(index * 0.31f, elapsed * noiseFrequency);
        return (noise - 0.5f) * 2f;
    }

    private Vector3 GetPerpendicular(Vector3 direction)
    {
        if (direction == Vector3.zero)
            return Vector3.right;

        Vector3 cross = Vector3.Cross(direction, Vector3.forward);
        if (cross.sqrMagnitude < 0.0001f)
            cross = Vector3.Cross(direction, Vector3.up);

        return cross.normalized;
    }

    private void EnsurePointBuffer()
    {
        int count = Mathf.Max(2, segmentCount);
        if (_points == null || _points.Length != count)
            _points = new Vector3[count];
    }

    private void EnsureGradient()
    {
        if (colorOverLife != null && colorOverLife.colorKeys.Length > 0)
            return;

        var gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(new Color(0.55f, 0.9f, 1f), 0.45f),
                new GradientColorKey(new Color(0.2f, 0.55f, 1f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.9f, 0.6f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLife = gradient;
    }

    private void OnDisable()
    {
        if (_playRoutine != null)
        {
            StopCoroutine(_playRoutine);
            _playRoutine = null;
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
            lineRenderer.startWidth = startWidth;
            lineRenderer.endWidth = endWidth;
        }
    }
}