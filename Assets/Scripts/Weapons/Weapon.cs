using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    private const float MinShootDelayMultiplier = 0.1f;
    private const float MultiProjectileSpreadStep = 8f;
    private const float CritMultiplier = 2f;

    [SerializeField] private WeaponDefinition _definition;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private ProjectilePool _projectilePool;

    private Transform _target;
    private GameObject _modelInstance;
    private float _nextShootTime;
    private float _damageMultiplier = 1f;
    private float _shootDelayMultiplier = 1f;
    private int _bonusPierce;
    private float _critChance;

    public event Action Changed;

    public WeaponDefinition Definition => _definition;

    public float CurrentShootDelay => (_definition != null ? _definition.ShootDelay : 1f) * _shootDelayMultiplier;

    public float MinShootDelay => (_definition != null ? _definition.ShootDelay : 1f) * MinShootDelayMultiplier;

    public int ProjectileCount => _definition != null ? _definition.ProjectileCount : 1;

    public int Pierce => (_definition != null ? _definition.Pierce : 0) + _bonusPierce;

    public float CritChance => Mathf.Clamp01(_critChance);

    public float CritDamageMultiplier => CritMultiplier;

    private void Awake()
    {
        DisableLegacyModels();
        ApplyDefinitionVisuals();
    }

    public Vector2 GetDamageRange(float extraDamagePercent = 0f)
    {
        if (_definition == null)
            return Vector2.zero;

        float multiplier = _damageMultiplier + extraDamagePercent;
        return new Vector2(_definition.MinDamage, _definition.MaxDamage) * multiplier;
    }

    public void SetTarget(Enemy target)
    {
        _target = target != null ? target.transform : null;
    }

    public void SetDefinition(WeaponDefinition definition)
    {
        if (definition == null || definition == _definition)
            return;

        _definition = definition;
        ApplyDefinitionVisuals();
        _nextShootTime = 0f;
        Changed?.Invoke();
    }

    public void IncreaseDamage(float percent)
    {
        _damageMultiplier += percent;
        Changed?.Invoke();
    }

    public void IncreaseAttackSpeed(float percent)
    {
        _shootDelayMultiplier = Mathf.Max(
            _shootDelayMultiplier * (1f - percent),
            MinShootDelayMultiplier);
        Changed?.Invoke();
    }

    public void AddPierce(int count)
    {
        _bonusPierce = Mathf.Max(0, _bonusPierce + Mathf.Max(0, count));
        Changed?.Invoke();
    }

    public void AddCritChance(float amount)
    {
        _critChance = Mathf.Clamp01(_critChance + amount);
        Changed?.Invoke();
    }

    public void Shoot()
    {
        if (_definition == null || _projectilePool == null || _shootPoint == null)
            return;

        if (Time.time < _nextShootTime)
            return;

        if (_target == null)
            return;

        _nextShootTime = Time.time + CurrentShootDelay;

        int projectileCount = ProjectileCount;
        int pierce = Pierce;
        float spread = Mathf.Max(_definition.SpreadAngle, MultiProjectileSpreadStep * (projectileCount - 1));
        Quaternion aimRotation = GetAimRotation();

        for (int i = 0; i < projectileCount; i++)
        {
            float angleOffset;

            if (projectileCount <= 1)
            {
                angleOffset = spread > 0f
                    ? UnityEngine.Random.Range(-spread * 0.5f, spread * 0.5f)
                    : 0f;
            }
            else
            {
                angleOffset = Mathf.Lerp(-spread * 0.5f, spread * 0.5f, i / (float)(projectileCount - 1));
            }

            float damageRoll = UnityEngine.Random.Range(_definition.MinDamage, _definition.MaxDamage);
            float damage = damageRoll * _damageMultiplier;
            float roll01 = Mathf.InverseLerp(_definition.MinDamage, _definition.MaxDamage, damageRoll);

            if (CritChance > 0f && UnityEngine.Random.value < CritChance)
            {
                damage *= CritMultiplier;
                roll01 = 1f;
            }

            Projectile projectile = _projectilePool.Get();
            projectile.transform.position = _shootPoint.position;
            projectile.transform.rotation = aimRotation * Quaternion.Euler(0f, angleOffset, 0f);
            projectile.SetDamage(damage, roll01);
            projectile.SetSpeed(_definition.ProjectileSpeed);
            projectile.SetPierce(pierce);
        }
    }

    private Quaternion GetAimRotation()
    {
        Vector3 toTarget = _target.position - _shootPoint.position;

        if (toTarget.sqrMagnitude < 0.0001f)
            return _shootPoint.rotation;

        return Quaternion.LookRotation(toTarget);
    }

    private void ApplyDefinitionVisuals()
    {
        if (_modelInstance != null)
        {
            _modelInstance.SetActive(false);
            Destroy(_modelInstance);
            _modelInstance = null;
        }

        if (_definition == null)
            return;

        if (_definition.ModelPrefab != null)
        {
            _modelInstance = Instantiate(_definition.ModelPrefab, transform);
            _modelInstance.name = "Model";
            _modelInstance.transform.localPosition = _definition.ModelLocalPosition;
            _modelInstance.transform.localRotation = _definition.ModelLocalRotation;
            _modelInstance.transform.localScale = Vector3.one * _definition.ModelScale;
            SetLayerRecursively(_modelInstance, gameObject.layer);
        }

        if (_shootPoint != null)
            _shootPoint.localPosition = _definition.MuzzleLocalPosition;
    }

    private void DisableLegacyModels()
    {
        foreach (Transform child in transform)
        {
            if (child == _shootPoint || child.name == "ShootPoint")
                continue;

            child.gameObject.SetActive(false);
        }
    }

    private static void SetLayerRecursively(GameObject target, int layer)
    {
        target.layer = layer;

        foreach (Transform child in target.transform)
            SetLayerRecursively(child.gameObject, layer);
    }
}
