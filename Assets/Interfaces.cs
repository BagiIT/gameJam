using UnityEngine;

public interface IDamageable
{
    bool IsAlive { get; }
    void TakeDamage(int amount);
}

public interface IPoolableDeath
{
    void HandleDeath();
}

public interface IAggroTarget
{
    Transform GetAggroTargetTransform();
    bool IsAggroTargetAlive();
    bool CanBeAggroTargeted();
}
