using System;
using System.Collections.Generic;
using UnityEngine;

public class Waves : MonoBehaviour
{
    private const int InitialWave = 1;
    private const float DefaultBossSummonHealthScale = 1f;
    private const float EliteKindRollThreshold = 0.5f;

    [Header("Баланс")]
    [SerializeField] private WaveBalance _waveBalance = new();

    [Header("Прогрессия")]
    [SerializeField] private WaveEnemyProgression _progression = new();
    [SerializeField] private StoryLevelScaling _levelScaling = new();

    [Header("Дроп")]
    [SerializeField] private GameObject _medKitPrefab;
    [SerializeField] [Range(0f, 1f)] private float _medKitDropChance = 0.05f;

    [Header("Арена")]
    [SerializeField] private ArenaSettings _arenaSettings = new();

    [Header("Префабы")]
    [SerializeField] private GameObject _bossPrefab;

    [Header("Босс")]
    [SerializeField] private BossSettings _bossSettings = new();

    [Header("Ссылки")]
    [SerializeField] private EnemyFactory _enemyFactory;
    [SerializeField] private Player _player;
    [SerializeField] private Health _playerHealth;

    [Header("UI")]
    [SerializeField] private Sprite _bossBarSprite;
    [SerializeField] private Sprite _bossTitleSprite;
    [SerializeField] private Sprite _bossWarningSprite;

    [SerializeField] private int _currentWave = InitialWave;

    private readonly GameSession _session = new();
    private readonly RunStatistics _stats = new();
    private readonly Queue<EnemyArchetype> _spawnOrder = new();
    private readonly List<EnemyArchetype> _spawnBuffer = new();
    private readonly Queue<EnemyEliteKind> _eliteOrder = new();
    private readonly List<EnemyEliteKind> _eliteBuffer = new();
    private readonly List<Enemy> _dismissBuffer = new();

    private WaveRules _rules;
    private WaveSpawner _spawner;
    private EnemyTracker _tracker;
    private StrayEnemyGuard _guard;
    private ArenaGround _ground;

    private WavePhase _phase;
    private int _level = StoryModeSession.FirstLevel;
    private float _lastSpawnTime;
    private float _pauseStartedAt;
    private float _runStartedAt;
    private float _runFinishedAt;
    private EnemyWaveScale _currentScale;
    private Enemy _boss;
    private BossHealthBarView _bossHealthBar;
    private BossWarningView _bossWarning;
    private float _bossWarningStartedAt;

    public int CurrentLevel => _level;

    public int CurrentWave => _currentWave;

    public WavePhase Phase => _phase;

    public float RunTime => Mathf.Max(0f, (_session.IsFinished ? _runFinishedAt : Time.time) - _runStartedAt);

    public Vector3 BossDeathPosition { get; private set; }

    public float PauseSecondsRemaining
    {
        get
        {
            if (_phase != WavePhase.Pause)
                return 0f;

            return Mathf.Max(0f, _waveBalance.PauseBetweenWaves - (Time.time - _pauseStartedAt));
        }
    }

    public float BossWarningSecondsRemaining
    {
        get
        {
            if (_phase != WavePhase.BossIncoming)
                return 0f;

            return Mathf.Max(0f, _waveBalance.BossWarningDuration - (Time.time - _bossWarningStartedAt));
        }
    }

    public bool IsGameOver => _session.IsFinished;

    public bool IsVictory => _session.IsVictory;

    public IReadOnlyList<Enemy> LivingEnemies => _tracker.Living;

    public int Kills => _stats.Kills;

    public int EliteKills => _stats.EliteKills;

    public int CompletedWaves => _stats.CompletedWaves;

    public float DamageDealt => _stats.DamageDealt;

    public float DamageTaken => _stats.DamageTaken;

    public event Action<bool> Ended;

    private void Awake()
    {
        _rules = new WaveRules(_waveBalance.FirstWaveCount, _waveBalance.GrowthStep);
        ArenaSpawnPoints spawnPoints = new ArenaSpawnPoints(_arenaSettings.Bounds);
        _ground = new ArenaGround(_arenaSettings.Bounds, _arenaSettings.FloorMask, _arenaSettings.GroundRayHeight);
        _spawner = new WaveSpawner(_enemyFactory, _bossPrefab, _player, spawnPoints, _ground);
        _tracker = new EnemyTracker();
        _guard = new StrayEnemyGuard(
            _tracker,
            _arenaSettings.Bounds,
            _arenaSettings.GuardMargin,
            _arenaSettings.DeadTimeoutSeconds,
            _arenaSettings.ApproachEpsilon);

        _tracker.EnemyDied += _guard.Forget;
        _tracker.EnemyDied += HandleEnemyDied;
        _tracker.EnemyDamaged += HandleEnemyDamaged;
        _tracker.AllCleared += HandleAllEnemiesCleared;
        _session.Ended += HandleGameEnded;
        _bossHealthBar = BossHealthBarView.Create(transform, _bossBarSprite, _bossTitleSprite);
        _bossWarning = BossWarningView.Create(transform, _bossWarningSprite, _bossTitleSprite);
    }

