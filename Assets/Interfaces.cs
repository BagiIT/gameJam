public interface IDamageable
{
    bool IsAlive { get; }
    void TakeDamage(int amount);
}

public interface IPoolableDeath
{
    void HandleDeath();
}
