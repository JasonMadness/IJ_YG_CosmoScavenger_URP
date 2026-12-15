using System;

/// <summary>
/// Кривая уровней: накопление опыта и повышение уровня.
/// Не зависит от Unity и переиспользуется разными системами прогресса.
/// </summary>
public sealed class LevelTrack
{
    private readonly int _initialLevel;
    private readonly int _baseRequirement;
    private readonly int _requirementIncrease;

    public LevelTrack(int initialLevel, int baseRequirement, int requirementIncrease)
    {
        _initialLevel = Math.Max(1, initialLevel);
        _baseRequirement = Math.Max(1, baseRequirement);
        _requirementIncrease = Math.Max(0, requirementIncrease);
        Reset();
    }

    public int Level { get; private set; }

    public int CurrentExperience { get; private set; }

    public int RequiredExperience { get; private set; }

    public float Progress => RequiredExperience <= 0
        ? 0f
        : (float)CurrentExperience / RequiredExperience;

    public event Action LevelIncreased;

    public void Add(int amount)
    {
        if (amount <= 0)
            return;

        CurrentExperience = (int)Math.Min(int.MaxValue, (long)CurrentExperience + amount);

        while (CurrentExperience >= RequiredExperience)
        {
            if (RequiredExperience < 1)
                RequiredExperience = 1;

            CurrentExperience -= RequiredExperience;
            Level++;
            RequiredExperience += _requirementIncrease;
            LevelIncreased?.Invoke();
        }
    }

    /// <summary>
    /// Сбрасывает прогресс к базовому состоянию.
    /// </summary>
    public void Reset()
    {
        Level = _initialLevel;
        RequiredExperience = _baseRequirement;
        CurrentExperience = 0;
    }

    /// <summary>
    /// Восстанавливает состояние из сохранения, приводя его к допустимым значениям.
    /// </summary>
    public void Restore(int level, int currentExperience, int requiredExperience)
    {
        Level = Math.Max(1, level);
        RequiredExperience = Math.Max(1, requiredExperience);
        CurrentExperience = Math.Clamp(currentExperience, 0, RequiredExperience - 1);
    }
}
