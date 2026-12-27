using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MetaUpgradeItemView : MonoBehaviour
{
    private const float PercentMultiplier = 100f;

    [SerializeField] private TMP_Text _titleLabel;
    [SerializeField] private TMP_Text _descriptionLabel;
    [SerializeField] private TMP_Text _priceLabel;
    [SerializeField] private Button _buyButton;

    private MetaUpgradeDefinition _definition;
    private Action<MetaUpgradeDefinition> _onBuy;

    private void Awake()
    {
        if (_buyButton != null)
            _buyButton.onClick.AddListener(HandleBuy);
    }

    private void OnDestroy()
    {
        if (_buyButton != null)
            _buyButton.onClick.RemoveListener(HandleBuy);
    }

    public void Bind(MetaUpgradeDefinition definition, Action<MetaUpgradeDefinition> onBuy)
    {
        _definition = definition;
        _onBuy = onBuy;
    }

    public void Refresh(MetaProgression progression)
    {
        if (_definition == null || progression == null)
            return;

        int level = progression.GetUpgradeLevel(_definition.Bonus, _definition.AmountPerLevel);
        int price = _definition.PriceForLevel(level);

        if (_titleLabel != null)
            _titleLabel.text = _definition.Title;

        if (_descriptionLabel != null)
            _descriptionLabel.text = BuildDescription(level);

        if (_priceLabel != null)
            _priceLabel.text = "Цена: " + price;

        if (_buyButton != null)
            _buyButton.interactable = _definition.IsMaxLevel(level) == false
                                      && progression.AvailableBonuses >= price;
    }

    private string BuildDescription(int level)
    {
        float current = _definition.AmountPerLevel * level;
        float next = _definition.AmountPerLevel * (level + 1);

        string text = "Уровень: " + level;

        if (string.IsNullOrEmpty(_definition.Description) == false)
            text += "\n" + _definition.Description;

        text += "\nСейчас: " + FormatEffect(current) + "  →  Следующий: " + FormatEffect(next);
        return text;
    }

    private string FormatEffect(float amount)
    {
        if (_definition.Bonus == PermanentBonus.Armor)
            return "+" + amount.ToString("0.##");

        return "+" + Mathf.RoundToInt(amount * PercentMultiplier) + "%";
    }

    private void HandleBuy()
    {
        _onBuy?.Invoke(_definition);
    }
}
