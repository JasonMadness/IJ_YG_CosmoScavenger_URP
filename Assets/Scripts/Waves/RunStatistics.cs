/// <summary>
/// Статистика текущего забега: убийства и фактически пройденные волны.
/// Не зависит от Unity, сбрасывается вместе со сценой.
/// </summary>
public sealed class RunStatistics
{
    public int Kills { get; private set; }

    public int CompletedWaves { get; private set; }

    public void RegisterKill()
    {
        Kills++;
    }

    public void RegisterCompletedWave()
    {
        CompletedWaves++;
    }
}
