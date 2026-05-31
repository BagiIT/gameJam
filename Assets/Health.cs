using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 10;

    [Header("Damage Flash")]
    [SerializeField] private bool flashOnDamage = true;
    [SerializeField] private SpriteRenderer[] flashRenderers;
    [SerializeField] private Color damageFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float damageFlashDuration = 0.15f;

    public int CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private Color[] _originalColors;
    private Coroutine _flashRoutine;

    private void Awake()
    {
        AutoAssignFlashRenderers();
        CacheOriginalColors();
        ResetHealth();
    }

    private void OnEnable()
    {
        CacheOriginalColors();
        RestoreOriginalColorsImmediate();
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

        if (flashOnDamage)
            PlayDamageFlash();

        if (CurrentHealth == 0)
            Die();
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

    private void PlayDamageFlash()
    {
        if (flashRenderers == null || flashRenderers.Length == 0)
            return;

        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        if (_originalColors == null || _originalColors.Length != flashRenderers.Length)
            CacheOriginalColors();

        for (int i = 0; i < flashRenderers.Length; i++)
        {
            if (flashRenderers[i] == null)
                continue;

            flashRenderers[i].color = damageFlashColor;
        }

        float elapsed = 0f;
        while (elapsed < damageFlashDuration)
        {
            elapsed += Time.deltaTime;
            float t = damageFlashDuration > 0f ? Mathf.Clamp01(elapsed / damageFlashDuration) : 1f;

            for (int i = 0; i < flashRenderers.Length; i++)
            {
                if (flashRenderers[i] == null)
                    continue;

                flashRenderers[i].color = Color.Lerp(damageFlashColor, _originalColors[i], t);
            }

            yield return null;
        }

        RestoreOriginalColorsImmediate();
        _flashRoutine = null;
    }

    private void AutoAssignFlashRenderers()
    {
        if (flashRenderers != null && flashRenderers.Length > 0)
            return;

        flashRenderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    private void CacheOriginalColors()
    {
        if (flashRenderers == null)
            return;

        _originalColors = new Color[flashRenderers.Length];
        for (int i = 0; i < flashRenderers.Length; i++)
        {
            _originalColors[i] = flashRenderers[i] != null ? flashRenderers[i].color : Color.white;
        }
    }

    private void RestoreOriginalColorsImmediate()
    {
        if (flashRenderers == null || _originalColors == null)
            return;

        for (int i = 0; i < flashRenderers.Length; i++)
        {
            if (flashRenderers[i] == null)
                continue;

            flashRenderers[i].color = _originalColors[i];
        }
    }
}
