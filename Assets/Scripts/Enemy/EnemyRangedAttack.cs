using System;
using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    private const float MinAimSqrMagnitude = 0.0001f;
    private const float AimHeight = 1f;
    private const float MuzzleFlashScale = 0.85f;

    [SerializeField] private float _damage = 4f;
    [SerializeField] private float _attackInterval = 2f;
    [SerializeField] private float _attackRange = 5f;
    [SerializeField] private float _projectileSpeed = 9f;
    [SerializeField] private Transform _shootPoint;

    private float _baseDamage;
    private float _baseAttackInterval;
    private Health _targetHealth;
    private EnemyProjectilePool _projectilePool;
    private float _nextAttackTime;

    public event Action TargetAttacked;

    private void Awake()
    {
        _baseDamage = _damage;
        _baseAttackInterval = _attackInterval;
    }

    private void Update()
    {
        if (_projectilePool == null || _targetHealth == null || _targetHealth.CurrentHealth <= 0f)
            return;

        if (Time.time < _nextAttackTime)
            return;

        if (GetFlatDistance() > _attackRange)
            return;

        if (TryShoot() == false)
            return;

        _nextAttackTime = Time.time + _attackInterval;
        TargetAttacked?.Invoke();
    }

    public void SetTarget(Health targetHealth)
    {
        _targetHealth = targetHealth;
        _nextAttackTime = Time.time + _attackInterval;
    }

    public void SetProjectilePool(EnemyProjectilePool projectilePool)
    {
        _projectilePool = projectilePool;
    }

    public void ApplyDamageMultiplier(float multiplier)
    {
        if (multiplier <= 0f)
            multiplier = 1f;

        _damage = _baseDamage * multiplier;
    }

    public void ApplyAttackSpeedMultiplier(float multiplier)
    {
        if (multiplier <= 0f)
            multiplier = 1f;

        _attackInterval = _baseAttackInterval / multiplier;
    }

    private bool TryShoot()
    {
        Vector3 origin = _shootPoint != null ? _shootPoint.position : transform.position;
        Vector3 aimPoint = _targetHealth.transform.position + Vector3.up * AimHeight;
        Vector3 direction = aimPoint - origin;

        if (direction.sqrMagnitude < MinAimSqrMagnitude)
            return false;

        EnemyProjectile projectile = _projectilePool.Get();

        if (projectile == null)
            return false;

        projectile.Launch(origin, direction.normalized, _damage, _projectileSpeed, _projectilePool);
        VfxSpawner.MuzzleFlash(origin, direction.normalized, VfxSpawner.EnemyProjectileColor, MuzzleFlashScale);
        return true;
    }

    private float GetFlatDistance()
    {
        Vector3 toTarget = _targetHealth.transform.position - transform.position;
        return new Vector2(toTarget.x, toTarget.z).magnitude;
    }
}
