using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private Weapon _weapon;
    [SerializeField] private Transform _hand;

    private Enemy _target;
    private bool _hasTarget;

    public WeaponDefinition CurrentWeapon => _weapon.Definition;

    public int Pierce => _weapon.Pierce;

    public float CritChance => _weapon.CritChance;

    public float CritDamageMultiplier => _weapon.CritDamageMultiplier;

    public float CurrentShootDelay => _weapon.CurrentShootDelay;

    public float MinShootDelay => _weapon.MinShootDelay;

    public int MagazineSize => _weapon.MagazineSize;

    public int CurrentAmmo => _weapon.CurrentAmmo;

    public bool IsReloading => _weapon.IsReloading;

    public float ReloadProgress => _weapon.ReloadProgress;

    public float CurrentReloadDuration => _weapon.CurrentReloadDuration;

    public float MinReloadDuration => _weapon.MinReloadDuration;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            _weapon.RequestReload();

        if (_target == null)
            return;
        if (_hasTarget == false)
            return;
        if (_target.IsTargetable == false)
            return;

        _weapon.Shoot();
    }

    public void OnEnemyDetected(Enemy enemy)
    {
        _target = enemy;
        _hasTarget = enemy != null;
        _weapon.SetTarget(_target);
    }

    public void EquipWeapon(WeaponDefinition definition)
    {
        _weapon.SetDefinition(definition);
    }

    public void IncreaseDamage(float percent)
    {
        _weapon.IncreaseDamage(percent);
    }

    public void IncreaseAttackSpeed(float percent)
    {
        _weapon.IncreaseAttackSpeed(percent);
    }

    public void AddPierce(int count)
    {
        _weapon.AddPierce(count);
    }

    public void IncreaseCritChance(float amount)
    {
        _weapon.AddCritChance(amount);
    }

    public void IncreaseMagazineSize(int amount)
    {
        _weapon.IncreaseMagazineSize(amount);
    }

    public void IncreaseReloadSpeed(float percent)
    {
        _weapon.IncreaseReloadSpeed(percent);
    }

    public Vector2 GetDamageRange(float extraDamagePercent = 0f)
    {
        return _weapon.GetDamageRange(extraDamagePercent);
    }
}
