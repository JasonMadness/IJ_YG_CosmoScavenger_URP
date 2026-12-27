using System;
using UnityEngine;

public enum BossState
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

public enum BossAbility
{
    Circle,
    Sector,
    Dash
}

public enum BossPhase
{
    First,
    Second,
    Third
}

public sealed class Boss : MonoBehaviour
{
    private const float PhaseChangeCooldownCap = 0.8f;
    private const float PhaseChangeRecoverCap = 0.2f;
    private const float SectorRangeFactor = 0.9f;
    private const int Phase2AbilityCycle = 2;
    private const int Phase3AbilityCycle = 3;
    private const float MinDirectionSqrMagnitude = 0.0001f;
    private const float MinDashLength = 0.05f;
    private const float MinDashHalfAngle = 4f;
    private const float MaxDashHalfAngle = 45f;
    private const float FullCircleDegrees = 360f;
    private const float MinMeleeDamage = 1f;
    private const float FallbackMeleeDamage = 10f;
    private const float MinSegmentLengthSqr = 0.000001f;
    private const float DashChargeInterval = 0.06f;
    private const float BossDeathRadiusFactor = 1.4f;
    private const float FallbackBossDeathRadius = 4f;

    private Enemy _enemy;
    private Health _health;
    private EnemyMeleeAttack _meleeAttack;
    private EnemyMeleeAnimation _meleeAnimation;

    private Transform _player;
    private Health _playerHealth;
    private BossSettings _settings;
    private Bounds _arenaBounds;
    private Func<EnemyArchetype, Vector3, Enemy> _summonAdd;

