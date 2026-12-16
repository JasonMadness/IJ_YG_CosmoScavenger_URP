using UnityEngine;

[CreateAssetMenu(fileName = "ArmorUpgrade", menuName = "Progress/Upgrades/Armor")]
public class ArmorUpgrade : PlayerUpgrade
{
    [SerializeField] private float _armorAmount = 0.05f;

    public override string GetDescription(Player player)
    {
        float currentResistance = player.DamageResistance;
        float nextResistance = Mathf.Clamp(
            currentResistance + _armorAmount, 0f, Health.MaxResistance);

        return $"Сопротивление: {currentResistance * 100f:0}% → {nextResistance * 100f:0}%";
    }

    public override void Apply(Player player)
    {
        player.IncreaseArmor(_armorAmount);
    }
}
