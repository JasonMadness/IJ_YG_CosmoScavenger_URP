using UnityEngine;

public enum UpgradeRarity
{
    Common,
    Rare,
    Epic,
}

public static class UpgradeRarityInfo
{
    private static readonly Color CommonCardColor = new Color(0.14f, 0.16f, 0.24f, 1f);
    private static readonly Color RareCardColor = new Color(0.12f, 0.27f, 0.52f, 1f);
    private static readonly Color EpicCardColor = new Color(0.32f, 0.14f, 0.48f, 1f);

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
                return RareCardColor;
            case UpgradeRarity.Epic:
                return EpicCardColor;
            default:
                return CommonCardColor;
        }
    }
}
