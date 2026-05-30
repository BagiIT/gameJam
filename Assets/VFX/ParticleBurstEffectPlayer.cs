using UnityEngine;

public class ParticleBurstEffectPlayer : MonoBehaviour, IEffectPlayable
{
    [SerializeField] private ParticleSystem targetParticleSystem;
    [SerializeField] private bool playChildren = true;

    private void Reset()
    {
        if (targetParticleSystem == null)
            targetParticleSystem = GetComponent<ParticleSystem>();

        if (targetParticleSystem == null)
            targetParticleSystem = GetComponentInChildren<ParticleSystem>(true);
    }

    private void Awake()
    {
        if (targetParticleSystem == null)
            targetParticleSystem = GetComponent<ParticleSystem>();

        if (targetParticleSystem == null)
            targetParticleSystem = GetComponentInChildren<ParticleSystem>(true);
    }

    public void PlayBurst(BurstEffectRequest request)
    {
        transform.position = request.Position;
        transform.rotation = request.Rotation;

        if (targetParticleSystem == null)
        {
            Debug.LogError($"{name} is missing a ParticleSystem reference.", this);
            return;
        }

        targetParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        targetParticleSystem.Play(playChildren);
    }

    public void PlayAttached(AttachedEffectRequest request)
    {
        if (targetParticleSystem == null)
        {
            Debug.LogError($"{name} is missing a ParticleSystem reference.", this);
            return;
        }

        targetParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        targetParticleSystem.Play(playChildren);
    }

    public void PlayLine(LineEffectRequest request)
    {
        Debug.LogWarning($"{name} uses ParticleBurstEffectPlayer but received a line request. Add a dedicated line effect player for this prefab.", this);
    }
}