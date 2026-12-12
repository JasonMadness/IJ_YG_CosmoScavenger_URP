using System;

/// <summary>
/// Откладывает сохранение: вызывает переданное действие не чаще одного раза за <paramref name="delay"/>.
/// Не зависит от Unity, время передаётся извне — так класс легко тестировать.
/// </summary>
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

    /// <summary>
    /// Помечает состояние изменённым. Повторные вызовы не отодвигают момент сохранения.
    /// </summary>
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
        if (!_isDirty)
            return;

        _save();
        _isDirty = false;
    }
}
