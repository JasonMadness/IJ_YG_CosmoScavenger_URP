using UnityEngine;

public abstract class PlayerUpgrade : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField] private UpgradeRarity _rarity = UpgradeRarity.Common;

    public string Title => _title;

    public UpgradeRarity Rarity => _rarity;

    public abstract string GetDescription(Player player);

    public abstract void Apply(Player player);

    public virtual bool IsAvailable(Player player)
    {
        return true;
    }
}
