using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackRadiusUpgrade", menuName = "Progress/Upgrades/AttackRadius")]
public class AttackRadiusUpgrade : PlayerUpgrade
{
    [SerializeField] private float _radiusPercent = 0.01f;

    public override string GetDescription(Player player)
    {
        float currentRadius = player.AttackRadius;
        float nextRadius = currentRadius + player.BaseAttackRadius * _radiusPercent;

        return FormattableString.Invariant($"{currentRadius:0.00} → {nextRadius:0.00} м");
    }

    public override void Apply(Player player)
    {
        player.IncreaseAttackRadius(_radiusPercent);
    }
}