    private void OnEnable()
    {
        _session.BindPlayer(_playerHealth);

        if (_playerHealth != null)
        {
            _playerHealth.Damaged -= HandlePlayerDamaged;
            _playerHealth.Damaged += HandlePlayerDamaged;
        }
    }

    private void Start()
    {
        _level = StoryModeSession.ClampLevel(StoryModeSession.SelectedLevel);
        _currentWave = InitialWave;
        PrepareWave(_currentWave);
        _phase = WavePhase.Spawning;
        _lastSpawnTime = Time.time - _waveBalance.SpawnInterval;
        _runStartedAt = Time.time;
    }

    private void Update()
    {
        if (_session.IsFinished)
            return;

        switch (_phase)
        {
            case WavePhase.Spawning:
                TickSpawning();
                break;
            case WavePhase.WaitingForEnemies:
                TickWaitingForEnemies();
                break;
            case WavePhase.Pause:
                TickPause();
                break;
            case WavePhase.BossIncoming:
                TickBossIncoming();
                break;
        }

        _guard.Tick(Time.time);
    }

    private void OnDisable()
    {
        _session.UnbindPlayer();

        if (_playerHealth != null)
            _playerHealth.Damaged -= HandlePlayerDamaged;
    }

    private void OnDestroy()
    {
        if (_playerHealth != null)
            _playerHealth.Damaged -= HandlePlayerDamaged;

        _session.UnbindPlayer();
        _session.Ended -= HandleGameEnded;

        if (_tracker != null)
        {
            _tracker.EnemyDied -= _guard.Forget;
            _tracker.EnemyDied -= HandleEnemyDied;
            _tracker.EnemyDamaged -= HandleEnemyDamaged;
            _tracker.AllCleared -= HandleAllEnemiesCleared;
            _tracker.Clear();
        }

        _boss = null;
        _dismissBuffer.Clear();

        if (_bossHealthBar != null)
            _bossHealthBar.Unbind();

        if (_bossWarning != null)
            _bossWarning.Hide();

        if (_guard != null)
            _guard.Clear();
    }

    private static EnemyEliteKind RollEliteKind()
    {
        return UnityEngine.Random.value < EliteKindRollThreshold
            ? EnemyEliteKind.Shielded
            : EnemyEliteKind.Explosive;
    }

    private void TickSpawning()
    {
        if (_spawnOrder.Count > 0)
        {
            if (Time.time >= _lastSpawnTime + _waveBalance.SpawnInterval)
            {
                EnemyArchetype archetype = _spawnOrder.Dequeue();
                EnemyEliteKind eliteKind = _eliteOrder.Count > 0 ? _eliteOrder.Dequeue() : EnemyEliteKind.None;
                Enemy enemy = _spawner.SpawnRegular(archetype, _currentScale, eliteKind);

                if (enemy == null)
                {
                    _session.Lose();
                    return;
                }

                _tracker.Track(enemy);
                _lastSpawnTime = Time.time;
            }

            return;
        }

        _phase = WavePhase.WaitingForEnemies;
    }

    private void PrepareWave(int wave)
    {
        _currentScale = _levelScaling.Scale(_progression.GetScale(wave), _level);
        int count = _levelScaling.ScaleCount(_rules.CountForWave(wave), _level);
        _progression.GetComposition(wave).BuildSpawnOrder(count, _spawnBuffer);
        _spawnOrder.Clear();

        foreach (EnemyArchetype archetype in _spawnBuffer)
            _spawnOrder.Enqueue(archetype);

        BuildEliteSchedule(wave, _spawnOrder.Count);
    }

    private void BuildEliteSchedule(int wave, int total)
    {
        _eliteOrder.Clear();
        _eliteBuffer.Clear();

        float chance = _levelScaling.ScaleEliteChance(_progression.GetEliteChance(wave), _level);

        if (total <= 0 || chance <= 0f)
        {
            for (int i = 0; i < total; i++)
                _eliteBuffer.Add(EnemyEliteKind.None);
        }
        else
        {
            bool hasElite = false;

            for (int i = 0; i < total; i++)
            {
                if (UnityEngine.Random.value < chance)
                {
                    _eliteBuffer.Add(RollEliteKind());
                    hasElite = true;
                }
                else
                {
                    _eliteBuffer.Add(EnemyEliteKind.None);
                }
            }

            if (hasElite == false)
            {
                int index = UnityEngine.Random.Range(0, total);
                _eliteBuffer[index] = RollEliteKind();
            }
        }

        foreach (EnemyEliteKind kind in _eliteBuffer)
            _eliteOrder.Enqueue(kind);
    }

    private void TickWaitingForEnemies()
    {
        if (_tracker.ActiveCount > 0)
            return;

        _stats.RegisterCompletedWave();

        if (_currentWave >= _progression.FinalWave)
        {
            BeginBossWarning();
            return;
        }

        _phase = WavePhase.Pause;
        _pauseStartedAt = Time.time;
    }

    private void TickPause()
    {
        if (PauseSecondsRemaining > 0f)
            return;

        _currentWave++;
        PrepareWave(_currentWave);
        _phase = WavePhase.Spawning;
    }

