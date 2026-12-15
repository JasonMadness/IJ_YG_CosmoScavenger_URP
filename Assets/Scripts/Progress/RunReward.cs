/// <summary>
/// Готовая награда за забег. Считается один раз и передаётся в UI.
/// </summary>
public readonly struct RunReward
{
    public RunReward(
        bool victory,
        int kills,
        int completedWaves,
        int eliteKills,
        int experienceForKills,
        int experienceForElites,
        int experienceForWaves,
        int victoryExperience)
    {
        Victory = victory;
        Kills = kills;
        CompletedWaves = completedWaves;
        EliteKills = eliteKills;
        ExperienceForKills = experienceForKills;
        ExperienceForElites = experienceForElites;
        ExperienceForWaves = experienceForWaves;
        VictoryExperience = victoryExperience;
    }

    public bool Victory { get; }

    public int Kills { get; }

    public int CompletedWaves { get; }

    public int EliteKills { get; }

    public int ExperienceForKills { get; }

    public int ExperienceForElites { get; }

    public int ExperienceForWaves { get; }

    public int VictoryExperience { get; }

    public int TotalExperience => ExperienceForKills + ExperienceForElites + ExperienceForWaves + VictoryExperience;
}
