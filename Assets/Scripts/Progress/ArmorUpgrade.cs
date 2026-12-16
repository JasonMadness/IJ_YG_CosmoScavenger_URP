using UnityEngine;

[CreateAssetMenu(fileName = "ArmorUpgrade", menuName = "Progress/Upgrades/Armor")]
public class ArmorUpgrade : PlayerUpgrade
{
    private const float PercentMultiplier = 100f;

    [SerializeField] private float _armorAmount = 0.05f;

    public override string GetDescription(Player player)
    {
        float currentResistance = player.DamageResistance;
        float nextResistance = Mathf.Clamp(
            currentResistance + _armorAmount, 0f, Health.MaxResistance);

        return $"Сопротивление: {currentResistance * PercentMultiplier:0}% → {nextResistance * PercentMultiplier:0}%";
    }

    public override void Apply(Player player)
    {
        player.IncreaseArmor(_armorAmount);
    }
}
