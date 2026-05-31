using UnityEngine;

public class EnemyWabble : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform model;

    [Header("Speed")]
    [SerializeField] private float speedForMaxEffect = 0.2f;
    [SerializeField] private float minSpeedToWobble = 0.0001f;

    [Header("Bob")]
    [SerializeField] private float bobFrequency = 18f;
    [SerializeField] private float bobAmount = 0.35f;

    [Header("Tilt")]
    [SerializeField] private float rotationAmount = 25f;

    [Header("Smoothing")]
    [SerializeField] private float blendSpeed = 25f;
    [SerializeField] private float returnSpeed = 20f;
    
    private Vector3 baseLocalPosition;
    private Quaternion baseLocalRotation;
    private Vector3 lastWorldPosition;

    private float wobbleTime;
    private float currentWeight;

    private void Awake()
    {
        if (model == null)
            model = transform.GetChild(0);

        baseLocalPosition = model.localPosition;
        baseLocalRotation = model.localRotation;
        lastWorldPosition = transform.position;
    }

    private void LateUpdate()
    {
        Vector3 delta = transform.position - lastWorldPosition;
        float speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastWorldPosition = transform.position;

        float targetWeight = speed > minSpeedToWobble
            ? Mathf.Clamp01(speed / speedForMaxEffect)
            : 0f;

        float smooth = targetWeight > 0f ? blendSpeed : returnSpeed;
        currentWeight = Mathf.Lerp(currentWeight, targetWeight, Time.deltaTime * smooth);

        if (currentWeight > 0.001f)
            wobbleTime += Time.deltaTime * bobFrequency * Mathf.Lerp(0.7f, 1.3f, currentWeight);

        float bob = Mathf.Sin(wobbleTime) * bobAmount * currentWeight;
        float tilt = Mathf.Sin(wobbleTime) * rotationAmount * currentWeight;

        Vector3 targetPosition = baseLocalPosition + new Vector3(0f, bob, 0f);
        Quaternion targetRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, tilt);

        model.localPosition = Vector3.Lerp(model.localPosition, targetPosition, Time.deltaTime * blendSpeed);
        model.localRotation = Quaternion.Lerp(model.localRotation, targetRotation, Time.deltaTime * blendSpeed);
    }
}
