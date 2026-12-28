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

    public void ApplyCompactLayout(float cardWidth)
    {
        float labelWidth = Mathf.Max(120f, cardWidth - 200f);
        float descriptionWidth = Mathf.Max(100f, cardWidth - 190f);

        ConfigureLabel(_titleLabel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -5f), new Vector2(labelWidth, 28f), 18f);
        ConfigureLabel(_descriptionLabel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -32f), new Vector2(descriptionWidth, 69f), 11f);
        ConfigureLabel(_priceLabel, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -6f), new Vector2(140f, 28f), 18f);

        if (_priceLabel != null)
            _priceLabel.alignment = TextAlignmentOptions.TopRight;

        if (_buyButton != null && _buyButton.transform is RectTransform buttonRect)
        {
            buttonRect.anchorMin = new Vector2(1f, 0f);
            buttonRect.anchorMax = new Vector2(1f, 0f);
            buttonRect.pivot = new Vector2(1f, 0f);
            buttonRect.anchoredPosition = new Vector2(-14f, 8f);
            buttonRect.sizeDelta = new Vector2(140f, 40f);
        }
    }

    private static void ConfigureLabel(
        TMP_Text label,
        Vector2 anchor,
        Vector2 pivot,
        Vector2 anchoredPosition,
        Vector2 size,
        float fontSize)
    {
        if (label == null)
            return;

        RectTransform rect = label.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        label.fontSize = fontSize;
    }

    private string FormatEffect(float amount)
    {
        switch (_definition.Bonus)
        {
            case PermanentBonus.Armor:
                return "+" + amount.ToString("0.##");
            case PermanentBonus.MagazineSize:
            case PermanentBonus.Pierce:
                return "+" + Mathf.RoundToInt(amount);
            case PermanentBonus.HealthRegeneration:
                return "+" + amount.ToString("0.##") + " HP/с";
            default:
                return "+" + Mathf.RoundToInt(amount * PercentMultiplier) + "%";
        }
    }

    private void HandleBuy()
    {
        _onBuy?.Invoke(_definition);
    }
}
