using UnityEngine;

public abstract class PlayerUpgrade : ScriptableObject
{
    [SerializeField] private string _title;

    public string Title => _title;

    public abstract string GetDescription(Player player);

    public abstract void Apply(Player player);
}
