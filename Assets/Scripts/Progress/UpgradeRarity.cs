using UnityEngine;

public enum UpgradeRarity
{
    Common,
    Rare,
    Epic,
}

public static class UpgradeRarityInfo
{
    private static readonly Color CommonCardFill = new Color(0.16f, 0.23f, 0.38f, 1f);
    private static readonly Color RareCardFill = new Color(0.09f, 0.30f, 0.56f, 1f);
    private static readonly Color EpicCardFill = new Color(0.30f, 0.13f, 0.52f, 1f);

    private static readonly Color CommonCardFrame = new Color(0.72f, 0.80f, 0.96f, 1f);
    private static readonly Color RareCardFrame = new Color(0.30f, 0.72f, 1f, 1f);
    private static readonly Color EpicCardFrame = new Color(0.82f, 0.45f, 1f, 1f);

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
                return "#6CC8FF";
            case UpgradeRarity.Epic:
                return "#D98CFF";
            default:
                return "#D8E3FA";
        }
    }

    public static Color GetCardFillColor(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Rare:
                return RareCardFill;
            case UpgradeRarity.Epic:
                return EpicCardFill;
            default:
                return CommonCardFill;
        }
    }

    public static Color GetCardFrameColor(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Rare:
                return RareCardFrame;
            case UpgradeRarity.Epic:
                return EpicCardFrame;
            default:
                return CommonCardFrame;
        }
    }
}
