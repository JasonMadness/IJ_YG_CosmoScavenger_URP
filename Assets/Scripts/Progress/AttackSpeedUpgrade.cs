using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackSpeedUpgrade", menuName = "Progress/Upgrades/AttackSpeed")]
public class AttackSpeedUpgrade : PlayerUpgrade
{
    [SerializeField] private float _attackSpeedPercent = 0.05f;

    public override string GetDescription(Player player)
    {
        float currentDelay = player.CurrentShootDelay;
        float nextDelay = Mathf.Max(currentDelay * (1f - _attackSpeedPercent), player.MinShootDelay);

        return FormattableString.Invariant($"Интервал: {currentDelay:0.00} → {nextDelay:0.00} с");
    }

    public override void Apply(Player player)
    {
        player.IncreaseAttackSpeed(_attackSpeedPercent);
    }
}
