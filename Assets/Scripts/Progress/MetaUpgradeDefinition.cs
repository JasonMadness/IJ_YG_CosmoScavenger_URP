using System;
using UnityEngine;

[Serializable]
public sealed class MetaUpgradeDefinition
{
    [SerializeField] private PermanentBonus _bonus;
    [SerializeField] private UpgradeRarity _rarity = UpgradeRarity.Common;
    [SerializeField] private string _title;
    [SerializeField] private string _description;
    [SerializeField] private float _amountPerLevel;
    [SerializeField] private int _basePrice;
    [SerializeField] private int _priceStep;
    [SerializeField] private int _maxLevel;

    public PermanentBonus Bonus => _bonus;

    public UpgradeRarity Rarity => _rarity;

    public string Title => _title;

    public string Description => _description;

    public float AmountPerLevel => _amountPerLevel;

    public int BasePrice => _basePrice;

    public int PriceStep => _priceStep;

    public int MaxLevel => _maxLevel;

    public int PriceForLevel(int level)
    {
        return Mathf.Max(0, _basePrice + _priceStep * Mathf.Max(0, level));
    }

    public bool IsMaxLevel(int level)
    {
        return _maxLevel > 0 && level >= _maxLevel;
    }
}