    private void BeginBossWarning()
    {
        float duration = _waveBalance.BossWarningDuration;

        if (duration <= 0f || _bossWarning == null)
        {
            SpawnBoss();
            return;
        }

        _phase = WavePhase.BossIncoming;
        _bossWarningStartedAt = Time.time;
        _bossWarning.Show(duration);
    }

    private void TickBossIncoming()
    {
        float remaining = BossWarningSecondsRemaining;

        if (_bossWarning != null)
            _bossWarning.SetSecondsRemaining(remaining);

        if (remaining > 0f)
            return;

        if (_bossWarning != null)
            _bossWarning.Hide();

        SpawnBoss();
    }

    private void SpawnBoss()
    {
        if (_bossWarning != null)
            _bossWarning.Hide();

        _phase = WavePhase.Boss;

        _boss = _spawner.SpawnBoss(_levelScaling.Scale(_progression.GetBossScale(), _level));

        if (_boss == null)
        {
            BossDeathPosition = _player != null ? _player.transform.position : Vector3.zero;
            _session.Win();
            return;
        }

        Enemy boss = _boss;
        _tracker.Track(boss);

        Boss bossBehaviour = boss.GetComponent<Boss>();

        if (bossBehaviour == null)
            bossBehaviour = boss.gameObject.AddComponent<Boss>();

        BossSettings bossSettings = _bossSettings ?? new BossSettings();
        bossBehaviour.Initialize(_player, bossSettings, _arenaSettings.Bounds, SpawnBossSummon);

        if (_bossHealthBar != null)
            _bossHealthBar.Bind(boss.GetComponent<Health>(), bossSettings.Phase2Threshold, bossSettings.Phase3Threshold);
    }

    private Enemy SpawnBossSummon(EnemyArchetype archetype, Vector3 position)
    {
        EnemyWaveScale scale = _currentScale ?? EnemyWaveScale.Neutral;
        float healthScale = _bossSettings != null
            ? _bossSettings.SummonHealthScale
            : DefaultBossSummonHealthScale;

        if (Mathf.Approximately(healthScale, DefaultBossSummonHealthScale) == false)
            scale = new EnemyWaveScale(scale.Health * healthScale, scale.Damage, scale.Speed, scale.AttackSpeed, scale.Experience);

        Enemy enemy = _spawner.SpawnSummon(archetype, scale, position);

        if (enemy != null)
            _tracker.Track(enemy);

        return enemy;
    }

    private void HandleAllEnemiesCleared()
    {
        if (_phase != WavePhase.Boss)
            return;

        _session.Win();
    }

    private void HandleEnemyDamaged(float damage)
    {
        _stats.RegisterDamageDealt(damage);
    }

    private void HandlePlayerDamaged(float damage)
    {
        _stats.RegisterDamageTaken(damage);
    }

    private void HandleEnemyDied(Enemy enemy)
    {
        _stats.RegisterKill();

        if (enemy != null && enemy.IsElite)
            _stats.RegisterEliteKill();

        if (enemy != null && enemy != _boss)
            TryDropMedKit(enemy);

        if (enemy == null || enemy != _boss || _phase != WavePhase.Boss)
            return;

        RecordBossDeathPosition(enemy);
        DismissRemainingSummons();

        if (_bossHealthBar != null)
            _bossHealthBar.Unbind();

        _boss = null;
        _session.Win();
    }

    private void TryDropMedKit(Enemy enemy)
    {
        if (_medKitPrefab == null || _medKitDropChance <= 0f)
            return;

        if (UnityEngine.Random.value >= _medKitDropChance)
            return;

        Vector3 pivot = enemy.transform.position;
        float groundY = _ground != null ? _ground.GetFloorY(pivot) : pivot.y - enemy.GetPivotToFeet();
        Vector3 dropPosition = new Vector3(pivot.x, groundY, pivot.z);
        MedKitPickup.Spawn(_medKitPrefab, dropPosition, _player, _playerHealth);
    }

    private void RecordBossDeathPosition(Enemy boss)
    {
        Vector3 pivot = boss.transform.position;
        float groundY = pivot.y - boss.GetPivotToFeet();
        BossDeathPosition = new Vector3(pivot.x, groundY, pivot.z);
    }

    private void DismissRemainingSummons()
    {
        _dismissBuffer.Clear();

        foreach (Enemy enemy in _tracker.Living)
        {
            if (enemy != null && enemy != _boss)
                _dismissBuffer.Add(enemy);
        }

        _tracker.Clear();
        _guard.Clear();

        for (int i = 0; i < _dismissBuffer.Count; i++)
        {
            Enemy enemy = _dismissBuffer[i];

            if (enemy != null)
                enemy.DismissSilently();
        }

        _dismissBuffer.Clear();
    }

    private void HandleGameEnded(bool victory)
    {
        if (_bossHealthBar != null)
            _bossHealthBar.Unbind();

        if (_bossWarning != null)
            _bossWarning.Hide();

        _runFinishedAt = Time.time;
        _phase = victory ? WavePhase.Victory : WavePhase.GameOver;
        Ended?.Invoke(victory);
    }
}
