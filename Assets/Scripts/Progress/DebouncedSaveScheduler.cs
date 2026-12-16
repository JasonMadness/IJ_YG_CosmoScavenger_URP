using System;

public sealed class DebouncedSaveScheduler
{
    private readonly Action _save;
    private readonly float _delay;

    private bool _isDirty;
    private float _nextSaveTime;

    public DebouncedSaveScheduler(Action save, float delay)
    {
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _delay = Math.Max(0f, delay);
    }

    public bool HasPendingChanges => _isDirty;

    public void MarkDirty(float now)
    {
        if (_isDirty)
            return;

        _isDirty = true;
        _nextSaveTime = now + _delay;
    }

    public void Tick(float now)
    {
        if (_isDirty && now >= _nextSaveTime)
            Flush();
    }

    public void Flush()
    {
        if (_isDirty == false)
            return;

        _save();
        _isDirty = false;
    }
}
