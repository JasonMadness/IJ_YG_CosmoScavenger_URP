using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class EnemyDetector : MonoBehaviour
{
    private const int MaxColliders = 32;

    [SerializeField] private float _radius = 5f;
    [SerializeField] private LayerMask _enemyLayer;

    private readonly Collider[] _buffer = new Collider[MaxColliders];

    private float _baseRadius;

    public float Radius => _radius;

    public float BaseRadius => _baseRadius;

    public event Action<Enemy> ClosestEnemyDetected;

    public event Action RadiusChanged;

    private void Awake()
    {
        _baseRadius = _radius;
    }

    private void Update()
    {
        DetectClosestEnemy();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }

    public void DetectClosestEnemy()
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position, _radius, _buffer, _enemyLayer);

        float closestDistance = Mathf.Infinity;
        Enemy closestEnemy = null;

        for (int i = 0; i < count; i++)
        {
            if (_buffer[i].TryGetComponent(out Enemy enemy) == false)
                continue;

            if (enemy.IsTargetable == false)
                continue;

            float sqrDistance = (enemy.transform.position - transform.position).sqrMagnitude;

            if (sqrDistance < closestDistance)
            {
                closestDistance = sqrDistance;
                closestEnemy = enemy;
            }
        }

        ClosestEnemyDetected?.Invoke(closestEnemy);
    }

    public void IncreaseRadius(float percent)
    {
        if ((percent > 0f) == false || float.IsInfinity(percent))
            return;

        _radius += _baseRadius * percent;
        RadiusChanged?.Invoke();
    }
}
