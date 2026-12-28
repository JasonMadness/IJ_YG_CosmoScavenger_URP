using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public const float MaxResistance = 0.9f;
    public const float MaxDodgeChance = 0.75f;

    private const float MinHealthFactor = -1f;
    private const float MinMaxHealth = 1f;

    [SerializeField] private float _maxHealth;

    private float _baseMaxHealth;
    private float _currentHealth;
    private float _damageResistance;
    private float _dodgeChance;
    private float _healthRegeneration;
    private bool _isDead;

    public float CurrentHealth => _currentHealth;

    public float MaxHealth => _maxHealth;

    public float DamageResistance => _damageResistance;

    public float DodgeChance => _dodgeChance;

    public float HealthRegeneration => _healthRegeneration;

    public event Action Died;

    public event Action HealthChanged;

    public event Action<float> Damaged;

    private void Awake()
    {
        _baseMaxHealth = _maxHealth;
        _currentHealth = _maxHealth;
    }

    private void Update()
    {
        if (_isDead || _healthRegeneration <= 0f)
            return;

        if (_currentHealth >= _maxHealth)
            return;

        Heal(_healthRegeneration * Time.deltaTime);
    }

    public void ApplyMaxHealthMultiplier(float multiplier)
    {
        if (multiplier <= 0f)
            multiplier = 1f;

        _maxHealth = _baseMaxHealth * multiplier;
    }

    public void IncreaseMaxHealth(float percent)
    {
        if (float.IsNaN(percent) || float.IsInfinity(percent))
            return;

        if (percent <= MinHealthFactor || Mathf.Approximately(percent, 0f))
            return;

        float previousMax = _maxHealth;
        _maxHealth = Mathf.Max(MinMaxHealth, _maxHealth * (1f + percent));
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + (_maxHealth - previousMax));
        HealthChanged?.Invoke();
    }

    public void TakeDamage(float damage)
    {
        if (_isDead)
            return;

        if (_dodgeChance > 0f && UnityEngine.Random.value < _dodgeChance)
            return;

        float appliedDamage = damage * (1f - _damageResistance);
        _currentHealth -= appliedDamage;
        HealthChanged?.Invoke();
        Damaged?.Invoke(appliedDamage);

        if (_currentHealth <= 0f)
            Die();
    }

    public void AddDamageResistance(float amount)
    {
        _damageResistance = Mathf.Clamp(_damageResistance + amount, 0f, MaxResistance);
    }

    public float Heal(float amount)
    {
        if (_isDead || amount <= 0f)
            return 0f;

        float previousHealth = _currentHealth;
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        float healed = _currentHealth - previousHealth;

        if (healed > 0f)
            HealthChanged?.Invoke();

        return healed;
    }

    public float HealPercent(float percent)
    {
        if (float.IsNaN(percent) || float.IsInfinity(percent) || percent <= 0f)
            return 0f;

        return Heal(_maxHealth * percent);
    }

    public void AddDodgeChance(float amount)
    {
        _dodgeChance = Mathf.Clamp(_dodgeChance + amount, 0f, MaxDodgeChance);
    }

    public void AddHealthRegeneration(float amountPerSecond)
    {
        if (float.IsNaN(amountPerSecond) || float.IsInfinity(amountPerSecond) || amountPerSecond <= 0f)
            return;

        _healthRegeneration += amountPerSecond;
    }

    public void ResetDamageResistance()
    {
        _damageResistance = 0f;
    }

    public void Restore()
    {
        _currentHealth = _maxHealth;
        _isDead = false;
        HealthChanged?.Invoke();
    }

    private void Die()
    {
        _isDead = true;
        Died?.Invoke();
        gameObject.SetActive(false);
    }
}
