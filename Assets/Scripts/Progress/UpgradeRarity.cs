using UnityEngine;

public enum UpgradeRarity
{
    Common,
    Rare,
    Epic,
}

public static class UpgradeRarityInfo
{
    public static string GetTitle(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Rare:
                return "Редкое";
            case UpgradeRarity.Epic:
                return "Эпическое";
            default:
                return "Обычное";
        }
    }

    public static string GetColorHex(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Rare:
                return "#4DA6FF";
            case UpgradeRarity.Epic:
                return "#C46BFF";
            default:
                return "#FFFFFF";
        }
    }

    public static Color GetCardColor(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Rare:
                return new Color(0.12f, 0.27f, 0.52f, 1f);
            case UpgradeRarity.Epic:
                return new Color(0.32f, 0.14f, 0.48f, 1f);
            default:
                return new Color(0.14f, 0.16f, 0.24f, 1f);
        }
    }
}