    private BossState _state = BossState.Dormant;
    private BossPhase _phase = BossPhase.First;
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
    private float _dashFxTimer;
    private bool _dashHit;

    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        _health = GetComponent<Health>();
        _meleeAttack = GetComponent<EnemyMeleeAttack>();
        _meleeAnimation = GetComponent<EnemyMeleeAnimation>();
        RemoveWorldHealthBar();
    }

    private void Update()
    {
        if (_initialized == false || _state == BossState.Dead)
            return;

        if (_player == null || _playerHealth == null || _playerHealth.CurrentHealth <= 0f)
        {
            CancelTelegraph();
            SetBaseBehaviourEnabled(false);
            return;
        }

        if (_enemy.IsSpawned == false)
            return;

        UpdatePhaseAndSummon();

        switch (_state)
        {
            case BossState.Chase:
                TickChase();
                break;
            case BossState.Telegraph:
                TickTelegraph();
                break;
            case BossState.DashWindup:
                TickDashWindup();
                break;
            case BossState.Dash:
                TickDash();
                break;
            case BossState.Summon:
                TickSummon();
                break;
            case BossState.Recover:
                TickRecover();
                break;
        }
    }

    private void OnDisable()
    {
        CancelTelegraph();

        if (_health != null)
            _health.Died -= HandleDied;

        if (_initialized && _state != BossState.Dead)
            SetBaseBehaviourEnabled(false);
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

    private static float DistancePointToSegmentFlat(Vector3 point, Vector3 segmentStart, Vector3 segmentEnd)
    {
        Vector2 p = new Vector2(point.x, point.z);
        Vector2 a = new Vector2(segmentStart.x, segmentStart.z);
        Vector2 b = new Vector2(segmentEnd.x, segmentEnd.z);
        Vector2 ab = b - a;
        float lengthSquared = ab.sqrMagnitude;

        if (lengthSquared <= MinSegmentLengthSqr)
            return Vector2.Distance(p, a);

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSquared);
        return Vector2.Distance(p, a + ab * t);
    }

    private void UpdatePhaseAndSummon()
    {
        float healthPercent = GetHealthPercent();
        BossPhase phase = ResolvePhase(healthPercent);

        if (phase > _phase)
        {
            _phase = phase;
            VfxSpawner.BossPhaseShift(
                transform.position,
                new Vector3(transform.position.x, GetGroundY(), transform.position.z),
                VfxSpawner.PhaseShiftColor);

            if (_state == BossState.Chase)
                _abilityTimer = Mathf.Min(_abilityTimer, PhaseChangeCooldownCap);
            else if (_state == BossState.Recover)
                _stateTimer = Mathf.Min(_stateTimer, PhaseChangeRecoverCap);
        }

        if (_addsSummoned == false && _summonPending == false && healthPercent <= _settings.SummonThreshold)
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
            case BossAbility.Circle:
                StartCircle();
                break;
            case BossAbility.Sector:
                StartSector();
                break;
            case BossAbility.Dash:
                StartDash();
                break;
        }
    }

    private BossAbility ChooseAbility()
    {
        _abilityIndex++;
        float distance = FlatDistanceToPlayer();
        bool playerInSectorRange = distance <= _settings.SectorRadius * SectorRangeFactor;

        switch (_phase)
        {
            case BossPhase.First:
                return BossAbility.Circle;
            case BossPhase.Second:
                return _abilityIndex % Phase2AbilityCycle == 0 && playerInSectorRange
                    ? BossAbility.Sector
                    : BossAbility.Circle;
            default:
                switch (_abilityIndex % Phase3AbilityCycle)
                {
                    case 0:
                        return BossAbility.Circle;
                    case 1:
                        return playerInSectorRange ? BossAbility.Sector : BossAbility.Circle;
                    default:
                        return BossAbility.Dash;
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

        _state = BossState.Telegraph;
        _stateTimer = _settings.CircleDelay;
        PlayAttackAnimation();
    }

    private void StartSector()
    {
        SetBaseBehaviourEnabled(false);

        Vector3 direction = GetFlatDirectionToPlayer();

        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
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

        _state = BossState.Telegraph;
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

        if (direction.sqrMagnitude < MinDirectionSqrMagnitude)
            direction = GetFlatForward();

        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        _dashStart = transform.position;
        Vector3 destination = _dashStart + direction * _settings.DashDistance;
        destination = ClampToArenaXZ(destination, _settings.DashArenaInset);
        destination.y = _dashStart.y;
        _dashEnd = destination;

        float dashLength = Vector3.Distance(_dashStart, _dashEnd);

        if (dashLength <= MinDashLength)
        {
            EnterRecover();
            return;
        }

        Vector3 origin = new Vector3(_dashStart.x, GetGroundY(), _dashStart.z);
        float halfAngle = Mathf.Atan2(_settings.DashHitRadius, dashLength) * Mathf.Rad2Deg;
        halfAngle = Mathf.Clamp(halfAngle, MinDashHalfAngle, MaxDashHalfAngle);

        SpawnTelegraph(GroundTelegraph.SpawnSector(
            origin,
            direction,
            dashLength,
            halfAngle,
            _settings.DashWindup,
            0f,
            null,
            transform));

        _state = BossState.DashWindup;
        _stateTimer = _settings.DashWindup;
        _dashFxTimer = 0f;
        VfxSpawner.DashCharge(origin, VfxSpawner.DangerColor);
        PlayAttackAnimation();
    }

    private void TickDashWindup()
    {
        _stateTimer -= Time.deltaTime;
        _dashFxTimer -= Time.deltaTime;

        if (_stateTimer > 0f)
        {
            if (_dashFxTimer <= 0f)
            {
                _dashFxTimer = DashChargeInterval;
                VfxSpawner.DashCharge(
                    new Vector3(transform.position.x, GetGroundY(), transform.position.z),
                    VfxSpawner.DangerColor);
            }

            return;
        }

        CancelTelegraph();
        _state = BossState.Dash;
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
        VfxSpawner.DashSpray(
            new Vector3(previous.x, GetGroundY(), previous.z),
            next - previous,
            VfxSpawner.DangerColor);

        if (_dashHit == false && _playerHealth != null && _playerHealth.CurrentHealth > 0f)
        {
            float distance = DistancePointToSegmentFlat(_player.position, previous, next);

            if (distance <= _settings.DashHitRadius)
            {
                _playerHealth.TakeDamage(GetMeleeDamage() * _settings.DashDamageMultiplier);
                VfxSpawner.BossDashImpact(_player.position, VfxSpawner.DangerColor);
                _dashHit = true;
            }
        }

        if (progress >= 1f)
        {
            VfxSpawner.DashEnd(new Vector3(next.x, GetGroundY(), next.z), VfxSpawner.DangerColor);
            EnterRecover();
        }
    }

    private void StartSummon()
    {
        _summonPending = false;
        _addsSummoned = true;
        _state = BossState.Summon;
        _stateTimer = _settings.SummonCastTime;
        SetBaseBehaviourEnabled(false);
        VfxSpawner.SummonTelegraph(
            new Vector3(transform.position.x, GetGroundY(), transform.position.z),
            _settings.SummonRadius,
            _settings.SummonCastTime,
            VfxSpawner.SummonColor);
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

        float startAngle = UnityEngine.Random.Range(0f, FullCircleDegrees);
        float groundY = GetGroundY();

        for (int i = 0; i < archetypes.Length; i++)
        {
            float angle = (startAngle + i * (FullCircleDegrees / archetypes.Length)) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * _settings.SummonRadius;
            Vector3 position = ClampToArenaXZ(transform.position + offset, _settings.SummonArenaInset);
            _summonAdd(archetypes[i], position);
            VfxSpawner.SummonSpawn(new Vector3(position.x, groundY, position.z), VfxSpawner.SummonColor);
        }
    }

    private void EnterRecover()
    {
        _state = BossState.Recover;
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
        _state = BossState.Chase;
        SetBaseBehaviourEnabled(true);
    }

    private float GetIntervalForPhase()
    {
        switch (_phase)
        {
            case BossPhase.First:
                return _settings.Phase1Interval;
            case BossPhase.Second:
                return _settings.Phase2Interval;
            default:
                return _settings.Phase3Interval;
        }
    }

    private BossPhase ResolvePhase(float healthPercent)
    {
        if (healthPercent <= _settings.Phase3Threshold)
            return BossPhase.Third;

        if (healthPercent <= _settings.Phase2Threshold)
            return BossPhase.Second;

        return BossPhase.First;
    }

    private float GetHealthPercent()
    {
        if (_health == null || _health.MaxHealth <= 0f)
            return 0f;

        return Mathf.Clamp01(_health.CurrentHealth / _health.MaxHealth);
    }

    private float GetMeleeDamage()
    {
        return _meleeAttack != null ? Mathf.Max(MinMeleeDamage, _meleeAttack.Damage) : FallbackMeleeDamage;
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

        if (toPlayer.sqrMagnitude < MinDirectionSqrMagnitude)
            return Vector3.zero;

        return toPlayer.normalized;
    }

    private Vector3 GetFlatForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < MinDirectionSqrMagnitude)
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

    private void RemoveWorldHealthBar()
    {
        HealthView[] healthViews = GetComponentsInChildren<HealthView>(true);

        for (int i = 0; i < healthViews.Length; i++)
        {
            if (healthViews[i] == null)
                continue;

            healthViews[i].gameObject.SetActive(false);
            Destroy(healthViews[i].gameObject);
        }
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
        _state = BossState.Dead;
        CancelTelegraph();
        SetBaseBehaviourEnabled(false);

        Vector3 pivot = transform.position;
        float radius = _settings != null ? _settings.CircleRadius * BossDeathRadiusFactor : FallbackBossDeathRadius;
        VfxSpawner.BossDeath(pivot, new Vector3(pivot.x, GetGroundY(), pivot.z), radius);
    }
}
