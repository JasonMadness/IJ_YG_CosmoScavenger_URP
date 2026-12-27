using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MagazineSizeUpgrade", menuName = "Progress/Upgrades/MagazineSize")]
public class MagazineSizeUpgrade : PlayerUpgrade
{
    [SerializeField] private WeaponDefinition _machineGun;
    [SerializeField] private int _machineGunBonus = 5;
    [SerializeField] private WeaponDefinition _rifle;
    [SerializeField] private int _rifleBonus = 1;
    [SerializeField] private WeaponDefinition _shotgun;
    [SerializeField] private int _shotgunBonus = 2;

    public override bool IsAvailable(Player player)
    {
        return player != null
            && player.CurrentWeapon != null
            && GetBonus(player.CurrentWeapon) > 0;
    }

    public override string GetDescription(Player player)
    {
        int bonus = player != null && player.CurrentWeapon != null
            ? GetBonus(player.CurrentWeapon)
            : 0;

        if (bonus <= 0)
            return string.Empty;

        int current = player.MagazineSize;
        int next = current + bonus;

        return FormattableString.Invariant($"Обойма: {current} → {next}");
    }

    public override void Apply(Player player)
    {
        if (player == null || player.CurrentWeapon == null)
            return;

        int bonus = GetBonus(player.CurrentWeapon);

        if (bonus > 0)
            player.IncreaseMagazineSize(bonus);
    }

    private int GetBonus(WeaponDefinition weapon)
    {
        if (weapon == null)
            return 0;

        if (weapon == _machineGun)
            return Mathf.Max(0, _machineGunBonus);

        if (weapon == _rifle)
            return Mathf.Max(0, _rifleBonus);

        if (weapon == _shotgun)
            return Mathf.Max(0, _shotgunBonus);

        return 0;
    }
}
