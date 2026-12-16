using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageUpgrade", menuName = "Progress/Upgrades/Damage")]
public class DamageUpgrade : PlayerUpgrade
{
    private const float AverageFactor = 0.5f;

    [SerializeField] private float _damagePercent = 0.05f;

    public override string GetDescription(Player player)
    {
        Vector2 current = player.GetDamageRange();
        Vector2 next = player.GetDamageRange(_damagePercent);
        float currentAverage = (current.x + current.y) * AverageFactor;
        float nextAverage = (next.x + next.y) * AverageFactor;

        return FormattableString.Invariant(
            $"Средний урон: {currentAverage:0.00} → {nextAverage:0.00}");
    }

    public override void Apply(Player player)
    {
        player.IncreaseDamage(_damagePercent);
    }
}
