using System;
using UnityEngine;

[CreateAssetMenu(fileName = "VampirismUpgrade", menuName = "Progress/Upgrades/Vampirism")]
public class VampirismUpgrade : PlayerUpgrade
{
    private const float PercentMultiplier = 100f;

    [SerializeField] private float _vampirismPercent = 0.01f;

    public override string GetDescription(Player player)
    {
        float current = player.Vampirism;
        float next = current + _vampirismPercent;

        return FormattableString.Invariant(
            $"Вампиризм: {current * PercentMultiplier:0.#}% → {next * PercentMultiplier:0.#}%");
    }

    public override void Apply(Player player)
    {
        player.IncreaseVampirism(_vampirismPercent);
    }
}
