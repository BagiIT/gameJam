using UnityEngine;

public class BulletVisualizer : MonoBehaviour
{
    [Header("Visual Prefabs")]
    [SerializeField] private GameObject bulletTrailPrefab;
    [SerializeField] private GameObject hitEffectPrefab;

    [Header("Trail Settings")]
    [SerializeField] private float trailDuration = 0.1f;
    [SerializeField] private float trailWidth = 0.03f;

    public void FireBullet(Vector2 startPosition, Vector2 targetPosition, float damage)
    {
        DrawTrail(startPosition, targetPosition);
        PlayHitEffect(targetPosition);
    }

    private void DrawTrail(Vector2 start, Vector2 end)
    {
        if (bulletTrailPrefab == null)
            return;

        GameObject trailInstance = Instantiate(bulletTrailPrefab, start, Quaternion.identity);
        LineRenderer line = trailInstance.GetComponent<LineRenderer>();

        if (line == null)
            line = trailInstance.GetComponentInChildren<LineRenderer>();

        if (line == null)
        {
            Debug.LogError($"BulletTrailPrefab {bulletTrailPrefab.name} is missing a LineRenderer component.", this);
            Destroy(trailInstance);
            return;
        }

        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.startWidth = trailWidth;
        line.endWidth = trailWidth * 0.5f;

        Destroy(trailInstance, trailDuration);
    }

    private void PlayHitEffect(Vector2 position)
    {
        if (hitEffectPrefab == null)
            return;

        GameObject hitInstance = Instantiate(hitEffectPrefab, position, Quaternion.identity);
        ParticleSystem ps = hitInstance.GetComponent<ParticleSystem>();

        if (ps != null)
        {
            float lifetime = ps.main.duration + ps.main.startLifetime.constantMax;
            Destroy(hitInstance, lifetime);
        }
        else
        {
            Destroy(hitInstance, 0.5f);
        }
    }
}
