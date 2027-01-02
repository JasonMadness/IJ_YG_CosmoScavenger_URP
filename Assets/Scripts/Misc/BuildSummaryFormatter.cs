using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class BuildSummaryFormatter
{
    private const string NoUpgradesText = "Пока нет";

    public static string FormatWeapon(Player player)
    {
        WeaponDefinition weapon = player.CurrentWeapon;

        if (weapon == null)
            return string.Empty;

        Vector2 damageRange = player.GetDamageRange();
        float averageDamage = (damageRange.x + damageRange.y) * 0.5f;
        float critFactor = 1f + player.CritChance * (player.CritDamageMultiplier - 1f);
        float shotDamage = averageDamage * weapon.ProjectileCount * critFactor;
        int magazineSize = player.MagazineSize;
        float shootDelay = player.CurrentShootDelay;
        float reloadDuration = player.CurrentReloadDuration;
        float burstDps = shotDamage / shootDelay;
        float cycleDuration = (magazineSize - 1) * shootDelay + Mathf.Max(reloadDuration, shootDelay);
        float sustainedDps = shotDamage * magazineSize / cycleDuration;

        return weapon.Title + "\n"
            + "DPS в очереди: " + burstDps.ToString("0.#") + "\n"
            + "DPS с перезарядкой: " + sustainedDps.ToString("0.#") + "\n"
            + "Обойма: " + magazineSize + "\n"
            + "Пробитие: " + player.Pierce;
    }

    public static string FormatUpgrades(IReadOnlyList<PlayerUpgrade> upgrades)
    {
        if (upgrades.Count == 0)
            return NoUpgradesText;

        List<PlayerUpgrade> order = new();
        Dictionary<PlayerUpgrade, int> counts = new();

        foreach (PlayerUpgrade upgrade in upgrades)
        {
            if (counts.TryGetValue(upgrade, out int count) == false)
                order.Add(upgrade);

            counts[upgrade] = count + 1;
        }

        StringBuilder builder = new();

        foreach (PlayerUpgrade upgrade in order)
        {
            builder.Append("<color=").Append(UpgradeRarityInfo.GetColorHex(upgrade.Rarity)).Append('>');
            builder.Append(upgrade.Title).Append("</color>");

            if (counts[upgrade] > 1)
                builder.Append(" x").Append(counts[upgrade]);

            builder.Append('\n');
        }

        return builder.ToString();
    }
}
