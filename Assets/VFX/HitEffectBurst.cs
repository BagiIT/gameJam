using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class HitEffectBurst : MonoBehaviour
{
    [Header("Effect Settings")]
    [SerializeField] private float autoDestroyDelay = 0.5f;

    private ParticleSystem ps;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;

        ps.Play();
        Destroy(gameObject, ps.main.duration + autoDestroyDelay);
    }
}