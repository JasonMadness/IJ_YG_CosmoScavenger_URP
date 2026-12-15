using System;
using UnityEngine;

/// <summary>
/// Настройки награды за забег. Значения задаются в инспекторе.
/// </summary>
[Serializable]
public sealed class RunRewardSettings
{
    [SerializeField] private int _experiencePerKill = 2;
    [SerializeField] private int _experiencePerElite = 6;
    [SerializeField] private int _experiencePerWave = 10;
    [SerializeField] private int _victoryExperience = 25;

    public int ExperiencePerKill => Mathf.Max(0, _experiencePerKill);

    public int ExperiencePerElite => Mathf.Max(0, _experiencePerElite);

    public int ExperiencePerWave => Mathf.Max(0, _experiencePerWave);

    public int VictoryExperience => Mathf.Max(0, _victoryExperience);
}
