using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageUpgrade", menuName = "Progress/Upgrades/Damage")]
public class DamageUpgrade : PlayerUpgrade
{
    [SerializeField] private float _damagePercent = 0.05f;

    public override string GetDescription(Player player)
    {
        Vector2 current = player.GetDamageRange();
        Vector2 next = player.GetDamageRange(_damagePercent);

        return FormattableString.Invariant(
            $"{current.x:0.00}–{current.y:0.00} → {next.x:0.00}–{next.y:0.00}");
    }

    public override void Apply(Player player)
    {
        player.IncreaseDamage(_damagePercent);
    }
}
