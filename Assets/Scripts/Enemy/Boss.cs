using System;
using UnityEngine;

/// <summary>
/// Стейт-машина боя с боссом: фазы по здоровью, телеграфируемые атаки по площади,
/// рывок к игроку и вызов аддов на половине здоровья.
/// </summary>
public sealed class Boss : MonoBehaviour
{
    private enum State
    {
        Dormant,
        Chase,
        Telegraph,
        DashWindup,
        Dash,
        Summon,
        Recover,
        Dead
    }

    private enum Ability
    {
        Circle,
        Sector,
        Dash
    }

    private Enemy _enemy;
    private Health _health;
    private EnemyMeleeAttack _meleeAttack;
    private EnemyMeleeAnimation _meleeAnimation;

    private Transform _player;
    private Health _playerHealth;
    private BossSettings _settings;
    private Bounds _arenaBounds;
    private Func<EnemyArchetype, Vector3, Enemy> _summonAdd;

    private State _state = State.Dormant;
    private int _phase = 1;
    private float _stateTimer;
    private float _abilityTimer;
    private int _abilityIndex;
    private bool _addsSummoned;
    private bool _summonPending;
    private bool _initialized;
    private GroundTelegraph _telegraph;

    private Vector3 _dashStart;
    private Vector3 _dashEnd;
    private float _dashTimer;
    private bool _dashHit;

    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        _health = GetComponent<Health>();
        _meleeAttack = GetComponent<EnemyMeleeAttack>();
        _meleeAnimation = GetComponent<EnemyMeleeAnimation>();
    }

    public void Initialize(
        Player player,
        BossSettings settings,
        Bounds arenaBounds,
        Func<EnemyArchetype, Vector3, Enemy> summonAdd)
    {
        if (_initialized || player == null || _enemy == null || _health == null)
            return;

        _initialized = true;
        _player = player.transform;
        _playerHealth = player.GetComponent<Health>();
        _settings = settings ?? new BossSettings();
        _arenaBounds = arenaBounds;
        _summonAdd = summonAdd;

        _health.Died += HandleDied;

        float healthPercent = GetHealthPercent();
        _phase = ResolvePhase(healthPercent);
        _abilityTimer = _settings.InitialCooldown;
        _summonPending = healthPercent <= _settings.SummonThreshold;

        EnterChase();
    }

    private void Update()
    {
        if (!_initialized || _state == State.Dead)
            return;

        if (_player == null || _playerHealth == null || _playerHealth.CurrentHealth <= 0f)
        {
            CancelTelegraph();
            SetBaseBehaviourEnabled(false);
            return;
        }

        if (!_enemy.IsSpawned)
            return;

        UpdatePhaseAndSummon();

        switch (_state)
        {
            case State.Chase:
                TickChase();
                break;
            case State.Telegraph:
                TickTelegraph();
                break;
            case State.DashWindup:
                TickDashWindup();
                break;
            case State.Dash:
                TickDash();
                break;
            case State.Summon:
                TickSummon();
                break;
            case State.Recover:
                TickRecover();
                break;
        }
    }

    private void OnDisable()
    {
        CancelTelegraph();

        if (_health != null)
            _health.Died -= HandleDied;

        if (_initialized && _state != State.Dead)
            SetBaseBehaviourEnabled(false);
    }

    private void UpdatePhaseAndSummon()
    {
        float healthPercent = GetHealthPercent();
        int phase = ResolvePhase(healthPercent);

        if (phase > _phase)
        {
            _phase = phase;

            if (_state == State.Chase)
                _abilityTimer = Mathf.Min(_abilityTimer, 0.8f);
            else if (_state == State.Recover)
                _stateTimer = Mathf.Min(_stateTimer, 0.2f);
        }

        if (!_addsSummoned && !_summonPending && healthPercent <= _settings.SummonThreshold)
            _summonPending = true;
    }

    private void TickChase()
    {
        if (_summonPending)
        {
            StartSummon();
            return;
        }

        _abilityTimer -= Time.deltaTime;

        if (_abilityTimer > 0f)
            return;

        StartAbility();
    }

    private void StartAbility()
    {
        switch (ChooseAbility())
        {
            case Ability.Circle:
                StartCircle();
                break;
            case Ability.Sector:
                StartSector();
                break;
            case Ability.Dash:
                StartDash();
                break;
        }
    }

    private Ability ChooseAbility()
    {
        _abilityIndex++;
        float distance = FlatDistanceToPlayer();
        bool playerInSectorRange = distance <= _settings.SectorRadius * 0.9f;

        switch (_phase)
        {
            case 1:
                return Ability.Circle;
            case 2:
                return _abilityIndex % 2 == 0 && playerInSectorRange ? Ability.Sector : Ability.Circle;
            default:
                switch (_abilityIndex % 3)
                {
                    case 0:
                        return Ability.Circle;
                    case 1:
                        return playerInSectorRange ? Ability.Sector : Ability.Circle;
                    default:
                        return Ability.Dash;
                }
        }
    }

    private void StartCircle()
    {
        SetBaseBehaviourEnabled(false);

        Vector3 center = new Vector3(_player.position.x, GetGroundY(), _player.position.z);
        float damage = GetMeleeDamage() * _settings.CircleDamageMultiplier;

        SpawnTelegraph(GroundTelegraph.SpawnCircle(
            center,
            _settings.CircleRadius,
            _settings.CircleDelay,
            damage,
            _playerHealth,
            transform));

        _state = State.Telegraph;
        _stateTimer = _settings.CircleDelay;
        PlayAttackAnimation();
    }

    private void StartSector()
    {
        SetBaseBehaviourEnabled(false);

        Vector3 direction = GetFlatDirectionToPlayer();

        if (direction.sqrMagnitude < 0.0001f)
            direction = GetFlatForward();

        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        Vector3 origin = new Vector3(transform.position.x, GetGroundY(), transform.position.z);
        float damage = GetMeleeDamage() * _settings.SectorDamageMultiplier;

        SpawnTelegraph(GroundTelegraph.SpawnSector(
            origin,
            direction,
            _settings.SectorRadius,
            _settings.SectorHalfAngle,
            _settings.SectorDelay,
            damage,
            _playerHealth,
            transform));

        _state = State.Telegraph;
        _stateTimer = _settings.SectorDelay;
        PlayAttackAnimation();
    }

    private void TickTelegraph()
    {
        _stateTimer -= Time.deltaTime;

        if (_stateTimer > 0f)
            return;

        _telegraph = null;
        EnterRecover();
    }

    private void StartDash()
    {
        SetBaseBehaviourEnabled(false);

        Vector3 direction = GetFlatDirectionToPlayer();

        if (direction.sqrMagnitude < 0.0001f)
            direction = GetFlatForward();

        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        _dashStart = transform.position;
        Vector3 destination = _dashStart + direction * _settings.DashDistance;
        destination = ClampToArenaXZ(destination, _settings.DashArenaInset);
        destination.y = _dashStart.y;
        _dashEnd = destination;

        float dashLength = Vector3.Distance(_dashStart, _dashEnd);

        if (dashLength <= 0.05f)
        {
            EnterRecover();
            return;
        }

        Vector3 origin = new Vector3(_dashStart.x, GetGroundY(), _dashStart.z);
        float halfAngle = Mathf.Atan2(_settings.DashHitRadius, dashLength) * Mathf.Rad2Deg;
        halfAngle = Mathf.Clamp(halfAngle, 4f, 45f);

        SpawnTelegraph(GroundTelegraph.SpawnSector(
            origin,
            direction,
            dashLength,
            halfAngle,
            _settings.DashWindup,
            0f,
            null,
            transform));

        _state = State.DashWindup;
        _stateTimer = _settings.DashWindup;
        PlayAttackAnimation();
    }

    private void TickDashWindup()
    {
        _stateTimer -= Time.deltaTime;

        if (_stateTimer > 0f)
            return;

        CancelTelegraph();
        _state = State.Dash;
        _dashTimer = 0f;
        _dashHit = false;
    }

    private void TickDash()
    {
        _dashTimer += Time.deltaTime;

        float duration = _settings.DashDuration;
        float progress = Mathf.Clamp01(_dashTimer / duration);

        Vector3 previous = transform.position;
        Vector3 next = Vector3.Lerp(_dashStart, _dashEnd, progress);
        next.y = _dashStart.y;
        transform.position = next;

        if (!_dashHit && _playerHealth != null && _playerHealth.CurrentHealth > 0f)
        {
            float distance = DistancePointToSegmentFlat(_player.position, previous, next);

            if (distance <= _settings.DashHitRadius)
            {
                _playerHealth.TakeDamage(GetMeleeDamage() * _settings.DashDamageMultiplier);
                _dashHit = true;
            }
        }

        if (progress >= 1f)
            EnterRecover();
    }

    private void StartSummon()
    {
        _summonPending = false;
        _addsSummoned = true;
        _state = State.Summon;
        _stateTimer = _settings.SummonCastTime;
        SetBaseBehaviourEnabled(false);
        PlayAttackAnimation();
    }

    private void TickSummon()
    {
        _stateTimer -= Time.deltaTime;

        if (_stateTimer > 0f)
            return;

        SpawnAdds();
        EnterRecover();
    }

    private void SpawnAdds()
    {
        if (_summonAdd == null)
            return;

        EnemyArchetype[] archetypes = _settings.SummonArchetypes;

        if (archetypes == null || archetypes.Length == 0)
            return;

        float startAngle = UnityEngine.Random.Range(0f, 360f);

        for (int i = 0; i < archetypes.Length; i++)
        {
            float angle = (startAngle + i * (360f / archetypes.Length)) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * _settings.SummonRadius;
            Vector3 position = ClampToArenaXZ(transform.position + offset, _settings.SummonArenaInset);
            _summonAdd(archetypes[i], position);
        }
    }

    private void EnterRecover()
    {
        _state = State.Recover;
        _stateTimer = _settings.RecoverDuration;
        SetBaseBehaviourEnabled(false);
    }

    private void TickRecover()
    {
        _stateTimer -= Time.deltaTime;

        if (_stateTimer > 0f)
            return;

        if (_summonPending)
        {
            StartSummon();
            return;
        }

        _abilityTimer = GetIntervalForPhase();
        EnterChase();
    }

    private void EnterChase()
    {
        _state = State.Chase;
        SetBaseBehaviourEnabled(true);
    }

    private float GetIntervalForPhase()
    {
        switch (_phase)
        {
            case 1:
                return _settings.Phase1Interval;
            case 2:
                return _settings.Phase2Interval;
            default:
                return _settings.Phase3Interval;
        }
    }

    private int ResolvePhase(float healthPercent)
    {
        if (healthPercent <= _settings.Phase3Threshold)
            return 3;

        if (healthPercent <= _settings.Phase2Threshold)
            return 2;

        return 1;
    }

    private float GetHealthPercent()
    {
        if (_health == null || _health.MaxHealth <= 0f)
            return 0f;

        return Mathf.Clamp01(_health.CurrentHealth / _health.MaxHealth);
    }

    private float GetMeleeDamage()
    {
        return _meleeAttack != null ? Mathf.Max(1f, _meleeAttack.Damage) : 10f;
    }

    private float GetGroundY()
    {
        return transform.position.y - _enemy.GetPivotToFeet();
    }

    private float FlatDistanceToPlayer()
    {
        Vector3 toPlayer = _player.position - transform.position;
        toPlayer.y = 0f;
        return toPlayer.magnitude;
    }

    private Vector3 GetFlatDirectionToPlayer()
    {
        Vector3 toPlayer = _player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.sqrMagnitude < 0.0001f)
            return Vector3.zero;

        return toPlayer.normalized;
    }

    private Vector3 GetFlatForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
            return Vector3.forward;

        return forward.normalized;
    }

    private Vector3 ClampToArenaXZ(Vector3 position, float inset)
    {
        float minX = _arenaBounds.min.x + inset;
        float maxX = _arenaBounds.max.x - inset;
        float minZ = _arenaBounds.min.z + inset;
        float maxZ = _arenaBounds.max.z - inset;

        if (minX > maxX)
        {
            minX = _arenaBounds.center.x;
            maxX = _arenaBounds.center.x;
        }

        if (minZ > maxZ)
        {
            minZ = _arenaBounds.center.z;
            maxZ = _arenaBounds.center.z;
        }

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);

        return position;
    }

    private static float DistancePointToSegmentFlat(Vector3 point, Vector3 segmentStart, Vector3 segmentEnd)
    {
        Vector2 p = new Vector2(point.x, point.z);
        Vector2 a = new Vector2(segmentStart.x, segmentStart.z);
        Vector2 b = new Vector2(segmentEnd.x, segmentEnd.z);
        Vector2 ab = b - a;
        float lengthSquared = ab.sqrMagnitude;

        if (lengthSquared <= 0.000001f)
            return Vector2.Distance(p, a);

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSquared);
        return Vector2.Distance(p, a + ab * t);
    }

    private void SpawnTelegraph(GroundTelegraph telegraph)
    {
        CancelTelegraph();
        _telegraph = telegraph;
    }

    private void CancelTelegraph()
    {
        if (_telegraph == null)
            return;

        Destroy(_telegraph.gameObject);
        _telegraph = null;
    }

    private void PlayAttackAnimation()
    {
        if (_meleeAnimation != null)
            _meleeAnimation.PlayAttack();
    }

    private void SetBaseBehaviourEnabled(bool enabled)
    {
        if (_enemy != null)
            _enemy.SetBaseBehaviourEnabled(enabled);
    }

    private void HandleDied()
    {
        _state = State.Dead;
        CancelTelegraph();
        SetBaseBehaviourEnabled(false);
    }
}
