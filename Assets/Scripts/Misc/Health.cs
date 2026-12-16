using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public const float MaxResistance = 0.9f;
    public const float MaxDodgeChance = 0.75f;

    [SerializeField] private float _maxHealth;

    private float _baseMaxHealth;
    private float _currentHealth;
    private float _damageResistance;
    private float _dodgeChance;
    private bool _isDead;

    public float CurrentHealth => _currentHealth;

    public float MaxHealth => _maxHealth;

    public float DamageResistance => _damageResistance;

    public float DodgeChance => _dodgeChance;

    public event Action Died;

    public event Action HealthChanged;

    private void Awake()
    {
        _baseMaxHealth = _maxHealth;
        _currentHealth = _maxHealth;
    }

    public void ApplyMaxHealthMultiplier(float multiplier)
    {
        if (multiplier <= 0f)
            multiplier = 1f;

        _maxHealth = _baseMaxHealth * multiplier;
    }

    /// <summary>
    /// Увеличивает максимальный запас здоровья на указанный процент.
    /// Текущее здоровье растёт на ту же величину, чтобы бонус не «ранил» игрока.
    /// </summary>
    public void IncreaseMaxHealth(float percent)
    {
        if (float.IsNaN(percent) || float.IsInfinity(percent))
            return;

        if (percent <= -1f || Mathf.Approximately(percent, 0f))
            return;

        float previousMax = _maxHealth;
        _maxHealth = Mathf.Max(1f, _maxHealth * (1f + percent));
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + (_maxHealth - previousMax));
        HealthChanged?.Invoke();
    }

    public void TakeDamage(float damage)
    {
        if (_isDead)
            return;

        if (_dodgeChance > 0f && UnityEngine.Random.value < _dodgeChance)
            return;

        _currentHealth -= damage * (1f - _damageResistance);
        HealthChanged?.Invoke();

        if (_currentHealth <= 0)
            Die();
    }

    public void AddDamageResistance(float amount)
    {
        _damageResistance = Mathf.Clamp(_damageResistance + amount, 0f, MaxResistance);
    }

    public void AddDodgeChance(float amount)
    {
        _dodgeChance = Mathf.Clamp(_dodgeChance + amount, 0f, MaxDodgeChance);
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
