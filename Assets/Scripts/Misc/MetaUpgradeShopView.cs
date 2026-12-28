using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MetaUpgradeShopView : MonoBehaviour
{
    private const int Columns = 2;
    private const float HorizontalGap = 12f;
    private const float VerticalGap = 8f;
    private const float CardHeight = 104f;
    private const float DefaultContainerWidth = 860f;

    [SerializeField] private MetaUpgradeCatalog _catalog;
    [SerializeField] private TMP_Text _balanceLabel;
    [SerializeField] private Button _closeButton;
    [SerializeField] private MetaUpgradeItemView[] _items;

    private MetaProgression _progression;

    private void Awake()
    {
        if (_closeButton != null)
            _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        _progression = MetaProgression.Instance;

        if (_progression != null)
            _progression.Changed += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (_progression != null)
            _progression.Changed -= Refresh;
    }

    private void OnDestroy()
    {
        if (_closeButton != null)
            _closeButton.onClick.RemoveListener(Close);
    }

    private void Refresh()
    {
        if (_progression == null)
            _progression = MetaProgression.Instance;

        if (_balanceLabel != null && _progression != null)
            _balanceLabel.text = "Бонусов: " + _progression.AvailableBonuses;

        if (_items == null)
            return;

        IReadOnlyList<MetaUpgradeDefinition> upgrades = _catalog != null ? _catalog.Upgrades : null;

        if (upgrades != null)
        {
            EnsureItemCount(upgrades.Count);
            LayoutItems(upgrades.Count);
        }

        for (int i = 0; i < _items.Length; i++)
        {
            MetaUpgradeItemView item = _items[i];

            if (item == null)
                continue;

            if (upgrades != null && i < upgrades.Count)
            {
                item.gameObject.SetActive(true);
                item.Bind(upgrades[i], Buy);
                item.Refresh(_progression);
            }
            else
            {
                item.gameObject.SetActive(false);
            }
        }
    }

    private void Buy(MetaUpgradeDefinition definition)
    {
        if (_progression == null || definition == null)
            return;

        int level = _progression.GetUpgradeLevel(definition.Bonus, definition.AmountPerLevel);
        int price = definition.PriceForLevel(level);

        if (_progression.TryPurchaseUpgrade(definition.Bonus, definition.AmountPerLevel, price))
            Refresh();
    }

    private void EnsureItemCount(int requiredCount)
    {
        if (_items == null || _items.Length == 0 || requiredCount <= _items.Length)
            return;

        MetaUpgradeItemView template = _items[0];

        if (template == null)
            return;

        List<MetaUpgradeItemView> items = new List<MetaUpgradeItemView>(_items);

        while (items.Count < requiredCount)
        {
            MetaUpgradeItemView clone = Instantiate(template, template.transform.parent);
            clone.name = "UpgradeCard" + (items.Count + 1);
            items.Add(clone);
        }

        _items = items.ToArray();
    }

    private void LayoutItems(int activeCount)
    {
        if (_items == null || _items.Length == 0 || activeCount <= 0)
            return;

        RectTransform container = _items[0] != null ? _items[0].transform.parent as RectTransform : null;
        float containerWidth = container != null && container.rect.width > 0f
            ? container.rect.width
            : DefaultContainerWidth;
        int columns = Mathf.Min(Columns, activeCount);
        int rows = Mathf.CeilToInt(activeCount / (float)columns);
        float cardWidth = (containerWidth - HorizontalGap * (columns - 1)) / columns;
        float verticalStep = CardHeight + VerticalGap;
        float startY = (rows - 1) * verticalStep * 0.5f;
        float startX = -(columns - 1) * (cardWidth + HorizontalGap) * 0.5f;

        for (int i = 0; i < activeCount && i < _items.Length; i++)
        {
            MetaUpgradeItemView item = _items[i];

            if (item == null)
                continue;

            if (item.transform is RectTransform rect)
            {
                int row = i / columns;
                int column = i % columns;
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(cardWidth, CardHeight);
                rect.anchoredPosition = new Vector2(
                    startX + column * (cardWidth + HorizontalGap),
                    startY - row * verticalStep);
            }

            item.ApplyCompactLayout(cardWidth);
        }
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }
}
