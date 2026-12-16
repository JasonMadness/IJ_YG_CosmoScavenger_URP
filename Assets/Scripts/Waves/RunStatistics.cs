public sealed class RunStatistics
{
    public int Kills { get; private set; }

    public int EliteKills { get; private set; }

    public int CompletedWaves { get; private set; }

    public void RegisterKill()
    {
        Kills++;
    }

    public void RegisterEliteKill()
    {
        EliteKills++;
    }

    public void RegisterCompletedWave()
    {
        CompletedWaves++;
    }
}
