using UnityEngine;

[CreateAssetMenu(fileName = "WeaponUpgrade", menuName = "Progress/Upgrades/Weapon")]
public class WeaponUpgrade : PlayerUpgrade
{
    [SerializeField] private WeaponDefinition _weapon;

    public override bool IsAvailable(Player player)
    {
        return _weapon != null && player.CurrentWeapon != _weapon;
    }

    public override string GetDescription(Player player)
    {
        if (_weapon == null)
            return string.Empty;

        return _weapon.GetDescription() + "\nЗаменит текущее оружие";
    }

    public override void Apply(Player player)
    {
        if (_weapon != null)
            player.EquipWeapon(_weapon);
    }
}
