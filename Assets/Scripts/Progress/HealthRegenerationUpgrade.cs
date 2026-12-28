using System;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthRegenerationUpgrade", menuName = "Progress/Upgrades/HealthRegeneration")]
public class HealthRegenerationUpgrade : PlayerUpgrade
{
    [SerializeField] private float _healthPerSecond = 0.1f;

    public override string GetDescription(Player player)
    {
        float current = player.HealthRegeneration;
        float next = current + _healthPerSecond;

        return FormattableString.Invariant($"Регенерация: {current:0.##} → {next:0.##} HP/с");
    }

    public override void Apply(Player player)
    {
        player.IncreaseHealthRegeneration(_healthPerSecond);
    }
}
