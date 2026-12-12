using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Каталог перманентных улучшений, доступных в магазине главного меню.
/// </summary>
[CreateAssetMenu(fileName = "MetaUpgradeCatalog", menuName = "Progress/MetaUpgradeCatalog")]
public sealed class MetaUpgradeCatalog : ScriptableObject
{
    [SerializeField] private List<MetaUpgradeDefinition> _upgrades = new();

    public IReadOnlyList<MetaUpgradeDefinition> Upgrades => _upgrades;
}
