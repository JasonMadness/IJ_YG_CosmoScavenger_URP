public sealed class RunStatistics
{
    public int Kills { get; private set; }

    public int EliteKills { get; private set; }

    public int CompletedWaves { get; private set; }

    public float DamageDealt { get; private set; }

    public float DamageTaken { get; private set; }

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

    public void RegisterDamageDealt(float amount)
    {
        if (amount > 0f)
            DamageDealt += amount;
    }

    public void RegisterDamageTaken(float amount)
    {
        if (amount > 0f)
            DamageTaken += amount;
    }
}
