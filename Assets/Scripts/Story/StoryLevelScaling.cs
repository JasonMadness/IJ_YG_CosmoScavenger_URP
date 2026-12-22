using System;
using UnityEngine;

[Serializable]
public sealed class StoryLevelScaling
{
    [Header("Рост за уровень")]
    [SerializeField] private float _healthGrowthPerLevel = 0.15f;
    [SerializeField] private float _damageGrowthPerLevel = 0.07f;
    [SerializeField] private float _speedGrowthPerLevel = 0.005f;
    [SerializeField] private float _attackSpeedGrowthPerLevel = 0.006f;
    [SerializeField] private float _experienceGrowthPerLevel = 0.10f;
    [SerializeField] private float _countGrowthPerLevel = 0.03f;
    [SerializeField] private float _eliteChanceGrowthPerLevel = 0.003f;
    [SerializeField] private float _eliteChanceMax = 0.45f;

    public EnemyWaveScale Scale(EnemyWaveScale baseScale, int level)
    {
        if (baseScale == null)
            return EnemyWaveScale.Neutral;

        int steps = GetLevelSteps(level);
        float healthMultiplier = 1f + _healthGrowthPerLevel * steps;
        float damageMultiplier = 1f + _damageGrowthPerLevel * steps;
        float speedMultiplier = 1f + _speedGrowthPerLevel * steps;
        float attackSpeedMultiplier = 1f + _attackSpeedGrowthPerLevel * steps;
        float experienceMultiplier = 1f + _experienceGrowthPerLevel * steps;

        return new EnemyWaveScale(
            baseScale.Health * healthMultiplier,
            baseScale.Damage * damageMultiplier,
            baseScale.Speed * speedMultiplier,
            baseScale.AttackSpeed * attackSpeedMultiplier,
            baseScale.Experience * experienceMultiplier);
    }

    public int ScaleCount(int baseCount, int level)
    {
        if (baseCount <= 0)
            return 0;

        float multiplier = 1f + _countGrowthPerLevel * GetLevelSteps(level);
        return Mathf.Max(1, Mathf.RoundToInt(baseCount * multiplier));
    }

    public float ScaleEliteChance(float baseChance, int level)
    {
        float chance = baseChance + _eliteChanceGrowthPerLevel * GetLevelSteps(level);
        return Mathf.Clamp(chance, 0f, _eliteChanceMax);
    }

    private static int GetLevelSteps(int level)
    {
        return Mathf.Max(0, level - StoryModeSession.FirstLevel);
    }
}
