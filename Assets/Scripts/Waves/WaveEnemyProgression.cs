using UnityEngine;

[System.Serializable]
public sealed class WaveEnemyData
{
    [SerializeField] private float _healthMultiplier = 1f;
    [SerializeField] private float _damageMultiplier = 1f;
    [SerializeField] private float _speedMultiplier = 1f;
    [SerializeField] private float _attackSpeedMultiplier = 1f;
    [SerializeField] private float _experienceMultiplier = 1f;
    [SerializeField] private WaveEnemyComposition _composition = new();

    public WaveEnemyData()
    {
    }

    public WaveEnemyData(float healthMultiplier, float damageMultiplier, float speedMultiplier, float attackSpeedMultiplier, float experienceMultiplier)
        : this(healthMultiplier, damageMultiplier, speedMultiplier, attackSpeedMultiplier, experienceMultiplier, null)
    {
    }

    public WaveEnemyData(
        float healthMultiplier,
        float damageMultiplier,
        float speedMultiplier,
        float attackSpeedMultiplier,
        float experienceMultiplier,
        WaveEnemyComposition composition)
    {
        _healthMultiplier = healthMultiplier;
        _damageMultiplier = damageMultiplier;
        _speedMultiplier = speedMultiplier;
        _attackSpeedMultiplier = attackSpeedMultiplier;
        _experienceMultiplier = experienceMultiplier;

        if (composition != null)
            _composition = composition;
    }

    public float HealthMultiplier => _healthMultiplier;

    public float DamageMultiplier => _damageMultiplier;

    public float SpeedMultiplier => _speedMultiplier;

    public float AttackSpeedMultiplier => _attackSpeedMultiplier;

    public float ExperienceMultiplier => _experienceMultiplier;

    public WaveEnemyComposition Composition
    {
        get
        {
            if (_composition == null)
                _composition = new WaveEnemyComposition();

            return _composition;
        }
    }

    public EnemyWaveScale ToScale()
    {
        return new EnemyWaveScale(
            _healthMultiplier,
            _damageMultiplier,
            _speedMultiplier,
            _attackSpeedMultiplier,
            _experienceMultiplier);
    }
}

[System.Serializable]
public sealed class WaveEnemyProgression
{
    private const int DefaultFinalWave = 5;

    [SerializeField] private WaveEnemyData[] _waves =
    {
        new WaveEnemyData(1.00f, 1.00f, 1.00f, 1.00f, 1.00f, new WaveEnemyComposition(1, 0, 0, 0)),
        new WaveEnemyData(1.05f, 1.03f, 1.02f, 1.02f, 1.05f, new WaveEnemyComposition(3, 1, 0, 0)),
        new WaveEnemyData(1.10f, 1.06f, 1.03f, 1.03f, 1.10f, new WaveEnemyComposition(3, 2, 1, 0)),
        new WaveEnemyData(1.16f, 1.09f, 1.04f, 1.04f, 1.15f, new WaveEnemyComposition(3, 1, 1, 1)),
        new WaveEnemyData(1.22f, 1.12f, 1.05f, 1.05f, 1.20f, new WaveEnemyComposition(2, 2, 1, 2)),
    };

    [SerializeField] private float _bossHealthMultiplier = 5f;
    [SerializeField] private float _bossDamageMultiplier = 2f;
    [SerializeField] private float _bossSpeedMultiplier = 1.1f;
    [SerializeField] private float _bossExperienceMultiplier = 10f;

    [SerializeField] private float[] _eliteChanceByWave = { 0f, 0.10f, 0.12f, 0.15f, 0.18f };

    public int FinalWave => _waves != null && _waves.Length > 0 ? _waves.Length : DefaultFinalWave;

    public EnemyWaveScale GetScale(int wave)
    {
        if (_waves == null || wave < 1 || wave > _waves.Length)
            return EnemyWaveScale.Neutral;

        WaveEnemyData data = _waves[wave - 1];

        return data == null ? EnemyWaveScale.Neutral : data.ToScale();
    }

    public WaveEnemyComposition GetComposition(int wave)
    {
        if (_waves == null || wave < 1 || wave > _waves.Length)
            return WaveEnemyComposition.Default;

        WaveEnemyData data = _waves[wave - 1];

        return data == null ? WaveEnemyComposition.Default : data.Composition;
    }

    public float GetEliteChance(int wave)
    {
        if (_eliteChanceByWave == null || wave < 1 || wave > _eliteChanceByWave.Length)
            return 0f;

        return Mathf.Clamp01(_eliteChanceByWave[wave - 1]);
    }

    public EnemyWaveScale GetBossScale()
    {
        return new EnemyWaveScale(
            _bossHealthMultiplier,
            _bossDamageMultiplier,
            _bossSpeedMultiplier,
            1f,
            _bossExperienceMultiplier);
    }
}
