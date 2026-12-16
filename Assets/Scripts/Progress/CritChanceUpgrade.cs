using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CritChanceUpgrade", menuName = "Progress/Upgrades/CritChance")]
public class CritChanceUpgrade : PlayerUpgrade
{
    private const float PercentMultiplier = 100f;

    [SerializeField] private float _critChanceAmount = 0.1f;

    public override string GetDescription(Player player)
    {
        float current = player.CritChance;
        float next = Mathf.Clamp01(current + _critChanceAmount);

        return FormattableString.Invariant(
            $"Крит: {current * PercentMultiplier:0}% → {next * PercentMultiplier:0}% (урон ×{player.CritDamageMultiplier:0})");
    }

    public override void Apply(Player player)
    {
        player.IncreaseCritChance(_critChanceAmount);
    }
}
