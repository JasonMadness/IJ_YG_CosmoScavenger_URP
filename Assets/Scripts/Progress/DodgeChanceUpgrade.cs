using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DodgeChanceUpgrade", menuName = "Progress/Upgrades/DodgeChance")]
public class DodgeChanceUpgrade : PlayerUpgrade
{
    private const float PercentMultiplier = 100f;

    [SerializeField] private float _dodgeChanceAmount = 0.01f;

    public override string GetDescription(Player player)
    {
        float current = player.DodgeChance;
        float next = Mathf.Clamp(current + _dodgeChanceAmount, 0f, Health.MaxDodgeChance);

        return FormattableString.Invariant(
            $"Уворот: {current * PercentMultiplier:0}% → {next * PercentMultiplier:0}%");
    }

    public override void Apply(Player player)
    {
        player.IncreaseDodgeChance(_dodgeChanceAmount);
    }
}
