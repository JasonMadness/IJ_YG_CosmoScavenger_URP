using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ReloadSpeedUpgrade", menuName = "Progress/Upgrades/ReloadSpeed")]
public class ReloadSpeedUpgrade : PlayerUpgrade
{
    [SerializeField] private float _reloadSpeedPercent = 0.05f;

    public override string GetDescription(Player player)
    {
        float currentDuration = player.CurrentReloadDuration;
        float nextDuration = Mathf.Max(
            currentDuration * (1f - _reloadSpeedPercent),
            player.MinReloadDuration);

        return FormattableString.Invariant(
            $"Перезарядка: {currentDuration:0.00} → {nextDuration:0.00} с");
    }

    public override void Apply(Player player)
    {
        player.IncreaseReloadSpeed(_reloadSpeedPercent);
    }
}
