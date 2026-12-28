using System;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthUpgrade", menuName = "Progress/Upgrades/Health")]
public class HealthUpgrade : PlayerUpgrade
{
    [SerializeField] private float _healthPercent = 0.05f;

    public override string GetDescription(Player player)
    {
        float current = player.MaxHealth;
        float next = current * (1f + _healthPercent);

        return FormattableString.Invariant($"Макс. здоровье: {current:0} → {next:0}");
    }

    public override void Apply(Player player)
    {
        player.IncreaseMaxHealth(_healthPercent);
    }
}
