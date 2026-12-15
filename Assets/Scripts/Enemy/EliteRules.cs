using UnityEngine;

/// <summary>
/// Характеристики элитных врагов: усиление, резист, взрыв и визуальные отличия.
/// </summary>
public static class EliteRules
{
    public const float HealthMultiplier = 2.2f;
    public const float DamageMultiplier = 1.25f;
    public const float ExperienceMultiplier = 2.5f;
    public const float ShieldDamageResistance = 0.35f;
    public const float ExplosionDamage = 15f;
    public const float ExplosionRadius = 3f;
    public const float ExplosionDelay = 0.45f;
    public const float VisualScaleMultiplier = 1.25f;

    public static readonly Color ShieldedColor = new Color(0.35f, 0.75f, 1f);
    public static readonly Color ExplosiveColor = new Color(1f, 0.45f, 0.15f);

    public static EnemyWaveScale ScaleFor(EnemyWaveScale baseScale, EnemyEliteKind kind)
    {
        if (kind == EnemyEliteKind.None)
            return baseScale;

        return new EnemyWaveScale(
            baseScale.Health * HealthMultiplier,
            baseScale.Damage * DamageMultiplier,
            baseScale.Speed,
            baseScale.AttackSpeed,
            baseScale.Experience * ExperienceMultiplier);
    }

    public static Color GetColor(EnemyEliteKind kind)
    {
        return kind == EnemyEliteKind.Explosive ? ExplosiveColor : ShieldedColor;
    }
}
