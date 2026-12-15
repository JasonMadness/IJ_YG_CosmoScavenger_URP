using System;

/// <summary>
/// Чистый расчёт награды за забег: без сцены, UI и MetaProgression.
/// </summary>
public static class RunRewardCalculator
{
    public static RunReward Calculate(
        int kills,
        int completedWaves,
        int eliteKills,
        bool victory,
        RunRewardSettings settings)
    {
        if (settings == null)
            return new RunReward(victory, 0, 0, 0, 0, 0, 0, 0);

        int safeKills = Math.Max(0, kills);
        int safeWaves = Math.Max(0, completedWaves);
        int safeEliteKills = Math.Max(0, eliteKills);

        int experienceForKills = safeKills * settings.ExperiencePerKill;
        int experienceForElites = safeEliteKills * settings.ExperiencePerElite;
        int experienceForWaves = safeWaves * settings.ExperiencePerWave;
        int victoryExperience = victory ? settings.VictoryExperience : 0;

        return new RunReward(
            victory,
            safeKills,
            safeWaves,
            safeEliteKills,
            experienceForKills,
            experienceForElites,
            experienceForWaves,
            victoryExperience);
    }
}
