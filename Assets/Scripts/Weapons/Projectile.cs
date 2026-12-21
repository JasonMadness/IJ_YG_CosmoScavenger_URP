using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private const float MinNormalSqrMagnitude = 0.0001f;
    private const float MinVfxScale = 0.1f;
    private const float DefaultVfxScale = 1f;
    private const float DefaultTrailWidth = 0.14f;
    private const float DefaultTrailLifetime = 0.12f;

    private static readonly Color DefaultVfxColor = new Color(0.3f, 1f, 0.7f, 1f);

    [SerializeField] private float _speed = 10f;
    [SerializeField] private Rigidbody _rigidbody;

    private readonly HashSet<Enemy> _hitEnemies = new();

    private float _damage;
    private float _damageRoll01;
    private int _pierceRemaining;
    private ProjectilePool _pool;
    private TrailRenderer _trail;
    private Color _vfxColor = DefaultVfxColor;
    private float _vfxScale = DefaultVfxScale;
    private float _trailWidth = DefaultTrailWidth;
    private float _trailLifetime = DefaultTrailLifetime;
    private bool _critical;
    private bool _isReleased;

    private void Awake()
    {
        _trail = VfxTrail.Ensure(gameObject);
    }

    private void FixedUpdate()
    {
        _rigidbody.velocity = transform.forward * _speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isReleased)
            return;

        if (other.GetComponentInParent<Player>() != null)
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            if (_hitEnemies.Add(enemy) == false)
                return;

            SpawnHitEffect(other, enemy);

            Vector3 damageNumberPosition = enemy.GetDamageNumberPosition();
            enemy.TakeDamage(_damage);
            DamageNumberSpawner.Show(damageNumberPosition, _damage, _damageRoll01);

            if (_pierceRemaining > 0)
            {
                _pierceRemaining--;
                return;
            }
        }

        Release();
    }

    public void Initialize(ProjectilePool pool)
    {
        _pool = pool;
        _isReleased = false;
        _critical = false;
        _hitEnemies.Clear();
        _pierceRemaining = 0;
        VfxTrail.Stop(_trail);
    }

    public void SetDamage(float damage, float damageRoll01)
    {
        _damage = damage;
        _damageRoll01 = damageRoll01;
    }

    public void SetSpeed(float speed)
    {
        if (speed > 0f)
            _speed = speed;
    }

    public void SetPierce(int pierce)
    {
        _pierceRemaining = Mathf.Max(0, pierce);
    }

    public void SetCritical(bool critical)
    {
        _critical = critical;
    }

    public void SetVisual(Color color, float scale, float trailWidth, float trailLifetime)
    {
        _vfxColor = color;
        _vfxScale = Mathf.Max(MinVfxScale, scale);
        _trailWidth = trailWidth > 0f ? trailWidth : DefaultTrailWidth;
        _trailLifetime = trailLifetime > 0f ? trailLifetime : DefaultTrailLifetime;

        if (_trail == null)
            _trail = VfxTrail.Ensure(gameObject);

        VfxTrail.Apply(_trail, _vfxColor, _trailWidth * _vfxScale, _trailLifetime);
    }

    private void SpawnHitEffect(Collider other, Enemy enemy)
    {
        Vector3 contactPoint = other.ClosestPoint(transform.position);
        Vector3 normal = transform.position - contactPoint;

        if (normal.sqrMagnitude < MinNormalSqrMagnitude)
            normal = -transform.forward;

        if (normal.sqrMagnitude < MinNormalSqrMagnitude)
            normal = Vector3.up;

        VfxSpawner.HitSpark(contactPoint, normal.normalized, _vfxColor, _vfxScale, _critical);
        enemy.PlayHitFeedback(_critical);
    }

    private void Release()
    {
        if (_isReleased)
            return;

        _isReleased = true;
        VfxTrail.Stop(_trail);

        if (_pool == null)
            Destroy(gameObject);
        else
            _pool.Release(this);
    }
}
