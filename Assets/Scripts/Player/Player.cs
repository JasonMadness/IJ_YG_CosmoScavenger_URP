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

    private void OnEnable()
    {
        _playerMover.MoveDirectionChanged += _playerRotator.OnMoveDirectionChanged;
        _enemyDetector.ClosestEnemyDetected += _playerRotator.OnEnemyDetected;
        _enemyDetector.ClosestEnemyDetected += _playerShooter.OnEnemyDetected;
    }

    private void OnDisable()
    {
        _playerMover.MoveDirectionChanged -= _playerRotator.OnMoveDirectionChanged;
        _enemyDetector.ClosestEnemyDetected -= _playerRotator.OnEnemyDetected;
        _enemyDetector.ClosestEnemyDetected -= _playerShooter.OnEnemyDetected;
    }

    public void GainExperience(int amount)
    {
        _experience.Add(amount);
    }

    public float CurrentShootDelay => _playerShooter.CurrentShootDelay;

    public float MinShootDelay => _playerShooter.MinShootDelay;

    public float MoveSpeed => _playerMover.MoveSpeed;

    public float DamageResistance => _health.DamageResistance;

    public float AttackRadius => _enemyDetector.Radius;

    public float BaseAttackRadius => _enemyDetector.BaseRadius;

    public Vector2 GetDamageRange(float extraDamagePercent = 0f)
    {
        return _playerShooter.GetDamageRange(extraDamagePercent);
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

    public void IncreaseArmor(float amount)
    {
        _health.AddDamageResistance(amount);
    }
}
