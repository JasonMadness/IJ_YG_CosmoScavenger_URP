using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Панель магазина перманентных улучшений в главном меню.
/// </summary>
public sealed class MetaUpgradeShopView : MonoBehaviour
{
    [SerializeField] private MetaUpgradeCatalog _catalog;
    [SerializeField] private Text _balanceLabel;
    [SerializeField] private Button _closeButton;
    [SerializeField] private MetaUpgradeItemView[] _items;

    private MetaProgression _progression;

    private void Awake()
    {
        if (_closeButton != null)
            _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        if (_closeButton != null)
            _closeButton.onClick.RemoveListener(Close);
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

    private void Refresh()
    {
        if (_progression == null)
            _progression = MetaProgression.Instance;

        if (_balanceLabel != null && _progression != null)
            _balanceLabel.text = "Бонусов: " + _progression.AvailableBonuses;

        if (_items == null)
            return;

        IReadOnlyList<MetaUpgradeDefinition> upgrades = _catalog != null ? _catalog.Upgrades : null;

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

    private void Close()
    {
        gameObject.SetActive(false);
    }
}
