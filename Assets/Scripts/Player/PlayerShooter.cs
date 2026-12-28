using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    private const float MinAimSqrMagnitude = 0.0001f;
    private const float MinLaserWidth = 0.01f;
    private const float MinLaserFadeDuration = 0.0001f;

    [SerializeField] private Weapon _weapon;
    [SerializeField] private Transform _hand;
    [SerializeField] private EnemyDetector _enemyDetector;
    [SerializeField] private Color _laserColor = new Color(1f, 0.22f, 0.18f, 1f);
    [SerializeField] private float _laserWidth = 0.18f;
    [SerializeField] private float _laserFadeDuration = 0.15f;
    [SerializeField] private float _laserGroundOffset = 0.04f;

    private Enemy _target;
    private bool _hasTarget;
    private Vector3 _aimDirection = Vector3.forward;
    private AimLaser _laser;

    public bool IsAiming { get; private set; }

    public bool HasAutoTarget => _hasTarget && _target != null && _target.IsTargetable;

    public Vector3 AimDirection => _aimDirection;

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

    private void Awake()
    {
        if (_enemyDetector == null)
            Debug.LogError($"[{nameof(PlayerShooter)}] {nameof(_enemyDetector)} не назначен в Inspector.", this);

        _laser = new AimLaser(
            transform,
            "AimLaser",
            _laserColor,
            Mathf.Max(MinLaserWidth, _laserWidth),
            Mathf.Max(MinLaserFadeDuration, _laserFadeDuration),
            _laserGroundOffset);
    }

    private void OnDisable()
    {
        SetAiming(false, true);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            _weapon.RequestReload();

        UpdateAim();
        UpdateLaser();

        if (IsAiming)
        {
            _weapon.SetAiming(true, _aimDirection);
            _weapon.Shoot();
            return;
        }

        _weapon.SetAiming(false, _aimDirection);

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

    public void IncreaseAllMagazineSizes(int amount)
    {
        _weapon.AddGlobalMagazineBonus(amount);
    }

    public Vector2 GetDamageRange(float extraDamagePercent = 0f)
    {
        return _weapon.GetDamageRange(extraDamagePercent);
    }

    private void UpdateAim()
    {
        Mouse mouse = Mouse.current;
        bool aimHeld = mouse != null && mouse.rightButton.isPressed;

        SetAiming(aimHeld, false);

        if (aimHeld == false || mouse == null)
            return;

        if (TryGetAimDirection(mouse.position.ReadValue(), out Vector3 direction))
            _aimDirection = direction;
    }

    private void SetAiming(bool aiming, bool immediateHide)
    {
        IsAiming = aiming;

        if (_laser == null)
            return;

        if (immediateHide)
            _laser.HideImmediate();
        else
            _laser.SetVisible(aiming);
    }

    private void UpdateLaser()
    {
        if (_laser == null)
            return;

        float radius = _enemyDetector != null ? _enemyDetector.Radius : 0f;
        _laser.Update(transform.position, _aimDirection, radius, Time.deltaTime);
    }

    private bool TryGetAimDirection(Vector2 screenPosition, out Vector3 direction)
    {
        direction = _aimDirection;

        Camera camera = Camera.main;

        if (camera == null)
            return false;

        Ray ray = camera.ScreenPointToRay(screenPosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(ray, out float distance) == false)
            return false;

        Vector3 toPoint = ray.GetPoint(distance) - transform.position;
        toPoint.y = 0f;

        if (toPoint.sqrMagnitude < MinAimSqrMagnitude)
            return false;

        direction = toPoint.normalized;
        return true;
    }
}
