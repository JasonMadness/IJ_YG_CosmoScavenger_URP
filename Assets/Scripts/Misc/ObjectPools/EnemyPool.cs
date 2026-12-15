using UnityEngine;

public class EnemyPool : Pool<Enemy>
{
    [SerializeField] private EnemyArchetype _archetype;

    public EnemyArchetype Archetype => _archetype;
}
