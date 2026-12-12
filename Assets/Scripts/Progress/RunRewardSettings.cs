using System;
using UnityEngine;

/// <summary>
/// Настройки награды за забег. Значения задаются в инспекторе.
/// </summary>
[Serializable]
public sealed class RunRewardSettings
{
    [SerializeField] private int _experiencePerKill = 2;
    [SerializeField] private int _experiencePerWave = 10;
    [SerializeField] private int _victoryExperience = 25;
    [SerializeField] private PermanentBonus _victoryBonus = PermanentBonus.Damage;
    [SerializeField] private float _victoryBonusAmount = 0.05f;

    public int ExperiencePerKill => Mathf.Max(0, _experiencePerKill);

    public int ExperiencePerWave => Mathf.Max(0, _experiencePerWave);

    public int VictoryExperience => Mathf.Max(0, _victoryExperience);

    public PermanentBonus VictoryBonus => _victoryBonus;

    public float VictoryBonusAmount => Mathf.Max(0f, _victoryBonusAmount);
}
