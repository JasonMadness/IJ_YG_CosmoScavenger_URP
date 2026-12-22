using System;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    private const float MinShootDelayMultiplier = 0.1f;
    private const float MinReloadDelayMultiplier = 0.1f;
    private const float MultiProjectileSpreadStep = 8f;
    private const float CritMultiplier = 2f;
    private const float MinAimSqrMagnitude = 0.0001f;
    private const float MinReloadDurationEpsilon = 0.0001f;
    private const float SpreadHalfFactor = 0.5f;
    private const float DefaultShootDelay = 1f;
    private const float DefaultReloadDuration = 2f;
    private const int DefaultProjectileCount = 1;

    [SerializeField] private WeaponDefinition _definition;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private ProjectilePool _projectilePool;

    private readonly Dictionary<WeaponDefinition, int> _bonusMagazineByDefinition = new();

    private Transform _target;
    private GameObject _modelInstance;
    private float _nextShootTime;
    private float _damageMultiplier = 1f;
    private float _shootDelayMultiplier = 1f;
    private float _reloadDelayMultiplier = 1f;
    private int _bonusPierce;
    private float _critChance;
    private int _currentAmmo;
    private bool _isReloading;
    private float _reloadStartTime;

    public event Action Changed;

    public WeaponDefinition Definition => _definition;

    public float CurrentShootDelay => (_definition != null ? _definition.ShootDelay : DefaultShootDelay) * _shootDelayMultiplier;

    public float MinShootDelay => (_definition != null ? _definition.ShootDelay : DefaultShootDelay) * MinShootDelayMultiplier;

    public int ProjectileCount => _definition != null ? _definition.ProjectileCount : DefaultProjectileCount;

    public int Pierce => (_definition != null ? _definition.Pierce : 0) + _bonusPierce;

    public float CritChance => Mathf.Clamp01(_critChance);

    public float CritDamageMultiplier => CritMultiplier;

    public int MagazineSize => _definition != null
        ? _definition.MagazineSize + GetBonusMagazine(_definition)
        : 0;

    public int CurrentAmmo => _currentAmmo;

    public bool IsReloading => _isReloading;

    public bool CanReload => _definition != null && _isReloading == false && _currentAmmo < MagazineSize;

    public void RequestReload()
    {
        BeginReload();
    }

    public float CurrentReloadDuration => (_definition != null ? _definition.ReloadDuration : DefaultReloadDuration) * _reloadDelayMultiplier;

    public float MinReloadDuration => (_definition != null ? _definition.ReloadDuration : DefaultReloadDuration) * MinReloadDelayMultiplier;

    public float ReloadProgress => _isReloading
        ? Mathf.Clamp01((Time.time - _reloadStartTime) / Mathf.Max(MinReloadDurationEpsilon, CurrentReloadDuration))
        : 0f;

    private void Awake()
    {
        DisableLegacyModels();
        ApplyDefinitionVisuals();
        ResetMagazine();
    }

    private void Update()
    {
        if (_isReloading == false)
            return;

        if (Time.time < _reloadStartTime + CurrentReloadDuration)
            return;

        CompleteReload();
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
        ResetMagazine();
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

    public void IncreaseMagazineSize(int amount)
    {
        if (_definition == null || amount <= 0)
            return;

        _bonusMagazineByDefinition.TryGetValue(_definition, out int currentBonus);
        _bonusMagazineByDefinition[_definition] = currentBonus + amount;
        _currentAmmo = Mathf.Min(_currentAmmo + amount, MagazineSize);
        Changed?.Invoke();
    }

    public void IncreaseReloadSpeed(float percent)
    {
        _reloadDelayMultiplier = Mathf.Max(
            _reloadDelayMultiplier * (1f - percent),
            MinReloadDelayMultiplier);
        Changed?.Invoke();
    }

    public void Shoot()
    {
        if (_definition == null || _projectilePool == null || _shootPoint == null)
            return;

        if (_isReloading)
            return;

        if (_target == null)
            return;

        if (_currentAmmo <= 0)
        {
            BeginReload();
            return;
        }

        if (Time.time < _nextShootTime)
            return;

        _nextShootTime = Time.time + CurrentShootDelay;

        int projectileCount = ProjectileCount;
        int pierce = Pierce;
        float spread = Mathf.Max(_definition.SpreadAngle, MultiProjectileSpreadStep * (projectileCount - 1));
        Quaternion aimRotation = GetAimRotation();
        Color vfxColor = _definition.VfxColor;
        float vfxScale = _definition.VfxScale;
        float trailWidth = _definition.TrailWidth;
        float trailLifetime = _definition.TrailLifetime;

        for (int i = 0; i < projectileCount; i++)
        {
            float angleOffset;

            if (projectileCount <= 1)
            {
                angleOffset = spread > 0f
                    ? UnityEngine.Random.Range(-spread * SpreadHalfFactor, spread * SpreadHalfFactor)
                    : 0f;
            }
            else
            {
                angleOffset = Mathf.Lerp(
                    -spread * SpreadHalfFactor,
                    spread * SpreadHalfFactor,
                    i / (float)(projectileCount - 1));
            }

            float damageRoll = UnityEngine.Random.Range(_definition.MinDamage, _definition.MaxDamage);
            float damage = damageRoll * _damageMultiplier;
            float roll01 = Mathf.InverseLerp(_definition.MinDamage, _definition.MaxDamage, damageRoll);
            bool isCritical = CritChance > 0f && UnityEngine.Random.value < CritChance;

            if (isCritical)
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
            projectile.SetCritical(isCritical);
            projectile.SetVisual(vfxColor, vfxScale, trailWidth, trailLifetime);
        }

        VfxSpawner.MuzzleFlash(_shootPoint.position, aimRotation * Vector3.forward, vfxColor, vfxScale);
        _currentAmmo = Mathf.Max(0, _currentAmmo - 1);
        Changed?.Invoke();

        if (_currentAmmo <= 0)
            BeginReload();
    }

    private static void SetLayerRecursively(GameObject target, int layer)
    {
        target.layer = layer;

        foreach (Transform child in target.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private void ResetMagazine()
    {
        _isReloading = false;
        _reloadStartTime = 0f;
        _currentAmmo = MagazineSize;
    }

    private void BeginReload()
    {
        if (_definition == null || _isReloading || _currentAmmo >= MagazineSize)
            return;

        _isReloading = true;
        _reloadStartTime = Time.time;
        Changed?.Invoke();
    }

    private void CompleteReload()
    {
        _isReloading = false;
        _currentAmmo = MagazineSize;
        Changed?.Invoke();
    }

    private int GetBonusMagazine(WeaponDefinition definition)
    {
        return _bonusMagazineByDefinition.TryGetValue(definition, out int bonus) ? bonus : 0;
    }

    private Quaternion GetAimRotation()
    {
        Vector3 toTarget = _target.position - _shootPoint.position;

        if (toTarget.sqrMagnitude < MinAimSqrMagnitude)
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
}
