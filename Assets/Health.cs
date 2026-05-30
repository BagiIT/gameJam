using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 10;

    public int CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0;


    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        ResetHealth();
    }
    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
    }

    public void SetMaxAndReset(int newMaxHealth)
    {
        maxHealth = newMaxHealth;
        CurrentHealth = maxHealth;
    }


    public void TakeDamage(int amount)
    {
        if (!IsAlive)
            return;

        if (amount <= 0)
            return;

        CurrentHealth -= amount;

        if (CurrentHealth < 0)
            CurrentHealth = 0;

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth == 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (!IsAlive)
            return;

        if (amount <= 0)
            return;

        CurrentHealth += amount;

        if (CurrentHealth > maxHealth)
            CurrentHealth = maxHealth;

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        OnDied?.Invoke();
        if (GetComponent<MainBase>())
        {
            gameObject.transform.GetChild(0).gameObject.SetActive(false);
            MainBase.Instance.SetGameOver();
            return;
        }
        IPoolableDeath poolableDeath = GetComponent<IPoolableDeath>();
        if (poolableDeath != null)
        {
            poolableDeath.HandleDeath();
            return;
        }

        Destroy(gameObject);
    }
}
