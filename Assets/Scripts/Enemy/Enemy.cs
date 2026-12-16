using UnityEngine;

public class Enemy : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] private EnemyMover _enemyMover;
    [SerializeField] private EnemyMeleeAttack _enemyMeleeAttack;
    [SerializeField] private EnemyRangedAttack _enemyRangedAttack;
    [SerializeField] private EnemyMeleeAnimation _enemyMeleeAnimation;
    [SerializeField] private Health _health;
    [SerializeField] private int _experienceReward = 10;

    private int _currentExperienceReward;
    private Player _player;
    private Health _playerHealth;
    private EnemyPool _enemyPool;
    private Collider[] _colliders;
    private Collider[] _playerColliders;
    private Renderer[] _renderers;
    private MaterialPropertyBlock _materialBlock;
    private Vector3 _baseScale;
    private EnemyEliteKind _eliteKind;
    private float _explosionDamage;
    private bool _isSpawned;

    public bool IsTargetable => _isSpawned && _health.CurrentHealth > 0;

    public bool IsSpawned => _isSpawned;

    public bool IsElite => _eliteKind != EnemyEliteKind.None;

    public EnemyEliteKind EliteKind => _eliteKind;

    private void Awake()
    {
        _colliders = GetComponentsInChildren<Collider>(true);
        _renderers = GetComponentsInChildren<Renderer>(true);
        _materialBlock = new MaterialPropertyBlock();
        _baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        _health.Died += HandleDeath;

        if (_enemyMeleeAnimation == null)
            return;

        if (_enemyMeleeAttack != null)
            _enemyMeleeAttack.TargetAttacked += _enemyMeleeAnimation.PlayAttack;

        if (_enemyRangedAttack != null)
            _enemyRangedAttack.TargetAttacked += _enemyMeleeAnimation.PlayAttack;
    }

    private void OnDisable()
    {
        _health.Died -= HandleDeath;

        if (_enemyMeleeAnimation != null)
        {
            if (_enemyMeleeAttack != null)
                _enemyMeleeAttack.TargetAttacked -= _enemyMeleeAnimation.PlayAttack;

            if (_enemyRangedAttack != null)
                _enemyRangedAttack.TargetAttacked -= _enemyMeleeAnimation.PlayAttack;
        }

        _isSpawned = false;
    }

    public void Initialize(Player player, EnemyPool enemyPool)
    {
        Initialize(player, enemyPool, null, null, EnemyEliteKind.None);
    }

    public void Initialize(Player player, EnemyPool enemyPool, EnemyWaveScale scale)
    {
        Initialize(player, enemyPool, scale, null, EnemyEliteKind.None);
    }

    public void Initialize(Player player, EnemyPool enemyPool, EnemyWaveScale scale, EnemyProjectilePool projectilePool)
    {
        Initialize(player, enemyPool, scale, projectilePool, EnemyEliteKind.None);
    }

    public void Initialize(
        Player player,
        EnemyPool enemyPool,
        EnemyWaveScale scale,
        EnemyProjectilePool projectilePool,
        EnemyEliteKind eliteKind)
    {
        _player = player;
        _enemyPool = enemyPool;
        _isSpawned = false;
        _eliteKind = eliteKind;

        EnemyWaveScale effectiveScale = EliteRules.ScaleFor(scale ?? EnemyWaveScale.Neutral, eliteKind);
        _explosionDamage = EliteRules.ExplosionDamage * effectiveScale.Damage;

        _currentExperienceReward = Mathf.Max(1, Mathf.RoundToInt(_experienceReward * effectiveScale.Experience));

        _playerHealth = _player.GetComponent<Health>();

        _health.ResetDamageResistance();
        _health.ApplyMaxHealthMultiplier(effectiveScale.Health);
        _health.Restore();
        _enemyMover.ApplySpeedMultiplier(effectiveScale.Speed);

        if (eliteKind == EnemyEliteKind.Shielded)
            _health.AddDamageResistance(EliteRules.ShieldDamageResistance);

        ApplyEliteVisuals(eliteKind);

        if (_enemyMeleeAttack != null)
        {
            _enemyMeleeAttack.ApplyDamageMultiplier(effectiveScale.Damage);
            _enemyMeleeAttack.ApplyAttackSpeedMultiplier(effectiveScale.AttackSpeed);
            _enemyMeleeAttack.SetTarget(_playerHealth);
        }

        if (_enemyRangedAttack != null)
        {
            _enemyRangedAttack.SetProjectilePool(projectilePool);
            _enemyRangedAttack.ApplyDamageMultiplier(effectiveScale.Damage);
            _enemyRangedAttack.ApplyAttackSpeedMultiplier(effectiveScale.AttackSpeed);
            _enemyRangedAttack.SetTarget(_playerHealth);
        }

        _enemyMover.SetTarget(_player);
        IgnorePlayerCollisions();
    }

    public void Spawn(Vector3 position)
    {
        transform.position = position;

        if (_enemyMover != null)
            _enemyMover.SetGroundY(position.y);

        _isSpawned = true;

        Physics.SyncTransforms();
    }

    public float GetPivotToFeet()
    {
        float feetY = transform.position.y;

        foreach (Collider ownCollider in _colliders)
        {
            if (ownCollider == null)
                continue;

            feetY = Mathf.Min(feetY, ownCollider.bounds.min.y);
        }

        return transform.position.y - feetY;
    }

    public void TakeDamage(float damage)
    {
        _health.TakeDamage(damage);
    }

    /// <summary>
    /// Включает или выключает базовое поведение врага (погоню и атаки).
    /// Используется боссом на время телеграфируемых приёмов и рывка.
    /// </summary>
    public void SetBaseBehaviourEnabled(bool enabled)
    {
        if (_enemyMover != null)
            _enemyMover.enabled = enabled;

        if (_enemyMeleeAttack != null)
            _enemyMeleeAttack.enabled = enabled;

        if (_enemyRangedAttack != null)
            _enemyRangedAttack.enabled = enabled;
    }

    public Vector3 GetDamageNumberPosition()
    {
        float topY = transform.position.y;

        foreach (Collider ownCollider in _colliders)
        {
            if (ownCollider == null)
                continue;

            topY = Mathf.Max(topY, ownCollider.bounds.max.y);
        }

        return new Vector3(transform.position.x, topY + 0.25f, transform.position.z);
    }

    private void ApplyEliteVisuals(EnemyEliteKind eliteKind)
    {
        transform.localScale = eliteKind == EnemyEliteKind.None
            ? _baseScale
            : _baseScale * EliteRules.VisualScaleMultiplier;

        if (_renderers == null)
            return;

        if (eliteKind == EnemyEliteKind.None)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null)
                    _renderers[i].SetPropertyBlock(null);
            }

            return;
        }

        Color color = EliteRules.GetColor(eliteKind);
        _materialBlock.SetColor(BaseColorId, color);
        _materialBlock.SetColor(ColorId, color);

        for (int i = 0; i < _renderers.Length; i++)
        {
            if (_renderers[i] != null)
                _renderers[i].SetPropertyBlock(_materialBlock);
        }
    }

    private void IgnorePlayerCollisions()
    {
        if (_playerColliders == null)
            _playerColliders = _player.GetComponentsInChildren<Collider>(true);

        foreach (Collider ownCollider in _colliders)
        {
            foreach (Collider playerCollider in _playerColliders)
                Physics.IgnoreCollision(ownCollider, playerCollider);
        }
    }

    private void HandleDeath()
    {
        if (_eliteKind == EnemyEliteKind.Explosive && _playerHealth != null)
            SpawnExplosion();

        // Босс спавнится не из пула, поэтому ссылки могут не быть.
        // Падение здесь остановило бы весь список подписчиков Died,
        // и учёт волн не получил бы событие смерти.
        if (_player != null)
            _player.GainExperience(_currentExperienceReward);

        if (_enemyPool != null)
            _enemyPool.Release(this);
        else
            Destroy(gameObject);
    }

    private void SpawnExplosion()
    {
        float feetY = transform.position.y - GetPivotToFeet();
        Vector3 explosionPosition = new Vector3(transform.position.x, feetY, transform.position.z);

        EliteExplosion.Spawn(
            explosionPosition,
            EliteRules.ExplosionRadius,
            _explosionDamage,
            EliteRules.ExplosionDelay,
            _playerHealth);
    }
}
