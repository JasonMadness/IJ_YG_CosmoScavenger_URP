using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MoveSpeedUpgrade", menuName = "Progress/Upgrades/MoveSpeed")]
public class MoveSpeedUpgrade : PlayerUpgrade
{
    [SerializeField] private float _speedPercent = 0.15f;

    public override string GetDescription(Player player)
    {
        float currentSpeed = player.MoveSpeed;
        float nextSpeed = currentSpeed * (1f + _speedPercent);

        return FormattableString.Invariant($"{currentSpeed:0.00} → {nextSpeed:0.00}");
    }

    public override void Apply(Player player)
    {
        player.IncreaseMoveSpeed(_speedPercent);
    }
}
