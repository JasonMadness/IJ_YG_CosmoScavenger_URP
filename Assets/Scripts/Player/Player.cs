using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerMover _playerMover;
    [SerializeField] private PlayerRotator _playerRotator;
    [SerializeField] private PlayerShooter _playerShooter;
    [SerializeField] private PlayerAnimation _playerAnimation;
    [SerializeField] private EnemyDetector _enemyDetector;
    [SerializeField] private Health _health;
    [SerializeField] private Experience _experience;

    private readonly List<PlayerUpgrade> _takenUpgrades = new();

    public IReadOnlyList<PlayerUpgrade> TakenUpgrades
    {
        get { return _takenUpgrades; }
    }

    public float CurrentShootDelay => _playerShooter.CurrentShootDelay;

    public float MinShootDelay => _playerShooter.MinShootDelay;

    public int MagazineSize => _playerShooter.MagazineSize;

    public int CurrentAmmo => _playerShooter.CurrentAmmo;

    public bool IsReloading => _playerShooter.IsReloading;

    public float ReloadProgress => _playerShooter.ReloadProgress;

    public float CurrentReloadDuration => _playerShooter.CurrentReloadDuration;

    public float MinReloadDuration => _playerShooter.MinReloadDuration;

    public float MoveSpeed => _playerMover.MoveSpeed;

    public float DamageResistance => _health.DamageResistance;

    public float DodgeChance => _health.DodgeChance;

    public float AttackRadius => _enemyDetector.Radius;

    public float BaseAttackRadius => _enemyDetector.BaseRadius;

    public WeaponDefinition CurrentWeapon => _playerShooter.CurrentWeapon;

    public int Pierce => _playerShooter.Pierce;

    public float CritChance => _playerShooter.CritChance;

    public float CritDamageMultiplier => _playerShooter.CritDamageMultiplier;

    public float MaxHealth => _health.MaxHealth;

    public float HealthRegeneration => _health.HealthRegeneration;

    public float Vampirism => _vampirism;

    private float _vampirism;

    private void OnEnable()
    {
        _health.Damaged += HandleDamaged;
        Enemy.AnyDamaged += HandleEnemyDamaged;
        _playerMover.MoveDirectionChanged += _playerRotator.OnMoveDirectionChanged;
        _enemyDetector.ClosestEnemyDetected += _playerRotator.OnEnemyDetected;
        _enemyDetector.ClosestEnemyDetected += _playerShooter.OnEnemyDetected;
    }

    private void OnDisable()
    {
        _health.Damaged -= HandleDamaged;
        Enemy.AnyDamaged -= HandleEnemyDamaged;
        _playerMover.MoveDirectionChanged -= _playerRotator.OnMoveDirectionChanged;
        _enemyDetector.ClosestEnemyDetected -= _playerRotator.OnEnemyDetected;
        _enemyDetector.ClosestEnemyDetected -= _playerShooter.OnEnemyDetected;
    }

    public void ApplyUpgrade(PlayerUpgrade upgrade)
    {
        if (upgrade == null)
            return;

        upgrade.Apply(this);
        _takenUpgrades.Add(upgrade);
    }

    public void GainExperience(int amount)
    {
        _experience.Add(amount);
    }

    public Vector2 GetDamageRange(float extraDamagePercent = 0f)
    {
        return _playerShooter.GetDamageRange(extraDamagePercent);
    }

    public void EquipWeapon(WeaponDefinition definition)
    {
        _playerShooter.EquipWeapon(definition);
    }

    public void SetControlEnabled(bool enabled)
    {
        if (_playerMover != null)
            _playerMover.enabled = enabled;

        if (_playerRotator != null)
            _playerRotator.enabled = enabled;

        if (_playerShooter != null)
            _playerShooter.enabled = enabled;
    }

    public void IncreaseDamage(float percent)
    {
        _playerShooter.IncreaseDamage(percent);
    }

    public void IncreaseMoveSpeed(float percent)
    {
        _playerMover.IncreaseSpeed(percent);
    }

    public void IncreaseAttackSpeed(float percent)
    {
        _playerShooter.IncreaseAttackSpeed(percent);
    }

    public void IncreaseAttackRadius(float percent)
    {
        _enemyDetector.IncreaseRadius(percent);
    }

    public void IncreaseMaxHealth(float percent)
    {
        _health.IncreaseMaxHealth(percent);
    }

    public void IncreaseArmor(float amount)
    {
        _health.AddDamageResistance(amount);
    }

    public void IncreaseDodgeChance(float amount)
    {
        _health.AddDodgeChance(amount);
    }

    public void AddPierce(int count)
    {
        _playerShooter.AddPierce(count);
    }

    public void IncreaseCritChance(float amount)
    {
        _playerShooter.IncreaseCritChance(amount);
    }

    public void IncreaseMagazineSize(int amount)
    {
        _playerShooter.IncreaseMagazineSize(amount);
    }

    public void IncreaseReloadSpeed(float percent)
    {
        _playerShooter.IncreaseReloadSpeed(percent);
    }

    public void IncreaseAllMagazineSizes(int amount)
    {
        _playerShooter.IncreaseAllMagazineSizes(amount);
    }

    public void IncreaseHealthRegeneration(float amountPerSecond)
    {
        _health.AddHealthRegeneration(amountPerSecond);
    }

    public void IncreaseVampirism(float percent)
    {
        if (float.IsNaN(percent) || float.IsInfinity(percent) || percent <= 0f)
            return;

        _vampirism += percent;
    }

    private void HandleDamaged(float damage)
    {
        VfxSpawner.PlayerDamaged(damage);
    }

    private void HandleEnemyDamaged(float damage)
    {
        if (_vampirism <= 0f || damage <= 0f)
            return;

        _health.Heal(damage * _vampirism);
    }
}
