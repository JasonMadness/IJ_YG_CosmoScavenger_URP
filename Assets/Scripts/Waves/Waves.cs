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

    [SerializeField] private int _currentWave = InitialWave;

    private readonly GameSession _session = new();
    private readonly RunStatistics _stats = new();
    private readonly Queue<EnemyArchetype> _spawnOrder = new();
    private readonly List<EnemyArchetype> _spawnBuffer = new();
    private readonly Queue<EnemyEliteKind> _eliteOrder = new();
    private readonly List<EnemyEliteKind> _eliteBuffer = new();

    private WaveRules _rules;
    private WaveSpawner _spawner;
    private EnemyTracker _tracker;
    private StrayEnemyGuard _guard;

    private WavePhase _phase;
    private float _lastSpawnTime;
    private float _pauseStartedAt;
    private EnemyWaveScale _currentScale;

    public int CurrentWave => _currentWave;

    public WavePhase Phase => _phase;

    public float PauseSecondsRemaining
    {
        get
        {
            if (_phase != WavePhase.Pause)
                return 0f;

            return Mathf.Max(0f, _waveBalance.PauseBetweenWaves - (Time.time - _pauseStartedAt));
        }
    }

    public bool IsGameOver => _session.IsFinished;

    public bool IsVictory => _session.IsVictory;

    public IReadOnlyList<Enemy> LivingEnemies => _tracker.Living;

    public int Kills => _stats.Kills;

    public int EliteKills => _stats.EliteKills;

    public int CompletedWaves => _stats.CompletedWaves;

    public event Action<bool> Ended;

    private void Awake()
    {
        _rules = new WaveRules(_waveBalance.FirstWaveCount, _waveBalance.GrowthStep);
        ArenaSpawnPoints spawnPoints = new ArenaSpawnPoints(_arenaSettings.Bounds);
        ArenaGround ground = new ArenaGround(_arenaSettings.Bounds, _arenaSettings.FloorMask, _arenaSettings.GroundRayHeight);
        _spawner = new WaveSpawner(_enemyFactory, _bossPrefab, _player, spawnPoints, ground);
        _tracker = new EnemyTracker();
        _guard = new StrayEnemyGuard(
            _tracker,
            _arenaSettings.Bounds,
            _arenaSettings.GuardMargin,
            _arenaSettings.DeadTimeoutSeconds,
            _arenaSettings.ApproachEpsilon);

        _tracker.EnemyDied += _guard.Forget;
        _tracker.EnemyDied += HandleEnemyDied;
        _tracker.AllCleared += HandleAllEnemiesCleared;
        _session.Ended += HandleGameEnded;
    }

    private void OnEnable()
    {
        _session.BindPlayer(_playerHealth);
    }

    private void Start()
    {
        _currentWave = InitialWave;
        PrepareWave(_currentWave);
        _phase = WavePhase.Spawning;
        _lastSpawnTime = Time.time - _waveBalance.SpawnInterval;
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
        }

        _guard.Tick(Time.time);
    }

    private void OnDisable()
    {
        _session.UnbindPlayer();
    }

    private void OnDestroy()
    {
        _session.UnbindPlayer();
        _session.Ended -= HandleGameEnded;

        if (_tracker != null)
        {
            _tracker.EnemyDied -= _guard.Forget;
            _tracker.EnemyDied -= HandleEnemyDied;
            _tracker.AllCleared -= HandleAllEnemiesCleared;
            _tracker.Clear();
        }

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
        _currentScale = _progression.GetScale(wave);
        _progression.GetComposition(wave).BuildSpawnOrder(_rules.CountForWave(wave), _spawnBuffer);
        _spawnOrder.Clear();

        foreach (EnemyArchetype archetype in _spawnBuffer)
            _spawnOrder.Enqueue(archetype);

        BuildEliteSchedule(wave, _spawnOrder.Count);
    }

    private void BuildEliteSchedule(int wave, int total)
    {
        _eliteOrder.Clear();
        _eliteBuffer.Clear();

        float chance = _progression.GetEliteChance(wave);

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
            SpawnBoss();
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

    private void SpawnBoss()
    {
        _phase = WavePhase.Boss;

        Enemy boss = _spawner.SpawnBoss(_progression.GetBossScale());

        if (boss == null)
        {
            _session.Win();
            return;
        }

        _tracker.Track(boss);

        Boss bossBehaviour = boss.GetComponent<Boss>();

        if (bossBehaviour == null)
            bossBehaviour = boss.gameObject.AddComponent<Boss>();

        bossBehaviour.Initialize(_player, _bossSettings, _arenaSettings.Bounds, SpawnBossSummon);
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

    private void HandleEnemyDied(Enemy enemy)
    {
        _stats.RegisterKill();

        if (enemy != null && enemy.IsElite)
            _stats.RegisterEliteKill();
    }

    private void HandleGameEnded(bool victory)
    {
        _phase = victory ? WavePhase.Victory : WavePhase.GameOver;
        Ended?.Invoke(victory);
    }
}
