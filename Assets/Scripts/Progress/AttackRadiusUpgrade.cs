using UnityEngine;

[CreateAssetMenu(fileName = "AttackRadiusUpgrade", menuName = "Progress/Upgrades/AttackRadius")]
public class AttackRadiusUpgrade : PlayerUpgrade
{
    [SerializeField] private float _radiusPercent = 0.01f;

    public override void Apply(Player player)
    {
        player.IncreaseAttackRadius(_radiusPercent);
    }
}
