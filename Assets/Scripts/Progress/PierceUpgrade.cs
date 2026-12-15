using UnityEngine;

[CreateAssetMenu(fileName = "PierceUpgrade", menuName = "Progress/Upgrades/Pierce")]
public class PierceUpgrade : PlayerUpgrade
{
    [SerializeField] private int _pierceAmount = 1;

    public override string GetDescription(Player player)
    {
        int current = player.Pierce;
        int next = current + Mathf.Max(0, _pierceAmount);

        return $"Пробитие: {current} → {next}";
    }

    public override void Apply(Player player)
    {
        player.AddPierce(_pierceAmount);
    }
}
