using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BulletTrailPrefab : MonoBehaviour
{
    [Header("Trail Settings")]
    [SerializeField] private float autoDestroyTime = 0.1f;

    private void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();
        if (line == null)
        {
            Debug.LogError("BulletTrailPrefab is missing a LineRenderer component.", this);
            return;
        }

        line.useWorldSpace = true;
        line.positionCount = 2;
        Destroy(gameObject, autoDestroyTime);
    }
}
