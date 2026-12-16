using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    [SerializeField] private EnemyPool[] _enemyPools;
    [SerializeField] private EnemyProjectilePool _enemyProjectilePool;
    [SerializeField] private Player _player;

    private readonly Dictionary<EnemyArchetype, EnemyPool> _pools = new();
    private readonly HashSet<EnemyArchetype> _missingArchetypes = new();
    private EnemyPool _fallbackPool;
    private bool _poolsReady;

    public Enemy Create(EnemyArchetype archetype, EnemyWaveScale scale)
    {
        return Create(archetype, scale, EnemyEliteKind.None);
    }

    public Enemy Create(EnemyArchetype archetype, EnemyWaveScale scale, EnemyEliteKind eliteKind)
    {
        EnemyPool pool = GetPool(archetype);

        if (pool == null)
        {
            Debug.LogError("[EnemyFactory] Не назначен ни один EnemyPool в Inspector.");
            return null;
        }

        Enemy enemy = pool.Get();
        enemy.Initialize(_player, pool, scale, _enemyProjectilePool, eliteKind);
        return enemy;
    }

    private EnemyPool GetPool(EnemyArchetype archetype)
    {
        EnsurePoolsReady();

        if (_pools.TryGetValue(archetype, out EnemyPool pool))
            return pool;

        if (_missingArchetypes.Add(archetype))
            Debug.LogWarning($"[EnemyFactory] Нет пула для архетипа {archetype}, использую запасной.");

        return _fallbackPool;
    }

    private void EnsurePoolsReady()
    {
        if (_poolsReady)
            return;

        _poolsReady = true;

        if (_enemyPools == null)
            return;

        foreach (EnemyPool pool in _enemyPools)
        {
            if (pool == null)
                continue;

            if (_pools.ContainsKey(pool.Archetype) == false)
                _pools.Add(pool.Archetype, pool);

            if (_fallbackPool == null)
                _fallbackPool = pool;
        }
    }
}
