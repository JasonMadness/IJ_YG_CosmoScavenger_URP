using UnityEngine;

public static class StoryModeSession
{
    public const int FirstLevel = 1;
    public const int TotalLevels = 50;

    public static int SelectedLevel { get; set; } = FirstLevel;

    public static int ClampLevel(int level)
    {
        return Mathf.Clamp(level, FirstLevel, TotalLevels);
    }

    public static bool IsValidLevel(int level)
    {
        return level >= FirstLevel && level <= TotalLevels;
    }
}
