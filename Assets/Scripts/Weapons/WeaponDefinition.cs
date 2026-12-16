using System;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "Weapons/WeaponDefinition")]
public class WeaponDefinition : ScriptableObject
{
    private const float MinShootDelay = 0.01f;
    private const float MinProjectileSpeed = 0.1f;

    [SerializeField] private string _title = "Оружие";
    [SerializeField] private float _minDamage = 3f;
    [SerializeField] private float _maxDamage = 7f;
    [SerializeField] private float _shootDelay = 1f;
    [SerializeField] private float _projectileSpeed = 10f;
    [SerializeField] private int _projectileCount = 1;
    [SerializeField] private float _spreadAngle;
    [SerializeField] private int _pierce;
    [SerializeField] private int _magazineSize = 8;
    [SerializeField] private float _reloadDuration = 2f;

    [Header("Модель")]
    [SerializeField] private GameObject _modelPrefab;
    [SerializeField] private Vector3 _modelLocalPosition;
    [SerializeField] private Vector3 _modelLocalEuler;
    [SerializeField] private float _modelScale = 1f;
    [SerializeField] private Vector3 _muzzleLocalPosition;

    public string Title => _title;

    public float MinDamage => Mathf.Min(_minDamage, _maxDamage);

    public float MaxDamage => Mathf.Max(_minDamage, _maxDamage);

    public float ShootDelay => Mathf.Max(MinShootDelay, _shootDelay);

    public float ProjectileSpeed => Mathf.Max(MinProjectileSpeed, _projectileSpeed);

    public int ProjectileCount => Mathf.Max(1, _projectileCount);

    public float SpreadAngle => Mathf.Max(0f, _spreadAngle);

    public int Pierce => Mathf.Max(0, _pierce);

    public int MagazineSize => Mathf.Max(1, _magazineSize);

    public float ReloadDuration => Mathf.Max(MinShootDelay, _reloadDuration);

    public GameObject ModelPrefab => _modelPrefab;

    public Vector3 ModelLocalPosition => _modelLocalPosition;

    public Quaternion ModelLocalRotation => Quaternion.Euler(_modelLocalEuler);

    public float ModelScale => _modelScale > 0f ? _modelScale : 1f;

    public Vector3 MuzzleLocalPosition => _muzzleLocalPosition;

    public string GetDescription()
    {
        string damageLine = FormattableString.Invariant(
            $"Урон: {MinDamage:0.#}–{MaxDamage:0.#} · Интервал: {ShootDelay:0.00} с");

        string projectilesLine = FormattableString.Invariant($"Снарядов: {ProjectileCount}");

        if (SpreadAngle > 0f)
            projectilesLine += FormattableString.Invariant($" · Разброс: {SpreadAngle:0}°");

        if (Pierce > 0)
            projectilesLine += $" · Пробитие: {Pierce}";

        string magazineLine = FormattableString.Invariant(
            $"Обойма: {MagazineSize} · Перезарядка: {ReloadDuration:0.00} с");

        return damageLine + "\n" + projectilesLine + "\n" + magazineLine;
    }
}
